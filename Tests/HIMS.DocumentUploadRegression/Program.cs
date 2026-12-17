using HIMS.API.Models.DocumentManagement;
using HIMS.API.Utility;
using HIMS.Core.Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using HIMS.Data.Models;
using HIMS.Services.DocumentManagement;
using System.Reflection;
using HIMS.API.Controllers.DocumentManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;
using System.Text.Json.Serialization;
using HIMS.Data.DTO.OPPatient;
using QRCoder;
using SkiaSharp;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;

static void Require(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}

static void Expect<TException>(Action action, string message) where TException : Exception
{
    try
    {
        action();
        throw new InvalidOperationException(message);
    }
    catch (TException)
    {
    }
}

var testRoot = Path.Combine(AppContext.BaseDirectory, ".document-upload-tests");
if (Directory.Exists(testRoot))
    Directory.Delete(testRoot, true);

try
{
    Directory.CreateDirectory(testRoot);
    AppSettings.Initialize(new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["DocumentStorageBasePath"] = testRoot
        })
        .Build());

    var folder = DocumentStorageHelper.CreatePatientFolder(testRoot, 17, "REG:2026-17", "IP/09/2026/1050");
    Require(folder == Path.Combine(testRoot, "17", "REG_2026-17", "IP_09_2026_1050", "Files"),
        "The expected patient/registration/visit folder was not created.");
    Require(Directory.Exists(folder), "The document folder hierarchy was not created.");

    Expect<ArgumentException>(
        () => DocumentStorageHelper.CreatePatientFolder(testRoot, 17, @"..\outside", "VISIT-8"),
        "A traversal registration number was accepted.");
    Expect<ArgumentException>(
        () => DocumentStorageHelper.SanitizeIdentifier("VISIT\\8", "VisitNo"),
        "A path separator in a visit number was accepted.");

    static FormFile NewFile(string name, byte[] content) =>
        new(new MemoryStream(content), 0, content.Length, "document", name);

    var timestamp = new DateTime(2026, 12, 8, 11, 30, 0);
    var first = await DocumentStorageHelper.SaveUniqueFileAsync(
        NewFile("report.pdf", new byte[] { 1, 2, 3 }),
        folder,
        timestamp,
        "Discharge Summary",
        "IP/09/2026/1050");
    var second = await DocumentStorageHelper.SaveUniqueFileAsync(
        NewFile("report.pdf", new byte[] { 4, 5 }),
        folder,
        timestamp,
        "Discharge Summary",
        "IP/09/2026/1050");

    Require(first.StoredFileName == "2026_12_08_0001_Discharge_Summary_IP_09_2026_1050.pdf",
        "The stored name did not use the required human-readable format.");
    Require(second.StoredFileName == "2026_12_08_0002_Discharge_Summary_IP_09_2026_1050.pdf",
        "A colliding stored name was not advanced to the next sequence.");
    Require(File.ReadAllBytes(first.PhysicalPath).SequenceEqual(new byte[] { 1, 2, 3 }) &&
            File.ReadAllBytes(second.PhysicalPath).SequenceEqual(new byte[] { 4, 5 }),
        "A collision overwrote an existing file.");

    var emptyFile = new FormFile(Stream.Null, 0, 0, "document", "empty.pdf");
    Expect<ArgumentException>(
        () => DocumentStorageHelper.ValidateFile(emptyFile),
        "An empty upload was accepted.");
    Expect<ArgumentException>(
        () => DocumentStorageHelper.ValidateOriginalFileName(@"C:\unsafe\report.pdf"),
        "An unsafe original file name was accepted.");
    Expect<ArgumentException>(() => DocumentStorageHelper.ValidateFile(NewFile("bad.exe", new byte[] { 1 })), "An unsupported extension was accepted.");
    Expect<ArgumentException>(() => DocumentStorageHelper.ValidateFile(new FormFile(Stream.Null, 0, DocumentStorageHelper.MaxFileSize + 1, "document", "large.pdf")), "An oversized file was accepted.");
    Require(DocumentStorageHelper.GetRenamedFileName("new name", "old.pdf") == "new name.pdf", "Rename did not preserve the extension.");
    Expect<ArgumentException>(() => DocumentStorageHelper.GetRenamedFileName("new.exe", "old.pdf"), "Rename changed the extension.");
    Expect<ArgumentException>(() => DocumentStorageHelper.GetRenamedFileName("../new.pdf", "old.pdf"), "Rename accepted a path.");
    Require(DocumentStorageHelper.GetRenamedFileName("renamed.pdf", "old.pdf") == "renamed.pdf", "Full filename rename changed the extension.");
    Require(DocumentCategoryColors.Normalize("#2563EB") == "#2563eb",
        "A predefined folder color was not normalized.");
    Require(DocumentCategoryColors.Normalize("red;display:none") == DocumentCategoryColors.Default,
        "An unsafe folder color was accepted.");
    DocumentStorageHelper.ValidateFile(new FormFile(Stream.Null, 0, DocumentStorageHelper.MaxFileSize, "document", "large.PDF"));

    var options = new DbContextOptionsBuilder<HIMSDbContext>()
        .UseSqlServer("Server=localhost;Database=translation-only;Integrated Security=true;TrustServerCertificate=true")
        .Options;
    await using var context = new HIMSDbContext(options);
    var service = new DocumentUploadService(context);
    var projection = typeof(DocumentUploadService).GetMethod("DocumentProjection", BindingFlags.Instance | BindingFlags.NonPublic)!;
    foreach (var metadata in new[] { false, true })
    {
        var query = (IQueryable<DocumentFile>)projection.Invoke(service, new object[] { metadata })!;
        var sql = query.Where(d => d.AdmissionId == 123 && d.DocCatId == 4 && d.OrgFileName.ToLower().Contains("report") && d.FileKind.ToLower() == "pdf")
            .OrderByDescending(d => d.CreatedDate).ThenByDescending(d => d.Id).Skip(24).Take(24).ToQueryString();
        Require(sql.Contains("OFFSET") && sql.Contains("IsDeleted"), "Document search did not translate to a paged, non-deleted SQL query.");
        Require(metadata == sql.Contains("PhysicalStoragePath"), "Legacy projection unexpectedly references metadata columns.");
    }

    var fake = DispatchProxy.Create<IDocumentUploadService, UploadServiceProxy>();
    var proxy = (UploadServiceProxy)fake;
    var controller = new DocumentUploadController(fake, null!, null!, NullLogger<DocumentUploadController>.Instance)
    {
        ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
    };
    var noMetadata = await controller.SaveFiles(new List<DocumentFileModel> { new() });
    Require(noMetadata.Result is ObjectResult { StatusCode: 503 } && proxy.Calls.SequenceEqual(new[] { "HasDocumentMetadataColumnsAsync" }),
        "Missing metadata did not reject upload before storage operations.");
    proxy.MetadataAvailable = true;
    var jpegUpload = await controller.SaveFiles(new List<DocumentFileModel>
    {
        new() { AdmissionId = 12, PatientId = 17, RegistrationNo = "REG-17", VisitNo = "VISIT-12", DocCatId = 4,
            Document = NewFile("edited.jpg", new byte[] { 1, 2 }), OriginalFileName = "edited.png", FileKind = "image" }
    });
    Require(jpegUpload.Value?.StatusCode == 200 && proxy.Uploaded?.Single().OrgFileName == "edited.jpg",
        "Edited image upload did not preserve the actual JPEG extension.");
    proxy.Calls.Clear();
    var moveResult = await controller.Move(44, new DocumentUploadController.MoveRequest
    {
        CategoryId = 3, AdmissionId = 12, PatientId = 17
    });
    Require(moveResult.Value?.StatusCode == 200 &&
            proxy.LastMethod == "Move" &&
            (long)proxy.LastArgs![0]! == 44 &&
            (long)proxy.LastArgs[1]! == 3 &&
            (long)proxy.LastArgs[2]! == 12 &&
            (long)proxy.LastArgs[3]! == 17,
        "Move did not preserve the selected patient/visit scope.");
    proxy.MetadataAvailable = false;
    proxy.Calls.Clear();
    var invalidRename = await controller.Rename(3, new DocumentUploadController.RenameRequest { Name = "wrong.exe" });
    Require(invalidRename.Result is BadRequestObjectResult && !proxy.Calls.Contains("Rename"), "Invalid rename reached persistence.");
    proxy.Calls.Clear();
    var missingDelete = await controller.Delete(3);
    Require(missingDelete.Result is NotFoundObjectResult &&
        proxy.Calls.SequenceEqual(new[] { "HasDocumentAuditTableAsync", "Delete" }), "Missing delete was reported as success.");
    var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
    proxy.AuditItems = new List<DocumentAuditLog>
    {
        new() { Id = 8, DocumentId = 44, AdmissionId = 12, PatientId = 17, Action = "Moved" }
    };
    var auditResponse = await controller.AuditLogs(17, 12, 1, 20);
    var serializedAudit = JsonSerializer.Serialize(auditResponse.Data, jsonOptions);
    Require(serializedAudit.Contains("\"totalCount\":1") && serializedAudit.Contains("\"action\":\"Moved\""),
        "Patient/visit audit page was not returned.");
    var mappedDocument = DocumentSearchItem.FromDocument(new DocumentFile { Id = 1, OrgFileName = "a.pdf", SavedFileName = "stored.pdf", FileSize = "2048", FileKind = "pdf", DocNo = "D1" });
    using (var json = JsonDocument.Parse(JsonSerializer.Serialize(mappedDocument, jsonOptions)))
    {
        var root = json.RootElement;
        Require(root.GetProperty("fileSize").GetInt64() == 2048 && root.GetProperty("fileKind").GetString() == "pdf", "Document size/kind JSON types are wrong.");
        Require(root.TryGetProperty("uploadedBy", out var uploadedBy) && uploadedBy.ValueKind == JsonValueKind.Null &&
                root.TryGetProperty("orgFileName", out _) && root.TryGetProperty("savedFileName", out _) &&
                root.TryGetProperty("docCatId", out _) && root.TryGetProperty("createdBy", out _) && root.TryGetProperty("createdDate", out _),
                "Document response omitted required fields.");
    }
    var patient = DocumentPatient.FromRegistration(new RegistrationAutoCompleteDto { Id = 8, AgeYear = "42", PhotoInitials = "" });
    using (var json = JsonDocument.Parse(JsonSerializer.Serialize(patient, jsonOptions)))
        Require(json.RootElement.GetProperty("ageYear").GetInt32() == 42 &&
                json.RootElement.TryGetProperty("gender", out _) && json.RootElement.TryGetProperty("regNo", out _) &&
                json.RootElement.TryGetProperty("mobileNo", out _) && json.RootElement.TryGetProperty("photoInitials", out _),
                "Patient response omitted required fields or used the wrong age type.");
    using (var json = JsonDocument.Parse(JsonSerializer.Serialize(new HIMS.Data.DTO.DocumentManagement.DocumentCategoryDto(), jsonOptions)))
        Require(json.RootElement.TryGetProperty("parentId", out _) && json.RootElement.GetProperty("children").GetArrayLength() == 0 &&
                json.RootElement.GetProperty("hasChildren").ValueKind == JsonValueKind.False, "Folder node JSON shape is wrong.");

    var utility = DispatchProxy.Create<IFileUtility, FileUtilityProxy>();
    ((FileUtilityProxy)utility).Root = testRoot;
    var downloadController = new DocumentUploadController(fake, utility, null!, NullLogger<DocumentUploadController>.Instance);
    var tifPath = Path.Combine(folder, "original.tiff");
    File.WriteAllBytes(tifPath, new byte[] { 73, 73, 42, 0 });
    proxy.Document = new DocumentFile { Id = 9, OrgFileName = "original.tiff", SavedFileName = "original.tiff", PhysicalStoragePath = tifPath };
    var download = await downloadController.Download(9);
    Require(download is PhysicalFileResult { EnableRangeProcessing: true, FileDownloadName: "original.tiff", ContentType: "image/tiff" } file &&
            file.FileName == tifPath && File.ReadAllBytes(file.FileName).SequenceEqual(new byte[] { 73, 73, 42, 0 }),
            "ID download did not return original TIFF with ranges enabled.");
    Require(await downloadController.Preview(9) is ObjectResult { StatusCode: 415 }, "TIFF preview should report unsupported.");
    proxy.Document = null;
    Require(await downloadController.Download(9) is NotFoundObjectResult, "Missing or deleted document was downloadable.");
    proxy.Document = new DocumentFile { Id = 9, OrgFileName = "old.pdf", SavedFileName = "old.pdf", PhysicalStoragePath = Path.GetFullPath(Path.Combine(testRoot, "..", "outside.pdf")) };
    Require(await downloadController.Download(9) is NotFoundObjectResult, "An outside storage path was downloadable.");

    var categoryService = DispatchProxy.Create<IDocumentCategoryService, CategoryServiceProxy>();
    var categoryProxy = (CategoryServiceProxy)categoryService;
    var categories = new DocumentCategoryController(categoryService) { ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() } };
    var nonempty = await categories.Delete(4);
    Require(nonempty.Result is ConflictObjectResult && categoryProxy.Calls.SequenceEqual(new[] { "DeleteIfEmpty" }), "Nonempty folder deletion was not rejected.");
    categoryProxy.Calls.Clear();
    var edited = await categories.Edit(4, new DocumentCategoryEditModel { Id = 4, DocCategory = "Renamed" });
    Require(edited.Value?.StatusCode == 200 && edited.Value.Data is DocumentCategoryModel category &&
            category.ParentId == 2 && category.Icon == "folder" && category.SortOrder == 7, "Folder rename lost existing properties or returned no data.");
    var created = await categories.Post(new DocumentCategory { DocCategory = "New folder", ParentId = 2 });
    Require(created.Value?.StatusCode == 200 && created.Value.Data is DocumentCategoryModel, "Folder creation returned no success data.");
    categoryProxy.DeleteResult = CategoryDeleteResult.Deleted;
    Require((await categories.Delete(4)).Value?.StatusCode == 200, "Empty folder delete did not return success.");

    var validator = new DocumentFileModelValidator();
    var invalidSelection = new DocumentFileModel
    {
        Document = NewFile("report.pdf", new byte[] { 1 }),
        DocCatId = 1,
        DocumentType = "Report"
    };
    Require(!validator.Validate(invalidSelection).IsValid,
        "An upload with no patient/admission/registration/visit selection was accepted.");

    var recognition = new DocumentRecognitionService();
    using (var qrGenerator = new QRCodeGenerator())
    using (var qrData = qrGenerator.CreateQrCode(
        "{\"DocumentTrackingId\":\"DOC20261215000001\"}", QRCodeGenerator.ECCLevel.Q))
    using (var qr = new PngByteQRCode(qrData))
    {
        var qrPath = Path.Combine(testRoot, "sticker-qr.png");
        await File.WriteAllBytesAsync(qrPath, qr.GetGraphic(12));
        var recognized = await recognition.RecognizeAsync(qrPath);
        Require(recognized.Identification == "Qr" &&
                DocumentRecognitionService.ExtractTrackingId(recognized.BarcodeValue) == "DOC20261215000001",
            "ZXing did not decode the generated QR tracking sticker.");
        var compactQrPath = Path.Combine(testRoot, "sticker-compact-qr.png");
        using (var compactData = qrGenerator.CreateQrCode(
            "DOC20261215000003", QRCodeGenerator.ECCLevel.Q))
        using (var compactQr = new PngByteQRCode(compactData))
            await File.WriteAllBytesAsync(compactQrPath, compactQr.GetGraphic(10));
        var compactResult = await recognition.RecognizeAsync(compactQrPath);
        Require(compactResult.Identification == "Qr" &&
                compactResult.BarcodeValue == "DOC20261215000003" &&
                compactResult.Detection?.AppliedRotationAngle == 0,
            "The compact tracking-ID-only sticker was not decoded on the fast path.");
        var fastCompactResult = await recognition.RecognizeAsync(
            compactQrPath, DocumentRecognitionLevel.Fast);
        Require(fastCompactResult.Identification == "Qr" &&
                fastCompactResult.Detection?.DetectionAttempts == 1,
            "Fast processing did not stop after the first valid original-image decode.");
        var pdfPath = Path.Combine(testRoot, "sticker-qr.pdf");
        using var pdf = new PdfDocument();
        var page = pdf.AddPage();
        page.Width = XUnit.FromMillimeter(100);
        page.Height = XUnit.FromMillimeter(100);
        using (var graphics = XGraphics.FromPdfPage(page))
        using (var qrImage = XImage.FromFile(qrPath))
            graphics.DrawImage(qrImage, 5, 5, page.Width - 10, page.Height - 10);
        pdf.Save(pdfPath);
        var recognizedPdf = await recognition.RecognizeAsync(pdfPath);
        Require(recognizedPdf.Identification == "Qr" &&
                DocumentRecognitionService.ExtractTrackingId(recognizedPdf.BarcodeValue) == "DOC20261215000001",
            "PDF rasterization did not find the QR tracking sticker.");

        var multiPagePath = Path.Combine(testRoot, "mixed-patients.pdf");
        var secondQrPath = Path.Combine(testRoot, "second-qr.png");
        using (var secondData = qrGenerator.CreateQrCode(
            "{\"DocumentTrackingId\":\"DOC20261215000002\"}", QRCodeGenerator.ECCLevel.Q))
        using (var secondQr = new PngByteQRCode(secondData))
            await File.WriteAllBytesAsync(secondQrPath, secondQr.GetGraphic(12));
        var blankPath = Path.Combine(testRoot, "blank.png");
        using (var blank = new SKBitmap(600, 600))
        using (var blankCanvas = new SKCanvas(blank))
        {
            blankCanvas.Clear(SKColors.White);
            using var blankImage = SKImage.FromBitmap(blank);
            using var blankEncoded = blankImage.Encode(SKEncodedImageFormat.Png, 100);
            await using var blankOutput = File.Create(blankPath);
            blankEncoded.SaveTo(blankOutput);
        }
        using (var multiPdf = new PdfDocument())
        {
            foreach (var stickerPath in new[] { qrPath, blankPath, secondQrPath, blankPath })
            {
                var stickerPage = multiPdf.AddPage();
                stickerPage.Width = XUnit.FromMillimeter(100);
                stickerPage.Height = XUnit.FromMillimeter(100);
                using var graphics = XGraphics.FromPdfPage(stickerPage);
                using var image = XImage.FromFile(stickerPath);
                graphics.DrawImage(image, 5, 5, stickerPage.Width - 10, stickerPage.Height - 10);
            }
            multiPdf.Save(multiPagePath);
        }
        var splitResult = await recognition.RecognizeAsync(multiPagePath);
        Require(splitResult.Segments?.Count == 2 &&
                splitResult.PageCount == 4 &&
                splitResult.Segments[0].StartPage == 1 &&
                splitResult.Segments[0].EndPage == 2 &&
                splitResult.Segments[1].StartPage == 3 &&
                splitResult.Segments[1].EndPage == 4 &&
                splitResult.Segments[0].BarcodeValue == "DOC20261215000001" &&
                splitResult.Segments[1].BarcodeValue == "DOC20261215000002",
            "A multi-page PDF was not split at each QR sticker boundary.");
        var splitPath = Path.Combine(testRoot, "second-segment.pdf");
        DocumentRecognitionService.SplitPdfSegment(multiPagePath, 3, 4, splitPath);
        Require(PDFtoImage.Conversion.GetPageCount(File.ReadAllBytes(splitPath), null) == 2,
            "The generated segment PDF did not contain only the selected pages.");

        var groupedPath = Path.Combine(testRoot, "grouped-images.pdf");
        DocumentRecognitionService.MergeToPdf(new[] { qrPath, blankPath, splitPath }, groupedPath);
        Require(PDFtoImage.Conversion.GetPageCount(File.ReadAllBytes(groupedPath), null) == 4,
            "Images and PDFs were not merged into one ordered PDF.");

        var smallStickerPath = Path.Combine(testRoot, "small-sticker.pdf");
        using (var smallPdf = new PdfDocument())
        {
            var letter = smallPdf.AddPage();
            letter.Width = XUnit.FromMillimeter(216);
            letter.Height = XUnit.FromMillimeter(279);
            using var graphics = XGraphics.FromPdfPage(letter);
            using var image = XImage.FromFile(qrPath);
            graphics.DrawImage(image, 90, 300, XUnit.FromMillimeter(24), XUnit.FromMillimeter(24));
            smallPdf.Save(smallStickerPath);
        }
        var smallResult = await recognition.RecognizeAsync(smallStickerPath);
        Require(smallResult.Identification == "Qr" && smallResult.BarcodeValue == "DOC20261215000001",
            "A small sticker on a full page was not detected.");

        using var qrBitmap = SKBitmap.Decode(await File.ReadAllBytesAsync(qrPath));
        using var secondBitmap = SKBitmap.Decode(await File.ReadAllBytesAsync(secondQrPath));
        Require(qrBitmap != null && secondBitmap != null, "Generated QR images could not be loaded for orientation tests.");

        async Task SavePlacedSticker(
            string path, float angle, float x, float y, float size,
            SKBitmap? sticker = null, int width = 900, int height = 1200, float skewX = 0)
        {
            using var page = new SKBitmap(width, height);
            using var canvas = new SKCanvas(page);
            canvas.Clear(SKColors.White);
            if (Math.Abs(skewX) > 0.001) canvas.Skew(skewX, 0);
            canvas.Translate(x, y);
            canvas.RotateDegrees(angle);
            canvas.DrawBitmap(
                sticker ?? qrBitmap!,
                new SKRect(-size / 2, -size / 2, size / 2, size / 2));
            using var image = SKImage.FromBitmap(page);
            using var encoded = image.Encode(SKEncodedImageFormat.Png, 90);
            await using var output = File.Create(path);
            encoded.SaveTo(output);
        }

        var orientationCases = new (string Name, float Angle, float X, float Y, float Size)[]
        {
            ("horizontal", 0, 170, 170, 240),
            ("vertical-90", 90, 710, 250, 240),
            ("upside-down-180", 180, 450, 600, 240),
            ("rotated-270", 270, 170, 960, 240),
            ("diagonal-15", 15, 400, 360, 230),
            ("diagonal-30", 30, 660, 720, 230),
            ("diagonal-45", 45, 300, 920, 230),
            ("diagonal-60", 60, 720, 1010, 230),
            ("bottom-right", 0, 745, 1035, 190),
            ("centre", 0, 450, 600, 210)
        };
        foreach (var orientation in orientationCases)
        {
            var path = Path.Combine(testRoot, $"orientation-{orientation.Name}.png");
            await SavePlacedSticker(path, orientation.Angle, orientation.X, orientation.Y, orientation.Size);
            var result = await recognition.RecognizeAsync(path);
            Require(result.Identification == "Qr" &&
                    result.BarcodeValue == "DOC20261215000001" &&
                    result.Detection != null && result.Detection.DetectionAttempts > 0,
                $"Application QR was not decoded for {orientation.Name} placement.");
        }
        var rotated90Path = Path.Combine(testRoot, "orientation-vertical-90.png");
        var fastRotated = await recognition.RecognizeAsync(
            rotated90Path, DocumentRecognitionLevel.Fast);
        var moderateRotated = await recognition.RecognizeAsync(
            rotated90Path, DocumentRecognitionLevel.Moderate);
        Require(fastRotated.Identification == "Qr" &&
                moderateRotated.Identification == "Qr" &&
                fastRotated.Detection!.DetectionAttempts <= 1 &&
                moderateRotated.Detection!.DetectionAttempts <= 24,
            "Fast and Moderate processing did not honor their detection attempt limits.");

        var complexSmall = await recognition.RecognizeAsync(
            smallStickerPath, DocumentRecognitionLevel.Complex);
        Require(complexSmall.Identification == "Qr" &&
                complexSmall.Detection!.DetectionAttempts <= 64,
            "Complex processing exceeded its configured attempt limit.");

        var lowResolutionPath = Path.Combine(testRoot, "orientation-low-resolution.png");
        await SavePlacedSticker(lowResolutionPath, 45, 270, 360, 160, width: 600, height: 800);
        using (var low = SKBitmap.Decode(lowResolutionPath))
        using (var resized = low!.Resize(new SKImageInfo(240, 320), new SKSamplingOptions(SKFilterMode.Nearest, SKMipmapMode.None)))
        using (var image = SKImage.FromBitmap(resized))
        using (var encoded = image.Encode(SKEncodedImageFormat.Jpeg, 55))
        await using (var output = File.Create(lowResolutionPath))
            encoded.SaveTo(output);
        var lowResult = await recognition.RecognizeAsync(lowResolutionPath);
        Require(lowResult.Identification == "Qr" && lowResult.BarcodeValue == "DOC20261215000001",
            "A low-resolution, diagonally placed QR sticker was not decoded.");

        var skewPath = Path.Combine(testRoot, "orientation-skewed.png");
        await SavePlacedSticker(skewPath, 15, 360, 560, 280, skewX: .08f);
        var skewResult = await recognition.RecognizeAsync(skewPath);
        Require(skewResult.Identification == "Qr" && skewResult.BarcodeValue == "DOC20261215000001",
            "A skewed diagonal QR sticker was not decoded.");

        var twoCodesPath = Path.Combine(testRoot, "multiple-stickers.png");
        using (var multiCodePage = new SKBitmap(1000, 700))
        using (var canvas = new SKCanvas(multiCodePage))
        {
            canvas.Clear(SKColors.White);
            canvas.DrawBitmap(qrBitmap!, new SKRect(40, 40, 280, 280));
            canvas.DrawBitmap(secondBitmap!, new SKRect(680, 390, 920, 630));
            using var image = SKImage.FromBitmap(multiCodePage);
            using var encoded = image.Encode(SKEncodedImageFormat.Png, 100);
            await using var output = File.Create(twoCodesPath);
            encoded.SaveTo(output);
        }
        var twoCodes = await recognition.RecognizeAsync(twoCodesPath);
        Require(twoCodes.Identification == "Pending" &&
                twoCodes.Detection?.DetectedTrackingIds.Count == 2 &&
                twoCodes.ErrorMessage!.Contains("Multiple", StringComparison.OrdinalIgnoreCase),
            "Multiple application stickers on one page were not routed to review.");

        using (var invalidGenerator = new QRCodeGenerator())
        using (var invalidData = invalidGenerator.CreateQrCode(
            "{\"DocumentTrackingId\":\"INVALID\"}", QRCodeGenerator.ECCLevel.Q))
        using (var invalidQr = new PngByteQRCode(invalidData))
        {
            var invalidPath = Path.Combine(testRoot, "invalid-tracking.png");
            await File.WriteAllBytesAsync(invalidPath, invalidQr.GetGraphic(12));
            var invalid = await recognition.RecognizeAsync(invalidPath);
            Require(invalid.Identification == "Pending" &&
                    invalid.ErrorMessage!.Contains("not a valid application", StringComparison.OrdinalIgnoreCase),
                "An invalid sticker tracking ID was accepted.");
        }
    }

    var barcodePath = Path.Combine(testRoot, "sticker-barcode.png");
    var barcodeWriter = new ZXing.SkiaSharp.BarcodeWriter
    {
        Format = ZXing.BarcodeFormat.CODE_128,
        Options = new ZXing.Common.EncodingOptions { Width = 500, Height = 140, Margin = 12 }
    };
    using (var barcodeBitmap = barcodeWriter.Write("DOC20261215000001"))
    using (var barcodeImage = SKImage.FromBitmap(barcodeBitmap))
    using (var barcodeEncoded = barcodeImage.Encode(SKEncodedImageFormat.Png, 100))
    {
        await using var barcodeOutput = File.Create(barcodePath);
        barcodeEncoded.SaveTo(barcodeOutput);
    }
    var barcodeResult = await recognition.RecognizeAsync(barcodePath);
    Require(barcodeResult.Identification == "Barcode" && barcodeResult.BarcodeValue == "DOC20261215000001",
        "ZXing did not decode the generated Code 128 tracking sticker.");
    using (var barcodeBitmap = SKBitmap.Decode(await File.ReadAllBytesAsync(barcodePath)))
    {
        Require(barcodeBitmap != null, "The generated barcode could not be loaded for orientation tests.");
        foreach (var angle in new[] { 90, 180, 270, -45, 45 })
        {
            using var barcodePage = new SKBitmap(1000, 700);
            using var barcodeCanvas = new SKCanvas(barcodePage);
            barcodeCanvas.Clear(SKColors.White);
            barcodeCanvas.Translate(500, 350);
            barcodeCanvas.RotateDegrees(angle);
            barcodeCanvas.DrawBitmap(
                barcodeBitmap!,
                new SKRect(-350, -100, 350, 100));
            using var image = SKImage.FromBitmap(barcodePage);
            using var encoded = image.Encode(SKEncodedImageFormat.Png, 95);
            var rotatedBarcodePath = Path.Combine(testRoot, $"barcode-{angle}.png");
            await using (var output = File.Create(rotatedBarcodePath))
                encoded.SaveTo(output);
            var rotated = await recognition.RecognizeAsync(rotatedBarcodePath);
            Require(rotated.Identification == "Barcode" &&
                    rotated.BarcodeValue == "DOC20261215000001",
                $"Code 128 was not decoded at {angle} degrees.");
        }
    }

    // A repeated tracking ID still creates an explicit boundary. The processing service
    // applies the configured duplicate policy before either segment is stored.
    var duplicateStickerPath = Path.Combine(testRoot, "duplicate-sticker-boundaries.pdf");
    using (var duplicatePdf = new PdfDocument())
    {
        foreach (var marker in new[] { 0, 1, 2 })
        {
            var duplicatePage = duplicatePdf.AddPage();
            duplicatePage.Width = XUnit.FromMillimeter(100);
            duplicatePage.Height = XUnit.FromMillimeter(100);
            using var graphics = XGraphics.FromPdfPage(duplicatePage);
            if (marker != 1)
            {
                using var qrImage = XImage.FromFile(Path.Combine(testRoot, "sticker-qr.png"));
                graphics.DrawImage(qrImage, 5, 5, duplicatePage.Width - 10, duplicatePage.Height - 10);
            }
        }
        duplicatePdf.Save(duplicateStickerPath);
    }
    var duplicateBoundaries = await recognition.RecognizeAsync(duplicateStickerPath);
    Require(duplicateBoundaries.Segments?.Count == 2 &&
            duplicateBoundaries.Segments[0].StartPage == 1 &&
            duplicateBoundaries.Segments[0].EndPage == 2 &&
            duplicateBoundaries.Segments[1].StartPage == 3,
        "Repeated sticker IDs did not create explicit document boundaries.");

    // Page text must never classify a document; only decoded stickers are accepted.
    var textOnlyPath = Path.Combine(testRoot, "text-only.png");
    using (var textImage = new SKBitmap(1200, 260))
    using (var canvas = new SKCanvas(textImage))
    {
        canvas.Clear(SKColors.White);
        using var paint = new SKPaint
        {
            Color = SKColors.Black,
            IsAntialias = true
        };
        using var font = new SKFont(
            SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold), 72);
        canvas.DrawText("DOC20261215000001", 35, 145, font, paint);
        using var image = SKImage.FromBitmap(textImage);
        using var encoded = image.Encode(SKEncodedImageFormat.Png, 100);
        await using var output = File.Create(textOnlyPath);
        encoded.SaveTo(output);
    }
    var textOnlyResult = await recognition.RecognizeAsync(textOnlyPath);
    Require(textOnlyResult.Identification == "Pending" && textOnlyResult.BarcodeValue == null,
        "Printed text was classified without a QR code or barcode sticker.");

    var processingService = DispatchProxy.Create<IDocumentProcessingService, ProcessingServiceProxy>();
    var processingController = new DocumentProcessingController(processingService, null!)
    {
        ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
    };
    var batches = await processingController.GetBatches();
    var reviews = await processingController.GetReviewQueue();
    var audits = await processingController.GetAudits();
    Require(batches.Value?.StatusCode == 200 &&
            reviews.Value?.StatusCode == 200 &&
            audits.Value?.StatusCode == 200,
        "Empty processing page queries returned a bad request instead of normalized empty pages.");
    var controllerType = typeof(DocumentProcessingController);
    foreach (var routeMethod in new[] { "GetBatches", "GetReviewQueue", "GetAudits" })
    {
        var parameterNames = controllerType.GetMethod(routeMethod)!.GetParameters()
            .Select(parameter => parameter.Name!.ToLowerInvariant()).ToArray();
        foreach (var frontendParameter in new[] { "page", "pagesize" })
            Require(parameterNames.Contains(frontendParameter),
                $"{routeMethod} did not expose the {frontendParameter} query parameter expected by the global validator.");
        Require(!parameterNames.Contains("query"),
            $"{routeMethod} still uses a complex query argument rejected by the global validator.");
    }
    var auditParameterNames = controllerType.GetMethod("GetAudits")!.GetParameters()
        .Select(parameter => parameter.Name!.ToLowerInvariant()).ToArray();
    Require(auditParameterNames.Contains("trackingid"),
        "Audit logs do not expose the tracking ID filter expected by the frontend.");

    Console.WriteLine("PASS: document storage sanitization, naming collision, and input validation.");
}

