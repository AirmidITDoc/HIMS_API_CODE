using Asp.Versioning;
using DocumentFormat.OpenXml.Office2010.Excel;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.Common;
using HIMS.API.Models.DocumentManagement;
using HIMS.API.PdfUtility;
using HIMS.API.Utility;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data.DTO.DocumentManagement;
using HIMS.Data.Models;
using HIMS.Services.DocumentManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.IsisMtt.X509;
using static LinqToDB.Reflection.Methods.LinqToDB;

namespace HIMS.API.Controllers.DocumentManagement
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class DocumentUploadController : BaseController
    {
        private readonly IDocumentUploadService _repository;
        private readonly IFileUtility _FileUtility;
        private readonly ICategoryMergeService _merge;
        private readonly ILogger<DocumentUploadController> _logger;
        public DocumentUploadController(
            IDocumentUploadService repository,
            IFileUtility fileUtility,
            ICategoryMergeService categoryMergeService,
            ILogger<DocumentUploadController> logger)
        {
            _repository = repository;
            _FileUtility = fileUtility;
            _merge = categoryMergeService;
            _logger = logger;
        }

        //List API
        [HttpGet]
        [Route("search-patient")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ApiResponse> SearchPatient(string Keyword)
        {
            var PatientList = await _repository.SearchRegistration(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Patients retrieved.", PatientList.Select(DocumentPatient.FromRegistration).ToList());
        }
        [HttpGet]
        [Route("patient-admissions")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ApiResponse> SearchPatient(long PatientId)
        {
            var RegList = await _repository.GetRegistrationsByPatientId(PatientId);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Category tree retrieved successfully.", RegList.Select(x => new { x.AdmissionDate, x.Ipdno, x.Ipnumber, x.RegId, x.PatientTypeId, x.AdmissionId }));
        }

        [HttpPost("upload-files")]
        [RequestSizeLimit(440401920)]
        [RequestFormLimits(MultipartBodyLengthLimit = 440401920)]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Add)]
        public async Task<ActionResult<ApiResponse>> SaveFiles([FromForm] List<DocumentFileModel> model)
        {
            if (model == null || model.Count == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "At least one document is required.");
            if (model.Count > DocumentStorageHelper.MaxFiles)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "A maximum of 20 files may be uploaded.");
            if (!await _repository.HasDocumentMetadataColumnsAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(ApiStatusCode.Status503ServiceUnavailable, "Document upload metadata migration is required."));
            if (!await _repository.HasDocumentAuditTableAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(ApiStatusCode.Status503ServiceUnavailable, "Document audit migration is required."));

            var items = model.Where(item => item.Id == 0).ToList();
            if (items.Count == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No new documents were selected.");

            var storedFiles = new List<StoredDocument>();
            var files = new List<DocumentFile>();
            var uploadDateTime = AppTime.Now;
            var validatedSelections = new HashSet<(long AdmissionId, long PatientId, string RegistrationNo, string VisitNo, long DocCatId)>();
            try
            {
                foreach (var item in items)
                {
                    if (validatedSelections.Add(GetSelectionKey(item)))
                    {
                        var selectionError = await _repository.ValidateUploadSelection(
                            item.AdmissionId,
                            item.PatientId,
                            item.RegistrationNo,
                            item.VisitNo,
                            item.DocCatId);
                        if (!string.IsNullOrWhiteSpace(selectionError))
                            throw new ArgumentException(selectionError);
                    }

                    DocumentStorageHelper.ValidateFile(item.Document);
                    var originalFileName = item.OriginalFileName ?? item.OrgFileName ?? item.Document!.FileName;
                    DocumentStorageHelper.ValidateOriginalFileName(originalFileName);
                    DocumentStorageHelper.ValidateOriginalFileName(item.Document!.FileName);
                    if (!string.Equals(Path.GetExtension(originalFileName), Path.GetExtension(item.Document.FileName), StringComparison.OrdinalIgnoreCase))
                    {
                        originalFileName = Path.GetFileNameWithoutExtension(originalFileName) + Path.GetExtension(item.Document.FileName);
                        DocumentStorageHelper.ValidateOriginalFileName(originalFileName);
                    }

                    var registrationNo = DocumentStorageHelper.ValidateReferenceValue(
                        item.RegistrationNo,
                        nameof(item.RegistrationNo));
                    var visitNo = DocumentStorageHelper.ValidateReferenceValue(
                        item.VisitNo,
                        nameof(item.VisitNo));
                    var documentType = string.IsNullOrWhiteSpace(item.DocumentType)
                        ? item.FileKind!
                        : item.DocumentType!;
                    var documentTypeToken = DocumentStorageHelper.SanitizeFileNamePart(
                        documentType,
                        nameof(item.DocumentType));
                    if (documentType.Trim().Length > 100)
                        throw new ArgumentException("DocumentType cannot exceed 100 characters.", nameof(item.DocumentType));
                    var source = string.IsNullOrWhiteSpace(item.ScanUploadSource)
                        ? "Upload"
                        : DocumentStorageHelper.SanitizeIdentifier(item.ScanUploadSource, nameof(item.ScanUploadSource));
                    if (source.Length > 50)
                        throw new ArgumentException("ScanUploadSource cannot exceed 50 characters.", nameof(item.ScanUploadSource));
                    var referenceNo = visitNo;
                    var folder = DocumentStorageHelper.CreatePatientFolder(
                        DocumentStorageHelper.GetDocumentStorageRoot(),
                        item.PatientId,
                        registrationNo,
                        visitNo);
                    var stored = await DocumentStorageHelper.SaveUniqueFileAsync(
                        item.Document,
                        folder,
                        uploadDateTime,
                        documentTypeToken,
                        referenceNo);
                    storedFiles.Add(stored);
                    if (stored.PhysicalPath.Length > 1000)
                        throw new ArgumentException("The configured document storage path is too long.");

                    files.Add(new DocumentFile
                    {
                        AdmissionId = item.AdmissionId,
                        PatientId = item.PatientId,
                        RegistrationNo = registrationNo,
                        VisitNo = visitNo,
                        DocCatId = item.DocCatId,
                        OrgFileName = originalFileName,
                        OriginalFileName = originalFileName,
                        SavedFileName = stored.StoredFileName,
                        PhysicalStoragePath = stored.PhysicalPath,
                        FileTags = item.FileTags,
                        CreatedBy = CurrentUserId,
                        CreatedDate = uploadDateTime,
                        FileKind = (item.FileKind ?? documentType).Length > 50
                            ? (item.FileKind ?? documentType)[..50]
                            : item.FileKind ?? documentType,
                        FileSize = stored.FileSize.ToString(System.Globalization.CultureInfo.InvariantCulture),
                        DocumentType = documentType.Trim(),
                        UploadedBy = CurrentUserName,
                        UploadDateTime = uploadDateTime,
                        FileExtension = stored.Extension,
                        ScanUploadSource = source,
                        IsActive = true
                    });
                }

                await _repository.Add(files, CurrentUserId, CurrentUserName);
                _logger.LogInformation(
                    "Stored {DocumentCount} document(s) for patient {PatientId} in admission {AdmissionId}.",
                    files.Count,
                    files[0].PatientId,
                    files[0].AdmissionId);
                return ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK,
                    "Files are saved successfully.",
                    files.Select(DocumentSearchItem.FromDocument).ToList());
            }
            catch (ArgumentException ex)
            {
                ThrowIfCleanupFailed(storedFiles, ex);
                _logger.LogWarning(ex, "Document upload validation failed for admission selection.");
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                ThrowIfCleanupFailed(storedFiles, ex);
                _logger.LogError(
                    ex,
                    "Document upload persistence failed for user {UserId}. Newly written files were removed.",
                    CurrentUserId);
                throw;
            }
        }

        [HttpGet("search-documents")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ApiResponse> SearchDocuments(long AdmissionId = 0, long CategoryId = 0, string? Keyword = "", string Kind = "all", int Page = 1, int PageSize = 24)
        {
            if (AdmissionId < 0 || CategoryId < 0 || Page < 1 || PageSize < 1 || PageSize > 100 || (long)(Page - 1) * PageSize > int.MaxValue)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid search parameters.");
            var result = await _repository.SearchDocuments(AdmissionId, CategoryId, Keyword, Kind, Page, PageSize);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Documents retrieved.", new { items = result.Items.Select(DocumentSearchItem.FromDocument).ToList(), totalCount = result.TotalCount });
        }

        [HttpGet("folder-statistics")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ApiResponse> FolderStatistics(long AdmissionId = 0)
        {
            if (AdmissionId < 0) return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid admission.");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Folder statistics retrieved.", await _repository.GetFolderStatistics(AdmissionId));
        }

        [HttpGet("recent-patients")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> RecentPatients()
        {
            if (CurrentUserId <= 0) return Unauthorized();
            try { return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Recent patients retrieved.", (await _repository.GetRecentPatients(CurrentUserId)).Select(DocumentPatient.FromRegistration).ToList()); }
            catch (DocumentRecentMigrationException ex) { return StatusCode(503, ApiResponseHelper.GenerateResponse(ApiStatusCode.Status503ServiceUnavailable, ex.Message)); }
        }

        [HttpPut("recent-patients/{patientId:long}")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> RecordRecentPatient(long patientId)
        {
            if (CurrentUserId <= 0) return Unauthorized();
            if (patientId <= 0) return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid patient."));
            try
            {
                if (!await _repository.RecordRecentPatient(CurrentUserId, patientId))
                    return NotFound(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Patient not found."));
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Recent patient recorded.");
            }
            catch (DocumentRecentMigrationException ex) { return StatusCode(503, ApiResponseHelper.GenerateResponse(ApiStatusCode.Status503ServiceUnavailable, ex.Message)); }
        }

        public sealed class RenameRequest { public string Name { get; set; } = ""; }
        public sealed class MoveRequest { public long CategoryId { get; set; } public long AdmissionId { get; set; } public long PatientId { get; set; } }

        [HttpPatch("{id:long}/rename")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Edit)]
        public async Task<ActionResult<ApiResponse>> Rename(long id, [FromBody] RenameRequest request)
        {
            if (!await _repository.HasDocumentAuditTableAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(ApiStatusCode.Status503ServiceUnavailable, "Document audit migration is required."));
            var document = await _repository.GetById(id);
            if (document == null) return NotFound(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Document not found."));
            try
            {
                var name = DocumentStorageHelper.GetRenamedFileName(request?.Name, document.OriginalFileName ?? document.OrgFileName);
                if (!await _repository.Rename(id, name, CurrentUserId, CurrentUserName))
                    return NotFound(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Document not found."));
                _logger.LogInformation("Document rename completed for document {DocumentId} by user {UserId}.", id, CurrentUserId);
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Document renamed.");
            }
            catch (ArgumentException ex) { return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, ex.Message)); }
            catch (DbUpdateConcurrencyException) { return Conflict(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status409Conflict, "Document was modified or deleted.")); }
        }

        [HttpPatch("{id:long}/move")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Edit)]
        public async Task<ActionResult<ApiResponse>> Move(long id, [FromBody] MoveRequest request)
        {
            try
            {
                if (!await _repository.HasDocumentAuditTableAsync())
                    return StatusCode(503, ApiResponseHelper.GenerateResponse(ApiStatusCode.Status503ServiceUnavailable, "Document audit migration is required."));
                if (request == null || !await _repository.Move(id, request.CategoryId, request.AdmissionId, request.PatientId, CurrentUserId, CurrentUserName))
                    return NotFound(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Document not found."));
                _logger.LogInformation("Document move completed for document {DocumentId} by user {UserId}.", id, CurrentUserId);
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Document moved.");
            }
            catch (ArgumentException ex) { return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, ex.Message)); }
            catch (DbUpdateConcurrencyException) { return Conflict(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status409Conflict, "Document was modified or deleted.")); }
        }

        [HttpDelete("{id:long}")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Delete)]
        public async Task<ActionResult<ApiResponse>> Delete(long id)
        {
            if (!await _repository.HasDocumentAuditTableAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(ApiStatusCode.Status503ServiceUnavailable, "Document audit migration is required."));
            try
            {
                if (!await _repository.Delete(id, CurrentUserId, CurrentUserName))
                    return NotFound(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Document not found."));
                _logger.LogInformation("Document deletion completed for document {DocumentId} by user {UserId}.", id, CurrentUserId);
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Document deleted.");
            }
            catch (DbUpdateConcurrencyException) { return Conflict(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status409Conflict, "Document was modified or deleted.")); }
        }

        [HttpGet("audit-logs")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ApiResponse> AuditLogs(long PatientId, long AdmissionId, int Page = 1, int PageSize = 20)
        {
            if (PatientId <= 0 || AdmissionId <= 0 || Page < 1 || PageSize < 1 || PageSize > 100)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid patient audit filter.");
            if (!await _repository.HasDocumentAuditTableAsync())
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status503ServiceUnavailable, "Document audit migration is required.");
            var result = await _repository.GetAuditLogs(PatientId, AdmissionId, Page, PageSize);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Document audit logs retrieved.",
                new { items = result.Items.Select(DocumentAuditItem.FromAudit).ToList(), totalCount = result.TotalCount });
        }

        [HttpGet("preview")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<IActionResult> Preview(long Id)
        {
            var document = await _repository.GetById(Id);
            if (document == null) return NotFound();
            var extension = Path.GetExtension(document.SavedFileName).ToLowerInvariant();
            if (extension == ".tif" || extension == ".tiff")
                return StatusCode(415, ApiResponseHelper.GenerateResponse(ApiStatusCode.Status415UnsupportedMediaType, "TIFF preview is not supported; download the original file."));
            try
            {
                var path = DocumentStorageHelper.ResolveStoredPath(document, _FileUtility.GetFolderPath("DocumentManagement"));
                return PhysicalFile(path, _FileUtility.GetMimeType(document.SavedFileName), enableRangeProcessing: true);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is System.Security.SecurityException || ex is FileNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("download")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<IActionResult> Download(long Id)
        {
            var document = await _repository.GetById(Id);
            if (document == null) return NotFound("File could not be downloaded.");
            try
            {
                var path = DocumentStorageHelper.ResolveStoredPath(document, _FileUtility.GetFolderPath("DocumentManagement"));
                var downloadName = string.IsNullOrWhiteSpace(document.OriginalFileName) ? document.OrgFileName : document.OriginalFileName;
                return PhysicalFile(path, _FileUtility.GetMimeType(document.SavedFileName), downloadName, enableRangeProcessing: true);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is System.Security.SecurityException || ex is FileNotFoundException)
            {
                return NotFound("File could not be downloaded.");
            }
        }

        private static (long AdmissionId, long PatientId, string RegistrationNo, string VisitNo, long DocCatId)
            GetSelectionKey(DocumentFileModel item) =>
            (item.AdmissionId, item.PatientId, item.RegistrationNo?.Trim() ?? string.Empty,
                item.VisitNo?.Trim() ?? string.Empty, item.DocCatId);

        private void ThrowIfCleanupFailed(List<StoredDocument> storedFiles, Exception originalException)
        {
            var cleanupExceptions = new List<Exception>();
            foreach (var stored in storedFiles)
            {
                try
                {
                    DocumentStorageHelper.DeleteStoredFile(stored.PhysicalPath);
                }
                catch (Exception cleanupException)
                {
                    cleanupExceptions.Add(cleanupException);
                    _logger.LogError(
                        cleanupException,
                        "Failed to remove newly written document file after upload failure: {StoredFileName}",
                        stored.StoredFileName);
                }
            }

            if (cleanupExceptions.Count > 0)
                throw new AggregateException(
                    "Document upload failed and one or more newly written files could not be removed.",
                    new[] { originalException }.Concat(cleanupExceptions));
        }

        [HttpGet]
        [Route("get-files")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ApiResponse> GetFiles()
        {
            var PatientList = await _repository.GetAllDocuments();
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Category tree retrieved successfully.", PatientList);
        }
        [HttpGet]
        [Route("get-admission-files")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ApiResponse> GetFiles(long AdmissionId, int CategoryId)
        {
            var PatientList = await _repository.GetDocumentsByCategoryAndAdmissionId(AdmissionId, CategoryId);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Category tree retrieved successfully.", PatientList);
        }
        [HttpGet]
        [Route("get-patient-files")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ApiResponse> GetPatientFiles(long PatientId)
        {
            var PatientList = await _repository.GetDocumentsByPatientId(PatientId);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Category tree retrieved successfully.", PatientList);
        }
        [HttpGet("get-file")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult> GetFile(string FileName)
        {
            try
            {
                var document = await _repository.GetBySavedFileName(FileName);
                if (document == null)
                    return NotFound("File could not be downloaded.");

                var physicalPath = DocumentStorageHelper.ResolveStoredPath(
                    document,
                    _FileUtility.GetFolderPath("DocumentManagement"));
                var downloadName = string.IsNullOrWhiteSpace(document.OriginalFileName)
                    ? document.OrgFileName
                    : document.OriginalFileName;
                return PhysicalFile(
                    physicalPath,
                    _FileUtility.GetMimeType(document.SavedFileName),
                    downloadName,
                    enableRangeProcessing: true);
            }
            catch (ArgumentException)
            {
                return NotFound("File could not be downloaded.");
            }
            catch (System.Security.SecurityException)
            {
                return NotFound("File could not be downloaded.");
            }
            catch (FileNotFoundException)
            {
                return NotFound("File could not be downloaded.");
            }
        }

        [HttpGet("merged-pdf")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<IActionResult> DownloadMergedPdf(int AdmissionId,int CategoryId, CancellationToken ct = default)
        {
            var PatientList = await _repository.GetDocumentsByCategoryAndAdmissionId(AdmissionId, CategoryId);
            var result = await _merge.MergeAsync(PatientList, _FileUtility.GetFolderPath("DocumentManagement"), ct);
            if (result == null)
                return NotFound(new { message = "No mergeable files found in this category." });

            Response.Headers["X-Skipped-Count"] = result.SkippedFiles.Count.ToString();
            Response.Headers["Access-Control-Expose-Headers"] = "X-Skipped-Count, Content-Disposition";

            // DeleteOnClose removes the temp file after the response is sent
            var stream = new FileStream(result.PdfPath, FileMode.Open, FileAccess.Read, FileShare.Read,
                81920, FileOptions.DeleteOnClose | FileOptions.Asynchronous);

            return File(stream, "application/pdf", $"category-{CategoryId}.pdf");
        }
    }
}
