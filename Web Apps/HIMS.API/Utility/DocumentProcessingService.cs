using HIMS.API.Models.DocumentManagement;
using HIMS.Core.Domain.Common;
using HIMS.Core.Infrastructure;
using HIMS.Data.Models;
using HIMS.Services.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;

namespace HIMS.API.Utility
{
    public interface IDocumentProcessingService
    {
        Task<bool> HasSchemaAsync();
        Task<List<DocumentSticker>> CreateStickersAsync(List<BulkStickerSelection> selections, int userId, string userName);
        Task<ProcessingBatchResponse> UploadBatchAsync(List<IFormFile> files, string source, string duplicateAction, int userId, string userName);
        Task<ProcessingBatchResponse?> GetBatchAsync(long id);
        Task<(List<ProcessingBatchResponse> Items, int TotalCount)> GetBatchesAsync(DocumentProcessingQuery query);
        Task<(List<ReviewDocumentResponse> Items, int TotalCount)> GetReviewQueueAsync(DocumentProcessingQuery query);
        Task<ReviewDocumentResponse?> ReassignAsync(long id, DocumentReassignmentRequest request, int userId, string userName);
        Task<ReviewDocumentResponse?> ReprocessAsync(long id, int userId, string userName);
        Task<bool> DeleteReviewDocumentAsync(long id, int userId, string userName);
        Task<DocumentProcessingItem?> GetItemAsync(long id);
        Task<(List<ProcessingAuditResponse> Items, int TotalCount)> GetAuditsAsync(DocumentProcessingQuery query);
    }

    public sealed class DocumentProcessingService : IDocumentProcessingService
    {
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".jpg", ".jpeg", ".png", ".tif", ".tiff", ".bmp"
        };
        private const long MaxFileSize = 100L * 1024 * 1024;
        private static readonly HashSet<string> ValidSources = new(StringComparer.OrdinalIgnoreCase) { "Upload", "Scan" };
        private static readonly HashSet<string> ValidDuplicateActions = new(StringComparer.OrdinalIgnoreCase) { "Skip", "Replace", "NewVersion" };
        private readonly HIMSDbContext _context;
        private readonly IDocumentUploadService _documents;

        public DocumentProcessingService(HIMSDbContext context, IDocumentUploadService documents)
        {
            _context = context;
            _documents = documents;
        }

        public async Task<bool> HasSchemaAsync()
        {
            var connection = _context.Database.GetDbConnection();
            var shouldClose = connection.State != System.Data.ConnectionState.Open;
            if (shouldClose) await connection.OpenAsync();
            try
            {
                await using var command = connection.CreateCommand();
                command.CommandText = @"SELECT CASE WHEN
                    OBJECT_ID('dbo.DocumentProcessingBatch', 'U') IS NOT NULL AND
                    OBJECT_ID('dbo.DocumentProcessingItem', 'U') IS NOT NULL AND
                    OBJECT_ID('dbo.DocumentSticker', 'U') IS NOT NULL
                    THEN 1 ELSE 0 END";
                return Convert.ToInt32(await command.ExecuteScalarAsync(), CultureInfo.InvariantCulture) == 1;
            }
            finally
            {
                if (shouldClose && connection.State == System.Data.ConnectionState.Open)
                    await connection.CloseAsync();
            }
        }