finally
{
    if (Directory.Exists(testRoot))
        Directory.Delete(testRoot, true);
}

public class ProcessingServiceProxy : DispatchProxy
{
    protected override object? Invoke(MethodInfo? method, object?[]? args) => method!.Name switch
    {
        "HasSchemaAsync" => Task.FromResult(true),
        "GetBatchesAsync" => Task.FromResult((new List<ProcessingBatchResponse>(), 0)),
        "GetReviewQueueAsync" => Task.FromResult((new List<ReviewDocumentResponse>(), 0)),
        "GetAuditsAsync" => Task.FromResult((new List<ProcessingAuditResponse>(), 0)),
        _ => throw new InvalidOperationException("Unexpected processing service call: " + method.Name)
    };
}

public class UploadServiceProxy : DispatchProxy
{
    public List<string> Calls { get; } = new();
    public string? LastMethod { get; set; }
    public object?[]? LastArgs { get; set; }
    public bool MetadataAvailable { get; set; }
    public bool AuditAvailable { get; set; } = true;
    public List<DocumentFile>? Uploaded { get; set; }
    public List<DocumentAuditLog> AuditItems { get; set; } = new();
    public DocumentFile? Document { get; set; } = new DocumentFile { Id = 3, OrgFileName = "old.pdf", SavedFileName = "stored.pdf" };
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        Calls.Add(targetMethod!.Name);
        LastMethod = targetMethod.Name;
        LastArgs = args;
        return targetMethod.Name switch
        {
            "HasDocumentMetadataColumnsAsync" => Task.FromResult(MetadataAvailable),
            "HasDocumentAuditTableAsync" => Task.FromResult(AuditAvailable),
            "ValidateUploadSelection" => Task.FromResult<string?>(null),
            "Add" => Task.FromResult(Uploaded = (List<DocumentFile>)args![0]!),
            "Move" => Task.FromResult(true),
            "GetById" => Task.FromResult(Document),
            "Delete" => Task.FromResult(false),
            "GetAuditLogs" => Task.FromResult((AuditItems, AuditItems.Count)),
            _ => throw new InvalidOperationException("Unexpected service call: " + targetMethod.Name)
        };
    }

}

