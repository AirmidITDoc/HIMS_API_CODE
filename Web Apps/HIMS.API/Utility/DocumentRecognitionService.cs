using PDFtoImage;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using OpenCvSharp;
using SkiaSharp;
using System.Text.Json;
using System.Text.RegularExpressions;
using ZXing.SkiaSharp;

namespace HIMS.API.Utility
{
    public interface IDocumentRecognitionService
    {
        Task<DocumentRecognitionResult> RecognizeAsync(
            string filePath,
            DocumentRecognitionLevel level = DocumentRecognitionLevel.Moderate,
            Func<DocumentRecognitionProgress, Task>? progress = null);
    }

    public enum DocumentRecognitionLevel
    {
        Fast,
        Moderate,
        Complex
    }

    public sealed record DocumentRecognitionProgress(
        int PageNumber,
        int TotalPages,
        string Stage,
        string PreprocessingMethod,
        int Attempts);

    public sealed record DocumentRecognitionProfile(
        DocumentRecognitionLevel Level,
        bool BasicEnhancement,
        bool StandardRotations,
        bool DiagonalRotations,
        bool RegionDetection,
        bool AdvancedEnhancement,
        bool PerspectiveCorrection,
        bool AlternativeDecoder,
        int MaximumAttempts)
    {
        public static DocumentRecognitionProfile Resolve(DocumentRecognitionLevel level) =>
            level switch
            {
                DocumentRecognitionLevel.Fast => new(level, false, false, false, false, false, false, false, 1),
                DocumentRecognitionLevel.Moderate => new(level, true, true, true, true, false, false, false, 24),
                _ => new(level, true, true, true, true, true, true, true, 64)
            };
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
        int PageCount = 1,
        DocumentDetectionDetails? Detection = null);

    public sealed record DocumentRecognitionSegment(
        int StartPage,
        int EndPage,
        string Identification,
        string? BarcodeValue,
        decimal? Confidence,
        string? ErrorMessage,
        DocumentDetectionDetails? Detection = null);

    public sealed record DocumentDetectionDetails(
        int AppliedRotationAngle,
        string PreprocessingMethod,
        int DetectionAttempts,
        IReadOnlyList<string> DetectedTrackingIds,
        IReadOnlyList<string> DetectedRawValues);