        public async Task<List<DocumentSticker>> CreateStickersAsync(
            List<BulkStickerSelection> selections, int userId, string userName)
        {
            if (selections == null || selections.Count == 0)
                throw new ArgumentException("At least one patient selection is required.");
            var created = new List<DocumentSticker>();
            var generatedAt = AppTime.Now;
            foreach (var selection in selections)
            {
                if (selection.PatientId <= 0 || selection.AdmissionId <= 0 || selection.CategoryIds.Count == 0)
                    throw new ArgumentException("A valid patient, visit and category selection is required.");

                var patient = await _context.Registrations.AsNoTracking()
                    .Where(item => item.RegId == selection.PatientId)
                    .Select(item => new
                    {
                        item.RegId, item.RegNo, item.FirstName, item.MiddleName, item.LastName
                    }).FirstOrDefaultAsync();
                var admission = await _context.Admissions.AsNoTracking()
                    .Where(item => item.AdmissionId == selection.AdmissionId && item.RegId == selection.PatientId)
                    .Select(item => new { item.Ipdno, item.Ipnumber }).FirstOrDefaultAsync();
                if (patient == null || admission == null)
                    throw new ArgumentException("The selected patient and visit do not match.");
                var visitNo = admission.Ipdno ?? admission.Ipnumber?.ToString(CultureInfo.InvariantCulture) ?? "";
                var categoryIds = selection.CategoryIds.Where(id => id > 0).Distinct().ToList();
                var categories = await _context.DocumentCategories.AsNoTracking()
                    .Where(item => categoryIds.Contains(item.Id) && item.IsActive && !item.IsDeleted)
                    .ToListAsync();
                if (categories.Count != categoryIds.Count)
                    throw new ArgumentException("One or more selected categories are invalid.");

                foreach (var category in categories)
                {
                    var trackingId = await NewTrackingIdAsync();
                    var sticker = new DocumentSticker
                    {
                        DocumentTrackingId = trackingId,
                        PatientId = patient.RegId,
                        PatientName = JoinName(patient.FirstName, patient.MiddleName, patient.LastName),
                        Uhid = patient.RegNo ?? "",
                        RegistrationNo = patient.RegNo ?? "",
                        AdmissionId = selection.AdmissionId,
                        VisitNo = visitNo,
                        CategoryId = category.Id,
                        Category = category.DocCategory,
                        Payload = JsonSerializer.Serialize(new
                        {
                            DocumentTrackingId = trackingId,
                            PatientId = patient.RegId,
                            UHID = patient.RegNo,
                            RegistrationNo = patient.RegNo,
                            VisitNo = visitNo,
                            CategoryId = category.Id,
                            Category = category.DocCategory,
                            GeneratedDate = generatedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                        }),
                        GeneratedById = userId,
                        GeneratedByName = userName,
                        GeneratedDate = generatedAt
                    };
                    created.Add(sticker);
                    _context.DocumentStickers.Add(sticker);
                    _context.DocumentAuditLogs.Add(new DocumentAuditLog
                    {
                        AdmissionId = selection.AdmissionId,
                        CategoryId = category.Id,
                        PatientId = patient.RegId,
                        RegistrationNo = patient.RegNo,
                        VisitNo = visitNo,
                        Action = "StickerGenerated",
                        Details = JsonSerializer.Serialize(new
                        {
                            BatchAction = "StickerGeneration",
                            TrackingId = trackingId,
                            Category = category.DocCategory,
                            Status = "Completed"
                        }),
                        ActionById = userId,
                        ActionByName = userName,
                        ActionDate = generatedAt
                    });
                }
            }
            await _context.SaveChangesAsync();
            return created;
        }

