using Asp.Versioning;
using ClosedXML.Excel;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.Common;
using HIMS.API.Models.DocumentManagement;
using HIMS.API.Utility;
using HIMS.Core;
using HIMS.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using System.Globalization;
using System.Text;

namespace HIMS.API.Controllers.DocumentManagement
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public sealed class DocumentProcessingController : BaseController
    {
        private readonly IDocumentProcessingService _service;
        private readonly IFileUtility _fileUtility;

        public DocumentProcessingController(IDocumentProcessingService service, IFileUtility fileUtility)
        {
            _service = service;
            _fileUtility = fileUtility;
        }

        [HttpPost("stickers")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Add)]
        public async Task<ActionResult<ApiResponse>> CreateStickers([FromBody] BulkStickerRequest request)
        {
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            if (request == null || request.Requests.Count == 0)
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest, "At least one sticker selection is required."));
            try
            {
                var stickers = await _service.CreateStickersAsync(request.Requests, CurrentUserId, CurrentUserName);
                return ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK, "Document tracking stickers generated.", stickers);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, ex.Message));
            }
        }

        [HttpPost("batches")]
        [HttpPost("/api/v{version:apiVersion}/documentmanagement/bulk-upload")]
        [RequestSizeLimit(1073741824)]
        [RequestFormLimits(MultipartBodyLengthLimit = 1073741824)]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Add)]
        public async Task<ActionResult<ApiResponse>> UploadBatch(
            [FromForm] List<IFormFile> files, [FromForm] string source, [FromForm] string duplicateAction,
            [FromForm] string processingLevel = "Moderate",
            [FromForm] string identificationMode = "StickerOnly",
            [FromForm] string? aiProfile = null,
            [FromForm] List<string>? languages = null,
            CancellationToken cancellationToken = default)
        {
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            try
            {
                var batch = await _service.UploadBatchAsync(
                    files ?? new List<IFormFile>(), source, duplicateAction,
                    CurrentUserId, CurrentUserName, processingLevel, identificationMode, aiProfile,
                    languages ?? new List<string>(), cancellationToken);
                return StatusCode(202, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status202Accepted, "Document batch queued.", batch));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, ex.Message));
            }
        }

        [HttpGet("batches/{id:long}")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> GetBatch(long id)
        {
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            var batch = await _service.GetBatchAsync(id);
            return batch == null
                ? NotFound(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Batch not found."))
                : ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Batch retrieved.", batch);
        }

        [HttpGet("batches")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> GetBatches(
            DateTime? FromDate = null, DateTime? ToDate = null, string? UploadedBy = null,
            string? BatchNumber = null, string? Status = null, string? Source = null,
            string? ProcessingLevel = null, string? Patient = null, string? Category = null,
            int Page = 1, int PageSize = 20)
        {
            var query = CreateQuery(
                FromDate, ToDate, UploadedBy, BatchNumber, patient: Patient,
                category: Category, status: Status, source: Source,
                processingLevel: ProcessingLevel,
                page: Page, pageSize: PageSize);
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            var result = await _service.GetBatchesAsync(query);
            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK, "Processing history retrieved.",
                new { items = result.Items, totalCount = result.TotalCount });
        }

        [HttpGet("review-queue")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> GetReviewQueue(
            DateTime? FromDate = null, DateTime? ToDate = null, string? BatchNumber = null,
            string? Patient = null, string? Status = null, string? ProcessingLevel = null,
            string? FailureType = null, int Page = 1, int PageSize = 20)
        {
            var query = CreateQuery(
                FromDate, ToDate, batchNumber: BatchNumber, patient: Patient, status: Status,
                processingLevel: ProcessingLevel, failureType: FailureType,
                page: Page, pageSize: PageSize);
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            var result = await _service.GetReviewQueueAsync(query);
            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK, "Review queue retrieved.",
                new { items = result.Items, totalCount = result.TotalCount });
        }

        [HttpPatch("documents/{id:long}/assignment")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Edit)]
        public async Task<ActionResult<ApiResponse>> Reassign(long id, [FromBody] DocumentReassignmentRequest request)
        {
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            try
            {
                var item = await _service.ReassignAsync(id, request, CurrentUserId, CurrentUserName);
                return item == null
                    ? NotFound(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Processing document not found."))
                    : ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Document assigned.", item);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, ex.Message));
            }
        }

        [HttpPost("documents/{id:long}/reprocess")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Edit)]
        public async Task<ActionResult<ApiResponse>> Reprocess(
            long id, [FromBody] DocumentRetryRequest? request = null)
        {
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            try
            {
                var item = await _service.ReprocessAsync(
                    id, CurrentUserId, CurrentUserName, request?.ProcessingLevel);
                return item == null
                    ? NotFound(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Processing document not found."))
                    : ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Document queued for reprocessing.", item);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, ex.Message));
            }
        }

        [HttpDelete("documents/{id:long}")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Delete)]
        public async Task<ActionResult<ApiResponse>> Delete(long id)
        {
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            return await _service.DeleteReviewDocumentAsync(id, CurrentUserId, CurrentUserName)
                ? ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Review document deleted.")
                : NotFound(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Processing document not found."));
        }

        [HttpGet("stickers")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> GetStickers(string? Search = null, int Page = 1, int PageSize = 20)
        {
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            var result = await _service.GetStickersAsync(Search, Page, PageSize);
            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK, "Stickers retrieved.",
                new { items = result.Items, totalCount = result.TotalCount });
        }

        [HttpPost("stickers/reprint")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Add)]
        public async Task<ActionResult<ApiResponse>> ReprintStickers([FromBody] StickerReprintRequest request)
        {
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            try
            {
                var stickers = await _service.ReprintStickersAsync(
                    request?.TrackingIds ?? new List<string>(), CurrentUserId, CurrentUserName);
                return ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK, "Document tracking stickers prepared for reprint.", stickers);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, ex.Message));
            }
        }

        [HttpGet("dashboard")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> GetDashboard(
            DateTime? FromDate = null, DateTime? ToDate = null, string? Status = null,
            string? Source = null, string? ProcessingLevel = null)
        {
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK, "Document processing dashboard retrieved.",
                await _service.GetDashboardAsync(CreateQuery(
                    FromDate, ToDate, status: Status, source: Source,
                    processingLevel: ProcessingLevel, page: 1, pageSize: 100)));
        }

        [HttpPost("documents/{id:long}/replace")]
        [RequestSizeLimit(157286400)]
        [RequestFormLimits(MultipartBodyLengthLimit = 157286400)]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Edit)]
        public async Task<ActionResult<ApiResponse>> Replace(long id, [FromForm] IFormFile file)
        {
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            try
            {
                var item = await _service.ReplaceAsync(id, file, CurrentUserId, CurrentUserName);
                return item == null
                    ? NotFound(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Processing document not found."))
                    : ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Document replaced.", item);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, ex.Message));
            }
        }

        [HttpPost("documents/{id:long}/merge")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Edit)]
        public async Task<ActionResult<ApiResponse>> Merge(long id, [FromBody] DocumentMergeRequest request)
        {
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            try
            {
                var item = await _service.MergeAsync(id, request?.TargetId ?? 0, CurrentUserId, CurrentUserName);
                return item == null
                    ? NotFound(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status404NotFound, "Processing document not found."))
                    : ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Documents merged.", item);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, ex.Message));
            }
        }

        [HttpGet("documents/{id:long}/download")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<IActionResult> Download(long id)
        {
            var item = await _service.GetItemAsync(id);
            if (item == null || string.IsNullOrWhiteSpace(item.PhysicalStoragePath) || !System.IO.File.Exists(item.PhysicalStoragePath))
                return NotFound();
            return PhysicalFile(
                item.PhysicalStoragePath,
                _fileUtility.GetMimeType(item.PhysicalStoragePath),
                Path.GetFileName(item.FileName));
        }

        [HttpGet("documents/{id:long}/preview")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<IActionResult> Preview(long id)
        {
            var item = await _service.GetItemAsync(id);
            if (item == null || string.IsNullOrWhiteSpace(item.PhysicalStoragePath) || !System.IO.File.Exists(item.PhysicalStoragePath))
                return NotFound();
            if (Path.GetExtension(item.PhysicalStoragePath).Equals(".tiff", StringComparison.OrdinalIgnoreCase) ||
                Path.GetExtension(item.PhysicalStoragePath).Equals(".tif", StringComparison.OrdinalIgnoreCase))
                return StatusCode(415, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status415UnsupportedMediaType, "TIFF preview is not supported; download the original file."));
            return PhysicalFile(
                item.PhysicalStoragePath,
                _fileUtility.GetMimeType(item.PhysicalStoragePath),
                enableRangeProcessing: true);
        }

        [HttpGet("audit-logs")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> GetAudits(
            DateTime? FromDate = null, DateTime? ToDate = null, string? BatchNumber = null,
            string? TrackingId = null, string? Patient = null, string? User = null, string? Category = null,
            string? Status = null, string? Source = null, string? ProcessingLevel = null, string? Action = null,
            int Page = 1, int PageSize = 50)
        {
            var query = CreateQuery(
                FromDate, ToDate, batchNumber: BatchNumber, trackingId: TrackingId, patient: Patient, user: User,
                category: Category, status: Status, source: Source,
                processingLevel: ProcessingLevel, action: Action, page: Page, pageSize: PageSize);
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            var result = await _service.GetAuditsAsync(query);
            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK, "Processing audit logs retrieved.",
                new { items = result.Items, totalCount = result.TotalCount });
        }

        [HttpGet("audit-logs/export")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Export)]
        public async Task<IActionResult> ExportAudits(
            DateTime? FromDate = null, DateTime? ToDate = null, string? BatchNumber = null,
            string? TrackingId = null, string? Patient = null, string? User = null, string? Category = null,
            string? Status = null, string? Source = null, string? ProcessingLevel = null, string? Action = null,
            string format = "xlsx")
        {
            if (!await _service.HasSchemaAsync())
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, "Document processing database migration is required."));
            var query = CreateQuery(
                FromDate, ToDate, batchNumber: BatchNumber, trackingId: TrackingId, patient: Patient, user: User,
                category: Category, status: Status, source: Source,
                processingLevel: ProcessingLevel, action: Action, page: 1, pageSize: 100);
            var rows = new List<ProcessingAuditResponse>();
            while (true)
            {
                var page = await _service.GetAuditsAsync(query);
                rows.AddRange(page.Items);
                if (rows.Count >= page.TotalCount || page.Items.Count == 0) break;
                query.Page++;
            }
            return format.ToLowerInvariant() switch
            {
                "csv" => File(CsvBytes(rows), "text/csv", "document-processing-audit.csv"),
                "xlsx" => File(ExcelBytes(rows), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "document-processing-audit.xlsx"),
                "pdf" => File(PdfBytes(rows), "application/pdf", "document-processing-audit.pdf"),
                _ => BadRequest(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Export format is invalid."))
            };
        }

        private static DocumentProcessingQuery CreateQuery(
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? uploadedBy = null,
            string? batchNumber = null,
            string? trackingId = null,
            string? patient = null,
            string? user = null,
            string? category = null,
            string? status = null,
            string? source = null,
            string? processingLevel = null,
            string? failureType = null,
            string? action = null,
            int page = 1,
            int pageSize = 20) => new()
        {
            FromDate = fromDate,
            ToDate = toDate,
            UploadedBy = uploadedBy,
            BatchNumber = batchNumber,
            TrackingId = trackingId,
            Patient = patient,
            User = user,
            Category = category,
            Status = status,
            Source = source,
            ProcessingLevel = processingLevel,
            FailureType = failureType,
            Action = action,
            Page = page,
            PageSize = pageSize
        };

        private static byte[] CsvBytes(List<ProcessingAuditResponse> rows)
        {
            var builder = new StringBuilder();
            builder.AppendLine("Timestamp,Action,Status,BatchNumber,TrackingId,ProcessingLevel,BarcodeOrQr,Detection,Rotation,Preprocessing,Attempts,Patient,Category,FileName,User,Source,ProcessingMs,Details");
            foreach (var row in rows)
            {
                string[] cells =
                {
                    row.Timestamp.ToString("O", CultureInfo.InvariantCulture), row.Action, row.Status,
                    row.BatchNumber ?? "", row.TrackingId ?? "", row.ProcessingLevel ?? "",
                    row.BarcodeValue ?? "", row.Detection ?? "",
                    row.AppliedRotationAngle?.ToString(CultureInfo.InvariantCulture) ?? "",
                    row.PreprocessingMethod ?? "", row.DetectionAttempts?.ToString(CultureInfo.InvariantCulture) ?? "",
                    row.PatientName ?? "", row.Category ?? "", row.FileName ?? "", row.UserName, row.Source ?? "",
                    row.ProcessingMilliseconds?.ToString(CultureInfo.InvariantCulture) ?? "", row.Details ?? ""
                };
                builder.AppendLine(string.Join(",", cells.Select(Csv)));
            }
            return new UTF8Encoding(true).GetBytes(builder.ToString());
        }

        private static string Csv(string value) =>
            "\"" + (value ?? "").Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";

        private static byte[] ExcelBytes(List<ProcessingAuditResponse> rows)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Audit Logs");
            string[] headings = { "Timestamp", "Action", "Status", "Batch", "Tracking ID", "Processing Level", "Barcode / QR", "Detection", "Rotation", "Preprocessing", "Attempts", "Patient", "Category", "File", "User", "Source", "Processing ms", "Details" };
            for (var index = 0; index < headings.Length; index++)
                sheet.Cell(1, index + 1).Value = headings[index];
            for (var row = 0; row < rows.Count; row++)
            {
                var item = rows[row];
                sheet.Cell(row + 2, 1).Value = item.Timestamp;
                sheet.Cell(row + 2, 2).Value = item.Action;
                sheet.Cell(row + 2, 3).Value = item.Status;
                sheet.Cell(row + 2, 4).Value = item.BatchNumber ?? "";
                sheet.Cell(row + 2, 5).Value = item.TrackingId ?? "";
                sheet.Cell(row + 2, 6).Value = item.ProcessingLevel ?? "";
                sheet.Cell(row + 2, 7).Value = item.BarcodeValue ?? "";
                sheet.Cell(row + 2, 8).Value = item.Detection ?? "";
                sheet.Cell(row + 2, 9).Value = item.AppliedRotationAngle?.ToString(CultureInfo.InvariantCulture) ?? "";
                sheet.Cell(row + 2, 10).Value = item.PreprocessingMethod ?? "";
                sheet.Cell(row + 2, 11).Value = item.DetectionAttempts?.ToString(CultureInfo.InvariantCulture) ?? "";
                sheet.Cell(row + 2, 12).Value = item.PatientName ?? "";
                sheet.Cell(row + 2, 13).Value = item.Category ?? "";
                sheet.Cell(row + 2, 14).Value = item.FileName ?? "";
                sheet.Cell(row + 2, 15).Value = item.UserName;
                sheet.Cell(row + 2, 16).Value = item.Source ?? "";
                sheet.Cell(row + 2, 17).Value = item.ProcessingMilliseconds?.ToString(CultureInfo.InvariantCulture) ?? "";
                sheet.Cell(row + 2, 18).Value = item.Details ?? "";
            }
            sheet.Range(1, 1, 1, headings.Length).Style.Font.Bold = true;
            sheet.Columns().AdjustToContents(1, rows.Count + 1);
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        private static byte[] PdfBytes(List<ProcessingAuditResponse> rows)
        {
            using var document = new PdfDocument();
            var page = document.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;
            using var graphics = XGraphics.FromPdfPage(page);
            var titleFont = new XFont("Arial", 14, XFontStyle.Bold);
            var font = new XFont("Arial", 8);
            graphics.DrawString("Document Processing Audit Logs", titleFont, XBrushes.Black, 30, 35);
            var y = 58.0;
            foreach (var row in rows)
            {
                if (y > page.Height - 35)
                {
                    page = document.AddPage();
                    page.Size = PdfSharpCore.PageSize.A4;
                    y = 30;
                }
                var line = $"{row.Timestamp:yyyy-MM-dd HH:mm:ss} | {row.Action} | {row.Status} | " +
                    $"{row.BatchNumber ?? row.TrackingId ?? row.FileName ?? ""} | {row.UserName}";
                using var textGraphics = page == document.Pages[0] ? null : graphics;
                if (textGraphics == null)
                {
                    using var nextGraphics = XGraphics.FromPdfPage(page);
                    nextGraphics.DrawString(line, font, XBrushes.Black,
                        new XRect(30, y, page.Width - 60, 12), XStringFormats.TopLeft);
                }
                else
                    graphics.DrawString(line, font, XBrushes.Black,
                        new XRect(30, y, page.Width - 60, 12), XStringFormats.TopLeft);
                y += 14;
            }
            using var stream = new MemoryStream();
            document.Save(stream, false);
            return stream.ToArray();
        }
    }
}