public class FileUtilityProxy : DispatchProxy
    {
        public string Root { get; set; } = "";
        protected override object? Invoke(MethodInfo? method, object?[]? args) => method!.Name switch
        {
            "GetFolderPath" => Root,
            "GetMimeType" => ((string)args![0]!).EndsWith(".tiff", StringComparison.OrdinalIgnoreCase) ? "image/tiff" : "application/pdf",
            _ => throw new InvalidOperationException(method.Name)
        };
    }

    public class CategoryServiceProxy : DispatchProxy
    {
        public List<string> Calls { get; } = new();
        public CategoryDeleteResult DeleteResult { get; set; } = CategoryDeleteResult.NotEmpty;
        private readonly DocumentCategory _category = new() { Id = 4, ParentId = 2, DocCategory = "Old", Icon = "folder", SortOrder = 7, IsActive = true };
        protected override object? Invoke(MethodInfo? method, object?[]? args)
        {
            Calls.Add(method!.Name);
            return method.Name switch
            {
                "DeleteIfEmpty" => Task.FromResult(DeleteResult),
                "GetById" => Task.FromResult<DocumentCategory?>(_category),
                "Update" => Task.FromResult((DocumentCategory)args![0]!),
                "Add" => Task.FromResult((DocumentCategory)args![0]!),
                _ => throw new InvalidOperationException(method.Name)
            };
        }
}