        public async Task<ProcessingBatchResponse> UploadBatchAsync(
            List<IFormFile> files, string source, string duplicateAction, int userId, string userName)
        {
            if (files == null || files.Count == 0) throw new ArgumentException("At least one file is required.");
            if (files.Count > 1000) throw new ArgumentException("A maximum of 1,000 files may be uploaded.");
            if (!ValidSources.Contains(source)) throw new ArgumentException("Source must be Upload or Scan.");
            if (!ValidDuplicateActions.Contains(duplicateAction)) throw new ArgumentException("DuplicateAction is invalid.");
            var startedAt = AppTime.Now;
            var stopwatch = Stopwatch.StartNew();
            var batch = new DocumentProcessingBatch
            {
                BatchNumber = $"BATCH-{startedAt:yyyyMMddHHmmss}-{RandomNumberGenerator.GetInt32(1000, 9999)}",
                UploadDate = startedAt,
                UploadedById = userId,
                UploadedByName = userName,
                Source = source,
                Status = "Processing",
                TotalFiles = files.Count,
                StartedAt = startedAt,
                DuplicateAction = duplicateAction
            };
            _context.DocumentProcessingBatches.Add(batch);
            await _context.SaveChangesAsync();
            var root = Path.Combine(DocumentStorageHelper.GetDocumentStorageRoot(), "Processing", batch.BatchNumber, "Review");
            Directory.CreateDirectory(root);
            try
            {
                foreach (var file in files)
                {
                    ValidateBulkFile(file);
                    var originalName = DocumentStorageHelper.ValidateOriginalFileName(Path.GetFileName(file.FileName));
                    var stagedPath = Path.Combine(root, $"{Guid.NewGuid():N}{Path.GetExtension(originalName).ToLowerInvariant()}");
                    string hash;
                    await using (var destination = new FileStream(stagedPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920,
                        FileOptions.Asynchronous | FileOptions.SequentialScan | FileOptions.WriteThrough))
                    {
                        await file.CopyToAsync(destination);
                    }
                    await using (var stream = File.OpenRead(stagedPath))
                    using (var sha = SHA256.Create())
                    {
                        hash = Convert.ToHexString(await sha.ComputeHashAsync(stream)).ToLowerInvariant();
                    }
                    var duplicate = await _context.DocumentProcessingItems.AsNoTracking()
                        .AnyAsync(item => item.FileHash == hash && item.DocumentId != null && item.Id > 0);
                    if (duplicate && duplicateAction.Equals("Skip", StringComparison.OrdinalIgnoreCase))
                    {
                        batch.Items.Add(new DocumentProcessingItem
                        {
                            FileName = originalName,
                            FileSize = file.Length,
                            FileHash = hash,
                            Status = "Completed",
                            Identification = "Manual",
                            ErrorMessage = "Duplicate skipped.",
                            ProcessingMilliseconds = 0,
                            PhysicalStoragePath = stagedPath
                        });
                        batch.Successful++;
                        continue;
                    }

                    batch.Items.Add(new DocumentProcessingItem
                    {
                        FileName = originalName,
                        FileSize = file.Length,
                        FileHash = hash,
                        Status = "ReviewRequired",
                        Identification = "Pending",
                        ErrorMessage = duplicate
                            ? "Duplicate detected; manual review is required for the selected duplicate policy."
                            : "Barcode/QR decoding and OCR workers are not configured for this deployment.",
                        PhysicalStoragePath = stagedPath,
                        ProcessingMilliseconds = 0
                    });
                    batch.Failed++;
                }
                batch.ProcessedFiles = batch.TotalFiles;
                batch.Progress = 100;
                batch.Status = batch.Failed > 0 && batch.Successful == 0 ? "ReviewRequired"
                    : batch.Failed > 0 ? "PartiallyCompleted" : "Completed";
                batch.CompletedAt = AppTime.Now;
                stopwatch.Stop();
                batch.ProcessingMilliseconds = stopwatch.ElapsedMilliseconds;
                _context.DocumentAuditLogs.Add(new DocumentAuditLog
                {
                    Action = "BatchUploaded",
                    FileName = batch.BatchNumber,
                    Details = JsonSerializer.Serialize(new
                    {
                        BatchNumber = batch.BatchNumber,
                        Source = batch.Source,
                        FileCount = batch.TotalFiles,
                        Status = batch.Status,
                        DuplicateAction = batch.DuplicateAction
                    }),
                    ActionById = userId,
                    ActionByName = userName,
                    ActionDate = AppTime.Now
                });
                await _context.SaveChangesAsync();
                return ToBatchResponse(batch, false);
            }
            catch (Exception ex)
            {
                batch.Status = "Failed";
                batch.CompletedAt = AppTime.Now;
                batch.ProcessingMilliseconds = stopwatch.ElapsedMilliseconds;
                batch.Failed = Math.Max(batch.Failed, batch.TotalFiles - batch.ProcessedFiles);
                await _context.SaveChangesAsync();
                throw new InvalidOperationException("The processing batch could not be stored. " + ex.Message, ex);
            }
        }

