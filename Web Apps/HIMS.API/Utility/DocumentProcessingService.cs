using HIMS.API.Models.DocumentManagement;
using HIMS.API.Hubs;
using HIMS.API.Infrastructure;
using HIMS.Core.Domain.Common;
using HIMS.Core.Infrastructure;
using HIMS.Data.Models;
using HIMS.Services.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using PDFtoImage;
using System.Collections.Concurrent;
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
        Task<(List<DocumentSticker> Items, int TotalCount)> GetStickersAsync(string? search, int page, int pageSize);
        Task<List<DocumentSticker>> ReprintStickersAsync(List<string> trackingIds, int userId, string userName);
        Task<ProcessingBatchResponse> UploadBatchAsync(
            List<IFormFile> files, string source, string duplicateAction,
            int userId, string userName, string processingLevel = "Moderate",
            string identificationMode = "StickerOnly", string? aiProfile = null,
            List<string>? languages = null, CancellationToken cancellationToken = default);
        Task ProcessBatchAsync(long batchId, int userId, string userName);
        Task ResumePendingBatchesAsync();
        Task<ProcessingBatchResponse?> GetBatchAsync(long id);
        Task<(List<ProcessingBatchResponse> Items, int TotalCount)> GetBatchesAsync(DocumentProcessingQuery query);
        Task<(List<ReviewDocumentResponse> Items, int TotalCount)> GetReviewQueueAsync(DocumentProcessingQuery query);
        Task<ReviewDocumentResponse?> ReassignAsync(long id, DocumentReassignmentRequest request, int userId, string userName);
        Task<ReviewDocumentResponse?> ReprocessAsync(
            long id, int userId, string userName, string? processingLevel = null);
        Task<ReviewDocumentResponse?> ReplaceAsync(long id, IFormFile file, int userId, string userName);
        Task<ReviewDocumentResponse?> MergeAsync(long id, long targetId, int userId, string userName);
        Task<bool> DeleteReviewDocumentAsync(long id, int userId, string userName);
        Task<DocumentProcessingItem?> GetItemAsync(long id);
        Task<(List<ProcessingAuditResponse> Items, int TotalCount)> GetAuditsAsync(DocumentProcessingQuery query);
        Task<ProcessingDashboardResponse> GetDashboardAsync(DocumentProcessingQuery? query = null);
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
        private static readonly ConcurrentDictionary<long, byte> ActiveBatches = new();
        // Batches are processed one at a time so large uploads never compete for CPU and PDF rendering.
        private static readonly SemaphoreSlim BatchGate = new(1, 1);
        private readonly SemaphoreSlim _progressPersistenceGate = new(1, 1);

        private readonly HIMSDbContext _context;
        private readonly IDocumentUploadService _documents;
        private readonly IDocumentRecognitionService _recognition;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DocumentProcessingService> _logger;
        private readonly IHubContext<DocumentProcessingHub> _progressHub;
        private readonly DocumentIntelligenceConfigurationState _intelligenceConfiguration;

        public DocumentProcessingService(
            HIMSDbContext context,
            IDocumentUploadService documents,
            IDocumentRecognitionService recognition,
            IServiceScopeFactory scopeFactory,
            ILogger<DocumentProcessingService> logger,
            IHubContext<DocumentProcessingHub> progressHub,
            DocumentIntelligenceConfigurationState intelligenceConfiguration)
        {
            _context = context;
            _documents = documents;
            _recognition = recognition;
            _scopeFactory = scopeFactory;
            _logger = logger;
            _progressHub = progressHub;
            _intelligenceConfiguration = intelligenceConfiguration;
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
                    OBJECT_ID('dbo.DocumentSticker', 'U') IS NOT NULL AND
                    COL_LENGTH('dbo.DocumentProcessingBatch', 'IdentificationMode') IS NOT NULL AND
                    COL_LENGTH('dbo.DocumentProcessingBatch', 'AiProfile') IS NOT NULL AND
                    COL_LENGTH('dbo.DocumentProcessingBatch', 'LanguagesJson') IS NOT NULL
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
                    var patientName = JoinName(patient.FirstName, patient.MiddleName, patient.LastName);
                    var sticker = new DocumentSticker
                    {
                        DocumentTrackingId = trackingId,
                        PatientId = patient.RegId,
                        PatientName = patientName,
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
                    _context.DocumentAuditLogs.Add(StickerAudit(sticker, "StickerGenerated", userId, userName));
                }
            }
            await _context.SaveChangesAsync();
            return created;
        }

        public async Task<(List<DocumentSticker> Items, int TotalCount)> GetStickersAsync(
            string? search, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);
            var source = _context.DocumentStickers.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                source = source.Where(item =>
                    item.DocumentTrackingId.Contains(term) || item.PatientName.Contains(term) ||
                    item.Uhid.Contains(term) || item.RegistrationNo.Contains(term) ||
                    item.VisitNo.Contains(term) || item.Category.Contains(term));
            }
            var total = await source.CountAsync();
            var items = await source.OrderByDescending(item => item.Id)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, total);
        }

        public async Task<List<DocumentSticker>> ReprintStickersAsync(
            List<string> trackingIds, int userId, string userName)
        {
            var ids = (trackingIds ?? new List<string>())
                .Where(id => !string.IsNullOrWhiteSpace(id)).Select(id => id.Trim().ToUpperInvariant())
                .Distinct().ToList();
            if (ids.Count == 0) throw new ArgumentException("At least one sticker is required for reprint.");
            if (ids.Count > 500) throw new ArgumentException("A maximum of 500 stickers may be reprinted at once.");
            var stickers = await _context.DocumentStickers.AsNoTracking()
                .Where(item => ids.Contains(item.DocumentTrackingId)).ToListAsync();
            if (stickers.Count != ids.Count)
                throw new ArgumentException("One or more stickers could not be found.");
            foreach (var sticker in stickers)
                _context.DocumentAuditLogs.Add(StickerAudit(sticker, "StickerReprinted", userId, userName));
            await _context.SaveChangesAsync();
            return stickers.OrderBy(item => ids.IndexOf(item.DocumentTrackingId)).ToList();
        }

        public async Task<ProcessingBatchResponse> UploadBatchAsync(
            List<IFormFile> files, string source, string duplicateAction,
            int userId, string userName, string processingLevel = "Moderate",
            string identificationMode = "StickerOnly", string? aiProfile = null,
            List<string>? languages = null, CancellationToken cancellationToken = default)
        {
            if (files == null || files.Count == 0) throw new ArgumentException("At least one file is required.");
            if (files.Count > 1000) throw new ArgumentException("A maximum of 1,000 files may be uploaded.");
            if (!ValidSources.Contains(source)) throw new ArgumentException("Source must be Upload or Scan.");
            if (!ValidDuplicateActions.Contains(duplicateAction)) throw new ArgumentException("DuplicateAction is invalid.");
            var level = NormalizeLevel(processingLevel);
            var startedAt = AppTime.Now;
            var normalizedMode = NormalizeIdentificationMode(identificationMode);
            if (normalizedMode == "AiSuggest" &&
                (!_intelligenceConfiguration.Available ||
                 HIMS.Data.AiModelSettings.Read(_context, _intelligenceConfiguration.Options.DefaultEnabled).Documents.Mode == "disabled" ||
                 _intelligenceConfiguration.Options.ProcessingMode.Equals(
                     "Off", StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException(
                    "AiSuggest is unavailable until document intelligence is configured and enabled.");
            var normalizedLanguages = NormalizeLanguages(languages);
            var normalizedProfile = NormalizeAiProfile(aiProfile, normalizedMode);
            foreach (var file in files) ValidateBulkFile(file);

            var batch = new DocumentProcessingBatch
            {
                BatchNumber = $"BATCH-{startedAt:yyyyMMddHHmmss}-{RandomNumberGenerator.GetInt32(1000, 9999)}",
                UploadDate = startedAt,
                UploadedById = userId,
                UploadedByName = userName,
                Source = source,
                Status = "Queued",
                TotalFiles = files.Count,
                StartedAt = startedAt,
                DuplicateAction = duplicateAction,
                ProcessingLevel = level.ToString(),
                IdentificationMode = normalizedMode,
                AiProfile = normalizedProfile,
                LanguagesJson = JsonSerializer.Serialize(normalizedLanguages),
                CurrentStage = "Queued for processing"
            };
            var root = Path.Combine(DocumentStorageHelper.GetDocumentStorageRoot(), "Processing", batch.BatchNumber, "Review");
            Directory.CreateDirectory(root);
            try
            {
                foreach (var file in files)
                {
                    var originalName = DocumentStorageHelper.ValidateOriginalFileName(Path.GetFileName(file.FileName));
                    var stagedPath = Path.Combine(root, $"{Guid.NewGuid():N}{Path.GetExtension(originalName).ToLowerInvariant()}");
                    string hash;
                    using (var sha = SHA256.Create())
                    {
                        await using var destination = new FileStream(stagedPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920,
                            FileOptions.Asynchronous | FileOptions.SequentialScan);
                        await using var cryptoStream = new CryptoStream(destination, sha, CryptoStreamMode.Write);
                        await file.CopyToAsync(cryptoStream);
                        await cryptoStream.FlushFinalBlockAsync();
                        hash = Convert.ToHexString(sha.Hash!).ToLowerInvariant();
                    }
                    batch.Items.Add(new DocumentProcessingItem
                    {
                        Batch = batch,
                        FileName = originalName,
                        FileSize = file.Length,
                        FileHash = hash,
                        Status = "Queued",
                        Identification = "Pending",
                        PhysicalStoragePath = stagedPath,
                        ProcessingLevel = level.ToString(),
                        ProcessingMilliseconds = 0
                    });
                    batch.TotalPages += CountDocumentPages(stagedPath);
                }
                _context.DocumentProcessingBatches.Add(batch);
                _context.DocumentAuditLogs.Add(new DocumentAuditLog
                {
                    Action = "BatchUploaded",
                    FileName = batch.BatchNumber,
                    Details = JsonSerializer.Serialize(new
                    {
                        BatchNumber = batch.BatchNumber,
                        Source = batch.Source,
                        TotalFiles = batch.TotalFiles,
                        TotalPages = batch.TotalPages,
                        ProcessingLevel = batch.ProcessingLevel,
                        Status = "Queued",
                        DuplicateAction = batch.DuplicateAction,
                        IdentificationMode = batch.IdentificationMode,
                        AiProfile = batch.AiProfile,
                        Languages = normalizedLanguages
                    }),
                    ActionById = userId,
                    ActionByName = userName,
                    ActionDate = startedAt
                });
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                if (batch.Id == 0 && Directory.Exists(root)) Directory.Delete(Path.GetDirectoryName(root)!, true);
                throw;
            }
            StartBackgroundProcessing(batch.Id, userId, userName);
            return ToBatchResponse(batch, false);
        }

        public async Task ResumePendingBatchesAsync()
        {
            if (!await HasSchemaAsync()) return;
            var pending = await _context.DocumentProcessingBatches.AsNoTracking()
                .Where(batch => batch.Status == "Queued" || batch.Status == "Processing")
                .Select(batch => new { batch.Id, batch.UploadedById, batch.UploadedByName })
                .ToListAsync();
            foreach (var batch in pending)
                StartBackgroundProcessing(batch.Id, batch.UploadedById, batch.UploadedByName);
        }

        private void StartBackgroundProcessing(long batchId, int userId, string userName)
        {
            if (!ActiveBatches.TryAdd(batchId, 0)) return;
            _ = Task.Run(async () =>
            {
                await BatchGate.WaitAsync();
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<IDocumentProcessingService>();
                    await service.ProcessBatchAsync(batchId, userId, userName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Document batch {BatchId} processing failed.", batchId);
                }
                finally
                {
                    BatchGate.Release();
                    ActiveBatches.TryRemove(batchId, out _);
                }
            });
        }

        public async Task ProcessBatchAsync(long batchId, int userId, string userName)
        {
            var batch = await _context.DocumentProcessingBatches
                .Include(value => value.DocumentProcessingItems)
                .FirstOrDefaultAsync(value => value.Id == batchId);
            if (batch == null || batch.Status is not ("Queued" or "Processing")) return;

            var queued = batch.DocumentProcessingItems.Where(item => item.Status == "Queued").OrderBy(item => item.Id).ToList();
            batch.Status = "Processing";
            batch.CurrentStage = "Validating Files";
            batch.ProcessedFiles = Math.Max(0, batch.TotalFiles - queued.Count);
            await _context.SaveChangesAsync();
            await PublishProgressAsync(batch, null, null, null, "Validating Files", "Processing");
            var root = Path.Combine(DocumentStorageHelper.GetDocumentStorageRoot(), "Processing", batch.BatchNumber, "Review");
            Directory.CreateDirectory(root);

            ImageGroup? group = null;
            try
            {
                foreach (var item in queued)
                {
                    try
                    {
                        batch.CurrentFileId = item.Id;
                        batch.CurrentFileName = item.FileName;
                        batch.CurrentPage = null;
                        batch.CurrentStage = "Reading PDF / Image";
                        await PublishProgressAsync(batch, item, null, null, "Reading PDF / Image", "Processing");
                        group = await ProcessQueuedItemAsync(batch, item, group, root, userId, userName);
                        await PublishProgressAsync(
                            batch,
                            item,
                            item.SourcePageEnd,
                            item.SourcePageEnd,
                            item.Status == "Completed"
                                ? "Document Classified and Saved"
                                : item.Status == "Duplicate"
                                    ? "Duplicate Skipped"
                                    : "Manual Review Required",
                            item.Status);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Document {FileName} in batch {BatchNumber} failed.", item.FileName, batch.BatchNumber);
                        item.Status = "Failed";
                        item.ErrorMessage = $"The file could not be processed: {ex.Message}";
                        await PublishProgressAsync(
                            batch, item, item.SourcePageEnd, item.SourcePageEnd,
                            "Processing Failed", "Failed");
                    }
                    batch.ProcessedFiles++;
                    batch.ProcessedPages = batch.Items
                        .Where(value => value.Status is "Completed" or "Failed" or "ReviewRequired" or "Duplicate")
                        .Sum(PageCount);
                    batch.Progress = Math.Min(99, batch.ProcessedFiles * 100 / Math.Max(1, batch.TotalFiles));
                    RefreshCounts(batch);
                    await _context.SaveChangesAsync();
                }
                await FlushImageGroupAsync(batch, group, root, userId, userName);
                await PublishProgressAsync(batch, null, null, null, "Processing Completed", "Completed");
                await _context.SaveChangesAsync();
                SuggestNeighbourMatches(batch);
                await QueueIdentificationJobsAsync(batch, userId, userName);
                await _context.SaveChangesAsync();
                batch.ProcessedFiles = batch.TotalFiles;
                batch.Progress = 100;
                RefreshCounts(batch);
                batch.Status = DetermineBatchStatus(batch);
                batch.CurrentStage = "Processing Completed";
                batch.CurrentFileId = null;
                batch.CurrentFileName = null;
                batch.CurrentPage = null;
                batch.CompletedAt = AppTime.Now;
                batch.ProcessingMilliseconds = (long)(batch.CompletedAt.Value - (batch.StartedAt ?? batch.UploadDate)).TotalMilliseconds;
                var summary = ToSummary(batch, ActiveItems(batch));
                _context.DocumentAuditLogs.Add(new DocumentAuditLog
                {
                    Action = "BatchProcessed",
                    FileName = batch.BatchNumber,
                    Details = JsonSerializer.Serialize(new
                    {
                        BatchNumber = batch.BatchNumber,
                        Source = batch.Source,
                        TotalFiles = summary.TotalFiles,
                        TotalPages = summary.TotalPages,
                        ProcessingLevel = batch.ProcessingLevel,
                        Documents = summary.DocumentsCreated,
                        Status = batch.Status,
                        ProcessingMs = batch.ProcessingMilliseconds
                    }),
                    ActionById = userId,
                    ActionByName = userName,
                    ActionDate = AppTime.Now
                });
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Document batch {BatchNumber} could not be finalised.", batch.BatchNumber);
                batch.Status = "Failed";
                batch.CompletedAt = AppTime.Now;
                await _context.SaveChangesAsync();
                throw;
            }
        }

        private async Task<ImageGroup?> ProcessQueuedItemAsync(
            DocumentProcessingBatch batch, DocumentProcessingItem item, ImageGroup? group,
            string root, int userId, string userName)
        {
            var path = item.PhysicalStoragePath;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                item.Status = "Failed";
                item.ErrorMessage = "The uploaded source file is unavailable.";
                return group;
            }

            var duplicate = !string.IsNullOrEmpty(item.FileHash) && await _context.DocumentProcessingItems.AsNoTracking()
                .AnyAsync(value => value.FileHash == item.FileHash && value.DocumentId != null && value.Id != item.Id);
            if (duplicate && batch.DuplicateAction.Equals("Skip", StringComparison.OrdinalIgnoreCase))
            {
                item.Status = "Duplicate";
                item.Identification = "Manual";
                item.ErrorMessage = "Duplicate skipped.";
                item.PhysicalStoragePath = null;
                DeleteStagedFile(path);
                AddClassificationAudit(item, "DocumentDuplicateSkipped", userId, userName);
                return group;
            }
            if (duplicate) item.ErrorMessage = "Duplicate detected; the selected duplicate policy was applied.";

            if (Path.GetExtension(path).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                await FlushImageGroupAsync(batch, group, root, userId, userName);
                await ProcessPdfAsync(batch, item, root, userId, userName);
                return null;
            }

            var stopwatch = Stopwatch.StartNew();
            var level = NormalizeLevel(batch.ProcessingLevel);
            var recognition = await _recognition.RecognizeAsync(
                path, level, progress => PublishProgressAsync(
                    batch, item, progress.PageNumber, progress.TotalPages,
                    "Detecting QR / Barcode", "Processing"));
            item.ProcessingMilliseconds = stopwatch.ElapsedMilliseconds;
            if (recognition.Identification != "Pending")
            {
                await FlushImageGroupAsync(batch, group, root, userId, userName);
                return new ImageGroup(item, recognition);
            }
            // Consecutive image files are one ordered document only for an explicit scanner
            // batch. Independently uploaded images must not be merged with each other.
            if (group != null && batch.Source.Equals("Scan", StringComparison.OrdinalIgnoreCase) &&
                !IsUnreadableFile(recognition.ErrorMessage))
            {
                group.Members.Add(item);
                return group;
            }
            item.SourcePageStart = 1;
            item.SourcePageEnd = 1;
            await ProcessRecognitionAsync(item, recognition, batch.Source, userId, userName);
            return group;
        }

        // Consecutive images without their own sticker belong to the preceding sticker image.
        private async Task FlushImageGroupAsync(
            DocumentProcessingBatch batch, ImageGroup? group, string root, int userId, string userName)
        {
            if (group == null) return;
            var head = group.Members[0];
            if (group.Members.Count == 1)
            {
                head.SourcePageStart = 1;
                head.SourcePageEnd = 1;
                await ProcessRecognitionAsync(head, group.Recognition, batch.Source, userId, userName);
                return;
            }
            var oldHeadPath = head.PhysicalStoragePath!;
            try
            {
                var mergedPath = Path.Combine(root, $"{Guid.NewGuid():N}_group.pdf");
                DocumentRecognitionService.MergeToPdf(group.Members.Select(member => member.PhysicalStoragePath!), mergedPath);
                head.FileName = Path.GetFileNameWithoutExtension(head.FileName) + "_group.pdf";
                head.PhysicalStoragePath = mergedPath;
                head.FileSize = new FileInfo(mergedPath).Length;
                head.FileHash = await ComputeFileHashAsync(mergedPath);
                head.SourcePageStart = 1;
                head.SourcePageEnd = group.Members.Count;
                foreach (var member in group.Members.Skip(1))
                {
                    DeleteStagedFile(member.PhysicalStoragePath);
                    batch.Items.Remove(member);
                    _context.DocumentProcessingItems.Remove(member);
                }
                DeleteStagedFile(oldHeadPath);
            }
            catch (Exception ex)
            {
                foreach (var member in group.Members)
                {
                    member.Status = "Failed";
                    member.ErrorMessage = $"The scanned pages could not be combined: {ex.Message}";
                }
                return;
            }
            await ProcessRecognitionAsync(head, group.Recognition, batch.Source, userId, userName);
        }

        private async Task<List<DocumentProcessingItem>> ProcessPdfAsync(
            DocumentProcessingBatch batch, DocumentProcessingItem item, string root, int userId, string userName)
        {
            var stagedPath = item.PhysicalStoragePath!;
            var stopwatch = Stopwatch.StartNew();
            var level = NormalizeLevel(batch.ProcessingLevel);
            var recognition = await _recognition.RecognizeAsync(
                stagedPath, level, progress => PublishProgressAsync(
                    batch, item, progress.PageNumber, progress.TotalPages,
                    progress.PreprocessingMethod == "original"
                        ? "Detecting QR / Barcode"
                        : "Applying Advanced Detection",
                    "Processing"));
            stopwatch.Stop();
            var segments = recognition.Segments ?? Array.Empty<DocumentRecognitionSegment>();
            if (segments.Count <= 1)
            {
                item.ProcessingMilliseconds = stopwatch.ElapsedMilliseconds;
                if (segments.Count == 1 && !item.SourcePageStart.HasValue)
                {
                    item.SourcePageStart = 1;
                    item.SourcePageEnd = recognition.PageCount;
                }
                await ProcessRecognitionAsync(item, recognition, batch.Source, userId, userName);
                return new List<DocumentProcessingItem> { item };
            }

            var originalName = item.FileName;
            var created = new List<DocumentProcessingItem>();
            for (var index = 0; index < segments.Count; index++)
            {
                var segment = segments[index];
                var segmentPath = DocumentRecognitionService.SplitPdfSegment(
                    stagedPath, segment.StartPage, segment.EndPage,
                    Path.Combine(root, $"{Guid.NewGuid():N}_{index + 1:D2}.pdf"));
                var segmentItem = new DocumentProcessingItem
                {
                    Batch = batch,
                    FileName = $"{Path.GetFileNameWithoutExtension(originalName)}_part{index + 1:D2}.pdf",
                    FileSize = new FileInfo(segmentPath).Length,
                    FileHash = await ComputeFileHashAsync(segmentPath),
                    Status = "ReviewRequired",
                    Identification = segment.Identification,
                    ProcessingLevel = batch.ProcessingLevel,
                    PhysicalStoragePath = segmentPath,
                    ProcessingMilliseconds = stopwatch.ElapsedMilliseconds / segments.Count,
                    SourcePageStart = segment.StartPage,
                    SourcePageEnd = segment.EndPage
                };
                batch.Items.Add(segmentItem);
                await ProcessRecognitionAsync(
                    segmentItem,
                    new DocumentRecognitionResult(
                        segment.Identification, segment.BarcodeValue, segment.Confidence, segment.ErrorMessage,
                        null, segment.EndPage - segment.StartPage + 1, segment.Detection),
                    batch.Source, userId, userName);
                created.Add(segmentItem);
            }
            batch.Items.Remove(item);
            _context.DocumentProcessingItems.Remove(item);
            DeleteStagedFile(stagedPath);
            return created;
        }

        public async Task<ProcessingBatchResponse?> GetBatchAsync(long id)
        {
            var batch = await _context.DocumentProcessingBatches.AsNoTracking()
                .Include(item => item.DocumentProcessingItems)
                .FirstOrDefaultAsync(item => item.Id == id);
            if (batch == null) return null;
            // Resume work that was interrupted by an application restart.
            if (batch.Status is "Queued" or "Processing")
                StartBackgroundProcessing(batch.Id, batch.UploadedById, batch.UploadedByName);
            return ToBatchResponse(batch, true);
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
            if (!string.IsNullOrWhiteSpace(query.Source)) source = source.Where(item => item.Source == query.Source);
            if (!string.IsNullOrWhiteSpace(query.ProcessingLevel))
                source = source.Where(item => item.ProcessingLevel == query.ProcessingLevel);
            if (!string.IsNullOrWhiteSpace(query.Patient))
                source = source.Where(item => item.DocumentProcessingItems.Any(document =>
                    (document.PatientName ?? "").Contains(query.Patient) ||
                    (document.RegistrationNo ?? "").Contains(query.Patient)));
            if (!string.IsNullOrWhiteSpace(query.Category))
                source = source.Where(item => item.DocumentProcessingItems.Any(document =>
                    (document.Category ?? "").Contains(query.Category)));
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
                (item.SuggestedUhid ?? "").Contains(query.Patient) ||
                (item.DocumentTrackingId ?? "").Contains(query.Patient));
            if (!string.IsNullOrWhiteSpace(query.Status)) source = source.Where(item => item.Status == query.Status);
            if (!string.IsNullOrWhiteSpace(query.ProcessingLevel))
                source = source.Where(item => item.ProcessingLevel == query.ProcessingLevel);
            var candidates = await source.OrderByDescending(item => item.Id).ToListAsync();
            if (!string.IsNullOrWhiteSpace(query.FailureType))
                candidates = candidates.Where(item =>
                    string.Equals(FailureType(item), query.FailureType, StringComparison.OrdinalIgnoreCase)).ToList();
            var total = candidates.Count;
            var items = candidates
                .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToList();
            return (items.Select(ToReviewResponse).ToList(), total);
        }

        public async Task<ReviewDocumentResponse?> ReassignAsync(
            long id, DocumentReassignmentRequest request, int userId, string userName)
        {
            var item = await _context.DocumentProcessingItems.Include(value => value.Batch)
                .ThenInclude(value => value.DocumentProcessingItems)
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
            var previousPatient = item.PatientName;
            var previousCategory = item.Category;
            var stagedPath = item.PhysicalStoragePath;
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
            item.PhysicalStoragePath = stored.PhysicalPath;
            AddClassificationAudit(item, "DocumentAssigned", userId, userName,
                new { PreviousPatient = previousPatient, PreviousCategory = previousCategory });
            UpdateBatchCounts(item.Batch);
            await _context.SaveChangesAsync();
            DeleteStagedFile(stagedPath);
            return ToReviewResponse(item);
        }

        public async Task<ReviewDocumentResponse?> ReprocessAsync(
            long id, int userId, string userName, string? processingLevel = null)
        {
            var item = await LoadReviewItemAsync(id);
            if (item == null) return null;
            if (item.DocumentId.HasValue) throw new ArgumentException("This document has already been processed.");
            var previousLevel = NormalizeLevel(item.ProcessingLevel);
            var retryLevel = NormalizeLevel(
                processingLevel ?? HigherLevel(previousLevel).ToString());
            item.ProcessingLevel = retryLevel.ToString();
            var result = await RecognizeAgainAsync(item, userId, userName);
            AddClassificationAudit(result, "DocumentReprocessQueued", userId, userName, new
            {
                OriginalProcessingLevel = previousLevel.ToString(),
                RetryProcessingLevel = retryLevel.ToString()
            });
            UpdateBatchCounts(item.Batch);
            await _context.SaveChangesAsync();
            return ToReviewResponse(result);
        }

        public async Task<ReviewDocumentResponse?> ReplaceAsync(long id, IFormFile file, int userId, string userName)
        {
            var item = await LoadReviewItemAsync(id);
            if (item == null) return null;
            if (item.DocumentId.HasValue) throw new ArgumentException("A processed document cannot be replaced.");
            if (file == null) throw new ArgumentException("A replacement file is required.");
            ValidateBulkFile(file);
            var originalName = DocumentStorageHelper.ValidateOriginalFileName(Path.GetFileName(file.FileName));
            var root = Path.Combine(DocumentStorageHelper.GetDocumentStorageRoot(), "Processing", item.Batch.BatchNumber, "Review");
            Directory.CreateDirectory(root);
            var newPath = Path.Combine(root, $"{Guid.NewGuid():N}{Path.GetExtension(originalName).ToLowerInvariant()}");
            await using (var destination = new FileStream(newPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                await file.CopyToAsync(destination);
            var previousPath = item.PhysicalStoragePath;
            item.FileName = originalName;
            item.FileSize = file.Length;
            item.FileHash = await ComputeFileHashAsync(newPath);
            item.PhysicalStoragePath = newPath;
            item.SourcePageStart = null;
            item.SourcePageEnd = null;
            DeleteStagedFile(previousPath);
            AddClassificationAudit(item, "DocumentReplaced", userId, userName);
            var replaced = await RecognizeAgainAsync(item, userId, userName, resetPages: true);
            UpdateBatchCounts(item.Batch);
            await _context.SaveChangesAsync();
            return ToReviewResponse(replaced);
        }

        public async Task<ReviewDocumentResponse?> MergeAsync(long id, long targetId, int userId, string userName)
        {
            if (id == targetId) throw new ArgumentException("A document cannot be merged into itself.");
            var source = await LoadReviewItemAsync(id);
            var target = await LoadReviewItemAsync(targetId);
            if (source == null || target == null) return null;
            if (source.DocumentId.HasValue || target.DocumentId.HasValue)
                throw new ArgumentException("Only documents awaiting review can be merged.");
            if (!StagedFileExists(source) || !StagedFileExists(target))
                throw new InvalidOperationException("One of the documents is no longer available.");

            var sourcePath = source.PhysicalStoragePath!;
            var targetPath = target.PhysicalStoragePath!;
            var mergedPath = Path.Combine(Path.GetDirectoryName(targetPath)!, $"{Guid.NewGuid():N}_merged.pdf");
            DocumentRecognitionService.MergeToPdf(new[] { targetPath, sourcePath }, mergedPath);
            var pages = PageCount(target) + PageCount(source);
            var mergedFrom = source.FileName;
            target.FileName = Path.GetFileNameWithoutExtension(target.FileName) + "_merged.pdf";
            target.PhysicalStoragePath = mergedPath;
            target.FileSize = new FileInfo(mergedPath).Length;
            target.FileHash = await ComputeFileHashAsync(mergedPath);
            target.SourcePageStart = 1;
            target.SourcePageEnd = pages;
            AddClassificationAudit(source, "DocumentMerged", userId, userName, new { MergedInto = target.Id });
            source.Status = "Deleted";
            source.ErrorMessage = $"Merged into document {target.Id}.";
            source.PhysicalStoragePath = null;
            DeleteStagedFile(sourcePath);
            DeleteStagedFile(targetPath);
            AddClassificationAudit(target, "DocumentMerged", userId, userName, new { MergedFrom = mergedFrom });
            var merged = await RecognizeAgainAsync(target, userId, userName);
            UpdateBatchCounts(source.Batch);
            if (target.BatchId != source.BatchId) UpdateBatchCounts(target.Batch);
            await _context.SaveChangesAsync();
            return ToReviewResponse(merged);
        }

        public async Task<bool> DeleteReviewDocumentAsync(long id, int userId, string userName)
        {
            var item = await LoadReviewItemAsync(id);
            if (item == null) return false;
            if (item.DocumentId.HasValue || item.Status == "Completed")
                throw new ArgumentException("A completed document cannot be deleted from the review queue.");
            var stagedPath = item.PhysicalStoragePath;
            AddClassificationAudit(item, "DocumentProcessingDeleted", userId, userName);
            item.Status = "Deleted";
            item.ErrorMessage = "Deleted from the review queue.";
            item.PhysicalStoragePath = null;
            UpdateBatchCounts(item.Batch);
            await _context.SaveChangesAsync();
            DeleteStagedFile(stagedPath);
            return true;
        }

        public Task<DocumentProcessingItem?> GetItemAsync(long id) =>
            _context.DocumentProcessingItems.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);

        public async Task<(List<ProcessingAuditResponse> Items, int TotalCount)> GetAuditsAsync(DocumentProcessingQuery query)
        {
            NormalizeQuery(query);
            var actions = new[]
            {
                "StickerGenerated", "StickerReprinted", "BatchUploaded", "BatchProcessed", "DocumentAssigned",
                "DocumentClassified", "DocumentReviewRequired", "DocumentDuplicateSkipped",
                "DocumentReprocessQueued", "DocumentReprocessFailed", "DocumentReplaced", "DocumentMerged",
                "DocumentProcessingDeleted"
            };
            var source = _context.DocumentAuditLogs.AsNoTracking().Where(item => actions.Contains(item.Action));
            if (query.FromDate.HasValue) source = source.Where(item => item.ActionDate >= query.FromDate.Value);
            if (query.ToDate.HasValue) source = source.Where(item => item.ActionDate < query.ToDate.Value.AddDays(1));
            if (!string.IsNullOrWhiteSpace(query.User)) source = source.Where(item => (item.ActionByName ?? "").Contains(query.User));
            if (!string.IsNullOrWhiteSpace(query.Action))
                source = source.Where(item => item.Action == query.Action);
            if (!string.IsNullOrWhiteSpace(query.BatchNumber))
                source = source.Where(item => (item.FileName ?? "").Contains(query.BatchNumber) ||
                    (item.Details ?? "").Contains(query.BatchNumber));
            if (!string.IsNullOrWhiteSpace(query.TrackingId))
                source = source.Where(item => (item.Details ?? "").Contains(query.TrackingId));
            if (!string.IsNullOrWhiteSpace(query.Patient))
                source = source.Where(item => (item.RegistrationNo ?? "").Contains(query.Patient) ||
                    (item.Details ?? "").Contains(query.Patient));
            if (!string.IsNullOrWhiteSpace(query.Category))
                source = source.Where(item => (item.Details ?? "").Contains(query.Category));
            if (!string.IsNullOrWhiteSpace(query.Status))
                source = source.Where(item => (item.Details ?? "").Contains(query.Status));
            if (!string.IsNullOrWhiteSpace(query.Source))
                source = source.Where(item => (item.Details ?? "").Contains(query.Source));
            if (!string.IsNullOrWhiteSpace(query.ProcessingLevel))
                source = source.Where(item => (item.Details ?? "").Contains(query.ProcessingLevel));
            var total = await source.CountAsync();
            var items = await source.OrderByDescending(item => item.ActionDate).ThenByDescending(item => item.Id)
                .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync();
            return (items.Select(item => ToAuditResponse(item)).ToList(), total);
        }

        public async Task<ProcessingDashboardResponse> GetDashboardAsync(
            DocumentProcessingQuery? query = null)
        {
            query ??= new DocumentProcessingQuery();
            var today = AppTime.Now.Date;
            var tomorrow = today.AddDays(1);
            var from = query.FromDate ?? today;
            var toExclusive = (query.ToDate ?? today).AddDays(1);
            var batches = _context.DocumentProcessingBatches.AsNoTracking()
                .Where(item => item.UploadDate >= from && item.UploadDate < toExclusive);
            if (!string.IsNullOrWhiteSpace(query.Source)) batches = batches.Where(item => item.Source == query.Source);
            if (!string.IsNullOrWhiteSpace(query.ProcessingLevel))
                batches = batches.Where(item => item.ProcessingLevel == query.ProcessingLevel);
            if (!string.IsNullOrWhiteSpace(query.Status)) batches = batches.Where(item => item.Status == query.Status);
            var batchIds = batches.Select(item => item.Id);
            var scopedItems = _context.DocumentProcessingItems.AsNoTracking()
                .Where(item => batchIds.Contains(item.BatchId));
            var totals = await scopedItems
                .Where(item => item.Status != "Deleted")
                .GroupBy(item => 1)
                .Select(group => new
                {
                    Completed = group.Count(item => item.Status == "Completed"),
                    Review = group.Count(item => item.Status == "ReviewRequired"),
                    Failed = group.Count(item => item.Status == "Failed"),
                    Qr = group.Count(item => item.Identification == "Qr"),
                    Barcode = group.Count(item => item.Identification == "Barcode"),
                    Duplicate = group.Count(item => item.Status == "Duplicate"),
                    Pages = group.Sum(item => item.SourcePageEnd.HasValue && item.SourcePageStart.HasValue
                        ? item.SourcePageEnd.Value - item.SourcePageStart.Value + 1
                        : 1),
                    Patients = group.Where(item => item.PatientId.HasValue)
                        .Select(item => item.PatientId!.Value).Distinct().Count(),
                    ProcessingMs = group.Sum(item => item.ProcessingMilliseconds ?? 0),
                    AutoClassified = group.Count(item => item.Status == "Completed" &&
                        item.Identification != "Manual")
                }).FirstOrDefaultAsync();
            var todaysUploads = await batches
                .CountAsync(item => item.UploadDate >= today && item.UploadDate < tomorrow);
            var todaysDocuments = await scopedItems
                .CountAsync(item => item.Status == "Completed" && item.Batch.UploadDate >= today && item.Batch.UploadDate < tomorrow);
            var stickersToday = await _context.DocumentStickers.AsNoTracking()
                .CountAsync(item => item.GeneratedDate >= from && item.GeneratedDate < toExclusive);
            var pendingItems = await scopedItems
                .Where(item => item.Status == "ReviewRequired" || item.Status == "Failed")
                .OrderByDescending(item => item.Id).Take(5000)
                .Select(item => new DocumentProcessingItem
                {
                    FileName = item.FileName, Status = item.Status, ErrorMessage = item.ErrorMessage,
                    DocumentTrackingId = item.DocumentTrackingId
                }).ToListAsync();
            var categoryDistribution = await scopedItems
                .Where(item => item.Status == "Completed" && !string.IsNullOrWhiteSpace(item.Category))
                .GroupBy(item => item.Category!)
                .Select(group => new ProcessingCategorySummary
                {
                    Category = group.Key,
                    Count = group.Count()
                }).OrderByDescending(item => item.Count).ToListAsync();
            var trend = await batches
                .OrderBy(item => item.UploadDate)
                .Select(item => new
                {
                    item.UploadDate, item.TotalFiles, item.Successful, item.Failed, item.Status
                }).ToListAsync();
            var trendPoints = trend.GroupBy(item => item.UploadDate.Date)
                .Select(group => new DashboardTrendPoint
                {
                    Date = group.Key,
                    Uploaded = group.Sum(item => item.TotalFiles),
                    Completed = group.Sum(item => item.Successful),
                    Failed = group.Where(item => item.Status == "Failed").Sum(item => item.Failed),
                    ReviewRequired = group.Where(item =>
                        item.Status == "ReviewRequired" || item.Status == "PartiallyCompleted")
                        .Sum(item => item.Failed)
                }).OrderBy(item => item.Date).ToList();
            var statusDistribution = await batches.GroupBy(item => item.Status)
                .Select(group => new ProcessingCategorySummary
                {
                    Category = group.Key,
                    Count = group.Count()
                }).OrderByDescending(item => item.Count).ToListAsync();
            var detectionPerformance = await scopedItems
                .Where(item => !string.IsNullOrWhiteSpace(item.ProcessingLevel))
                .GroupBy(item => item.ProcessingLevel)
                .Select(group => new DetectionLevelPerformance
                {
                    ProcessingLevel = group.Key,
                    TotalAttempts = group.Count(),
                    SuccessfulDocuments = group.Count(item => item.Status == "Completed"),
                    FailedDetections = group.Count(item => item.Status == "ReviewRequired" || item.Status == "Failed"),
                    AverageProcessingTimeMs = group.Average(item => (decimal)(item.ProcessingMilliseconds ?? 0))
                }).OrderBy(item => item.ProcessingLevel).ToListAsync();
            var patientFiles = await scopedItems
                .Where(item => item.PatientId.HasValue && item.Status != "Deleted")
                .Select(item => new
                {
                    item.Id,
                    PatientId = item.PatientId!.Value,
                    item.PatientName,
                    item.RegistrationNo,
                    item.FileName,
                    item.DocumentTrackingId,
                    item.Category,
                    item.SourcePageStart,
                    item.SourcePageEnd,
                    item.Status,
                    item.ErrorMessage,
                    item.ProcessingMilliseconds,
                    item.Batch.UploadDate
                }).OrderByDescending(item => item.UploadDate).ToListAsync();
            var patientSummary = patientFiles.GroupBy(item => item.PatientId)
                .Select(group => new DashboardPatientSummary
                {
                    PatientId = group.Key,
                    PatientName = group.Select(item => item.PatientName).FirstOrDefault() ?? "Unknown",
                    Uhid = group.Select(item => item.RegistrationNo).FirstOrDefault() ?? "",
                    Uploaded = group.Count(),
                    Successful = group.Count(item => item.Status == "Completed"),
                    Failed = group.Count(item => item.Status == "Failed"),
                    ReviewRequired = group.Count(item => item.Status == "ReviewRequired"),
                    ProcessingMilliseconds = group.Sum(item => item.ProcessingMilliseconds ?? 0),
                    Files = group.Select(item => new DashboardPatientFile
                    {
                        Id = item.Id,
                        FileName = item.FileName,
                        TrackingId = item.DocumentTrackingId,
                        Category = item.Category,
                        SourcePageStart = item.SourcePageStart,
                        SourcePageEnd = item.SourcePageEnd,
                        Status = item.Status,
                        ErrorMessage = item.ErrorMessage,
                        UploadDate = item.UploadDate
                    }).ToList()
                }).OrderByDescending(item => item.Uploaded)
                .ThenBy(item => item.PatientName).ToList();
            var recentBatches = await batches.OrderByDescending(item => item.UploadDate)
                .Take(8).ToListAsync();
            var processed = (totals?.Completed ?? 0) + (totals?.Review ?? 0) + (totals?.Failed ?? 0);
            var uploadedFiles = await batches.SumAsync(item => (int?)item.TotalFiles) ?? 0;
            var totalBatches = await batches.CountAsync();
            var activeBatches = await batches.CountAsync(item => item.Status == "Queued" || item.Status == "Processing");
            return new ProcessingDashboardResponse
            {
                TodaysUploads = todaysUploads,
                TodaysDocuments = todaysDocuments,
                StickersGeneratedToday = stickersToday,
                TotalUploadedFiles = uploadedFiles,
                TotalPagesProcessed = totals?.Pages ?? 0,
                DocumentsCreated = totals?.Completed ?? 0,
                DocumentsAutoClassified = totals?.AutoClassified ?? 0,
                DuplicateDocuments = totals?.Duplicate ?? 0,
                PatientsIdentified = totals?.Patients ?? 0,
                ReprocessedDocuments = await _context.DocumentAuditLogs.AsNoTracking()
                    .CountAsync(item => item.Action == "DocumentReprocessQueued" &&
                        item.ActionDate >= from && item.ActionDate < toExclusive),
                ActiveBatches = activeBatches,
                AverageProcessingTimeMs = processed == 0 ? 0 :
                    Math.Round((decimal)(totals?.ProcessingMs ?? 0) / processed, 2),
                AveragePagesPerDocument = processed == 0 ? 0 :
                    Math.Round((decimal)(totals?.Pages ?? 0) / processed, 2),
                FailedDocuments = totals?.Failed ?? 0,
                PendingReview = (totals?.Review ?? 0) + (totals?.Failed ?? 0),
                TotalDocumentsProcessed = totals?.Completed ?? 0,
                TotalQrDetected = totals?.Qr ?? 0,
                TotalBarcodeDetected = totals?.Barcode ?? 0,
                SuccessRate = processed == 0 ? 0 : Math.Round(100m * (totals?.Completed ?? 0) / processed, 2),
                FailureRate = processed == 0 ? 0 : Math.Round(100m * ((totals?.Review ?? 0) + (totals?.Failed ?? 0)) / processed, 2),
                FailureReasons = pendingItems.GroupBy(FailureType)
                    .Select(group => new ProcessingCategorySummary { Category = group.Key ?? "Manual Review", Count = group.Count() })
                    .OrderByDescending(group => group.Count).ToList(),
                CategoryDistribution = categoryDistribution,
                PatientSummary = patientSummary,
                Trend = trendPoints,
                StatusDistribution = statusDistribution,
                DetectionPerformance = detectionPerformance,
                RecentBatches = recentBatches.Select(item => ToBatchResponse(item, false)).ToList()
            };
        }

        private Task<DocumentProcessingItem?> LoadReviewItemAsync(long id) =>
            _context.DocumentProcessingItems
                .Include(value => value.Batch)
                .ThenInclude(value => value.DocumentProcessingItems)
                .FirstOrDefaultAsync(value => value.Id == id);

        private static bool StagedFileExists(DocumentProcessingItem item) =>
            !string.IsNullOrWhiteSpace(item.PhysicalStoragePath) && File.Exists(item.PhysicalStoragePath);

        private async Task<DocumentProcessingItem> RecognizeAgainAsync(
            DocumentProcessingItem item, int userId, string userName, bool resetPages = false)
        {
            if (!StagedFileExists(item))
            {
                item.Status = "Failed";
                item.ErrorMessage = "The uploaded source file is unavailable for reprocessing.";
                AddClassificationAudit(item, "DocumentReprocessFailed", userId, userName);
                return item;
            }
            var stagedPath = item.PhysicalStoragePath!;
            // A PDF holding several stickers is split again, exactly as on first upload.
            if (Path.GetExtension(stagedPath).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                if (resetPages)
                {
                    item.SourcePageStart = null;
                    item.SourcePageEnd = null;
                }
                var parts = await ProcessPdfAsync(item.Batch, item, Path.GetDirectoryName(stagedPath)!, userId, userName);
                return parts[0];
            }
            var stopwatch = Stopwatch.StartNew();
            var level = NormalizeLevel(item.ProcessingLevel);
            var result = await _recognition.RecognizeAsync(
                stagedPath, level, progress => PublishProgressAsync(
                    item.Batch, item, progress.PageNumber, progress.TotalPages,
                    "Retrying QR / Barcode Detection", "Processing"));
            item.ProcessingMilliseconds = stopwatch.ElapsedMilliseconds;
            if (resetPages)
            {
                item.SourcePageStart = 1;
                item.SourcePageEnd = result.PageCount;
            }
            await ProcessRecognitionAsync(item, result, item.Batch.Source, userId, userName);
            return item;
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

        private async Task StoreProcessedDocumentAsync(
            DocumentProcessingItem item,
            DocumentSticker sticker,
            string source,
            int userId,
            string userName)
        {
            if (string.IsNullOrWhiteSpace(item.PhysicalStoragePath) || !File.Exists(item.PhysicalStoragePath))
                throw new InvalidOperationException("The uploaded source file is unavailable.");
            var stagedPath = item.PhysicalStoragePath;
            var folder = DocumentStorageHelper.CreatePatientFolder(
                DocumentStorageHelper.GetDocumentStorageRoot(),
                sticker.PatientId,
                sticker.RegistrationNo,
                sticker.VisitNo);
            await using var stream = File.OpenRead(item.PhysicalStoragePath);
            var formFile = new FormFile(stream, 0, stream.Length, "document", item.FileName);
            var stored = await DocumentStorageHelper.SaveUniqueFileAsync(
                formFile, folder, AppTime.Now, sticker.Category, sticker.VisitNo);
            await stream.DisposeAsync();
            var document = new DocumentFile
            {
                AdmissionId = sticker.AdmissionId,
                PatientId = sticker.PatientId,
                RegistrationNo = sticker.RegistrationNo,
                VisitNo = sticker.VisitNo,
                DocCatId = sticker.CategoryId,
                OrgFileName = item.FileName,
                OriginalFileName = item.FileName,
                SavedFileName = stored.StoredFileName,
                PhysicalStoragePath = stored.PhysicalPath,
                FileKind = Path.GetExtension(item.FileName).TrimStart('.').ToLowerInvariant(),
                FileSize = stored.FileSize.ToString(CultureInfo.InvariantCulture),
                CreatedBy = userId,
                CreatedDate = AppTime.Now,
                DocumentType = sticker.Category,
                UploadedBy = userName,
                UploadDateTime = AppTime.Now,
                FileExtension = stored.Extension,
                ScanUploadSource = source,
                IsActive = true
            };
            await _documents.Add(new List<DocumentFile> { document }, userId, userName);
            item.DocumentId = document.Id;
            item.PatientId = sticker.PatientId;
            item.PatientName = sticker.PatientName;
            item.RegistrationNo = sticker.RegistrationNo;
            item.AdmissionId = sticker.AdmissionId;
            item.VisitNo = sticker.VisitNo;
            item.CategoryId = sticker.CategoryId;
            item.Category = sticker.Category;
            item.Status = "Completed";
            item.ErrorMessage = null;
            item.PhysicalStoragePath = stored.PhysicalPath;
            DeleteStagedFile(stagedPath);
        }

        // Classification is driven solely by the decoded sticker; page text is never interpreted.
        private async Task ProcessRecognitionAsync(
            DocumentProcessingItem item,
            DocumentRecognitionResult recognition,
            string source,
            int userId,
            string userName)
        {
            item.Identification = recognition.Identification;
            item.BarcodeValue = recognition.BarcodeValue;
            item.Confidence = recognition.Confidence;
            item.DetectionRotationAngle = recognition.Detection?.AppliedRotationAngle;
            item.DetectionPreprocessingMethod = recognition.Detection?.PreprocessingMethod;
            item.DetectionAttempts = recognition.Detection?.DetectionAttempts;
            // OcrText is reserved for actual OCR output and is never populated by sticker detection.
            item.OcrText = null;
            item.DocumentTrackingId = recognition.Identification == "Pending"
                ? null
                : DocumentRecognitionService.ExtractTrackingId(recognition.BarcodeValue);
            if (string.IsNullOrWhiteSpace(item.DocumentTrackingId))
            {
                item.Status = "ReviewRequired";
                item.ErrorMessage = recognition.ErrorMessage
                    ?? "No QR code or barcode sticker was found on this document.";
                AddClassificationAudit(item, "DocumentReviewRequired", userId, userName);
                return;
            }
            var sticker = await _context.DocumentStickers.AsNoTracking()
                .FirstOrDefaultAsync(value => value.DocumentTrackingId == item.DocumentTrackingId);
            if (sticker == null)
            {
                item.Status = "ReviewRequired";
                item.ErrorMessage = $"Tracking ID {item.DocumentTrackingId} was not found.";
                AddClassificationAudit(item, "DocumentReviewRequired", userId, userName);
                return;
            }
            var trackedDuplicate = _context.DocumentProcessingItems.Local.Any(value =>
                value.Id != item.Id &&
                value.Status == "Completed" &&
                string.Equals(value.DocumentTrackingId, item.DocumentTrackingId, StringComparison.OrdinalIgnoreCase));
            var persistedDuplicate = !trackedDuplicate && await _context.DocumentProcessingItems.AsNoTracking()
                .AnyAsync(value =>
                    value.Id != item.Id &&
                    value.Status == "Completed" &&
                    value.DocumentTrackingId == item.DocumentTrackingId);
            if (trackedDuplicate || persistedDuplicate)
            {
                if (item.Batch.DuplicateAction.Equals("Skip", StringComparison.OrdinalIgnoreCase))
                {
                    item.Status = "Duplicate";
                    item.Identification = "Manual";
                    item.ErrorMessage =
                        $"Tracking ID {item.DocumentTrackingId} was already used by a completed document; duplicate skipped.";
                    var path = item.PhysicalStoragePath;
                    item.PhysicalStoragePath = null;
                    DeleteStagedFile(path);
                    AddClassificationAudit(item, "DocumentDuplicateSkipped", userId, userName);
                    return;
                }
                if (item.Batch.DuplicateAction.Equals("Replace", StringComparison.OrdinalIgnoreCase))
                {
                    item.Status = "ReviewRequired";
                    item.ErrorMessage =
                        $"Tracking ID {item.DocumentTrackingId} is already in use. Review is required before replacing the existing document.";
                    AddClassificationAudit(item, "DocumentReviewRequired", userId, userName);
                    return;
                }
            }
            item.PatientId = sticker.PatientId;
            item.PatientName = sticker.PatientName;
            item.RegistrationNo = sticker.RegistrationNo;
            item.AdmissionId = sticker.AdmissionId;
            item.VisitNo = sticker.VisitNo;
            item.CategoryId = sticker.CategoryId;
            item.Category = sticker.Category;
            await PublishProgressAsync(
                item.Batch, item, item.SourcePageEnd, item.SourcePageEnd, "Patient Identified", "Processing");
            await PublishProgressAsync(
                item.Batch, item, item.SourcePageEnd, item.SourcePageEnd, "Saving Document", "Processing");
            await StoreProcessedDocumentAsync(item, sticker, source, userId, userName);
            AddClassificationAudit(item, "DocumentClassified", userId, userName);
        }

        private static async Task<string> ComputeFileHashAsync(string path)
        {
            await using var stream = File.OpenRead(path);
            using var sha = SHA256.Create();
            return Convert.ToHexString(await sha.ComputeHashAsync(stream)).ToLowerInvariant();
        }

        private static DocumentRecognitionLevel NormalizeLevel(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return DocumentRecognitionLevel.Moderate;
            return Enum.TryParse<DocumentRecognitionLevel>(value, true, out var level) &&
                   Enum.IsDefined(level)
                ? level
                : throw new ArgumentException("ProcessingLevel must be Fast, Moderate or Complex.");
        }

        private static DocumentRecognitionLevel HigherLevel(DocumentRecognitionLevel level) =>
            level == DocumentRecognitionLevel.Fast
                ? DocumentRecognitionLevel.Moderate
                : DocumentRecognitionLevel.Complex;

        private static string NormalizeIdentificationMode(string? value)
        {
            if (string.IsNullOrWhiteSpace(value) ||
                value.Equals("StickerOnly", StringComparison.OrdinalIgnoreCase))
                return "StickerOnly";
            if (value.Equals("AiSuggest", StringComparison.OrdinalIgnoreCase))
                return "AiSuggest";
            throw new ArgumentException("IdentificationMode must be StickerOnly or AiSuggest.");
        }

        private List<string> NormalizeLanguages(IEnumerable<string>? values)
        {
            var languages = (values ?? Array.Empty<string>())
                .SelectMany(value => (value ?? string.Empty)
                    .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                .Select(value => value.Trim().ToLowerInvariant())
                .Where(value => value.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (languages.Count == 0)
                languages = _intelligenceConfiguration.Options.SupportedLanguages
                    .Select(value => value.Trim().ToLowerInvariant()).ToList();
            var supported = _intelligenceConfiguration.Options.SupportedLanguages;
            var unsupported = languages.Where(value =>
                !supported.Contains(value, StringComparer.OrdinalIgnoreCase)).ToList();
            if (unsupported.Count > 0)
                throw new ArgumentException(
                    $"Unsupported language(s): {string.Join(", ", unsupported)}.");
            return languages;
        }

        private string? NormalizeAiProfile(string? value, string mode)
        {
            if (mode == "StickerOnly")
                return null;
            var profile = value?.Trim();
            if (string.IsNullOrWhiteSpace(profile) || profile.Equals("AutoDetect", StringComparison.OrdinalIgnoreCase))
                return "AutoDetect";
            var configured = _intelligenceConfiguration.Options.IdentityProfiles
                .Any(item => item.Name.Equals(profile, StringComparison.OrdinalIgnoreCase));
            if (!configured)
                throw new ArgumentException("AiProfile is not supported.");
            return _intelligenceConfiguration.Options.IdentityProfiles
                .First(item => item.Name.Equals(profile, StringComparison.OrdinalIgnoreCase)).Name;
        }

        private static List<string> DeserializeLanguages(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return new List<string>();
            try
            {
                return JsonSerializer.Deserialize<List<string>>(value) ?? new List<string>();
            }
            catch (JsonException)
            {
                return new List<string>();
            }
        }

        private async Task QueueIdentificationJobsAsync(
            DocumentProcessingBatch batch, int userId, string userName)
        {
            if (!batch.IdentificationMode.Equals("AiSuggest", StringComparison.OrdinalIgnoreCase))
                return;

            var choice = HIMS.Data.AiModelSettings.Read(
                _context, _intelligenceConfiguration.Options.DefaultEnabled, batch.UploadDate).Documents;
            if (choice.Mode == "disabled") return;
            var candidates = batch.Items.Where(item =>
                DocumentAiWorkflowRules.ShouldQueueIdentitySuggestion(batch, item))
                .ToList();
            foreach (var item in candidates)
            {
                if (item.Id <= 0 || _context.DocumentAiJobs.Local.Any(job =>
                    job.ProcessingItemId == item.Id) ||
                    await _context.DocumentAiJobs.AnyAsync(job =>
                        job.ProcessingItemId == item.Id))
                    continue;
                var now = AppTime.Now;
                _context.DocumentAiJobs.Add(new DocumentAiJob
                {
                    DocumentId = item.DocumentId,
                    ProcessingItemId = item.Id,
                    JobType = "IdentitySuggestion",
                    QueueName = _intelligenceConfiguration.Options.Worker.QueueName,
                    Status = "Queued",
                    Stage = "Pending",
                    Priority = _intelligenceConfiguration.Options.Limits.QueuePriority,
                    Attempts = 0,
                    ConfigurationVersion = (choice.Mode == "online" ? "online:" : "") + _intelligenceConfiguration.Options.ConfigurationVersion,
                    IdempotencyKey = $"identity-suggestion:{batch.Id}:{item.Id}",
                    AiProfile = batch.AiProfile ?? "AutoDetect",
                    LanguagesJson = batch.LanguagesJson,
                    RequestedDate = now,
                    RequestedById = userId,
                    RequestedByName = userName,
                    NextAttemptDate = now,
                    ReviewState = "Pending",
                    RowVersion = Array.Empty<byte>()
                });
            }
        }

        private static int CountDocumentPages(string path)
        {
            if (!Path.GetExtension(path).Equals(".pdf", StringComparison.OrdinalIgnoreCase)) return 1;
            try
            {
                return Math.Max(1, Conversion.GetPageCount(File.ReadAllBytes(path), null));
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidOperationException || ex is ArgumentException)
            {
                return 1;
            }
        }

        private async Task PublishProgressAsync(
            DocumentProcessingBatch batch,
            DocumentProcessingItem? item,
            int? pageNumber,
            int? filePageCount,
            string stage,
            string status)
        {
            lock (batch)
            {
                batch.EventSequence++;
                batch.CurrentFileId = item?.Id;
                batch.CurrentFileName = item?.FileName ?? batch.CurrentFileName;
                batch.CurrentPage = pageNumber;
                batch.CurrentStage = stage;
            }

            var pageWork = pageNumber.HasValue && filePageCount.HasValue
                ? Math.Min(pageNumber.Value, filePageCount.Value)
                : 0;
            var completedPages = Math.Min(batch.TotalPages, batch.ProcessedPages + pageWork);
            if (status == "Processing" && batch.TotalPages > 0)
                batch.Progress = Math.Clamp(completedPages * 100 / batch.TotalPages, 0, 99);

            var update = new ProcessingProgressResponse
            {
                BatchId = batch.Id,
                BatchNumber = batch.BatchNumber,
                Sequence = batch.EventSequence,
                FileId = item?.Id,
                FileName = item?.FileName ?? batch.CurrentFileName,
                PageNumber = pageNumber,
                TotalPages = batch.TotalPages,
                ProcessedPages = completedPages,
                ProcessingLevel = item?.ProcessingLevel ?? batch.ProcessingLevel,
                Stage = stage,
                Status = status,
                ProgressPercentage = batch.Progress,
                FileProgressPercentage = filePageCount.GetValueOrDefault() <= 0
                    ? null
                    : Math.Clamp(pageWork * 100 / filePageCount.Value, 0, 100),
                PatientName = item?.PatientName,
                RegistrationNo = item?.RegistrationNo,
                VisitNo = item?.VisitNo,
                Category = item?.Category,
                ErrorDetails = item?.ErrorMessage,
                Timestamp = AppTime.Now
            };
            var shouldPersist = !pageNumber.HasValue ||
                pageNumber == filePageCount ||
                pageNumber % 5 == 0;
            if (shouldPersist)
            {
                await _progressPersistenceGate.WaitAsync();
                try
                {
                    await _context.SaveChangesAsync();
                }
                finally
                {
                    _progressPersistenceGate.Release();
                }
            }
            try
            {
                await _progressHub.Clients.Group(DocumentProcessingHub.GroupName(batch.Id))
                    .SendAsync("DocumentProcessingProgress", update);
            }
            catch (Exception ex) when (ex is HubException || ex is InvalidOperationException)
            {
                _logger.LogWarning(ex, "Document processing progress could not be pushed for batch {BatchId}.", batch.Id);
            }
        }

        private static void ValidateBulkFile(IFormFile file)
        {
            if (file.Length <= 0) throw new ArgumentException($"{file.FileName}: the file is empty.");
            if (file.Length > MaxFileSize) throw new ArgumentException($"{file.FileName}: the file exceeds 100 MiB.");
            var extension = Path.GetExtension(file.FileName);
            if (!AllowedExtensions.Contains(extension))
                throw new ArgumentException($"{file.FileName}: unsupported document type.");
        }

        private static DocumentAuditLog StickerAudit(DocumentSticker sticker, string action, int userId, string userName) => new()
        {
            AdmissionId = sticker.AdmissionId,
            CategoryId = sticker.CategoryId,
            PatientId = sticker.PatientId,
            RegistrationNo = sticker.RegistrationNo,
            VisitNo = sticker.VisitNo,
            Action = action,
            Details = JsonSerializer.Serialize(new
            {
                BatchAction = "StickerGeneration",
                TrackingId = sticker.DocumentTrackingId,
                Patient = sticker.PatientName,
                Category = sticker.Category,
                Status = "Completed"
            }),
            ActionById = userId,
            ActionByName = userName,
            ActionDate = AppTime.Now
        };

        private void AddClassificationAudit(
            DocumentProcessingItem item, string action, int userId, string userName, object? extra = null)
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
                    BarcodeValue = item.BarcodeValue,
                    Detection = item.Identification,
                    ProcessingLevel = item.ProcessingLevel,
                    Patient = item.PatientName,
                    Category = item.Category,
                    StoragePath = DisplayStoragePath(item.PhysicalStoragePath),
                    SourcePageStart = item.SourcePageStart,
                    SourcePageEnd = item.SourcePageEnd,
                    AppliedRotationAngle = item.DetectionRotationAngle,
                    PreprocessingMethod = item.DetectionPreprocessingMethod,
                    DetectionAttempts = item.DetectionAttempts,
                    ProcessingMs = item.ProcessingMilliseconds,
                    SaveStatus = item.Status == "Completed" ? "Saved" : "Not saved",
                    Status = item.Status,
                    Error = item.ErrorMessage,
                    Extra = extra
                }),
                ActionById = userId,
                ActionByName = userName,
                ActionDate = AppTime.Now
            });
        }

        private static List<DocumentProcessingItem> ActiveItems(DocumentProcessingBatch batch) =>
            (batch.Items ?? new List<DocumentProcessingItem>()).Where(item => item.Status != "Deleted").ToList();

        private static void RefreshCounts(DocumentProcessingBatch batch)
        {
            batch.Successful = batch.Items.Count(item => item.Status == "Completed");
            batch.Failed = batch.Items.Count(item => item.Status is "Failed" or "ReviewRequired");
            batch.ProcessedPages = batch.Items
                .Where(item => item.Status is "Completed" or "Failed" or "ReviewRequired" or "Duplicate")
                .Sum(PageCount);
            if (batch.TotalPages > 0 && batch.Status != "Completed")
                batch.Progress = Math.Clamp(batch.ProcessedPages * 100 / batch.TotalPages, 0, 99);
        }

        private static string DetermineBatchStatus(DocumentProcessingBatch batch) =>
            batch.Failed > 0 ? (batch.Successful > 0 ? "PartiallyCompleted" : "ReviewRequired") : "Completed";

        private static void UpdateBatchCounts(DocumentProcessingBatch batch)
        {
            RefreshCounts(batch);
            batch.ProcessedFiles = batch.TotalFiles;
            batch.Progress = 100;
            batch.Status = DetermineBatchStatus(batch);
        }

        // Documents left for review get the nearest classified document in the batch as a suggestion.
        private static void SuggestNeighbourMatches(DocumentProcessingBatch batch)
        {
            var ordered = batch.Items.Where(item => item.Status != "Deleted").OrderBy(item => item.Id).ToList();
            for (var index = 0; index < ordered.Count; index++)
            {
                var item = ordered[index];
                if (item.Status != "ReviewRequired" && item.Status != "Failed") continue;
                var neighbour = ordered.Take(index).LastOrDefault(value => value.Status == "Completed" && value.PatientId.HasValue)
                    ?? ordered.Skip(index + 1).FirstOrDefault(value => value.Status == "Completed" && value.PatientId.HasValue);
                if (neighbour == null) continue;
                item.SuggestedPatientId = neighbour.PatientId;
                item.SuggestedPatientName = neighbour.PatientName;
                item.SuggestedUhid = neighbour.RegistrationNo;
            }
        }

        private static int PageCount(DocumentProcessingItem item) =>
            item.SourcePageStart.HasValue && item.SourcePageEnd.HasValue
                ? Math.Max(1, item.SourcePageEnd.Value - item.SourcePageStart.Value + 1)
                : 1;

        private static bool IsUnreadableFile(string? message) =>
            message != null &&
            (message.Contains("could not be decoded", StringComparison.OrdinalIgnoreCase) ||
             message.Contains("recognition failed", StringComparison.OrdinalIgnoreCase) ||
             message.Contains("unavailable", StringComparison.OrdinalIgnoreCase));

        private static string? FailureType(DocumentProcessingItem item)
        {
            if (item.Status is not ("ReviewRequired" or "Failed")) return null;
            var message = item.ErrorMessage ?? "";
            if (message.Contains("Duplicate", StringComparison.OrdinalIgnoreCase)) return "Duplicate Document";
            if (message.Contains("was not found", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(item.DocumentTrackingId)) return "Invalid Tracking ID";
            if (message.Contains("not a valid application tracking", StringComparison.OrdinalIgnoreCase))
                return "Unreadable Barcode";
            if (IsUnreadableFile(message) || message.Contains("could not be processed", StringComparison.OrdinalIgnoreCase) ||
                message.Contains("could not be combined", StringComparison.OrdinalIgnoreCase))
                return Path.GetExtension(item.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase)
                    ? "Corrupted PDF" : "Corrupted Image";
            if (message.Contains("No QR code or barcode", StringComparison.OrdinalIgnoreCase))
                return "QR / Barcode Not Found";
            return "Manual Review";
        }

        private static ProcessingBatchResponse ToBatchResponse(DocumentProcessingBatch batch, bool includeItems)
        {
            var items = ActiveItems(batch);
            return new ProcessingBatchResponse
            {
                Id = batch.Id, BatchNumber = batch.BatchNumber, UploadDate = batch.UploadDate,
                UploadedById = batch.UploadedById, UploadedByName = batch.UploadedByName,
                Source = batch.Source, Status = batch.Status, Progress = batch.Progress,
                TotalFiles = batch.TotalFiles, ProcessedFiles = batch.ProcessedFiles,
                Successful = batch.Successful, Failed = batch.Failed,
                ProcessingLevel = batch.ProcessingLevel,
                IdentificationMode = batch.IdentificationMode,
                AiProfile = batch.AiProfile,
                Languages = DeserializeLanguages(batch.LanguagesJson),
                TotalPages = batch.TotalPages,
                ProcessedPages = batch.ProcessedPages,
                EventSequence = batch.EventSequence,
                CurrentProgress = ToProgressResponse(batch),
                StartedAt = batch.StartedAt, CompletedAt = batch.CompletedAt,
                ProcessingMilliseconds = batch.ProcessingMilliseconds, DuplicateAction = batch.DuplicateAction,
                Summary = includeItems ? ToSummary(batch, items) : null,
                Documents = includeItems ? items.OrderBy(item => item.Id).Select(ToItemResponse).ToList() : null
            };
        }

        private static ProcessingProgressResponse? ToProgressResponse(DocumentProcessingBatch batch)
        {
            if (string.IsNullOrWhiteSpace(batch.CurrentStage)) return null;
            var current = batch.Items?.FirstOrDefault(item => item.Id == batch.CurrentFileId);
            var currentPages = current == null ? 0 : PageCount(current);
            return new ProcessingProgressResponse
            {
                BatchId = batch.Id,
                BatchNumber = batch.BatchNumber,
                Sequence = batch.EventSequence,
                FileId = batch.CurrentFileId,
                FileName = batch.CurrentFileName,
                PageNumber = batch.CurrentPage,
                TotalPages = batch.TotalPages,
                ProcessedPages = batch.ProcessedPages,
                ProcessingLevel = batch.ProcessingLevel,
                Stage = batch.CurrentStage,
                Status = batch.Status,
                ProgressPercentage = batch.Progress,
                FileProgressPercentage = currentPages == 0 || batch.CurrentPage == null
                    ? null
                    : Math.Clamp(batch.CurrentPage.Value * 100 / currentPages, 0, 100),
                PatientName = current?.PatientName,
                RegistrationNo = current?.RegistrationNo,
                VisitNo = current?.VisitNo,
                Category = current?.Category,
                ErrorDetails = current?.ErrorMessage,
                Timestamp = batch.CompletedAt ?? AppTime.Now
            };
        }

        private static ProcessingSummaryResponse ToSummary(
            DocumentProcessingBatch batch, List<DocumentProcessingItem> items)
        {
            var documents = items.Where(item => item.Status is not ("Duplicate" or "Queued")).ToList();
            var completed = items.Count(item => item.Status == "Completed");
            var detected = documents.Count(item => item.Identification is "Qr" or "Barcode");
            var unresolved = items.Count(item => item.Status is "ReviewRequired" or "Failed");
            return new ProcessingSummaryResponse
            {
                TotalFiles = batch.TotalFiles,
                TotalPages = items.Sum(PageCount),
                DocumentsCreated = items.Count(item => item.DocumentId.HasValue),
                QrDetected = items.Count(item => item.Identification == "Qr"),
                BarcodeDetected = items.Count(item => item.Identification == "Barcode"),
                SuccessfullyProcessed = completed,
                Failed = items.Count(item => item.Status == "Failed"),
                ManualReviewRequired = items.Count(item => item.Status == "ReviewRequired"),
                DuplicateDocuments = items.Count(item => item.Status == "Duplicate"),
                PatientsProcessed = items.Where(item => item.PatientId.HasValue).Select(item => item.PatientId).Distinct().Count(),
                DetectionSuccessRate = documents.Count == 0 ? 0 : Math.Round(100m * detected / documents.Count, 2),
                FailurePercentage = documents.Count == 0 ? 0 : Math.Round(100m * unresolved / documents.Count, 2),
                ProcessingLevel = batch.ProcessingLevel,
                AverageProcessingMilliseconds = items.Count == 0 ? 0 : (long)items.Average(item => item.ProcessingMilliseconds ?? 0),
                AveragePageProcessingMilliseconds = items.Sum(PageCount) == 0 ? 0 :
                    (long)items.Sum(item => item.ProcessingMilliseconds ?? 0) / items.Sum(PageCount),
                TotalProcessingMilliseconds = batch.ProcessingMilliseconds ?? 0,
                CategorySummary = items.Where(item => item.Status == "Completed" && !string.IsNullOrWhiteSpace(item.Category))
                    .GroupBy(item => item.Category!)
                    .Select(group => new ProcessingCategorySummary { Category = group.Key, Count = group.Count() })
                    .OrderByDescending(group => group.Count).ToList(),
                PatientSummary = items.Where(item => item.Status == "Completed" && item.PatientId.HasValue)
                    .GroupBy(item => item.PatientId!.Value).Select(group => new ProcessingPatientSummary
                    {
                        PatientId = group.Key,
                        PatientName = group.Select(item => item.PatientName).FirstOrDefault() ?? "",
                        Uhid = group.Select(item => item.RegistrationNo).FirstOrDefault() ?? "",
                        Count = group.Count(),
                        Pages = group.Sum(PageCount)
                    }).OrderByDescending(group => group.Count).ToList()
            };
        }

        private static ProcessingItemResponse ToItemResponse(DocumentProcessingItem item)
        {
            var detection = DetectionMetadata(item);
            return new ProcessingItemResponse
            {
                Id = item.Id, FileName = item.FileName, FileSize = item.FileSize, Status = item.Status,
                Identification = item.Identification, DocumentTrackingId = item.DocumentTrackingId,
                BarcodeValue = item.BarcodeValue, Confidence = item.Confidence, PatientId = item.PatientId,
                PatientName = item.PatientName, RegistrationNo = item.RegistrationNo, VisitNo = item.VisitNo,
                CategoryId = item.CategoryId, Category = item.Category, ErrorMessage = item.ErrorMessage,
                FailureType = FailureType(item), Pages = PageCount(item),
                DetectionRotationAngle = item.DetectionRotationAngle ?? detection?.AppliedRotationAngle,
                DetectionPreprocessingMethod = item.DetectionPreprocessingMethod ?? detection?.PreprocessingMethod,
                DetectionAttempts = item.DetectionAttempts ?? detection?.DetectionAttempts,
                ProcessingLevel = item.ProcessingLevel,
                ProcessingMilliseconds = item.ProcessingMilliseconds,
                SourcePageStart = item.SourcePageStart,
                SourcePageEnd = item.SourcePageEnd,
                StoragePath = DisplayStoragePath(item.PhysicalStoragePath)
            };
        }

        private static DocumentDetectionDetails? DetectionMetadata(DocumentProcessingItem item)
        {
            if (string.IsNullOrWhiteSpace(item.OcrText)) return null;
            try
            {
                return JsonSerializer.Deserialize<DocumentDetectionDetails>(item.OcrText);
            }
            catch (JsonException)
            {
                return null;
            }
        }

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
                FailureType = mapped.FailureType, Pages = mapped.Pages,
                DetectionRotationAngle = mapped.DetectionRotationAngle,
                DetectionPreprocessingMethod = mapped.DetectionPreprocessingMethod,
                DetectionAttempts = mapped.DetectionAttempts,
                ProcessingLevel = mapped.ProcessingLevel,
                ProcessingMilliseconds = mapped.ProcessingMilliseconds,
                SourcePageStart = mapped.SourcePageStart,
                SourcePageEnd = mapped.SourcePageEnd,
                StoragePath = mapped.StoragePath,
                BatchId = item.BatchId,
                BatchNumber = item.Batch.BatchNumber, UploadDate = item.Batch.UploadDate,
                UploadedByName = item.Batch.UploadedByName,
                PreviewUrl = $"/api/v1/DocumentProcessing/documents/{item.Id}/preview",
                SuggestedPatientId = item.SuggestedPatientId,
                SuggestedPatientName = item.SuggestedPatientName, SuggestedUhid = item.SuggestedUhid
            };
        }

        private static ProcessingAuditResponse ToAuditResponse(DocumentAuditLog item)
        {
            string? batch = null, tracking = null, patient = null, category = null, source = null,
                status = null, storagePath = null, barcode = null, detection = null, saveStatus = null,
                preprocessingMethod = null, processingLevel = null;
            int? sourcePageStart = null, sourcePageEnd = null, totalFiles = null, totalPages = null,
                appliedRotationAngle = null, detectionAttempts = null;
            long? processingMs = null;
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
                    storagePath = Text(root, "StoragePath");
                    barcode = Text(root, "BarcodeValue");
                    detection = Text(root, "Detection");
                    saveStatus = Text(root, "SaveStatus");
                    sourcePageStart = Integer(root, "SourcePageStart");
                    sourcePageEnd = Integer(root, "SourcePageEnd");
                    totalFiles = Integer(root, "TotalFiles");
                    totalPages = Integer(root, "TotalPages");
                    appliedRotationAngle = Integer(root, "AppliedRotationAngle");
                    detectionAttempts = Integer(root, "DetectionAttempts");
                    preprocessingMethod = Text(root, "PreprocessingMethod");
                    processingLevel = Text(root, "ProcessingLevel");
                    processingMs = root.TryGetProperty("ProcessingMs", out var ms) && ms.ValueKind == JsonValueKind.Number &&
                        ms.TryGetInt64(out var parsed) ? parsed : null;
                }
                catch (Exception ex) when (ex is JsonException || ex is InvalidOperationException) { }
            }
            return new ProcessingAuditResponse
            {
                Id = item.Id, Action = item.Action, ActivityType = "DocumentProcessing",
                BatchNumber = batch, TrackingId = tracking, PatientName = patient ?? item.RegistrationNo,
                Category = category, FileName = item.FileName, Status = status ?? "Completed",
                UserId = item.ActionById, UserName = item.ActionByName ?? "",
                Timestamp = item.ActionDate, Details = item.Details, Source = source,
                StoragePath = storagePath, SourcePageStart = sourcePageStart, SourcePageEnd = sourcePageEnd,
                VisitNo = item.VisitNo, BarcodeValue = barcode, Detection = detection,
                ProcessingMilliseconds = processingMs, AppliedRotationAngle = appliedRotationAngle,
                PreprocessingMethod = preprocessingMethod, DetectionAttempts = detectionAttempts,
                SaveStatus = saveStatus, ProcessingLevel = processingLevel,
                TotalFiles = totalFiles, TotalPages = totalPages
            };
        }

        private static string? Text(JsonElement element, string name) =>
            element.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null
                ? value.ToString() : null;

        private static int? Integer(JsonElement element, string name) =>
            element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number &&
            value.TryGetInt32(out var result)
                ? result : null;

        private static string? DisplayStoragePath(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            try
            {
                return Path.GetRelativePath(
                    DocumentStorageHelper.GetDocumentStorageRoot(),
                    Path.GetFullPath(path)).Replace(Path.DirectorySeparatorChar, '/');
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                return Path.GetFileName(path);
            }
        }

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

        private sealed class ImageGroup
        {
            public ImageGroup(DocumentProcessingItem head, DocumentRecognitionResult recognition)
            {
                Recognition = recognition;
                Members.Add(head);
            }

            public DocumentRecognitionResult Recognition { get; }
            public List<DocumentProcessingItem> Members { get; } = new();
        }
    }
}
