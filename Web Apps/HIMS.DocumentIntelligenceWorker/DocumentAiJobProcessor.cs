using System.Data;
using System.Data.Common;
using System.Text;
using System.Text.Json;
using HIMS.Data.Models;
using Microsoft.EntityFrameworkCore;
using PDFtoImage;
using SkiaSharp;

namespace HIMS.DocumentIntelligenceWorker;

public sealed class DocumentAiJobProcessor
{
    private readonly HIMSDbContext _context;
    private readonly IOllamaClient _ollama;
    private readonly DocumentAiWorkerOptions _options;
    private readonly ILogger<DocumentAiJobProcessor> _logger;

    public DocumentAiJobProcessor(
        HIMSDbContext context,
        IOllamaClient ollama,
        DocumentAiWorkerOptions options,
        ILogger<DocumentAiJobProcessor> logger)
    {
        _context = context;
        _ollama = ollama;
        _options = options;
        _logger = logger;
    }

    public async Task<DocumentAiJob?> LeaseAsync(CancellationToken cancellationToken)
    {
        if (_options.Choice.Mode == "disabled" ||
            _options.Choice.Mode == "online" && !HIMS.Data.AiModelChoice.OnlineReady) return null;
        var connection = _context.Database.GetDbConnection();
        var close = connection.State != ConnectionState.Open;
        if (close) await connection.OpenAsync(cancellationToken);
        long? jobId = null;
        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = @"
WITH NextJob AS
(
    SELECT TOP (1) Id
    FROM dbo.DocumentAiJob WITH (UPDLOCK, READPAST, ROWLOCK)
    WHERE QueueName = @queue
      AND ((Status = N'Queued' AND (NextAttemptDate IS NULL OR NextAttemptDate <= GETDATE()))
           OR (Status = N'Running' AND LeaseExpiresDate < GETDATE()))
    ORDER BY Priority, Id
)
UPDATE j SET
    Status = N'Running', Stage = N'Leased', LeaseOwner = @worker,
    LeaseExpiresDate = DATEADD(SECOND, @leaseSeconds, GETDATE()),
    HeartbeatDate = GETDATE(), StartedDate = ISNULL(StartedDate, GETDATE()),
    Attempts = Attempts + 1
OUTPUT INSERTED.Id
FROM dbo.DocumentAiJob j
INNER JOIN NextJob n ON n.Id = j.Id;";
            AddParameter(command, "@queue", _options.QueueName);
            AddParameter(command, "@worker", _options.WorkerId);
            AddParameter(command, "@leaseSeconds", _options.LeaseSeconds);
            var scalar = await command.ExecuteScalarAsync(cancellationToken);
            jobId = scalar == null || scalar == DBNull.Value ? null : Convert.ToInt64(scalar);
        }
        finally
        {
            if (close && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
        return jobId.HasValue
            ? await _context.DocumentAiJobs
                .Include(job => job.ProcessingItem).ThenInclude(item => item!.Batch)
                .FirstOrDefaultAsync(job => job.Id == jobId, cancellationToken)
            : null;
    }

    public async Task ProcessAsync(DocumentAiJob job, CancellationToken cancellationToken)
    {
        try
        {
            if (_options.Choice.Mode == "online" && !job.ConfigurationVersion.StartsWith("online:", StringComparison.Ordinal))
                throw new InvalidOperationException("AI_REANALYSIS_REQUIRED");
            var item = job.ProcessingItem
                ?? throw new InvalidOperationException("AI_PROCESSING_ITEM_REQUIRED");
            var path = item.PhysicalStoragePath;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                throw new FileNotFoundException("AI_STAGED_FILE_UNAVAILABLE");
            job.ModelName = _options.VisionModel;
            job.EmbeddingModelName = _options.EmbeddingModel;
            var pages = RenderPages(path);
            if (pages.Count > _options.MaxPages)
                throw new InvalidOperationException("AI_PAGE_LIMIT_EXCEEDED");
            job.Stage = "OcrAndExtraction";
            await SaveAsync(job, cancellationToken);

            var analyses = new List<(int Page, OllamaPageAnalysis Analysis)>();
            foreach (var page in pages)
            {
                var analysis = await _ollama.AnalyzePageAsync(
                    page.Bytes,
                    job.AiProfile ?? "AutoDetect",
                    DeserializeLanguages(job.LanguagesJson),
                    cancellationToken);
                analyses.Add((page.Page, analysis));
                await ReplacePageResultAsync(job.Id, page.Page, analysis, cancellationToken);
            }

            job.Stage = "IdentityReconciliation";
            await SaveAsync(job, cancellationToken);
            var identity = MergeIdentity(analyses.Select(item => item.Analysis));
            var complete = HasSufficientIdentity(identity);
            var candidates = await ReconcileAsync(identity, analyses, cancellationToken);
            await ReplaceCandidatesAsync(job.Id, candidates, cancellationToken);
            if (candidates.Count > 0 && item.Id > 0)
            {
                item.SuggestedPatientId = candidates[0].PatientId;
                item.SuggestedPatientName = candidates[0].PatientName;
                item.SuggestedUhid = candidates[0].RegistrationNo;
            }

            job.Stage = "SemanticIndexing";
            await SaveAsync(job, cancellationToken);
            await ReplaceChunksAsync(job, analyses, cancellationToken);

            job.Status = "Completed";
            job.Stage = "AwaitingReview";
            job.ReviewState = candidates.Count == 0
                ? (complete ? "NoCandidate" : "NeedsMoreEvidence")
                : (complete ? "Ready" : "NeedsMoreEvidence");
            job.LeaseOwner = null;
            job.LeaseExpiresDate = null;
            job.CompletedDate = DateTime.UtcNow;
            job.LastErrorCode = null;
            job.LastErrorMessage = null;
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            await FailOrRetryAsync(job, ex, cancellationToken);
        }
    }

    private async Task FailOrRetryAsync(
        DocumentAiJob job, Exception exception, CancellationToken cancellationToken)
    {
        var code = exception is TimeoutException || exception is OperationCanceledException
            ? "OLLAMA_TIMEOUT"
            : exception is InvalidDataException
                ? exception.Message
                : exception is HttpRequestException
                    ? "OLLAMA_UNAVAILABLE"
                    : SafeErrorCode(exception.Message);
        var retry = job.Attempts < Math.Max(0, _options.MaxAttempts) &&
                    code is "OLLAMA_TIMEOUT" or "OLLAMA_UNAVAILABLE";
        job.Status = retry ? "Queued" : "Failed";
        job.Stage = retry ? "RetryScheduled" : "Failed";
        job.LastErrorCode = code;
        job.LastErrorMessage = code;
        job.LeaseOwner = null;
        job.LeaseExpiresDate = null;
        job.HeartbeatDate = DateTime.UtcNow;
        job.NextAttemptDate = DateTime.UtcNow.AddSeconds(Math.Min(300, 10 * (int)Math.Pow(2, Math.Max(0, job.Attempts - 1))));
        if (!retry) job.CompletedDate = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogWarning(
            "Document AI job {JobId} failed with code {ErrorCode}; retry={Retry}.",
            job.Id, code, retry);
    }

    private async Task SaveAsync(DocumentAiJob job, CancellationToken cancellationToken)
    {
        job.HeartbeatDate = DateTime.UtcNow;
        job.LeaseExpiresDate = DateTime.UtcNow.AddSeconds(_options.LeaseSeconds);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private List<RenderedPage> RenderPages(string path)
    {
        var pages = new List<RenderedPage>();
        if (Path.GetExtension(path).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            var images = Conversion.ToImages(
                File.ReadAllBytes(path), null, new RenderOptions { Dpi = _options.ImageDpi });
            var number = 0;
            foreach (var bitmap in images)
            {
                using (bitmap)
                using (var image = SKImage.FromBitmap(bitmap))
                using (var encoded = image.Encode(SKEncodedImageFormat.Jpeg, 90))
                    pages.Add(new RenderedPage(++number, encoded.ToArray()));
                if (pages.Count >= _options.MaxPages) break;
            }
        }
        else
        {
            pages.Add(new RenderedPage(1, File.ReadAllBytes(path)));
        }
        return pages;
    }

    private async Task ReplacePageResultAsync(
        long jobId, int page, OllamaPageAnalysis analysis, CancellationToken cancellationToken)
    {
        var existing = await _context.DocumentAiPageResults
            .FirstOrDefaultAsync(item => item.JobId == jobId && item.PageNumber == page, cancellationToken);
        if (existing == null)
        {
            existing = new DocumentAiPageResult { JobId = jobId, PageNumber = page };
            _context.DocumentAiPageResults.Add(existing);
        }
        existing.OcrText = analysis.Text;
        existing.EvidenceJson = JsonSerializer.Serialize(analysis.Evidence);
        existing.ExtractionJson = JsonSerializer.Serialize(analysis.Identity);
        existing.QualityJson = analysis.Quality.ValueKind == JsonValueKind.Undefined
            ? "{}" : analysis.Quality.GetRawText();
        existing.Confidence = Math.Clamp(analysis.Confidence, 0, 100);
        existing.ModelName = _options.VisionModel;
        existing.ConfigurationVersion = _options.ConfigurationVersion;
        existing.CreatedDate = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task<List<DocumentAiCandidate>> ReconcileAsync(
        IReadOnlyDictionary<string, string?> identity,
        IReadOnlyList<(int Page, OllamaPageAnalysis Analysis)> analyses,
        CancellationToken cancellationToken)
    {
        var exact = Normalize(identity.GetValueOrDefault("uhid") ??
                              identity.GetValueOrDefault("registrationNumber"));
        var visitNumber = Normalize(identity.GetValueOrDefault("visitNumber"));
        var policyNumber = Normalize(identity.GetValueOrDefault("policyNumber"));
        var aadhaar = Normalize(identity.GetValueOrDefault("aadhaarNumber"));
        var pan = Normalize(identity.GetValueOrDefault("panNumber"));
        var passport = Normalize(identity.GetValueOrDefault("passportNumber"));
        var drivingLicence = Normalize(identity.GetValueOrDefault("drivingLicenceNumber"));
        var mobile = Digits(identity.GetValueOrDefault("mobile"));
        var abha = Normalize(identity.GetValueOrDefault("abhaNumber"));
        var name = identity.GetValueOrDefault("name") ?? string.Empty;
        var dob = ParseDate(identity.GetValueOrDefault("dateOfBirth"));

        var baseQuery = _context.Registrations.AsNoTracking().AsQueryable();
        if (!string.IsNullOrEmpty(exact) || !string.IsNullOrEmpty(aadhaar) ||
            !string.IsNullOrEmpty(pan) || !string.IsNullOrEmpty(passport) ||
            !string.IsNullOrEmpty(drivingLicence) || !string.IsNullOrEmpty(mobile) ||
            !string.IsNullOrEmpty(visitNumber) || !string.IsNullOrEmpty(policyNumber) ||
            !string.IsNullOrEmpty(name) || dob.HasValue)
        {
            baseQuery = baseQuery.Where(registration =>
                (!string.IsNullOrEmpty(exact) &&
                 (registration.RegNo ?? "").Replace("-", "").Replace(" ", "") == exact) ||
                (!string.IsNullOrEmpty(aadhaar) &&
                 (registration.AadharCardNo ?? "").Replace("-", "").Replace(" ", "") == aadhaar) ||
                (!string.IsNullOrEmpty(pan) &&
                 (registration.PanCardNo ?? "").Replace("-", "").Replace(" ", "") == pan) ||
                (!string.IsNullOrEmpty(passport) &&
                 (registration.MedTourismPassportNo ?? "").Replace("-", "").Replace(" ", "") == passport) ||
                (!string.IsNullOrEmpty(drivingLicence) &&
                 (registration.EmgDrivingLicenceNo ?? "").Replace("-", "").Replace(" ", "") == drivingLicence) ||
                (!string.IsNullOrEmpty(mobile) && registration.MobileNo == mobile) ||
                (dob.HasValue && registration.DateofBirth == dob) ||
                (!string.IsNullOrEmpty(name) &&
                 ((registration.FirstName ?? "") + " " + (registration.LastName ?? "")).Contains(name)));
        }
        var registrations = await baseQuery.Take(500).ToListAsync(cancellationToken);
        if (!string.IsNullOrEmpty(visitNumber) || !string.IsNullOrEmpty(policyNumber))
        {
            var admissionMatches = await _context.Admissions.AsNoTracking()
                .Where(admission => admission.RegId.HasValue &&
                    ((!string.IsNullOrEmpty(visitNumber) &&
                      (admission.Ipdno ?? "").Replace("-", "").Replace(" ", "") == visitNumber) ||
                     (!string.IsNullOrEmpty(policyNumber) &&
                      (admission.PolicyNo ?? "").Replace("-", "").Replace(" ", "") == policyNumber)))
                .Select(admission => admission.RegId!.Value)
                .Distinct()
                .ToListAsync(cancellationToken);
            if (admissionMatches.Count > 0)
            {
                var matched = await _context.Registrations.AsNoTracking()
                    .Where(value => admissionMatches.Contains(value.RegId))
                    .ToListAsync(cancellationToken);
                registrations = registrations.UnionBy(matched, value => value.RegId).ToList();
            }
        }
        if (!string.IsNullOrEmpty(abha))
        {
            var abhaMatches = await _context.TPatientAbhaInformations.AsNoTracking()
                .Where(value => value.AbhaNumber.Replace("-", "").Replace(" ", "") == abha &&
                    value.IsActive != false)
                .Select(value => value.RegId).ToListAsync(cancellationToken);
            if (abhaMatches.Count > 0)
            {
                var matched = await _context.Registrations.AsNoTracking()
                    .Where(value => abhaMatches.Contains(value.RegId)).ToListAsync(cancellationToken);
                registrations = registrations.UnionBy(matched, value => value.RegId).ToList();
            }
        }

        var ids = registrations.Select(value => value.RegId).ToList();
        var admissions = ids.Count == 0
            ? new List<Admission>()
            : await _context.Admissions.AsNoTracking()
                .Where(value => value.RegId.HasValue && ids.Contains(value.RegId.Value))
                .OrderByDescending(value => value.AdmissionDate)
                .ToListAsync(cancellationToken);
        var abhaByReg = await _context.TPatientAbhaInformations.AsNoTracking()
            .Where(value => ids.Contains(value.RegId) && value.IsActive != false)
            .ToListAsync(cancellationToken);

        var ranked = new List<(Registration Registration, decimal Score, List<object> Evidence)>();
        foreach (var registration in registrations)
        {
            var evidence = new List<object>();
            decimal score = 0;
            void Add(decimal weight, string field, bool exactMatch)
            {
                if (!exactMatch) return;
                score += weight;
                evidence.Add(new { field, match = "exact", weight });
            }
            Add(300, "uhid", !string.IsNullOrEmpty(exact) &&
                string.Equals(Normalize(registration.RegNo), exact, StringComparison.OrdinalIgnoreCase));
            Add(300, "aadhaarNumber", !string.IsNullOrEmpty(aadhaar) &&
                string.Equals(Normalize(registration.AadharCardNo), aadhaar, StringComparison.Ordinal));
            Add(300, "panNumber", !string.IsNullOrEmpty(pan) &&
                string.Equals(Normalize(registration.PanCardNo), pan, StringComparison.OrdinalIgnoreCase));
            Add(250, "passportNumber", !string.IsNullOrEmpty(passport) &&
                string.Equals(Normalize(registration.MedTourismPassportNo), passport, StringComparison.OrdinalIgnoreCase));
            Add(250, "drivingLicenceNumber", !string.IsNullOrEmpty(drivingLicence) &&
                string.Equals(Normalize(registration.EmgDrivingLicenceNo), drivingLicence, StringComparison.OrdinalIgnoreCase));
            Add(300, "abhaNumber", !string.IsNullOrEmpty(abha) &&
                abhaByReg.Any(value => value.RegId == registration.RegId &&
                    string.Equals(Normalize(value.AbhaNumber), abha, StringComparison.OrdinalIgnoreCase)));
            Add(80, "mobile", !string.IsNullOrEmpty(mobile) &&
                string.Equals(Digits(registration.MobileNo), mobile, StringComparison.Ordinal));
            Add(100, "dateOfBirth", dob.HasValue && registration.DateofBirth?.Date == dob.Value.Date);
            var registrationAdmissions = admissions
                .Where(value => value.RegId == registration.RegId).ToList();
            Add(200, "visitNumber", !string.IsNullOrEmpty(visitNumber) &&
                registrationAdmissions.Any(value =>
                    string.Equals(Normalize(value.Ipdno), visitNumber,
                        StringComparison.Ordinal)));
            Add(180, "policyNumber", !string.IsNullOrEmpty(policyNumber) &&
                registrationAdmissions.Any(value =>
                    string.Equals(Normalize(value.PolicyNo), policyNumber,
                        StringComparison.Ordinal)));

            var fullName = string.Join(' ', new[]
            {
                registration.FirstName, registration.MiddleName, registration.LastName
            }.Where(value => !string.IsNullOrWhiteSpace(value)));
            var nameScore = NameSimilarity(name, fullName);
            if (nameScore > 0)
            {
                score += nameScore;
                evidence.Add(new { field = "name", match = "weighted", weight = nameScore, similarity = nameScore / 120m });
            }
            if (score > 0) ranked.Add((registration, score, evidence));
        }

        return ranked.OrderByDescending(value => value.Score)
            .ThenBy(value => value.Registration.RegId)
            .Take(10)
            .Select((value, index) => new DocumentAiCandidate
            {
                Rank = index + 1,
                PatientId = value.Registration.RegId,
                AdmissionId = admissions.FirstOrDefault(item =>
                    item.RegId == value.Registration.RegId &&
                    ((!string.IsNullOrEmpty(visitNumber) &&
                      string.Equals(Normalize(item.Ipdno), visitNumber,
                          StringComparison.Ordinal)) ||
                     (!string.IsNullOrEmpty(policyNumber) &&
                      string.Equals(Normalize(item.PolicyNo), policyNumber,
                          StringComparison.Ordinal))))?.AdmissionId
                    ?? admissions.FirstOrDefault(
                        item => item.RegId == value.Registration.RegId)?.AdmissionId,
                PatientName = string.Join(' ', new[]
                {
                    value.Registration.FirstName, value.Registration.MiddleName, value.Registration.LastName
                }.Where(item => !string.IsNullOrWhiteSpace(item))),
                RegistrationNo = value.Registration.RegNo,
                Score = ClampPersistedScore(value.Score),
                EvidenceJson = JsonSerializer.Serialize(value.Evidence),
                Status = "Suggested",
                CreatedDate = DateTime.UtcNow
            }).ToList();
    }

    private async Task ReplaceCandidatesAsync(
        long jobId, List<DocumentAiCandidate> candidates, CancellationToken cancellationToken)
    {
        var old = _context.DocumentAiCandidates.Where(item => item.JobId == jobId);
        _context.DocumentAiCandidates.RemoveRange(old);
        foreach (var candidate in candidates)
            candidate.JobId = jobId;
        await _context.DocumentAiCandidates.AddRangeAsync(candidates, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task ReplaceChunksAsync(
        DocumentAiJob job,
        IReadOnlyList<(int Page, OllamaPageAnalysis Analysis)> analyses,
        CancellationToken cancellationToken)
    {
        var old = _context.DocumentAiChunks.Where(item => item.JobId == job.Id);
        _context.DocumentAiChunks.RemoveRange(old);
        foreach (var (page, analysis) in analyses)
        {
            var chunks = SplitChunks(analysis.Text);
            for (var index = 0; index < chunks.Count; index++)
            {
                var text = chunks[index];
                var embedding = await _ollama.EmbedAsync(text, cancellationToken);
                _context.DocumentAiChunks.Add(new DocumentAiChunk
                {
                    JobId = job.Id,
                    DocumentId = job.DocumentId,
                    PageNumber = page,
                    ChunkIndex = index,
                    Text = text,
                    EmbeddingJson = JsonSerializer.Serialize(embedding),
                    EmbeddingDimensions = embedding.Count,
                    EmbeddingModel = _options.EmbeddingModel,
                    Citation = $"processing-item:{job.ProcessingItemId}:page:{page}:chunk:{index + 1}",
                    CreatedDate = DateTime.UtcNow
                });
            }
        }
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static Dictionary<string, string?> MergeIdentity(
        IEnumerable<OllamaPageAnalysis> analyses)
    {
        var result = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (var analysis in analyses)
        foreach (var value in analysis.Identity)
            if (!string.IsNullOrWhiteSpace(value.Value) && !result.ContainsKey(value.Key))
                result[value.Key] = value.Value?.Trim();
        return result;
    }

    private bool HasSufficientIdentity(IReadOnlyDictionary<string, string?> identity)
    {
        var meaningful = identity.Count(value => !string.IsNullOrWhiteSpace(value.Value));
        if (meaningful < _options.MinimumRequiredIdentityFields)
            return false;
        if (!_options.RequireNameWithDobOrIdentifier)
            return true;
        if (string.IsNullOrWhiteSpace(identity.GetValueOrDefault("name")))
            return false;
        return !string.IsNullOrWhiteSpace(identity.GetValueOrDefault("dateOfBirth")) ||
               new[]
               {
                   "uhid", "registrationNumber", "abhaNumber", "aadhaarNumber",
                   "panNumber", "passportNumber", "drivingLicenceNumber",
                   "voterIdNumber", "policyNumber"
               }.Any(key => !string.IsNullOrWhiteSpace(identity.GetValueOrDefault(key)));
    }

    private static List<string> SplitChunks(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return new List<string>();
        var normalized = text.Replace("\r", " ").Replace("\n", " ");
        var chunks = new List<string>();
        for (var index = 0; index < normalized.Length; index += 900)
            chunks.Add(normalized.Substring(index, Math.Min(900, normalized.Length - index)).Trim());
        return chunks.Where(value => value.Length > 0).ToList();
    }

    public static decimal NameSimilarity(string left, string right)
    {
        var source = Tokens(left);
        var target = Tokens(right);
        if (source.Count == 0 || target.Count == 0) return 0;
        var exact = source.Intersect(target, StringComparer.OrdinalIgnoreCase).Count();
        var weighted = exact / (decimal)Math.Max(source.Count, target.Count) * 120;
        var distance = Levenshtein(string.Join(' ', source), string.Join(' ', target));
        var max = Math.Max(string.Join(' ', source).Length, string.Join(' ', target).Length);
        var fuzzy = max == 0 ? 0 : (1 - distance / (decimal)max) * 80;
        return Math.Round(Math.Max(weighted, fuzzy), 2);
    }

    private static List<string> Tokens(string value) =>
        new string((value ?? string.Empty).Where(char.IsLetterOrDigit)
            .Select(char.ToLowerInvariant).ToArray())
            .Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();

    private static int Levenshtein(string left, string right)
    {
        var row = Enumerable.Range(0, right.Length + 1).ToArray();
        for (var i = 1; i <= left.Length; i++)
        {
            var next = new int[right.Length + 1];
            next[0] = i;
            for (var j = 1; j <= right.Length; j++)
                next[j] = Math.Min(Math.Min(next[j - 1] + 1, row[j] + 1),
                    row[j - 1] + (left[i - 1] == right[j - 1] ? 0 : 1));
            row = next;
        }
        return row[right.Length];
    }

    private static string Normalize(string? value) =>
        new string((value ?? string.Empty)
            .Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant).ToArray());
    private static string Digits(string? value) =>
        new string((value ?? string.Empty).Where(char.IsDigit).ToArray());
    private static DateTime? ParseDate(string? value) =>
        DateTime.TryParse(value, out var result) ? result.Date : null;
    private static List<string> DeserializeLanguages(string? value)
    {
        try { return JsonSerializer.Deserialize<List<string>>(value ?? "[]") ?? new List<string>(); }
        catch (JsonException) { return new List<string> { "en", "hi", "mr" }; }
    }
    private static string SafeErrorCode(string value)
    {
        if (value == "AI_REANALYSIS_REQUIRED") return value;
        if (value.Contains("PAGE_LIMIT", StringComparison.OrdinalIgnoreCase))
            return "AI_PAGE_LIMIT_EXCEEDED";
        if (value.Contains("STAGED_FILE", StringComparison.OrdinalIgnoreCase))
            return "AI_STAGED_FILE_UNAVAILABLE";
        return "AI_PROCESSING_FAILED";
    }

    public static decimal ClampPersistedScore(decimal score) =>
        Math.Clamp(score, 0m, 1000m);
    private static void AddParameter(DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
    private sealed record RenderedPage(int Page, byte[] Bytes);
}