        public async Task<ProcessingBatchResponse?> GetBatchAsync(long id)
        {
            var batch = await _context.DocumentProcessingBatches.AsNoTracking()
                .Include(item => item.Items)
                .FirstOrDefaultAsync(item => item.Id == id);
            return batch == null ? null : ToBatchResponse(batch, true);
        }

        public async Task<(List<ProcessingBatchResponse> Items, int TotalCount)> GetBatchesAsync(DocumentProcessingQuery query)
        {
            NormalizeQuery(query);
            var source = _context.DocumentProcessingBatches.AsNoTracking();
            if (query.FromDate.HasValue) source = source.Where(item => item.UploadDate >= query.FromDate.Value);
            if (query.ToDate.HasValue) source = source.Where(item => item.UploadDate < query.ToDate.Value.AddDays(1));
            if (!string.IsNullOrWhiteSpace(query.BatchNumber)) source = source.Where(item => item.BatchNumber.Contains(query.BatchNumber));
            if (!string.IsNullOrWhiteSpace(query.UploadedBy)) source = source.Where(item => item.UploadedByName.Contains(query.UploadedBy));
            if (!string.IsNullOrWhiteSpace(query.Status)) source = source.Where(item => item.Status == query.Status);
            var total = await source.CountAsync();
            var items = await source.OrderByDescending(item => item.UploadDate).ThenByDescending(item => item.Id)
                .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync();
            return (items.Select(item => ToBatchResponse(item, false)).ToList(), total);
        }

        public async Task<(List<ReviewDocumentResponse> Items, int TotalCount)> GetReviewQueueAsync(DocumentProcessingQuery query)
        {
            NormalizeQuery(query);
            var source = _context.DocumentProcessingItems.AsNoTracking()
                .Include(item => item.Batch)
                .Where(item => item.Status == "ReviewRequired" || item.Status == "Failed");
            if (query.FromDate.HasValue) source = source.Where(item => item.Batch.UploadDate >= query.FromDate.Value);
            if (query.ToDate.HasValue) source = source.Where(item => item.Batch.UploadDate < query.ToDate.Value.AddDays(1));
            if (!string.IsNullOrWhiteSpace(query.BatchNumber)) source = source.Where(item => item.Batch.BatchNumber.Contains(query.BatchNumber));
            if (!string.IsNullOrWhiteSpace(query.Patient)) source = source.Where(item =>
                (item.PatientName ?? "").Contains(query.Patient) ||
                (item.RegistrationNo ?? "").Contains(query.Patient) ||
                (item.SuggestedPatientName ?? "").Contains(query.Patient) ||
                (item.SuggestedUhid ?? "").Contains(query.Patient));
            if (!string.IsNullOrWhiteSpace(query.Status)) source = source.Where(item => item.Status == query.Status);
            var total = await source.CountAsync();
            var items = await source.OrderByDescending(item => item.Id)
                .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync();
            return (items.Select(ToReviewResponse).ToList(), total);
        }

