using PDFtoImage;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using SkiaSharp;
using System.Text.Json;
using System.Text.RegularExpressions;
using ZXing.SkiaSharp;

namespace HIMS.API.Utility
{
    public interface IDocumentRecognitionService
    {
        Task<DocumentRecognitionResult> RecognizeAsync(string filePath);
    }

    /// <summary>
    /// Identification is "Qr", "Barcode" or "Pending" when no valid application sticker was decoded.
    /// Classification relies exclusively on the decoded sticker; page text is never read.
    /// </summary>
    public sealed record DocumentRecognitionResult(
        string Identification,
        string? BarcodeValue,
        decimal? Confidence,
        string? ErrorMessage,
        IReadOnlyList<DocumentRecognitionSegment>? Segments = null,
        int PageCount = 1);

    public sealed record DocumentRecognitionSegment(
        int StartPage,
        int EndPage,
        string Identification,
        string? BarcodeValue,
        decimal? Confidence,
        string? ErrorMessage);

    public sealed class DocumentRecognitionService : IDocumentRecognitionService
    {
        private const int FastPassMaxEdge = 1600;
        private const int PdfRenderDpi = 300;
        private static readonly Regex TrackingId =
            new(@"DOC\d{14}", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly int DecodeParallelism = Math.Clamp(Environment.ProcessorCount / 2, 1, 4);

        public async Task<DocumentRecognitionResult> RecognizeAsync(string filePath)
        {
            return await Task.Run(() => Recognize(filePath));
        }

        private DocumentRecognitionResult Recognize(string filePath)
        {
            if (!File.Exists(filePath))
                return Unreadable("The uploaded source file is unavailable.");

            try
            {
                if (Path.GetExtension(filePath).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                    return RecognizePdf(filePath);
                using var bitmap = SKBitmap.Decode(File.ReadAllBytes(filePath));
                if (bitmap == null)
                    return Unreadable("The uploaded image could not be decoded.");
                var code = DecodeCode(bitmap);
                return ToResult(code, 1, "No QR code or barcode sticker was found on this page.");
            }
            catch (Exception ex)
            {
                return Unreadable($"Document recognition failed: {ex.Message}");
            }
        }

        private static DocumentRecognitionResult Unreadable(string message) =>
            new("Pending", null, null, message, null, 1);

        private static DocumentRecognitionResult ToResult(DecodedCode? code, int pageCount, string notFoundMessage)
        {
            if (code == null) return new("Pending", null, null, notFoundMessage, null, pageCount);
            var tracking = ExtractTrackingId(code.Text);
            return tracking == null
                ? new("Pending", code.Text, null,
                    "The detected code is not a valid application tracking ID.", null, pageCount)
                : new(code.Type, tracking, 100, null, null, pageCount);
        }

        private DocumentRecognitionResult RecognizePdf(string filePath)
        {
            var bytes = File.ReadAllBytes(filePath);
            var pageCount = Conversion.GetPageCount(bytes, null);
            var pageCodes = new DecodedCode?[pageCount];
            using (var gate = new SemaphoreSlim(DecodeParallelism))
            {
                var tasks = new List<Task>();
                var pageNumber = 0;
                foreach (var renderedPage in Conversion.ToImages(bytes, null, new RenderOptions { Dpi = PdfRenderDpi }))
                {
                    var index = pageNumber++;
                    var bitmap = renderedPage;
                    gate.Wait();
                    tasks.Add(Task.Run(() =>
                    {
                        try { pageCodes[index] = DecodeCode(bitmap); }
                        finally { bitmap.Dispose(); gate.Release(); }
                    }));
                }
                Task.WaitAll(tasks.ToArray());
            }

            var segments = new List<MutableSegment>();
            MutableSegment? current = null;
            string? strayCode = null;
            for (var index = 0; index < pageCodes.Length; index++)
            {
                var number = index + 1;
                var code = pageCodes[index];
                var tracking = ExtractTrackingId(code?.Text);
                if (tracking != null)
                {
                    current = new MutableSegment
                    {
                        StartPage = number, EndPage = number, Identification = code!.Type, BarcodeValue = tracking
                    };
                    segments.Add(current);
                }
                else if (current == null)
                {
                    strayCode = code?.Text;
                    current = new MutableSegment { StartPage = number, EndPage = number, BarcodeValue = strayCode };
                    segments.Add(current);
                }
                else
                {
                    current.EndPage = number;
                }
            }

            var mapped = segments.Select(segment => new DocumentRecognitionSegment(
                segment.StartPage,
                segment.EndPage,
                segment.Identification,
                segment.BarcodeValue,
                segment.Identification == "Pending" ? null : 100,
                segment.Identification != "Pending"
                    ? null
                    : segment.BarcodeValue != null
                        ? "The detected code is not a valid application tracking ID."
                        : "No QR code or barcode sticker was found on the first page of this document.")).ToList();
            var first = mapped.FirstOrDefault(segment => segment.Identification != "Pending");
            return first == null
                ? new("Pending", strayCode, null,
                    strayCode != null
                        ? "The detected code is not a valid application tracking ID."
                        : "No QR code or barcode sticker was found in this document.", mapped, pageCount)
                : new(first.Identification, first.BarcodeValue, 100, null, mapped, pageCount);
        }

        private sealed record DecodedCode(string Text, string Type);

        private static DecodedCode? DecodeCode(SKBitmap bitmap)
        {
            // A fast pass on a reduced image covers the common clean-scan case cheaply.
            using var reduced = ScaleToMaxEdge(bitmap, FastPassMaxEdge);
            var code = TryDecode(reduced ?? bitmap, tryHarder: false);
            if (code != null) return code;

            using var enhanced = EnhanceContrast(reduced ?? bitmap);
            code = TryDecode(enhanced, tryHarder: true);
            if (code != null) return code;

            // Printed stickers are small on a full page, so downscaling destroys them. Re-read the
            // printed area at full resolution, then fall back to overlapping tiles.
            code = DecodeContentArea(bitmap);
            if (code != null) return code;
            return DecodeTiles(bitmap);
        }

        private static DecodedCode? DecodeContentArea(SKBitmap bitmap)
        {
            var area = FindContentBounds(bitmap);
            if (area == null) return null;
            using var crop = new SKBitmap();
            if (!bitmap.ExtractSubset(crop, area.Value)) return null;
            var longest = Math.Max(crop.Width, crop.Height);
            // Small stickers need enlarging so every QR module spans several pixels.
            using var resized = longest < 900 ? ScaleToEdge(crop, 900) : ScaleToMaxEdge(crop, FastPassMaxEdge);
            return TryDecode(resized ?? crop, tryHarder: true);
        }

        private static DecodedCode? DecodeTiles(SKBitmap bitmap)
        {
            const int columns = 2, rows = 3;
            var tileWidth = bitmap.Width / columns;
            var tileHeight = bitmap.Height / rows;
            // 25% overlap stops a sticker that straddles a boundary from being split.
            var overlapX = tileWidth / 4;
            var overlapY = tileHeight / 4;
            for (var row = 0; row < rows; row++)
            {
                for (var column = 0; column < columns; column++)
                {
                    var left = Math.Max(0, column * tileWidth - overlapX);
                    var top = Math.Max(0, row * tileHeight - overlapY);
                    var right = Math.Min(bitmap.Width, (column + 1) * tileWidth + overlapX);
                    var bottom = Math.Min(bitmap.Height, (row + 1) * tileHeight + overlapY);
                    using var tile = new SKBitmap();
                    if (!bitmap.ExtractSubset(tile, new SKRectI(left, top, right, bottom))) continue;
                    var code = TryDecode(tile, tryHarder: true);
                    if (code != null) return code;
                }
            }
            return null;
        }

        // Bounds of non-white pixels, or null when the page is blank or filled with content.
        private static SKRectI? FindContentBounds(SKBitmap bitmap)
        {
            if (bitmap.BytesPerPixel != 4) return null;
            var pixels = bitmap.GetPixelSpan();
            var stride = bitmap.RowBytes;
            int minX = bitmap.Width, minY = bitmap.Height, maxX = -1, maxY = -1;
            for (var y = 0; y < bitmap.Height; y += 2)
            {
                var rowStart = y * stride;
                for (var x = 0; x < bitmap.Width; x += 2)
                {
                    var offset = rowStart + x * 4;
                    if ((pixels[offset] + pixels[offset + 1] + pixels[offset + 2]) / 3 >= 200) continue;
                    if (x < minX) minX = x;
                    if (x > maxX) maxX = x;
                    if (y < minY) minY = y;
                    if (y > maxY) maxY = y;
                }
            }
            if (maxX < 0) return null;
            const int margin = 24;
            var bounds = new SKRectI(
                Math.Max(0, minX - margin), Math.Max(0, minY - margin),
                Math.Min(bitmap.Width, maxX + margin), Math.Min(bitmap.Height, maxY + margin));
            var coverage = (double)bounds.Width * bounds.Height / ((double)bitmap.Width * bitmap.Height);
            return coverage > 0.6 ? null : bounds;
        }

        private static SKBitmap? ScaleToEdge(SKBitmap source, int edge)
        {
            var longest = Math.Max(source.Width, source.Height);
            if (longest == edge) return null;
            var scale = (double)edge / longest;
            var info = new SKImageInfo(
                Math.Max(1, (int)(source.Width * scale)), Math.Max(1, (int)(source.Height * scale)));
            return source.Resize(info, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
        }

        private static DecodedCode? TryDecode(SKBitmap bitmap, bool tryHarder)
        {
            var reader = new BarcodeReader
            {
                AutoRotate = tryHarder,
                Options = new ZXing.Common.DecodingOptions
                {
                    TryHarder = tryHarder,
                    TryInverted = tryHarder,
                    PureBarcode = false,
                    PossibleFormats = new[]
                    {
                        ZXing.BarcodeFormat.QR_CODE, ZXing.BarcodeFormat.CODE_128,
                        ZXing.BarcodeFormat.CODE_39, ZXing.BarcodeFormat.DATA_MATRIX
                    }
                }
            };
            var result = reader.Decode(bitmap);
            if (result == null || string.IsNullOrWhiteSpace(result.Text)) return null;
            var type = result.BarcodeFormat is ZXing.BarcodeFormat.QR_CODE or ZXing.BarcodeFormat.DATA_MATRIX
                ? "Qr" : "Barcode";
            return new DecodedCode(result.Text, type);
        }

        private static SKBitmap? ScaleToMaxEdge(SKBitmap source, int maxEdge)
        {
            var longest = Math.Max(source.Width, source.Height);
            if (longest <= maxEdge) return null;
            var scale = (double)maxEdge / longest;
            var info = new SKImageInfo(
                Math.Max(1, (int)(source.Width * scale)), Math.Max(1, (int)(source.Height * scale)));
            return source.Resize(info, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
        }

        private static SKBitmap EnhanceContrast(SKBitmap source)
        {
            var target = new SKBitmap(source.Width, source.Height);
            using var canvas = new SKCanvas(target);
            using var paint = new SKPaint
            {
                ColorFilter = SKColorFilter.CreateColorMatrix(new[]
                {
                    1.8f, 1.8f, 1.8f, 0, -260,
                    1.8f, 1.8f, 1.8f, 0, -260,
                    1.8f, 1.8f, 1.8f, 0, -260,
                    0, 0, 0, 1, 0
                })
            };
            canvas.Clear(SKColors.White);
            canvas.DrawBitmap(source, 0, 0, paint);
            return target;
        }

        public static string? ExtractTrackingId(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var direct = TrackingId.Match(value);
            if (direct.Success) return direct.Value.ToUpperInvariant();
            try
            {
                using var json = JsonDocument.Parse(value);
                if (json.RootElement.TryGetProperty("DocumentTrackingId", out var tracking)
                    && tracking.ValueKind == JsonValueKind.String)
                    return tracking.GetString()?.Trim().ToUpperInvariant();
            }
            catch (JsonException) { }
            return null;
        }

        public static string SplitPdfSegment(string sourcePath, int startPage, int endPage, string destinationPath)
        {
            using var source = PdfReader.Open(sourcePath, PdfDocumentOpenMode.Import);
            using var destination = new PdfDocument();
            for (var index = startPage; index <= endPage; index++)
                destination.AddPage(source.Pages[index - 1]);
            destination.Save(destinationPath);
            return destinationPath;
        }

        /// <summary>Combines PDFs and images, in order, into a single PDF.</summary>
        public static string MergeToPdf(IEnumerable<string> sourcePaths, string destinationPath)
        {
            using var destination = new PdfDocument();
            foreach (var path in sourcePaths)
            {
                if (Path.GetExtension(path).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    using var source = PdfReader.Open(path, PdfDocumentOpenMode.Import);
                    foreach (var sourcePage in source.Pages) destination.AddPage(sourcePage);
                    continue;
                }
                using var bitmap = SKBitmap.Decode(File.ReadAllBytes(path))
                    ?? throw new InvalidOperationException($"{Path.GetFileName(path)} could not be decoded.");
                using var skImage = SKImage.FromBitmap(bitmap);
                var encoded = skImage.Encode(SKEncodedImageFormat.Jpeg, 90).ToArray();
                var page = destination.AddPage();
                page.Size = PdfSharpCore.PageSize.A4;
                page.Orientation = bitmap.Width > bitmap.Height
                    ? PdfSharpCore.PageOrientation.Landscape : PdfSharpCore.PageOrientation.Portrait;
                using var graphics = XGraphics.FromPdfPage(page);
                using var xImage = XImage.FromStream(() => new MemoryStream(encoded));
                var scale = Math.Min(page.Width.Point / bitmap.Width, page.Height.Point / bitmap.Height);
                var width = bitmap.Width * scale;
                var height = bitmap.Height * scale;
                graphics.DrawImage(xImage, (page.Width.Point - width) / 2, (page.Height.Point - height) / 2, width, height);
            }
            destination.Save(destinationPath);
            return destinationPath;
        }

        private sealed class MutableSegment
        {
            public int StartPage { get; init; }
            public int EndPage { get; set; }
            public string Identification { get; init; } = "Pending";
            public string? BarcodeValue { get; init; }
        }
    }
}
