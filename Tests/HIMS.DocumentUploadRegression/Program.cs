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
using HIMS.API.Utility;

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

    var processingService = DispatchProxy.Create<IDocumentProcessingService, ProcessingServiceProxy>();
    var processingController = new DocumentProcessingController(processingService, null!)
    {
        ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
    };
    var emptyQuery = new DocumentProcessingQuery();
    var batches = await processingController.GetBatches(emptyQuery);
    var reviews = await processingController.GetReviewQueue(emptyQuery);
    var audits = await processingController.GetAudits(emptyQuery);
    Require(batches.Value?.StatusCode == 200 &&
            reviews.Value?.StatusCode == 200 &&
            audits.Value?.StatusCode == 200,
        "Empty processing page queries returned a bad request instead of normalized empty pages.");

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