        public async Task<ReviewDocumentResponse?> ReassignAsync(
            long id, DocumentReassignmentRequest request, int userId, string userName)
        {
            var item = await _context.DocumentProcessingItems.Include(value => value.Batch)
                .FirstOrDefaultAsync(value => value.Id == id);
            if (item == null) return null;
            if (item.DocumentId.HasValue) throw new ArgumentException("This document has already been processed.");
            if (string.IsNullOrWhiteSpace(item.PhysicalStoragePath) || !File.Exists(item.PhysicalStoragePath))
                throw new InvalidOperationException("The uploaded source file is no longer available.");
            var selection = await ResolveSelectionAsync(request.PatientId, request.AdmissionId, request.CategoryId);
            await using var source = File.OpenRead(item.PhysicalStoragePath);
            var formFile = new FormFile(source, 0, source.Length, "document", item.FileName);
            var folder = DocumentStorageHelper.CreatePatientFolder(
                DocumentStorageHelper.GetDocumentStorageRoot(), selection.PatientId, selection.RegistrationNo, selection.VisitNo);
            var stored = await DocumentStorageHelper.SaveUniqueFileAsync(
                formFile, folder, AppTime.Now, selection.Category, selection.VisitNo);
            var document = new DocumentFile
            {
                AdmissionId = request.AdmissionId,
                PatientId = request.PatientId,
                RegistrationNo = selection.RegistrationNo,
                VisitNo = selection.VisitNo,
                DocCatId = request.CategoryId,
                OrgFileName = item.FileName,
                OriginalFileName = item.FileName,
                SavedFileName = stored.StoredFileName,
                PhysicalStoragePath = stored.PhysicalPath,
                FileKind = Path.GetExtension(item.FileName).TrimStart('.').ToLowerInvariant(),
                FileSize = stored.FileSize.ToString(CultureInfo.InvariantCulture),
                CreatedBy = userId,
                CreatedDate = AppTime.Now,
                DocumentType = selection.Category,
                UploadedBy = userName,
                UploadDateTime = AppTime.Now,
                FileExtension = stored.Extension,
                ScanUploadSource = item.Batch.Source,
                IsActive = true
            };
            await _documents.Add(new List<DocumentFile> { document }, userId, userName);
            item.DocumentId = document.Id;
            item.PatientId = request.PatientId;
            item.PatientName = selection.PatientName;
            item.RegistrationNo = selection.RegistrationNo;
            item.AdmissionId = request.AdmissionId;
            item.VisitNo = selection.VisitNo;
            item.CategoryId = request.CategoryId;
            item.Category = selection.Category;
            item.Status = "Completed";
            item.Identification = "Manual";
            item.ErrorMessage = null;
            AddClassificationAudit(item, "DocumentAssigned", userId, userName);
            UpdateBatchCounts(item.Batch);
            await _context.SaveChangesAsync();
            DeleteStagedFile(item.PhysicalStoragePath);
            return ToReviewResponse(item);
        }

        public async Task<ReviewDocumentResponse?> ReprocessAsync(long id, int userId, string userName)
        {
            var item = await _context.DocumentProcessingItems.Include(value => value.Batch)
                .FirstOrDefaultAsync(value => value.Id == id);
            if (item == null) return null;
            item.Status = "ReviewRequired";
            item.Identification = "Pending";
            item.ErrorMessage = "Queued for reprocessing. Barcode/OCR worker attachment is required.";
            AddClassificationAudit(item, "DocumentReprocessQueued", userId, userName);
            UpdateBatchCounts(item.Batch);
            await _context.SaveChangesAsync();
            return ToReviewResponse(item);
        }

        public async Task<bool> DeleteReviewDocumentAsync(long id, int userId, string userName)
        {
            var item = await _context.DocumentProcessingItems.Include(value => value.Batch)
                .FirstOrDefaultAsync(value => value.Id == id);
            if (item == null) return false;
            AddClassificationAudit(item, "DocumentProcessingDeleted", userId, userName);
            item.Status = "Failed";
            item.ErrorMessage = "Deleted from the review queue.";
            UpdateBatchCounts(item.Batch);
            await _context.SaveChangesAsync();
            DeleteStagedFile(item.PhysicalStoragePath);
            return true;
        }

