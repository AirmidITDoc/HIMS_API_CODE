using HIMS.API.Infrastructure;
using HIMS.API.Models.DocumentManagement;
using HIMS.Core.Infrastructure;
using HIMS.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Globalization;

namespace HIMS.API.Utility
{
    public interface IDocumentIntelligenceService
    {
        DocumentIntelligenceCapabilitiesResponse GetCapabilities();
        bool IsAvailable { get; }
        string UnavailableMessage { get; }
        Task<bool> HasSchemaAsync(CancellationToken cancellationToken);
        Task<bool> DocumentExistsAsync(long documentId, CancellationToken cancellationToken);
        Task<IReadOnlyList<DocumentMetadataDefinitionResponse>> GetDefinitionsAsync(
            long? categoryId, int hospitalId, int unitId, CancellationToken cancellationToken);
        Task<IReadOnlyList<DocumentMetadataValueResponse>> GetMetadataAsync(
            long documentId, long? versionId, CancellationToken cancellationToken);
        Task<IReadOnlyList<DocumentVersionResponse>> GetVersionsAsync(
            long documentId, CancellationToken cancellationToken);
        Task<DocumentAiJobResponse?> GetJobAsync(long jobId, CancellationToken cancellationToken);
        Task<DocumentAiJobResponse?> GetProcessingItemJobAsync(
            long processingItemId, CancellationToken cancellationToken);
        Task<ReviewDocumentResponse?> GetReviewAsync(
            long processingItemId, CancellationToken cancellationToken);
        Task<ReviewDocumentResponse> DecideReviewAsync(
            long processingItemId, ReviewDocumentDecisionRequest request,
            int userId, string userName, CancellationToken cancellationToken);
        Task<ReviewDocumentResponse> ReanalyzeAsync(
            long processingItemId, int userId, string userName,
            CancellationToken cancellationToken);
        Task<DocumentAiJobResponse> QueueAnalysisAsync(
            long documentId, QueueDocumentAnalysisRequest request, int userId, string userName,
            CancellationToken cancellationToken);
        Task<DocumentAiJobResponse> RetryJobAsync(
            long jobId, int userId, string userName, CancellationToken cancellationToken);
        Task<DocumentAiWorkerHealthResponse> GetWorkerHealthAsync(
            CancellationToken cancellationToken);
        Task<DocumentAiJobResponse> ReviewCandidateAsync(
            long jobId, long candidateId, ReviewDocumentAiCandidateRequest request,
            int userId, string userName, CancellationToken cancellationToken);
        Task<DocumentQuestionResponse> AskAsync(
            DocumentQuestionRequest request, int hospitalId, CancellationToken cancellationToken);
        Task<IndexedDocumentSearchResponse> SearchAsync(
            IndexedDocumentSearchRequest request, int hospitalId,
            CancellationToken cancellationToken);
    }

    public sealed class DocumentIntelligenceService : IDocumentIntelligenceService
    {
        private static readonly HashSet<string> RetryableStatuses =
            new(StringComparer.OrdinalIgnoreCase) { "Failed", "Cancelled" };

        private readonly HIMSDbContext _context;
        private readonly DocumentIntelligenceConfigurationState _configuration;
        private readonly IDocumentProcessingService _processing;
        private readonly IDocumentIntelligenceOllamaClient _ollama;

        public DocumentIntelligenceService(
            HIMSDbContext context,
            DocumentIntelligenceConfigurationState configuration,
            IDocumentProcessingService processing,
            IDocumentIntelligenceOllamaClient ollama)
        {
            _context = context;
            _configuration = configuration;
            _processing = processing;
            _ollama = ollama;
        }

        private HIMS.Data.AiModelChoice? _choice;
        private HIMS.Data.AiModelChoice Choice => _choice ??=
            HIMS.Data.AiModelSettings.Read(_context, _configuration.Options.DefaultEnabled).Documents;
        private string JobVersion => Choice.Mode == "online" ? "online:" + _configuration.Options.ConfigurationVersion
            : _configuration.Options.ConfigurationVersion;
        public bool IsAvailable => _configuration.Available && Choice.Mode != "disabled";
        public string UnavailableMessage => _configuration.Available ? "Document AI is disabled." : _configuration.Message;

        public DocumentIntelligenceCapabilitiesResponse GetCapabilities()
        {
            var options = _configuration.Options;
            var choice = Choice;
            var enabled = _configuration.Available && choice.Mode != "disabled";
            return new DocumentIntelligenceCapabilitiesResponse(
                "1.0",
                enabled,
                enabled,
                "foundation",
                enabled ? _configuration.Status : "Disabled",
                options.ProcessingMode,
                options.ConfigurationVersion,
                new DocumentIntelligenceModelResponse(
                    options.Models.Ocr,
                    options.Models.Classification,
                    options.Models.Extraction,
                    choice.Selected(options.Models.Vision),
                    options.Models.Embedding),
                new DocumentIntelligenceConfigurationResponse(
                    options.Worker.QueueName,
                    options.SupportedLanguages.AsReadOnly(),
                    options.Limits.MaxFileBytes,
                    options.Limits.MaxPages,
                    options.Limits.MaxRetryAttempts,
                    InferenceEnabled: enabled),
                new[]
                {
                    "bulk-identification",
                    "review-analysis",
                    "review-approval",
                    "reanalysis",
                    "indexed-search",
                    "document-qa"
                },
                options.IdentityProfiles.Select(profile => new DocumentAiProfileResponse(
                    profile.Name,
                    profile.DocumentLabel,
                    string.Join(", ", profile.RequiredFields))).ToList(),
                options.SupportedLanguages
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(language => language)
                    .ToList(),
                new DocumentAiWorkerHealthResponse(
                    "Unknown", enabled, false,
                    null, 0));
        }

        public async Task<bool> HasSchemaAsync(CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var shouldClose = connection.State != System.Data.ConnectionState.Open;
            if (shouldClose)
                await connection.OpenAsync(cancellationToken);
            try
            {
                await using var command = connection.CreateCommand();
                command.CommandText = @"SELECT CASE WHEN
                    OBJECT_ID('dbo.DocumentMetadataDefinition', 'U') IS NOT NULL AND
                    OBJECT_ID('dbo.DocumentMetadataValue', 'U') IS NOT NULL AND
                    OBJECT_ID('dbo.DocumentVersion', 'U') IS NOT NULL AND
                    OBJECT_ID('dbo.DocumentAiJob', 'U') IS NOT NULL AND
                    OBJECT_ID('dbo.DocumentAiPageResult', 'U') IS NOT NULL AND
                    OBJECT_ID('dbo.DocumentAiCandidate', 'U') IS NOT NULL AND
                    OBJECT_ID('dbo.DocumentAiChunk', 'U') IS NOT NULL AND
                    COL_LENGTH('dbo.DocumentAiJob', 'ProcessingItemId') IS NOT NULL
                    THEN 1 ELSE 0 END";
                return Convert.ToInt32(
                    await command.ExecuteScalarAsync(cancellationToken),
                    CultureInfo.InvariantCulture) == 1;
            }
            finally
            {
                if (shouldClose && connection.State == System.Data.ConnectionState.Open)
                    await connection.CloseAsync();
            }
        }