    public sealed class DocumentRecognitionService : IDocumentRecognitionService
    {
        private const int FastPassMaxEdge = 1600;
        private const int PdfRenderDpi = 300;
        private static readonly Regex TrackingId =
            new(@"DOC\d{14}", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly int DecodeParallelism = GetDecodeParallelism();

        public async Task<DocumentRecognitionResult> RecognizeAsync(
            string filePath,
            DocumentRecognitionLevel level = DocumentRecognitionLevel.Moderate,
            Func<DocumentRecognitionProgress, Task>? progress = null)
        {
            return await Task.Run(() => Recognize(filePath, level, progress));
        }

        private DocumentRecognitionResult Recognize(
            string filePath,
            DocumentRecognitionLevel level,
            Func<DocumentRecognitionProgress, Task>? progress)
        {
            if (!File.Exists(filePath))
                return Unreadable("The uploaded source file is unavailable.");

            try
            {
                if (Path.GetExtension(filePath).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                    return RecognizePdf(filePath, level, progress);
                using var bitmap = SKBitmap.Decode(File.ReadAllBytes(filePath));
                if (bitmap == null)
                    return Unreadable("The uploaded image could not be decoded.");
                progress?.Invoke(new DocumentRecognitionProgress(
                    1, 1, "Detecting QR / Barcode", "original", 1)).GetAwaiter().GetResult();
                return ToResult(DecodePage(bitmap, level), 1, "No QR code or barcode sticker was found on this page.");
            }
            catch (Exception ex)
            {
                return Unreadable($"Document recognition failed: {ex.Message}");
            }
        }

        private static DocumentRecognitionResult Unreadable(string message) =>
            new("Pending", null, null, message, null, 1,
                new DocumentDetectionDetails(0, "unavailable", 0, Array.Empty<string>(), Array.Empty<string>()));

        private static DocumentRecognitionResult ToResult(
            PageDetection detection, int pageCount, string notFoundMessage)
        {
            var valid = detection.ValidTrackingIds;
            var raw = detection.Codes.Select(code => code.Text).Distinct(StringComparer.Ordinal).ToList();
            var details = detection.Details;
            if (valid.Count > 1)
                return new("Pending", string.Join(", ", valid), null,
                    $"Multiple tracking stickers were detected on one page: {string.Join(", ", valid)}. " +
                    "The page was not assigned automatically.", null, pageCount, details);
            if (valid.Count == 1)
            {
                var code = detection.Codes.First(item =>
                    string.Equals(ExtractTrackingId(item.Text), valid[0], StringComparison.OrdinalIgnoreCase));
                return new(code.Type, valid[0], 100, null, null, pageCount, details);
            }
            if (details.PreprocessingMethod == "possible-sticker-low-resolution")
                return new("Pending", raw.FirstOrDefault(), null,
                    $"A QR-like sticker region was detected, but the source image is too low-resolution " +
                    $"or damaged to decode reliably ({pageCount}-page document). Upload the original full-resolution " +
                    "scan or rescan the sticker page.",
                    null, pageCount, details);
            return new("Pending", raw.FirstOrDefault(), null,
                raw.Count > 0 ? "The detected code is not a valid application tracking ID." : notFoundMessage,
                null, pageCount, details);
        }

        private DocumentRecognitionResult RecognizePdf(
            string filePath,
            DocumentRecognitionLevel level,
            Func<DocumentRecognitionProgress, Task>? progress)
        {
            var bytes = File.ReadAllBytes(filePath);
            var pageCount = Conversion.GetPageCount(bytes, null);
            var pageDetections = new PageDetection[pageCount];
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
                        try
                        {
                            pageDetections[index] = DecodePage(bitmap, level);
                            progress?.Invoke(new DocumentRecognitionProgress(
                                index + 1,
                                pageCount,
                                "Detecting QR / Barcode",
                                pageDetections[index].Details.PreprocessingMethod,
                                pageDetections[index].Details.DetectionAttempts))
                                .GetAwaiter().GetResult();
                        }
                        finally { bitmap.Dispose(); gate.Release(); }
                    }));
                }
                Task.WaitAll(tasks.ToArray());
            }

            var segments = new List<MutableSegment>();
            MutableSegment? current = null;
            for (var index = 0; index < pageDetections.Length; index++)
            {
                var number = index + 1;
                var detection = pageDetections[index];
                var valid = detection.ValidTrackingIds;
                var hasDetectedCode = detection.Codes.Count > 0;
                if (valid.Count == 1)
                {
                    var code = detection.Codes.First(item =>
                        string.Equals(ExtractTrackingId(item.Text), valid[0], StringComparison.OrdinalIgnoreCase));
                    current = new MutableSegment
                    {
                        StartPage = number, EndPage = number, Identification = code.Type,
                        BarcodeValue = valid[0], Detection = detection.Details
                    };
                    segments.Add(current);
                }
                else if (hasDetectedCode || current == null)
                {
                    // Invalid, ambiguous and orphaned pages are boundaries in their own right. They
                    // must never silently become continuation pages of the previous patient.
                    var error = valid.Count > 1
                        ? $"Multiple tracking stickers were detected on page {number}: {string.Join(", ", valid)}."
                        : detection.Details.PreprocessingMethod == "possible-sticker-low-resolution"
                            ? "A QR-like sticker region was detected, but the image is too low-resolution or damaged to decode reliably. Rescan the page."
                        : hasDetectedCode
                            ? $"The code detected on page {number} is not a valid application tracking ID."
                            : "No QR code or barcode sticker was found at the start of this document.";
                    current = new MutableSegment
                    {
                        StartPage = number, EndPage = number,
                        BarcodeValue = string.Join(", ", detection.Codes.Select(code => code.Text)
                            .Distinct(StringComparer.Ordinal)),
                        ErrorMessage = error,
                        Detection = detection.Details
                    };
                    segments.Add(current);
                }
                else
                {
                    current.EndPage = number;
                }
            }

            var mapped = segments.Select(segment =>
                new DocumentRecognitionSegment(
                    segment.StartPage,
                    segment.EndPage,
                    segment.Identification,
                    string.IsNullOrWhiteSpace(segment.BarcodeValue) ? null : segment.BarcodeValue,
                    segment.Identification == "Pending" ? null : 100,
                    segment.Identification == "Pending" ? segment.ErrorMessage : null,
                    segment.Detection)).ToList();
            var first = mapped.FirstOrDefault(segment => segment.Identification != "Pending");
            var summaryDetection = first?.Detection ?? mapped.FirstOrDefault()?.Detection;
            return first == null
                ? new("Pending", mapped.FirstOrDefault()?.BarcodeValue, null,
                    mapped.FirstOrDefault()?.ErrorMessage ??
                    "No QR code or barcode sticker was found in this document.",
                    mapped, pageCount, summaryDetection)
                : new(first.Identification, first.BarcodeValue, 100, null, mapped, pageCount, summaryDetection);
        }

        private sealed record DecodedCode(
            string Text, string Type, int RotationAngle, string PreprocessingMethod);
        private sealed record PageDetection(List<DecodedCode> Codes, DocumentDetectionDetails Details)
        {
            public List<string> ValidTrackingIds => Codes.Select(code => ExtractTrackingId(code.Text))
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => value!)
                .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        private sealed class DetectionProgress
        {
            public int Attempts { get; set; }
            public int MaximumAttempts { get; init; } = int.MaxValue;
            public List<DecodedCode> FirstInvalid { get; } = new();
        }

        private static PageDetection DecodePage(SKBitmap bitmap, DocumentRecognitionLevel level)
        {
            var profile = DocumentRecognitionProfile.Resolve(level);
            var progress = new DetectionProgress { MaximumAttempts = profile.MaximumAttempts };
            using var reduced = ScaleToMaxEdge(bitmap, FastPassMaxEdge);
            var source = reduced ?? bitmap;

            var codes = TryAttempt(bitmap, 0, "original", progress, tryHarder: false);
            if (codes.Count > 0 && codes.Any(code => ExtractTrackingId(code.Text) != null))
                return ToPageDetection(codes, progress);

            if (codes.Count > 0) progress.FirstInvalid.AddRange(codes);
            if (IsEffectivelyBlank(source))
                return ToPageDetection(new List<DecodedCode>(), progress);
            if (level == DocumentRecognitionLevel.Fast)
                return ToPageDetection(codes, progress);

            var preprocessingMethods = profile.AdvancedEnhancement
                ? new[] { "contrast", "adaptive-threshold", "sharpen" }
                : new[] { "contrast" };
            if (!profile.BasicEnhancement) preprocessingMethods = Array.Empty<string>();
            foreach (var preprocessing in preprocessingMethods)
            {
                using var processed = Preprocess(source, preprocessing);
                codes = TryAttempt(processed, 0, preprocessing, progress, tryHarder: true);
                if (HasValidCode(codes)) return ToPageDetection(codes, progress);
                if (codes.Count > 0) progress.FirstInvalid.AddRange(codes);
            }

            // ZXing handles many rotations, but explicit whole-page rotations are more reliable
            // for barcodes and very small or distorted stickers near page edges.
            var angles = !profile.StandardRotations
                ? Array.Empty<int>()
                : profile.DiagonalRotations
                ? new[] { 90, 180, 270, -60, -45, -30, -15, 15, 30, 45, 60 }
                : new[] { 90, 180, 270, -45, 45 };
            foreach (var angle in angles)
            {
                using var rotated = RotateBitmap(source, angle);
                codes = TryAttempt(rotated, angle, "rotation", progress, tryHarder: true);
                if (HasValidCode(codes)) return ToPageDetection(codes, progress);
                if (codes.Count > 0) progress.FirstInvalid.AddRange(codes);
            }

            // Low-cost geometric fallbacks for camera/skanner perspective and gently curled paper.
            // They run only after direct and orientation attempts have failed.
            if (profile.PerspectiveCorrection)
            foreach (var amount in new[] { -.12f, -.06f, .06f, .12f })
            {
                using var corrected = CorrectKeystone(source, amount);
                codes = TryAttempt(corrected, 0, $"keystone-{amount:0.00}", progress, tryHarder: true);
                if (HasValidCode(codes)) return ToPageDetection(codes, progress);
                if (codes.Count > 0) progress.FirstInvalid.AddRange(codes);
            }
            if (profile.PerspectiveCorrection)
            foreach (var amount in new[] { -.03f, .03f })
            {
                using var corrected = CorrectPageCurve(source, amount);
                codes = TryAttempt(corrected, 0, $"page-curve-{amount:0.00}", progress, tryHarder: true);
                if (HasValidCode(codes)) return ToPageDetection(codes, progress);
                if (codes.Count > 0) progress.FirstInvalid.AddRange(codes);
            }

            // Full-page downsizing destroys small stickers. Decode the detected-content region
            // at a larger scale, including rotations for diagonal pasted labels.
            var region = profile.RegionDetection
                ? DecodeContentRegions(bitmap, progress, profile.DiagonalRotations)
                : new List<DecodedCode>();
            if (region.Count > 0 && HasValidCode(region)) return ToPageDetection(region, progress);
            if (region.Count > 0) progress.FirstInvalid.AddRange(region);

            var tiled = profile.RegionDetection
                ? DecodeTiles(bitmap, progress, level)
                : new List<DecodedCode>();
            if (tiled.Count > 0 && HasValidCode(tiled)) return ToPageDetection(tiled, progress);
            if (tiled.Count > 0) progress.FirstInvalid.AddRange(tiled);

            if (profile.AlternativeDecoder)
            {
                var openCv = TryOpenCvDecode(bitmap, progress);
                if (openCv.Count > 0 && HasValidCode(openCv)) return ToPageDetection(openCv, progress);
                if (openCv.Count > 0) progress.FirstInvalid.AddRange(openCv);
            }

            var finalCodes = progress.FirstInvalid
                .GroupBy(code => $"{code.Type}|{code.Text}")
                .Select(group => group.First()).ToList();
            if (finalCodes.Count == 0 && HasLikelyLowResolutionQrRegion(source))
            {
                return new PageDetection(finalCodes, new DocumentDetectionDetails(
                    0, "possible-sticker-low-resolution", progress.Attempts,
                    Array.Empty<string>(), Array.Empty<string>()));
            }
            return ToPageDetection(finalCodes, progress);
        }

        private static PageDetection ToPageDetection(List<DecodedCode> codes, DetectionProgress progress)
        {
            var winner = codes.FirstOrDefault(code => ExtractTrackingId(code.Text) != null) ?? codes.FirstOrDefault();
            var distinct = codes.GroupBy(code => $"{code.Type}|{code.Text}")
                .Select(group => group.First()).ToList();
            return new PageDetection(distinct, new DocumentDetectionDetails(
                winner?.RotationAngle ?? 0,
                winner?.PreprocessingMethod ?? "not-found",
                progress.Attempts,
                distinct.Select(code => ExtractTrackingId(code.Text))
                    .Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => value!)
                    .Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
                distinct.Select(code => code.Text).Distinct(StringComparer.Ordinal).ToList()));
        }

        private static bool IsEffectivelyBlank(SKBitmap bitmap)
        {
            var darkPixels = 0;
            for (var y = 0; y < bitmap.Height; y += 4)
            {
                for (var x = 0; x < bitmap.Width; x += 4)
                {
                    var color = bitmap.GetPixel(x, y);
                    var luminance = (color.Red * 30 + color.Green * 59 + color.Blue * 11) / 100;
                    if (luminance < 200 && ++darkPixels > 8) return false;
                }
            }
            return true;
        }

        private static bool HasLikelyLowResolutionQrRegion(SKBitmap bitmap)
        {
            if (Math.Max(bitmap.Width, bitmap.Height) >= 900) return false;
            var best = 0;
            var startX = bitmap.Width / 2;
            var startY = bitmap.Height * 55 / 100;
            foreach (var size in new[] { 60, 80, 100, 120, Math.Min(140, bitmap.Width / 2) }
                .Distinct().Where(value => value >= 40))
            {
                for (var y = startY; y <= bitmap.Height - size; y += 8)
                {
                    for (var x = startX; x <= bitmap.Width - size; x += 8)
                    {
                        var dark = 0;
                        var samples = 0;
                        for (var yy = y; yy < y + size; yy += 3)
                        {
                            for (var xx = x; xx < x + size; xx += 3)
                            {
                                samples++;
                                if (Luminance(bitmap.GetPixel(xx, yy)) < 160) dark++;
                            }
                        }
                        var ratio = (double)dark / samples;
                        if (ratio < .12 || ratio > .78) continue;
                        var rowPatterns = 0;
                        var columnPatterns = 0;
                        for (var index = 0; index < 12; index++)
                        {
                            var line = Math.Max(0, index * size / 11 - 1);
                            rowPatterns += CountTransitions(bitmap, x, y + line, size, horizontal: true) >= 8 ? 1 : 0;
                            columnPatterns += CountTransitions(bitmap, x + line, y, size, horizontal: false) >= 8 ? 1 : 0;
                        }
                        var score = Math.Min(rowPatterns, columnPatterns) * 10 + rowPatterns + columnPatterns + 20;
                        best = Math.Max(best, score);
                    }
                }
            }
            return best >= 140;
        }

        private static int CountTransitions(SKBitmap bitmap, int x, int y, int length, bool horizontal)
        {
            var previous = -1;
            var transitions = 0;
            for (var index = 0; index < length; index++)
            {
                var point = horizontal
                    ? bitmap.GetPixel(Math.Min(bitmap.Width - 1, x + index), Math.Min(bitmap.Height - 1, y))
                    : bitmap.GetPixel(Math.Min(bitmap.Width - 1, x), Math.Min(bitmap.Height - 1, y + index));
                var value = Luminance(point) < 160 ? 1 : 0;
                if (previous >= 0 && previous != value) transitions++;
                previous = value;
            }
            return transitions;
        }

        private static int Luminance(SKColor color) =>
            (color.Red * 30 + color.Green * 59 + color.Blue * 11) / 100;

        private static bool HasValidCode(IReadOnlyList<DecodedCode> codes) =>
            codes.Any(code => ExtractTrackingId(code.Text) != null);

        private static List<DecodedCode> TryAttempt(
            SKBitmap bitmap, int angle, string preprocessing, DetectionProgress progress, bool tryHarder)
        {
            if (progress.Attempts >= progress.MaximumAttempts) return new List<DecodedCode>();
            progress.Attempts++;
            return TryDecodeAll(bitmap, tryHarder)
                .Select(code => code with { RotationAngle = angle, PreprocessingMethod = preprocessing })
                .ToList();
        }

        private static List<DecodedCode> DecodeContentRegions(
            SKBitmap bitmap, DetectionProgress progress, bool includeDiagonal)
        {
            var area = FindContentBounds(bitmap);
            if (area == null) return new List<DecodedCode>();
            using var crop = new SKBitmap();
            if (!bitmap.ExtractSubset(crop, area.Value)) return new List<DecodedCode>();
            using var resized = Math.Max(crop.Width, crop.Height) < 900
                ? ScaleToEdge(crop, 900)
                : ScaleToMaxEdge(crop, FastPassMaxEdge);
            var source = resized ?? crop;
            var result = TryAttempt(source, 0, "content-crop", progress, tryHarder: true);
            if (HasValidCode(result)) return result;
            if (!includeDiagonal) return result;
            foreach (var angle in new[] { -60, -45, -30, -15, 15, 30, 45, 60 })
            {
                using var rotated = RotateBitmap(source, angle);
                result = TryAttempt(rotated, angle, "content-crop-rotation", progress, tryHarder: true);
                if (HasValidCode(result)) return result;
            }
            using var contrast = Preprocess(source, "contrast");
            return TryAttempt(contrast, 0, "content-crop-contrast", progress, tryHarder: true);
        }

        private static List<DecodedCode> DecodeTiles(
            SKBitmap bitmap, DetectionProgress progress, DocumentRecognitionLevel level)
        {
            const int columns = 2, rows = 3;
            var tileWidth = bitmap.Width / columns;
            var tileHeight = bitmap.Height / rows;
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
                    var result = TryAttempt(tile, 0, $"tile-{row + 1}-{column + 1}", progress, tryHarder: true);
                    if (HasValidCode(result)) return result;
                    if (level == DocumentRecognitionLevel.Complex)
                    {
                        result = TryOpenCvDecode(tile, progress, $"opencv-tile-{row + 1}-{column + 1}");
                        if (HasValidCode(result)) return result;
                    }
                    if (level != DocumentRecognitionLevel.Complex) continue;
                    using var rotated = RotateBitmap(tile, 15);
                    result = TryAttempt(rotated, 15, $"tile-{row + 1}-{column + 1}-rotation", progress, tryHarder: true);
                    if (HasValidCode(result)) return result;
                    using var counterRotated = RotateBitmap(tile, -15);
                    result = TryAttempt(counterRotated, -15, $"tile-{row + 1}-{column + 1}-rotation", progress, tryHarder: true);
                    if (HasValidCode(result)) return result;
                }
            }
            return new List<DecodedCode>();
        }

        private static List<DecodedCode> TryOpenCvDecode(
            SKBitmap bitmap, DetectionProgress progress, string method = "opencv-qr")
        {
            if (progress.Attempts >= progress.MaximumAttempts) return new List<DecodedCode>();
            progress.Attempts++;
            try
            {
                using var image = SKImage.FromBitmap(bitmap);
                using var encoded = image.Encode(SKEncodedImageFormat.Png, 100);
                using var input = Cv2.ImDecode(encoded.ToArray(), ImreadModes.Grayscale);
                if (input.Empty()) return new List<DecodedCode>();
                using var detector = new QRCodeDetector();
                var values = new List<string>();
                var text = detector.DetectAndDecode(input, out var points);
                if (!string.IsNullOrWhiteSpace(text)) values.Add(text);
                if (detector.DetectMulti(input, out var multiPoints) && multiPoints != null && multiPoints.Length >= 4)
                {
                    if (detector.DecodeMulti(input, multiPoints, out var decoded))
                        values.AddRange(decoded.Where(value => !string.IsNullOrWhiteSpace(value)));
                }
                return values.Distinct(StringComparer.Ordinal)
                    .Select(value => new DecodedCode(value, "Qr", 0, method))
                    .ToList();
            }
            catch (OpenCvSharpException)
            {
                return new List<DecodedCode>();
            }
            catch (DllNotFoundException)
            {
                return new List<DecodedCode>();
            }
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

        private static List<DecodedCode> TryDecodeAll(SKBitmap bitmap, bool tryHarder)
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
            var results = reader.DecodeMultiple(bitmap);
            if (results == null || results.Length == 0)
            {
                var single = reader.Decode(bitmap);
                results = single == null ? Array.Empty<ZXing.Result>() : new[] { single };
            }
            return results
                .Where(result => !string.IsNullOrWhiteSpace(result.Text))
                .Select(result => new DecodedCode(
                    result.Text,
                    result.BarcodeFormat is ZXing.BarcodeFormat.QR_CODE or ZXing.BarcodeFormat.DATA_MATRIX
                        ? "Qr" : "Barcode",
                    0,
                    "original"))
                .ToList();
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

        private static SKBitmap RotateBitmap(SKBitmap source, int degrees)
        {
            var radians = Math.Abs(degrees) * Math.PI / 180d;
            var width = Math.Max(1, (int)Math.Ceiling(
                Math.Abs(source.Width * Math.Cos(radians)) + Math.Abs(source.Height * Math.Sin(radians))));
            var height = Math.Max(1, (int)Math.Ceiling(
                Math.Abs(source.Width * Math.Sin(radians)) + Math.Abs(source.Height * Math.Cos(radians))));
            var target = new SKBitmap(new SKImageInfo(width, height, source.ColorType, source.AlphaType));
            using var canvas = new SKCanvas(target);
            using var paint = new SKPaint
            {
                IsAntialias = true
            };
            canvas.Clear(SKColors.White);
            canvas.Translate(width / 2f, height / 2f);
            canvas.RotateDegrees(degrees);
            canvas.DrawBitmap(source, -source.Width / 2f, -source.Height / 2f, paint);
            return target;
        }

        private static SKBitmap Preprocess(SKBitmap source, string method)
        {
            if (method.Equals("contrast", StringComparison.Ordinal)) return EnhanceContrast(source);
            if (method.Equals("adaptive-threshold", StringComparison.Ordinal)) return AdaptiveThreshold(source);
            if (method.Equals("sharpen", StringComparison.Ordinal)) return Sharpen(source);
            return source.Copy();
        }

        private static SKBitmap CorrectKeystone(SKBitmap source, float amount)
        {
            var target = new SKBitmap(new SKImageInfo(
                source.Width, source.Height, source.ColorType, source.AlphaType));
            using var canvas = new SKCanvas(target);
            canvas.Clear(SKColors.White);
            for (var y = 0; y < source.Height; y++)
            {
                var vertical = (float)y / Math.Max(1, source.Height - 1) - .5f;
                var scale = Math.Clamp(1f + amount * vertical * 2f, .65f, 1.35f);
                var stripWidth = Math.Max(1, (int)Math.Round(source.Width * scale));
                var left = (source.Width - stripWidth) / 2;
                canvas.DrawBitmap(
                    source,
                    new SKRect(0, y, source.Width, Math.Min(source.Height, y + 1)),
                    new SKRect(left, y, left + stripWidth, y + 1));
            }
            return target;
        }

        private static SKBitmap CorrectPageCurve(SKBitmap source, float amount)
        {
            var target = new SKBitmap(new SKImageInfo(
                source.Width, source.Height, source.ColorType, source.AlphaType));
            using var canvas = new SKCanvas(target);
            canvas.Clear(SKColors.White);
            for (var x = 0; x < source.Width; x++)
            {
                var horizontal = (float)x / Math.Max(1, source.Width - 1) - .5f;
                var offset = (int)Math.Round(amount * source.Height * (horizontal * horizontal - .1f));
                canvas.DrawBitmap(
                    source,
                    new SKRect(x, 0, Math.Min(source.Width, x + 1), source.Height),
                    new SKRect(x, offset, x + 1, offset + source.Height));
            }
            return target;
        }

        // Integral-image thresholding preserves QR/barcode modules on unevenly lit and skewed scans.
        private static SKBitmap AdaptiveThreshold(SKBitmap source)
        {
            var width = source.Width;
            var height = source.Height;
            var integral = new long[(long)width * (height + 1) > int.MaxValue
                ? throw new InvalidOperationException("The rendered page is too large for preprocessing.")
                : (width + 1) * (height + 1)];
            var stride = width + 1;
            for (var y = 0; y < height; y++)
            {
                long row = 0;
                for (var x = 0; x < width; x++)
                {
                    var color = source.GetPixel(x, y);
                    var gray = (color.Red * 30 + color.Green * 59 + color.Blue * 11) / 100;
                    row += gray;
                    integral[(y + 1) * stride + x + 1] =
                        integral[y * stride + x + 1] + row;
                }
            }

            var target = new SKBitmap(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Opaque));
            const int radius = 15;
            for (var y = 0; y < height; y++)
            {
                var top = Math.Max(0, y - radius);
                var bottom = Math.Min(height - 1, y + radius);
                for (var x = 0; x < width; x++)
                {
                    var left = Math.Max(0, x - radius);
                    var right = Math.Min(width - 1, x + radius);
                    var count = (right - left + 1) * (bottom - top + 1);
                    var sum = integral[(bottom + 1) * stride + right + 1]
                        - integral[top * stride + right + 1]
                        - integral[(bottom + 1) * stride + left]
                        + integral[top * stride + left];
                    var mean = sum / count;
                    var color = source.GetPixel(x, y);
                    var gray = (color.Red * 30 + color.Green * 59 + color.Blue * 11) / 100;
                    var value = (byte)(gray < mean - 9 ? 0 : 255);
                    target.SetPixel(x, y, new SKColor(value, value, value));
                }
            }
            return target;
        }

        private static SKBitmap Sharpen(SKBitmap source)
        {
            var target = source.Copy();
            var width = source.Width;
            var height = source.Height;
            for (var y = 1; y < height - 1; y++)
            {
                for (var x = 1; x < width - 1; x++)
                {
                    var center = source.GetPixel(x, y);
                    var top = source.GetPixel(x, y - 1);
                    var bottom = source.GetPixel(x, y + 1);
                    var left = source.GetPixel(x - 1, y);
                    var right = source.GetPixel(x + 1, y);
                    byte Channel(int centre, int a, int b, int c, int d) =>
                        (byte)Math.Clamp(centre * 5 - a - b - c - d, 0, 255);
                    target.SetPixel(x, y, new SKColor(
                        Channel(center.Red, top.Red, bottom.Red, left.Red, right.Red),
                        Channel(center.Green, top.Green, bottom.Green, left.Green, right.Green),
                        Channel(center.Blue, top.Blue, bottom.Blue, left.Blue, right.Blue)));
                }
            }
            return target;
        }

        private static int GetDecodeParallelism()
        {
            var configured = Environment.GetEnvironmentVariable(
                "AIRMID_DOCUMENT_RECOGNITION_PARALLELISM");
            var requested = int.TryParse(configured, out var value)
                ? value
                : Environment.ProcessorCount / 2;
            return Math.Clamp(requested, 1, 4);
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
                {
                    var candidate = tracking.GetString()?.Trim().ToUpperInvariant();
                    return candidate != null &&
                        candidate.Length == 17 &&
                        candidate.StartsWith("DOC", StringComparison.Ordinal) &&
                        candidate.AsSpan(3).ToString().All(char.IsDigit)
                            ? candidate
                            : null;
                }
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
            public string? ErrorMessage { get; init; }
            public DocumentDetectionDetails? Detection { get; init; }
        }
    }
}