        public Task<DocumentProcessingItem?> GetItemAsync(long id) =>
            _context.DocumentProcessingItems.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);

        public async Task<(List<ProcessingAuditResponse> Items, int TotalCount)> GetAuditsAsync(DocumentProcessingQuery query)
        {
            NormalizeQuery(query);
            var actions = new[]
            {
                "StickerGenerated", "BatchUploaded", "OCRProcessed", "DocumentAssigned",
                "DocumentReprocessQueued", "DocumentProcessingDeleted"
            };
            var source = _context.DocumentAuditLogs.AsNoTracking().Where(item => actions.Contains(item.Action));
            if (query.FromDate.HasValue) source = source.Where(item => item.ActionDate >= query.FromDate.Value);
            if (query.ToDate.HasValue) source = source.Where(item => item.ActionDate < query.ToDate.Value.AddDays(1));
            if (!string.IsNullOrWhiteSpace(query.User)) source = source.Where(item => (item.ActionByName ?? "").Contains(query.User));
            if (!string.IsNullOrWhiteSpace(query.BatchNumber)) source = source.Where(item => (item.FileName ?? "").Contains(query.BatchNumber));
            if (!string.IsNullOrWhiteSpace(query.Patient))
                source = source.Where(item => (item.RegistrationNo ?? "").Contains(query.Patient));
            var total = await source.CountAsync();
            var items = await source.OrderByDescending(item => item.ActionDate).ThenByDescending(item => item.Id)
                .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync();
            return (items.Select(item => ToAuditResponse(item)).ToList(), total);
        }

        private async Task<string> NewTrackingIdAsync()
        {
            string trackingId;
            do
            {
                trackingId = $"DOC{AppTime.Now:yyyyMMdd}{RandomNumberGenerator.GetInt32(100000, 999999)}";
            } while (await _context.DocumentStickers.AnyAsync(item => item.DocumentTrackingId == trackingId));
            return trackingId;
        }

        private async Task<(long PatientId, string PatientName, string RegistrationNo, string VisitNo, string Category)> ResolveSelectionAsync(
            long patientId, long admissionId, long categoryId)
        {
            var validation = await _documents.GetRegistrationsByPatientId(patientId);
            var admission = validation.FirstOrDefault(item => item.AdmissionId == admissionId);
            var registration = await _context.Registrations.AsNoTracking()
                .Where(item => item.RegId == patientId)
                .Select(item => new { item.RegNo, item.FirstName, item.MiddleName, item.LastName })
                .FirstOrDefaultAsync();
            var category = await _context.DocumentCategories.AsNoTracking()
                .Where(item => item.Id == categoryId && item.IsActive && !item.IsDeleted)
                .Select(item => item.DocCategory).FirstOrDefaultAsync();
            if (admission == null || registration == null || category == null)
                throw new ArgumentException("The patient, admission or category selection is invalid.");
            var visitNo = admission.Ipdno ?? admission.Ipnumber?.ToString(CultureInfo.InvariantCulture) ?? "";
            var validationError = await _documents.ValidateUploadSelection(
                admissionId, patientId, registration.RegNo ?? "", visitNo, categoryId);
            if (!string.IsNullOrWhiteSpace(validationError))
                throw new ArgumentException(validationError);
            return (patientId, JoinName(registration.FirstName, registration.MiddleName, registration.LastName),
                registration.RegNo ?? "", visitNo, category);
        }

        private static void ValidateBulkFile(IFormFile file)
        {
            if (file.Length <= 0) throw new ArgumentException($"{file.FileName}: the file is empty.");
            if (file.Length > MaxFileSize) throw new ArgumentException($"{file.FileName}: the file exceeds 100 MiB.");
            var extension = Path.GetExtension(file.FileName);
            if (!AllowedExtensions.Contains(extension))
                throw new ArgumentException($"{file.FileName}: unsupported document type.");
        }

        private void AddClassificationAudit(DocumentProcessingItem item, string action, int userId, string userName)
        {
            _context.DocumentAuditLogs.Add(new DocumentAuditLog
            {
                DocumentId = item.DocumentId,
                AdmissionId = item.AdmissionId,
                CategoryId = item.CategoryId,
                PatientId = item.PatientId,
                RegistrationNo = item.RegistrationNo,
                VisitNo = item.VisitNo,
                Action = action,
                FileName = item.FileName,
                Details = JsonSerializer.Serialize(new
                {
                    BatchNumber = item.Batch.BatchNumber,
                    TrackingId = item.DocumentTrackingId,
                    Category = item.Category,
                    Status = item.Status,
                    Error = item.ErrorMessage
                }),
                ActionById = userId,
                ActionByName = userName,
                ActionDate = AppTime.Now
            });
        }

        private static void UpdateBatchCounts(DocumentProcessingBatch batch)
        {
            batch.Successful = batch.Items.Count(item => item.Status == "Completed");
            batch.Failed = batch.Items.Count(item => item.Status is "Failed" or "ReviewRequired");
            batch.ProcessedFiles = batch.Items.Count(item => item.Status is "Completed" or "Failed" or "ReviewRequired");
            batch.Progress = batch.TotalFiles == 0 ? 0 : batch.ProcessedFiles * 100 / batch.TotalFiles;
            batch.Status = batch.Failed > 0 ? (batch.Successful > 0 ? "PartiallyCompleted" : "ReviewRequired") : "Completed";
        }

        private static ProcessingBatchResponse ToBatchResponse(DocumentProcessingBatch batch, bool includeItems)
        {
            var items = batch.Items?.ToList() ?? new List<DocumentProcessingItem>();
            return new ProcessingBatchResponse
            {
                Id = batch.Id, BatchNumber = batch.BatchNumber, UploadDate = batch.UploadDate,
                UploadedById = batch.UploadedById, UploadedByName = batch.UploadedByName,
                Source = batch.Source, Status = batch.Status, Progress = batch.Progress,
                TotalFiles = batch.TotalFiles, ProcessedFiles = batch.ProcessedFiles,
                Successful = batch.Successful, Failed = batch.Failed,
                StartedAt = batch.StartedAt, CompletedAt = batch.CompletedAt,
                ProcessingMilliseconds = batch.ProcessingMilliseconds, DuplicateAction = batch.DuplicateAction,
                Summary = includeItems ? ToSummary(batch, items) : null,
                Documents = includeItems ? items.Select(ToItemResponse).ToList() : null
            };
        }

        private static ProcessingSummaryResponse ToSummary(
            DocumentProcessingBatch batch, List<DocumentProcessingItem> items)
        {
            var completed = items.Count(item => item.Status == "Completed");
            var review = items.Count(item => item.Status == "ReviewRequired");
            return new ProcessingSummaryResponse
            {
                TotalFiles = batch.TotalFiles,
                SuccessfullyProcessed = completed,
                AutoClassified = items.Count(item => item.Status == "Completed" && item.Identification is "Barcode" or "QR"),
                OcrProcessed = items.Count(item => item.Identification == "Ocr"),
                Failed = items.Count(item => item.Status == "Failed"),
                ManualReviewRequired = review,
                DuplicateDocuments = items.Count(item => (item.ErrorMessage ?? "").Contains("Duplicate", StringComparison.OrdinalIgnoreCase)),
                InvalidBarcode = items.Count(item => (item.ErrorMessage ?? "").Contains("barcode", StringComparison.OrdinalIgnoreCase)),
                PatientsProcessed = items.Where(item => item.PatientId.HasValue).Select(item => item.PatientId).Distinct().Count(),
                BarcodeSuccessRate = items.Count == 0 ? 0 : Math.Round(
                    100m * items.Count(item => item.Identification is "Barcode" or "QR") / items.Count, 2),
                OcrSuccessRate = items.Count == 0 ? 0 : Math.Round(
                    100m * items.Count(item => item.Identification == "Ocr") / items.Count, 2),
                FailurePercentage = batch.TotalFiles == 0 ? 0 : Math.Round(100m * items.Count(item => item.Status == "Failed") / batch.TotalFiles, 2),
                AverageProcessingMilliseconds = items.Count == 0 ? 0 : (long)items.Average(item => item.ProcessingMilliseconds ?? 0),
                TotalProcessingMilliseconds = batch.ProcessingMilliseconds ?? 0,
                CategorySummary = items.Where(item => item.CategoryId.HasValue && !string.IsNullOrWhiteSpace(item.Category))
                    .GroupBy(item => item.Category!).Select(group => new ProcessingCategorySummary { Category = group.Key, Count = group.Count() }).ToList(),
                PatientSummary = items.Where(item => item.PatientId.HasValue)
                    .GroupBy(item => item.PatientId!.Value).Select(group => new ProcessingPatientSummary
                    {
                        PatientId = group.Key,
                        PatientName = group.Select(item => item.PatientName).FirstOrDefault() ?? "",
                        Uhid = group.Select(item => item.RegistrationNo).FirstOrDefault() ?? "",
                        Count = group.Count()
                    }).ToList()
            };
        }

        private static ProcessingItemResponse ToItemResponse(DocumentProcessingItem item) => new()
        {
            Id = item.Id, FileName = item.FileName, FileSize = item.FileSize, Status = item.Status,
            Identification = item.Identification, DocumentTrackingId = item.DocumentTrackingId,
            BarcodeValue = item.BarcodeValue, Confidence = item.Confidence, PatientId = item.PatientId,
            PatientName = item.PatientName, RegistrationNo = item.RegistrationNo, VisitNo = item.VisitNo,
            CategoryId = item.CategoryId, Category = item.Category, ErrorMessage = item.ErrorMessage,
            ProcessingMilliseconds = item.ProcessingMilliseconds
        };

        private static ReviewDocumentResponse ToReviewResponse(DocumentProcessingItem item)
        {
            var mapped = ToItemResponse(item);
            return new ReviewDocumentResponse
            {
                Id = mapped.Id, FileName = mapped.FileName, FileSize = mapped.FileSize, Status = mapped.Status,
                Identification = mapped.Identification, DocumentTrackingId = mapped.DocumentTrackingId,
                BarcodeValue = mapped.BarcodeValue, Confidence = mapped.Confidence, PatientId = mapped.PatientId,
                PatientName = mapped.PatientName, RegistrationNo = mapped.RegistrationNo, VisitNo = mapped.VisitNo,
                CategoryId = mapped.CategoryId, Category = mapped.Category, ErrorMessage = mapped.ErrorMessage,
                ProcessingMilliseconds = mapped.ProcessingMilliseconds, BatchId = item.BatchId,
                BatchNumber = item.Batch.BatchNumber, UploadDate = item.Batch.UploadDate,
                UploadedByName = item.Batch.UploadedByName,
                PreviewUrl = $"/api/v1/DocumentProcessing/documents/{item.Id}/preview",
                OcrText = item.OcrText, SuggestedPatientId = item.SuggestedPatientId,
                SuggestedPatientName = item.SuggestedPatientName, SuggestedUhid = item.SuggestedUhid
            };
        }

        private static ProcessingAuditResponse ToAuditResponse(DocumentAuditLog item)
        {
            string? batch = null, tracking = null, patient = null, category = null, source = null, status = null;
            if (!string.IsNullOrWhiteSpace(item.Details))
            {
                try
                {
                    using var json = JsonDocument.Parse(item.Details);
                    var root = json.RootElement;
                    batch = Text(root, "BatchNumber");
                    tracking = Text(root, "TrackingId");
                    category = Text(root, "Category");
                    source = Text(root, "Source");
                    status = Text(root, "Status");
                    patient = Text(root, "Patient");
                }
                catch (JsonException) { }
            }
            return new ProcessingAuditResponse
            {
                Id = item.Id, Action = item.Action, ActivityType = "DocumentProcessing",
                BatchNumber = batch, TrackingId = tracking, PatientName = patient ?? item.RegistrationNo,
                Category = category, FileName = item.FileName, Status = status ?? "Completed",
                UserId = item.ActionById, UserName = item.ActionByName ?? "",
                Timestamp = item.ActionDate, Details = item.Details, Source = source
            };
        }

        private static string? Text(JsonElement element, string name) =>
            element.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null
                ? value.ToString() : null;

        private static string JoinName(string? first, string? middle, string? last) =>
            string.Join(" ", new[] { first, middle, last }.Where(value => !string.IsNullOrWhiteSpace(value)));

        private static void DeleteStagedFile(string? path)
        {
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path)) File.Delete(path);
        }

        private static void NormalizeQuery(DocumentProcessingQuery query)
        {
            query.Page = Math.Max(1, query.Page);
            query.PageSize = Math.Clamp(query.PageSize, 1, 100);
        }
    }
}