        public Task<bool> DocumentExistsAsync(long documentId, CancellationToken cancellationToken) =>
            _context.DocumentFiles.AsNoTracking()
                .AnyAsync(document => document.Id == documentId && !document.IsDeleted, cancellationToken);

        public async Task<IReadOnlyList<DocumentMetadataDefinitionResponse>> GetDefinitionsAsync(
            long? categoryId, int hospitalId, int unitId, CancellationToken cancellationToken)
        {
            var now = AppTime.Now;
            return await _context.DocumentMetadataDefinitions.AsNoTracking()
                .Where(definition =>
                    definition.IsActive == true &&
                    definition.EffectiveFrom <= now &&
                    (definition.EffectiveTo == null || definition.EffectiveTo >= now) &&
                    (definition.Scope == "Global" ||
                     (definition.HospitalId == hospitalId && (definition.UnitId == null || definition.UnitId == unitId))) &&
                    (categoryId == null || definition.DocumentCategoryId == null || definition.DocumentCategoryId == categoryId))
                .OrderBy(definition => definition.DisplayOrder)
                .ThenBy(definition => definition.Label)
                .Select(definition => new DocumentMetadataDefinitionResponse(
                    definition.Id,
                    definition.Scope,
                    definition.HospitalId,
                    definition.UnitId,
                    definition.DocumentCategoryId,
                    definition.FieldKey,
                    definition.Label,
                    definition.DataType,
                    definition.IsRequired,
                    definition.IsSensitive,
                    definition.MaskPolicy,
                    definition.DisplayOrder))
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<DocumentMetadataValueResponse>> GetMetadataAsync(
            long documentId, long? versionId, CancellationToken cancellationToken)
        {
            var selectedVersionId = versionId;
            if (selectedVersionId == null)
            {
                selectedVersionId = await _context.DocumentVersions.AsNoTracking()
                    .Where(version => version.DocumentId == documentId)
                    .OrderByDescending(version => version.VersionNumber)
                    .Select(version => (long?)version.Id)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            if (selectedVersionId == null)
                return Array.Empty<DocumentMetadataValueResponse>();

            var values = await _context.DocumentMetadataValues.AsNoTracking()
                .Include(value => value.Definition)
                .Where(value => value.DocumentVersionId == selectedVersionId &&
                    value.DocumentVersion.DocumentId == documentId)
                .OrderBy(value => value.Definition.DisplayOrder)
                .ToListAsync(cancellationToken);

            return values.Select(value => new DocumentMetadataValueResponse(
                    value.Id,
                    value.DocumentVersionId,
                    value.DefinitionId,
                    value.Definition.FieldKey,
                    value.Definition.Label,
                    value.Definition.IsSensitive ? null : value.RawValue,
                    value.Definition.IsSensitive ? null : value.NormalizedValue,
                    value.Source,
                    value.Confidence,
                    value.ApprovedDate != null,
                    ToOffset(value.CreatedDate)))
                .ToList();
        }

        public async Task<IReadOnlyList<DocumentVersionResponse>> GetVersionsAsync(
            long documentId, CancellationToken cancellationToken)
        {
            var versions = await _context.DocumentVersions.AsNoTracking()
                .Where(version => version.DocumentId == documentId)
                .OrderByDescending(version => version.VersionNumber)
                .ToListAsync(cancellationToken);

            return versions.Select(ToResponse).ToList();
        }

        public async Task<DocumentAiJobResponse?> GetJobAsync(
            long jobId, CancellationToken cancellationToken)
        {
            var job = await _context.DocumentAiJobs.AsNoTracking()
                .Include(item => item.DocumentAiPageResults)
                .Include(item => item.DocumentAiCandidates)
                .FirstOrDefaultAsync(item => item.Id == jobId, cancellationToken);
            return job == null ? null : ToResponse(job);
        }

        public async Task<DocumentAiJobResponse?> GetProcessingItemJobAsync(
            long processingItemId, CancellationToken cancellationToken)
        {
            var job = await _context.DocumentAiJobs.AsNoTracking()
                .Include(item => item.DocumentAiPageResults)
                .Include(item => item.DocumentAiCandidates)
                .FirstOrDefaultAsync(
                    item => item.ProcessingItemId == processingItemId,
                    cancellationToken);
            return job == null ? null : ToResponse(job);
        }

        public async Task<ReviewDocumentResponse?> GetReviewAsync(
            long processingItemId, CancellationToken cancellationToken)
        {
            var item = await _context.DocumentProcessingItems.AsNoTracking()
                .Include(value => value.Batch)
                .FirstOrDefaultAsync(value => value.Id == processingItemId, cancellationToken);
            if (item == null)
                return null;
            var job = await _context.DocumentAiJobs.AsNoTracking()
                .Include(value => value.DocumentAiPageResults)
                .Include(value => value.DocumentAiCandidates)
                .Include(value => value.DocumentAiChunks)
                .FirstOrDefaultAsync(
                    value => value.ProcessingItemId == processingItemId,
                    cancellationToken);
            return await ToReviewResponseAsync(item, job, cancellationToken);
        }

        public async Task<ReviewDocumentResponse> DecideReviewAsync(
            long processingItemId, ReviewDocumentDecisionRequest request,
            int userId, string userName, CancellationToken cancellationToken)
        {
            if (request == null ||
                !request.Decision.Equals("approve", StringComparison.OrdinalIgnoreCase) &&
                !request.Decision.Equals("reject", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Decision must be approve or reject.");
            var job = await _context.DocumentAiJobs
                .Include(value => value.DocumentAiCandidates)
                .FirstOrDefaultAsync(
                    value => value.ProcessingItemId == processingItemId,
                    cancellationToken)
                ?? throw new KeyNotFoundException("No AI review job exists for this processing item.");
            if (!string.IsNullOrWhiteSpace(request.JobId) &&
                !job.Id.ToString(CultureInfo.InvariantCulture)
                    .Equals(request.JobId, StringComparison.Ordinal))
                throw new ArgumentException("The supplied jobId does not match this review item.");

            if (request.Decision.Equals("approve", StringComparison.OrdinalIgnoreCase))
            {
                if (request.CategoryId == null)
                    throw new ArgumentException("CategoryId is required for approval.");
                var candidate = request.CandidateId.HasValue
                    ? job.Candidates.FirstOrDefault(value => value.Id == request.CandidateId.Value)
                    : job.Candidates.OrderBy(value => value.Rank).FirstOrDefault();
                if (candidate == null)
                    throw new ArgumentException("No patient candidate is available for approval.");
                await ReviewCandidateAsync(
                    job.Id, candidate.Id,
                    new ReviewDocumentAiCandidateRequest
                    {
                        Approve = true,
                        CategoryId = request.CategoryId,
                        Reason = request.Reason
                    },
                    userId, userName, cancellationToken);
            }
            else
            {
                if (job.ReviewState is "Approved" or "Rejected")
                    throw new InvalidOperationException("This AI suggestion has already been reviewed.");
                var candidate = request.CandidateId.HasValue
                    ? job.Candidates.FirstOrDefault(value => value.Id == request.CandidateId.Value)
                    : job.Candidates.OrderBy(value => value.Rank).FirstOrDefault();
                if (request.CandidateId.HasValue && candidate == null)
                    throw new KeyNotFoundException("Document AI candidate not found.");
                if (candidate != null)
                    candidate.Status = "Rejected";
                job.ReviewState = "Rejected";
                job.ReviewedDate = AppTime.Now;
                job.ReviewedById = userId;
                job.ReviewedByName = userName;
                var item = await _context.DocumentProcessingItems.AsNoTracking()
                    .FirstAsync(value => value.Id == processingItemId, cancellationToken);
                _context.DocumentAuditLogs.Add(new DocumentAuditLog
                {
                    Action = "DocumentAiCandidateRejected",
                    FileName = item.FileName,
                    PatientId = item.PatientId,
                    RegistrationNo = candidate?.RegistrationNo,
                    Details = JsonSerializer.Serialize(new
                    {
                        JobId = job.Id,
                        CandidateId = candidate?.Id,
                        Reason = string.IsNullOrWhiteSpace(request.Reason)
                            ? "Manual rejection" : request.Reason.Trim()
                    }),
                    ActionById = userId,
                    ActionByName = userName,
                    ActionDate = AppTime.Now
                });
                await _context.SaveChangesAsync(cancellationToken);
            }

            return await GetReviewAsync(processingItemId, cancellationToken)
                ?? throw new KeyNotFoundException("Document processing item not found.");
        }

        public async Task<ReviewDocumentResponse> ReanalyzeAsync(
            long processingItemId, int userId, string userName,
            CancellationToken cancellationToken)
        {
            var item = await _context.DocumentProcessingItems
                .Include(value => value.Batch)
                .FirstOrDefaultAsync(value => value.Id == processingItemId, cancellationToken)
                ?? throw new KeyNotFoundException("Document processing item not found.");
            if (item.DocumentId.HasValue)
                throw new InvalidOperationException("Assigned documents cannot be reanalyzed as staged review items.");
            var job = await _context.DocumentAiJobs
                .Include(value => value.DocumentAiPageResults)
                .Include(value => value.DocumentAiCandidates)
                .Include(value => value.DocumentAiChunks)
                .FirstOrDefaultAsync(
                    value => value.ProcessingItemId == processingItemId,
                    cancellationToken);
            if (job != null && job.Status.Equals("Running", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The AI job is currently running.");

            var now = AppTime.Now;
            if (job == null)
            {
                job = new DocumentAiJob
                {
                    ProcessingItemId = item.Id,
                    JobType = "IdentitySuggestion",
                    QueueName = _configuration.Options.Worker.QueueName,
                    Priority = _configuration.Options.Limits.QueuePriority,
                    Status = "Queued",
                    Stage = "Pending",
                    ConfigurationVersion = JobVersion,
                    IdempotencyKey = $"identity-suggestion:{item.BatchId}:{item.Id}:reanalyze:{Guid.NewGuid():N}",
                    AiProfile = item.Batch.AiProfile ?? "AutoDetect",
                    LanguagesJson = item.Batch.LanguagesJson,
                    RequestedDate = now,
                    RequestedById = userId,
                    RequestedByName = userName,
                    ReviewState = "Pending",
                    RowVersion = Array.Empty<byte>()
                };
                _context.DocumentAiJobs.Add(job);
            }
            else
            {
                _context.DocumentAiPageResults.RemoveRange(job.PageResults);
                _context.DocumentAiCandidates.RemoveRange(job.Candidates);
                _context.DocumentAiChunks.RemoveRange(job.Chunks);
                job.Status = "Queued";
                job.Stage = "Pending";
                job.Attempts = 0;
                job.LeaseOwner = null;
                job.LeaseExpiresDate = null;
                job.HeartbeatDate = null;
                job.LastErrorCode = null;
                job.LastErrorMessage = null;
                job.StartedDate = null;
                job.CompletedDate = null;
                job.NextAttemptDate = now;
                job.RequestedDate = now;
                job.RequestedById = userId;
                job.RequestedByName = userName;
                job.ReviewState = "Pending";
                job.ReviewedDate = null;
                job.ReviewedById = null;
                job.ReviewedByName = null;
                job.ConfigurationVersion = JobVersion;
            }
            _context.DocumentAuditLogs.Add(new DocumentAuditLog
            {
                Action = "DocumentAiReanalysisQueued",
                FileName = item.FileName,
                PatientId = item.PatientId,
                RegistrationNo = item.RegistrationNo,
                Details = JsonSerializer.Serialize(new { ProcessingItemId = item.Id, JobId = job.Id }),
                ActionById = userId,
                ActionByName = userName,
                ActionDate = now
            });
            await _context.SaveChangesAsync(cancellationToken);
            return await GetReviewAsync(processingItemId, cancellationToken)
                ?? throw new KeyNotFoundException("Document processing item not found.");
        }

        public async Task<DocumentAiJobResponse> QueueAnalysisAsync(
            long documentId, QueueDocumentAnalysisRequest request, int userId, string userName,
            CancellationToken cancellationToken)
        {
            if (documentId <= 0 || userId <= 0)
                throw new ArgumentException("A valid document and authenticated user are required.");
            var jobType = string.IsNullOrWhiteSpace(request?.JobType)
                ? "Analyze"
                : request.JobType.Trim();
            if (!string.Equals(jobType, "Analyze", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Only Analyze jobs are supported by the foundation API.");
            var idempotencyKey = request?.IdempotencyKey?.Trim();
            if (idempotencyKey?.Length > 200)
                throw new ArgumentException("Idempotency key must not exceed 200 characters.");

            if (idempotencyKey != null)
            {
                var existing = await _context.DocumentAiJobs.AsNoTracking()
                    .FirstOrDefaultAsync(job =>
                        job.DocumentId == documentId &&
                        job.JobType == "Analyze" &&
                        job.IdempotencyKey == idempotencyKey, cancellationToken);
                if (existing != null)
                    return ToResponse(existing);
            }

            var documentExists = await DocumentExistsAsync(documentId, cancellationToken);
            if (!documentExists)
                throw new KeyNotFoundException("Document not found.");

            var latestVersionId = await _context.DocumentVersions.AsNoTracking()
                .Where(version => version.DocumentId == documentId)
                .OrderByDescending(version => version.VersionNumber)
                .Select(version => (long?)version.Id)
                .FirstOrDefaultAsync(cancellationToken);
            var now = AppTime.Now;
            var job = new DocumentAiJob
            {
                DocumentId = documentId,
                DocumentVersionId = latestVersionId,
                JobType = "Analyze",
                QueueName = _configuration.Options.Worker.QueueName,
                Status = "Queued",
                Stage = "Pending",
                Priority = _configuration.Options.Limits.QueuePriority,
                Attempts = 0,
                ConfigurationVersion = JobVersion,
                IdempotencyKey = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey,
                RequestedDate = now,
                RequestedById = userId,
                RequestedByName = userName,
                NextAttemptDate = now,
                RowVersion = Array.Empty<byte>()
            };
            _context.DocumentAiJobs.Add(job);
            await _context.SaveChangesAsync(cancellationToken);
            return ToResponse(job);
        }

        public async Task<DocumentAiWorkerHealthResponse> GetWorkerHealthAsync(
            CancellationToken cancellationToken)
        {
            var heartbeat = await _context.DocumentAiWorkerHeartbeats.AsNoTracking()
                .OrderByDescending(item => item.HeartbeatDate)
                .FirstOrDefaultAsync(cancellationToken);
            var queued = await _context.DocumentAiJobs.AsNoTracking()
                .CountAsync(job => job.Status == "Queued", cancellationToken);
            var fresh = heartbeat != null &&
                heartbeat.HeartbeatDate >= DateTime.UtcNow.AddMinutes(-2);
            return new DocumentAiWorkerHealthResponse(
                !fresh ? "Unavailable" : heartbeat!.Status,
                IsAvailable,
                fresh && heartbeat!.OllamaReachable,
                heartbeat == null ? null : ToOffset(heartbeat.HeartbeatDate),
                queued);
        }

        public async Task<DocumentAiJobResponse> ReviewCandidateAsync(
            long jobId, long candidateId, ReviewDocumentAiCandidateRequest request,
            int userId, string userName, CancellationToken cancellationToken)
        {
            if (jobId <= 0 || candidateId <= 0 || userId <= 0)
                throw new ArgumentException("A valid candidate and authenticated user are required.");
            var job = await _context.DocumentAiJobs
                .Include(item => item.ProcessingItem)
                .Include(item => item.DocumentAiCandidates)
                .Include(item => item.DocumentAiChunks)
                .FirstOrDefaultAsync(item => item.Id == jobId, cancellationToken)
                ?? throw new KeyNotFoundException("Document AI job not found.");
            var candidate = job.Candidates.FirstOrDefault(item => item.Id == candidateId)
                ?? throw new KeyNotFoundException("Document AI candidate not found.");
            if (job.ReviewState is "Approved" or "Rejected" &&
                job.Candidates.Any(item => item.Status is "Approved" or "Rejected"))
                throw new InvalidOperationException("This AI suggestion has already been reviewed.");

            if (request.Approve)
            {
                if (candidate.PatientId == null || candidate.AdmissionId == null ||
                    request.CategoryId == null || job.ProcessingItemId == null)
                    throw new ArgumentException("A complete candidate and category are required for approval.");
                var assigned = await _processing.ReassignAsync(
                    job.ProcessingItemId.Value,
                    new DocumentReassignmentRequest
                    {
                        PatientId = candidate.PatientId.Value,
                        AdmissionId = candidate.AdmissionId.Value,
                        CategoryId = request.CategoryId.Value
                    },
                    userId, userName)
                    ?? throw new KeyNotFoundException("Document processing item not found.");
                if (assigned.Id != job.ProcessingItemId.Value)
                    throw new InvalidOperationException("The assignment service returned a different document item.");
                var assignedDocumentId = await _context.DocumentProcessingItems.AsNoTracking()
                    .Where(item => item.Id == job.ProcessingItemId.Value)
                    .Select(item => item.DocumentId)
                    .FirstOrDefaultAsync(cancellationToken);
                job.DocumentId = assignedDocumentId
                    ?? throw new InvalidOperationException(
                        "The document assignment did not persist a document identifier.");
                foreach (var chunk in job.Chunks) chunk.DocumentId = job.DocumentId;
                candidate.Status = "Approved";
                job.ReviewState = "Approved";
            }
            else
            {
                candidate.Status = "Rejected";
                job.ReviewState = "Rejected";
                _context.DocumentAuditLogs.Add(new DocumentAuditLog
                {
                    Action = "DocumentAiCandidateRejected",
                    FileName = job.ProcessingItem?.FileName ?? jobId.ToString(CultureInfo.InvariantCulture),
                    PatientId = job.ProcessingItem?.PatientId,
                    RegistrationNo = candidate.RegistrationNo,
                    Details = JsonSerializer.Serialize(new
                    {
                        job.Id,
                        CandidateId = candidate.Id,
                        Reason = string.IsNullOrWhiteSpace(request.Reason)
                            ? "Manual rejection" : request.Reason.Trim()
                    }),
                    ActionById = userId,
                    ActionByName = userName,
                    ActionDate = DateTime.UtcNow
                });
            }
            job.ReviewedDate = DateTime.UtcNow;
            job.ReviewedById = userId;
            job.ReviewedByName = userName;
            await _context.SaveChangesAsync(cancellationToken);
            return ToResponse(job);
        }

        public async Task<DocumentQuestionResponse> AskAsync(
            DocumentQuestionRequest request, int hospitalId, CancellationToken cancellationToken)
        {
            if (!IsAvailable)
                throw new InvalidOperationException("Document intelligence is unavailable.");
            if (string.IsNullOrWhiteSpace(request.Question) || request.Question.Length > 2000)
                throw new ArgumentException("Question must be between 1 and 2,000 characters.");
            var topK = Math.Clamp(request.TopK, 1, 10);
            var requestedDocumentIds = request.DocumentIds?
                .Where(value => value > 0).Distinct().ToList();
            if (requestedDocumentIds?.Count > 100)
                throw new ArgumentException("A maximum of 100 document IDs may be requested.");
            var authorizedDocumentIds = _context.DocumentFiles.AsNoTracking()
                .Where(document => !document.IsDeleted &&
                    document.Admission.HospitalId == hospitalId &&
                    (request.DocumentId == null || document.Id == request.DocumentId) &&
                    (requestedDocumentIds == null || requestedDocumentIds.Contains(document.Id)));
            var authorizedIds = await authorizedDocumentIds.Select(document => document.Id)
                .ToListAsync(cancellationToken);
            if (requestedDocumentIds != null &&
                authorizedIds.Count != requestedDocumentIds.Count)
                throw new KeyNotFoundException("One or more documents were not found or not authorized.");
            var approvedIds = authorizedIds.Count == 0
                ? new List<long>()
                : await _context.DocumentAiJobs.AsNoTracking()
                    .Where(job => job.DocumentId.HasValue &&
                        authorizedIds.Contains(job.DocumentId.Value) &&
                        job.ReviewState == "Approved")
                    .Select(job => job.DocumentId!.Value)
                    .Distinct()
                    .ToListAsync(cancellationToken);
            var ids = approvedIds;
            if ((request.DocumentId.HasValue || requestedDocumentIds != null) && authorizedIds.Count == 0)
                throw new KeyNotFoundException("Document not found or not authorized.");
            var chunks = await _context.DocumentAiChunks.AsNoTracking()
                .Where(chunk => chunk.DocumentId.HasValue && ids.Contains(chunk.DocumentId.Value))
                .OrderByDescending(chunk => chunk.Id)
                .Take(2000)
                .ToListAsync(cancellationToken);
            if (chunks.Count == 0)
                return new DocumentQuestionResponse("No evidence", false, Array.Empty<DocumentQuestionCitationResponse>());

            var query = await _ollama.EmbedAsync(request.Question, cancellationToken);
            var questionTokens = Tokenize(request.Question);
            var ranked = chunks.Select(chunk => new
            {
                Chunk = chunk,
                Score = Cosine(query, DeserializeVector(chunk.EmbeddingJson)) +
                    LexicalScore(questionTokens, chunk.Text)
            })
            .OrderByDescending(item => item.Score)
            .Take(topK).ToList();
            if (ranked.Count == 0 || ranked.All(item => item.Score <= 0.05))
                return new DocumentQuestionResponse("No evidence", false, Array.Empty<DocumentQuestionCitationResponse>());

            var citations = ranked.Select((item, index) =>
                new DocumentQuestionCitationResponse(
                    item.Chunk.DocumentId!.Value,
                    item.Chunk.PageNumber,
                    SensitiveDataMasker.Mask(item.Chunk.Text.Length > 700
                        ? item.Chunk.Text[..700] : item.Chunk.Text))).ToList();
            var evidence = string.Join("\n", ranked.Select((item, index) =>
                $"[{item.Chunk.Citation}] {SensitiveDataMasker.Mask(item.Chunk.Text)}"));
            var answer = await _ollama.AnswerAsync(request.Question, evidence, cancellationToken);
            var grounded = !answer.Equals("No evidence", StringComparison.OrdinalIgnoreCase) &&
                ranked.Any(item =>
                    answer.Contains(item.Chunk.Citation, StringComparison.Ordinal));
            return grounded
                ? new DocumentQuestionResponse(answer, true, citations)
                : new DocumentQuestionResponse("No evidence", false, Array.Empty<DocumentQuestionCitationResponse>());
        }

        public async Task<IndexedDocumentSearchResponse> SearchAsync(
            IndexedDocumentSearchRequest request, int hospitalId,
            CancellationToken cancellationToken)
        {
            if (!IsAvailable)
                throw new InvalidOperationException("Document intelligence is unavailable.");
            if (string.IsNullOrWhiteSpace(request.Query) || request.Query.Length > 2000)
                throw new ArgumentException("Query must be between 1 and 2,000 characters.");
            var page = Math.Max(1, request.Page);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);
            var scopedDocumentIds = await _context.DocumentFiles.AsNoTracking()
                .Where(document => !document.IsDeleted &&
                    document.Admission.HospitalId == hospitalId)
                .Select(document => document.Id)
                .ToListAsync(cancellationToken);
            var documentIds = scopedDocumentIds.Count == 0
                ? new List<long>()
                : await _context.DocumentAiJobs.AsNoTracking()
                    .Where(job => job.DocumentId.HasValue &&
                        scopedDocumentIds.Contains(job.DocumentId.Value) &&
                        job.ReviewState == "Approved")
                    .Select(job => job.DocumentId!.Value)
                    .Distinct()
                    .ToListAsync(cancellationToken);
            var chunks = await _context.DocumentAiChunks.AsNoTracking()
                .Where(chunk => chunk.DocumentId.HasValue &&
                    documentIds.Contains(chunk.DocumentId.Value))
                .OrderByDescending(chunk => chunk.Id)
                .Take(5000)
                .ToListAsync(cancellationToken);
            if (chunks.Count == 0)
                return new IndexedDocumentSearchResponse(
                    Array.Empty<IndexedDocumentSearchItemResponse>(), 0);

            var query = await _ollama.EmbedAsync(request.Query, cancellationToken);
            var queryTokens = Tokenize(request.Query);
            var rankedDocuments = chunks
                .GroupBy(chunk => chunk.DocumentId!.Value)
                .Select(group =>
                {
                    var rankedChunks = group.Select(chunk => new
                    {
                        Chunk = chunk,
                        Score = Cosine(query, DeserializeVector(chunk.EmbeddingJson)) +
                            LexicalScore(queryTokens, chunk.Text)
                    }).OrderByDescending(value => value.Score).ToList();
                    return new
                    {
                        DocumentId = group.Key,
                        Score = rankedChunks.First().Score,
                        Chunks = rankedChunks.Take(3).ToList()
                    };
                })
                .Where(value => value.Score > 0.05)
                .OrderByDescending(value => value.Score)
                .ToList();
            var total = rankedDocuments.Count;
            var selected = rankedDocuments
                .Skip((page - 1) * pageSize).Take(pageSize).ToList();
            var selectedIds = selected.Select(value => value.DocumentId).ToList();
            var documents = await _context.DocumentFiles.AsNoTracking()
                .Where(document => selectedIds.Contains(document.Id))
                .ToListAsync(cancellationToken);
            var categoryIds = documents.Select(value => value.DocCatId).Distinct().ToList();
            var categories = categoryIds.Count == 0
                ? new Dictionary<long, string>()
                : await _context.DocumentCategories.AsNoTracking()
                    .Where(category => categoryIds.Contains(category.Id))
                    .ToDictionaryAsync(value => value.Id, value => value.DocCategory, cancellationToken);
            var patientIds = documents
                .Where(document => document.PatientId.HasValue)
                .Select(document => document.PatientId!.Value)
                .Distinct()
                .ToList();
            var registrations = patientIds.Count == 0
                ? new Dictionary<long, Registration>()
                : await _context.Registrations.AsNoTracking()
                    .Where(registration => patientIds.Contains(registration.RegId))
                    .ToDictionaryAsync(value => value.RegId, cancellationToken);
            var approvedJobs = await _context.DocumentAiJobs.AsNoTracking()
                .Where(job => job.DocumentId.HasValue &&
                    selectedIds.Contains(job.DocumentId.Value) &&
                    job.ReviewState == "Approved")
                .ToListAsync(cancellationToken);

            var items = selected.Select(ranked =>
            {
                var document = documents.First(value => value.Id == ranked.DocumentId);
                Registration? registration = null;
                if (document.PatientId.HasValue)
                    registrations.TryGetValue(document.PatientId.Value, out registration);
                var fullName = registration == null ? null : string.Join(' ', new[]
                {
                    registration.FirstName, registration.MiddleName, registration.LastName
                }.Where(value => !string.IsNullOrWhiteSpace(value)));
                var approved = approvedJobs
                    .Where(value => value.DocumentId == document.Id)
                    .OrderByDescending(value => value.ReviewedDate)
                    .FirstOrDefault();
                categories.TryGetValue(document.DocCatId, out var category);
                return new IndexedDocumentSearchItemResponse(
                    document.Id,
                    document.OriginalFileName ?? document.OrgFileName,
                    SensitiveDataMasker.MaskName(fullName),
                    category,
                    ToOffset(approved?.ReviewedDate ?? document.UploadDateTime ??
                        document.CreatedDate),
                    Math.Clamp((decimal)ranked.Score * 100m, 0m, 100m),
                    ranked.Chunks.Select(value => new DocumentQuestionCitationResponse(
                        value.Chunk.DocumentId!.Value,
                        value.Chunk.PageNumber,
                        SensitiveDataMasker.Mask(
                            value.Chunk.Text.Length > 700
                                ? value.Chunk.Text[..700] : value.Chunk.Text))).ToList());
            }).ToList();
            return new IndexedDocumentSearchResponse(items, total);
        }

        public async Task<DocumentAiJobResponse> RetryJobAsync(
            long jobId, int userId, string userName, CancellationToken cancellationToken)
        {
            if (jobId <= 0 || userId <= 0)
                throw new ArgumentException("A valid job and authenticated user are required.");
            var job = await _context.DocumentAiJobs
                .FirstOrDefaultAsync(item => item.Id == jobId, cancellationToken)
                ?? throw new KeyNotFoundException("Document AI job not found.");
            if (!RetryableStatuses.Contains(job.Status))
                throw new InvalidOperationException("Only failed or cancelled jobs can be retried.");
            if (job.Attempts >= _configuration.Options.Limits.MaxRetryAttempts)
                throw new InvalidOperationException("The job retry limit has been reached.");

            var now = AppTime.Now;
            job.Status = "Queued";
            job.Stage = "Pending";
            job.LeaseOwner = null;
            job.LeaseExpiresDate = null;
            job.HeartbeatDate = null;
            job.LastErrorCode = null;
            job.StartedDate = null;
            job.CompletedDate = null;
            job.NextAttemptDate = now;
            job.RequestedById = userId;
            job.RequestedByName = userName;
            job.RequestedDate = now;
            await _context.SaveChangesAsync(cancellationToken);
            return ToResponse(job);
        }

        private async Task<ReviewDocumentResponse> ToReviewResponseAsync(
            DocumentProcessingItem item, DocumentAiJob? job,
            CancellationToken cancellationToken)
        {
            var pages = job?.PageResults.OrderBy(value => value.PageNumber).ToList()
                ?? new List<DocumentAiPageResult>();
            var candidates = job?.Candidates.OrderBy(value => value.Rank).ToList()
                ?? new List<DocumentAiCandidate>();
            var fields = ExtractFields(pages);
            var evidence = ExtractEvidence(pages);
            var warnings = ExtractWarnings(pages);
            var admissions = candidates
                .Where(value => value.AdmissionId.HasValue)
                .Select(value => value.AdmissionId!.Value)
                .Distinct().ToList();
            var admissionDetails = admissions.Count == 0
                ? new Dictionary<long, Admission>()
                : await _context.Admissions.AsNoTracking()
                    .Where(value => admissions.Contains(value.AdmissionId))
                    .ToDictionaryAsync(value => value.AdmissionId, cancellationToken);
            var currentVersion = job?.DocumentId.HasValue == true
                ? await _context.DocumentVersions.AsNoTracking()
                    .Where(value => value.DocumentId == job.DocumentId.Value)
                    .OrderByDescending(value => value.VersionNumber)
                    .Select(value => (int?)value.VersionNumber)
                    .FirstOrDefaultAsync(cancellationToken)
                : null;
            var averageConfidence = pages.Count == 0
                ? (decimal?)null
                : pages.Average(value => value.Confidence);
            var modelVersion = pages.FirstOrDefault()?.ModelName ?? job?.ModelName;
            var response = new ReviewDocumentResponse
            {
                Id = item.Id,
                FileName = item.FileName,
                FileSize = item.FileSize,
                SourcePageStart = item.SourcePageStart,
                SourcePageEnd = item.SourcePageEnd,
                StoragePath = item.PhysicalStoragePath,
                Status = item.Status,
                Identification = item.Identification,
                DocumentTrackingId = item.DocumentTrackingId,
                BarcodeValue = item.BarcodeValue,
                Confidence = averageConfidence,
                PatientId = item.PatientId,
                PatientName = item.PatientName,
                RegistrationNo = item.RegistrationNo,
                VisitNo = item.VisitNo,
                CategoryId = item.CategoryId,
                Category = item.Category,
                ErrorMessage = item.ErrorMessage,
                Pages = item.SourcePageStart.HasValue && item.SourcePageEnd.HasValue
                    ? Math.Max(1, item.SourcePageEnd.Value - item.SourcePageStart.Value + 1)
                    : 1,
                DetectionRotationAngle = item.DetectionRotationAngle,
                DetectionPreprocessingMethod = item.DetectionPreprocessingMethod,
                DetectionAttempts = item.DetectionAttempts,
                ProcessingLevel = item.ProcessingLevel,
                ProcessingMilliseconds = item.ProcessingMilliseconds,
                BatchId = item.BatchId,
                BatchNumber = item.Batch.BatchNumber,
                UploadDate = item.Batch.UploadDate,
                UploadedByName = item.Batch.UploadedByName,
                SuggestedPatientId = item.SuggestedPatientId,
                SuggestedPatientName = item.SuggestedPatientName,
                SuggestedUhid = item.SuggestedUhid == null
                    ? null : SensitiveDataMasker.MaskUhid(item.SuggestedUhid),
                Classification = new DocumentAiClassificationResponse(
                    item.CategoryId,
                    item.Category ?? job?.AiProfile,
                    averageConfidence,
                    modelVersion),
                ExtractedFields = fields,
                PatientCandidates = candidates
                    .Where(value => value.PatientId.HasValue)
                    .Select(value => new DocumentAiPatientCandidateResponse(
                        value.Rank,
                        value.Id,
                        value.JobId.ToString(CultureInfo.InvariantCulture),
                        value.PatientId!.Value,
                        value.PatientName ?? string.Empty,
                        SensitiveDataMasker.MaskUhid(value.RegistrationNo),
                        ToConfidence(value.Score),
                        CandidateEvidence(value, evidence)))
                    .ToList(),
                VisitCandidates = candidates
                    .Where(value => value.PatientId.HasValue && value.AdmissionId.HasValue)
                    .Select(value =>
                    {
                        admissionDetails.TryGetValue(value.AdmissionId!.Value, out var admission);
                        return new DocumentAiVisitCandidateResponse(
                            value.Rank,
                            value.Id,
                            value.JobId,
                            value.AdmissionId.Value,
                            value.PatientId!.Value,
                            SensitiveDataMasker.MaskUhid(
                                admission?.Ipdno ?? admission?.Ipnumber?.ToString(
                                    CultureInfo.InvariantCulture)),
                            ToConfidence(value.Score),
                            admission?.AdmissionDate == null ? null :
                                ToOffset(admission.AdmissionDate.Value),
                            CandidateEvidence(value, evidence));
                    }).ToList(),
                Warnings = warnings,
                Evidence = evidence,
                ApprovalStatus = job?.ReviewState is "Approved" or "Rejected"
                    ? job.ReviewState
                    : "Pending",
                Indexed = job?.Chunks.Count > 0 && job.DocumentId.HasValue,
                CurrentVersion = currentVersion,
                OcrConfidence = averageConfidence,
                ClassificationConfidence = averageConfidence
            };
            return response;
        }

        private static List<DocumentAiFieldResponse> ExtractFields(
            IReadOnlyList<DocumentAiPageResult> pages)
        {
            var fields = new Dictionary<string, DocumentAiFieldResponse>(
                StringComparer.OrdinalIgnoreCase);
            foreach (var page in pages)
            {
                Dictionary<string, string?>? identity = null;
                try
                {
                    identity = JsonSerializer.Deserialize<Dictionary<string, string?>>(
                        page.ExtractionJson ?? "{}");
                }
                catch (JsonException)
                {
                }
                if (identity == null)
                    continue;
                foreach (var pair in identity.Where(value =>
                    !string.IsNullOrWhiteSpace(value.Value)))
                {
                    if (fields.ContainsKey(pair.Key))
                        continue;
                    var sensitive = IsSensitiveField(pair.Key);
                    fields[pair.Key] = new DocumentAiFieldResponse(
                        pair.Key,
                        Humanize(pair.Key),
                        sensitive ? null : pair.Value,
                        sensitive ? MaskFieldValue(pair.Key, pair.Value) : pair.Value,
                        sensitive,
                        page.Confidence,
                        page.PageNumber,
                        new DocumentAiEvidenceResponse(
                            page.PageNumber,
                            sensitive ? MaskFieldValue(pair.Key, pair.Value) : pair.Value,
                            null));
                }
            }
            return fields.Values.ToList();
        }

        private static List<DocumentAiEvidenceResponse> ExtractEvidence(
            IReadOnlyList<DocumentAiPageResult> pages)
        {
            var result = new List<DocumentAiEvidenceResponse>();
            foreach (var page in pages)
            {
                try
                {
                    using var document = JsonDocument.Parse(page.EvidenceJson ?? "[]");
                    foreach (var element in document.RootElement.EnumerateArray())
                    {
                        var excerpt = element.TryGetProperty("value", out var value)
                            ? value.ToString() : null;
                        var field = element.TryGetProperty("field", out var fieldValue)
                            ? fieldValue.GetString() : null;
                        var safeExcerpt = IsSensitiveField(field ?? string.Empty)
                            ? MaskFieldValue(field!, excerpt)
                            : SensitiveDataMasker.Mask(excerpt);
                        result.Add(new DocumentAiEvidenceResponse(
                            element.TryGetProperty("page", out var pageValue) &&
                            pageValue.TryGetInt32(out var pageNumber)
                                ? pageNumber : page.PageNumber,
                            safeExcerpt,
                            TryBoundingBox(element)));
                    }
                }
                catch (JsonException)
                {
                }
            }
            return result;
        }

        private static List<DocumentAiWarningResponse> ExtractWarnings(
            IReadOnlyList<DocumentAiPageResult> pages)
        {
            var result = new List<DocumentAiWarningResponse>();
            foreach (var page in pages)
            {
                try
                {
                    using var document = JsonDocument.Parse(page.QualityJson ?? "{}");
                    if (!document.RootElement.TryGetProperty("issues", out var issues) ||
                        issues.ValueKind != JsonValueKind.Array)
                        continue;
                    foreach (var issue in issues.EnumerateArray())
                    {
                        var message = issue.ValueKind == JsonValueKind.String
                            ? issue.GetString() ?? "AI quality warning"
                            : issue.ToString();
                        result.Add(new DocumentAiWarningResponse(
                            "AI_QUALITY", "warning", SensitiveDataMasker.Mask(message),
                            page.PageNumber));
                    }
                }
                catch (JsonException)
                {
                }
            }
            return result;
        }

        private static DocumentAiEvidenceResponse? CandidateEvidence(
            DocumentAiCandidate candidate,
            IReadOnlyList<DocumentAiEvidenceResponse> evidence)
        {
            if (evidence.Count == 0)
                return null;
            return evidence.FirstOrDefault(item =>
                !string.IsNullOrWhiteSpace(item.Excerpt) &&
                (!string.IsNullOrWhiteSpace(candidate.RegistrationNo) &&
                 item.Excerpt.Contains(
                     candidate.RegistrationNo, StringComparison.OrdinalIgnoreCase)))
                ?? evidence.First();
        }

        private static DocumentAiBoundingBoxResponse? TryBoundingBox(JsonElement element)
        {
            if (!element.TryGetProperty("boundingBox", out var box) ||
                box.ValueKind != JsonValueKind.Object)
                return null;
            return new DocumentAiBoundingBoxResponse(
                box.TryGetProperty("x", out var x) ? x.GetDecimal() : 0,
                box.TryGetProperty("y", out var y) ? y.GetDecimal() : 0,
                box.TryGetProperty("width", out var width) ? width.GetDecimal() : 0,
                box.TryGetProperty("height", out var height) ? height.GetDecimal() : 0);
        }

        private static decimal ToConfidence(decimal score) =>
            Math.Clamp(Math.Round(score / 10m, 2), 0m, 100m);

        private static bool IsSensitiveField(string key) =>
            key.Contains("aadhaar", StringComparison.OrdinalIgnoreCase) ||
            key.Contains("pan", StringComparison.OrdinalIgnoreCase) ||
            key.Contains("mobile", StringComparison.OrdinalIgnoreCase) ||
            key.Contains("passport", StringComparison.OrdinalIgnoreCase) ||
            key.Contains("licence", StringComparison.OrdinalIgnoreCase) ||
            key.Contains("abha", StringComparison.OrdinalIgnoreCase) ||
            key.Contains("policy", StringComparison.OrdinalIgnoreCase) ||
            key.Contains("uhid", StringComparison.OrdinalIgnoreCase) ||
            key.Contains("registrationnumber", StringComparison.OrdinalIgnoreCase) ||
            key.Contains("visitnumber", StringComparison.OrdinalIgnoreCase);

        private static string MaskFieldValue(string key, string? value)
        {
            if (key.Contains("uhid", StringComparison.OrdinalIgnoreCase) ||
                key.Contains("registrationnumber", StringComparison.OrdinalIgnoreCase) ||
                key.Contains("visitnumber", StringComparison.OrdinalIgnoreCase))
                return SensitiveDataMasker.MaskUhid(value);
            return SensitiveDataMasker.Mask(value);
        }

        private static string Humanize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;
            return string.Concat(value.Select((character, index) =>
                index > 0 && char.IsUpper(character)
                    ? $" {character}" : character.ToString()));
        }

        private static DocumentVersionResponse ToResponse(DocumentVersion version) =>
            new(
                version.Id,
                version.DocumentId,
                version.VersionNumber,
                version.ParentVersionId,
                version.ReplacesVersionId,
                version.ContentHash,
                version.FileSize,
                version.MimeType,
                version.Source,
                version.CreatedById,
                version.CreatedByName,
                ToOffset(version.CreatedDate),
                version.Reason,
                version.LegalHold);

        private static DocumentAiJobResponse ToResponse(DocumentAiJob job) =>
            new(
                job.Id,
                job.DocumentId,
                job.DocumentVersionId,
                job.ProcessingItemId,
                job.JobType,
                job.Status,
                job.Stage,
                job.Attempts,
                job.ConfigurationVersion,
                job.LastErrorCode,
                ToOffset(job.RequestedDate),
                ToNullableOffset(job.StartedDate),
                ToNullableOffset(job.CompletedDate),
                ToNullableOffset(job.NextAttemptDate),
                job.AiProfile,
                DeserializeLanguages(job.LanguagesJson),
                job.ReviewState,
                (job.PageResults ?? Array.Empty<DocumentAiPageResult>())
                    .OrderBy(item => item.PageNumber)
                    .Select(item => new DocumentAiPageResultResponse(
                        item.PageNumber,
                        SensitiveDataMasker.Mask(item.OcrText),
                        SensitiveDataMasker.Mask(item.EvidenceJson),
                        SensitiveDataMasker.Mask(item.ExtractionJson),
                        item.QualityJson ?? "{}",
                        item.Confidence,
                        item.ModelName,
                        item.ConfigurationVersion)).ToList(),
                (job.Candidates ?? Array.Empty<DocumentAiCandidate>())
                    .OrderBy(item => item.Rank)
                    .Select(item => new DocumentAiCandidateResponse(
                        item.Id, item.Rank, item.PatientId, item.AdmissionId,
                        item.PatientName,
                        item.RegistrationNo == null ? null :
                            SensitiveDataMasker.Mask(item.RegistrationNo),
                        item.Score, SensitiveDataMasker.Mask(item.EvidenceJson),
                        item.Status)).ToList());

        private static double Cosine(IReadOnlyList<float> left, IReadOnlyList<float> right)
        {
            if (left.Count == 0 || left.Count != right.Count) return 0;
            double dot = 0, leftLength = 0, rightLength = 0;
            for (var index = 0; index < left.Count; index++)
            {
                dot += left[index] * right[index];
                leftLength += left[index] * left[index];
                rightLength += right[index] * right[index];
            }
            var denominator = Math.Sqrt(leftLength) * Math.Sqrt(rightLength);
            return denominator == 0 ? 0 : dot / denominator;
        }

        private static IReadOnlyList<float> DeserializeVector(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<float[]>(json)
                    ?? Array.Empty<float>();
            }
            catch (JsonException) { return Array.Empty<float>(); }
        }

        private static HashSet<string> Tokenize(string value) =>
            new(value.Split(new[] { ' ', '\r', '\n', '\t', ',', '.', ':', ';' },
                StringSplitOptions.RemoveEmptyEntries),
                StringComparer.OrdinalIgnoreCase);

        private static double LexicalScore(HashSet<string> query, string text)
        {
            if (query.Count == 0) return 0;
            var words = Tokenize(text);
            return query.Count(token => words.Contains(token)) / (double)query.Count * 0.2;
        }

        private static List<string> DeserializeLanguages(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<string>();
            try { return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>(); }
            catch (JsonException) { return new List<string>(); }
        }

        private static DateTimeOffset ToOffset(DateTime value) =>
            new(DateTime.SpecifyKind(value, DateTimeKind.Unspecified), TimeSpan.Zero);

        private static DateTimeOffset? ToNullableOffset(DateTime? value) =>
            value.HasValue ? ToOffset(value.Value) : null;
    }
}
