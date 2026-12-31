namespace HIMS.API.Models.DocumentManagement
{
    public sealed class BulkStickerSelection
    {
        public long PatientId { get; set; }
        public long AdmissionId { get; set; }
        public List<long> CategoryIds { get; set; } = new();
    }

    public sealed class BulkStickerRequest
    {
        public List<BulkStickerSelection> Requests { get; set; } = new();
    }

    public sealed class DocumentReassignmentRequest
    {
        public long PatientId { get; set; }
        public long AdmissionId { get; set; }
        public long CategoryId { get; set; }
    }

    public sealed class DocumentRetryRequest
    {
        public string ProcessingLevel { get; set; } = "Moderate";
    }

    public sealed class StickerReprintRequest
    {
        public List<string> TrackingIds { get; set; } = new();
    }

    public sealed class DocumentMergeRequest
    {
        public long TargetId { get; set; }
    }

    public sealed class ProcessingDashboardResponse
    {
        public int TodaysUploads { get; set; }
        public int TodaysDocuments { get; set; }
        public int StickersGeneratedToday { get; set; }
        public int PendingReview { get; set; }
        public int TotalDocumentsProcessed { get; set; }
        public int TotalQrDetected { get; set; }
        public int TotalBarcodeDetected { get; set; }
        public decimal SuccessRate { get; set; }
        public decimal FailureRate { get; set; }
        public int TotalUploadedFiles { get; set; }
        public int TotalPagesProcessed { get; set; }
        public int DocumentsCreated { get; set; }
        public int FailedDocuments { get; set; }
        public int DocumentsAutoClassified { get; set; }
        public int DuplicateDocuments { get; set; }
        public int PatientsIdentified { get; set; }
        public int ReprocessedDocuments { get; set; }
        public int ActiveBatches { get; set; }
        public decimal AverageProcessingTimeMs { get; set; }
        public decimal AveragePagesPerDocument { get; set; }
        public List<ProcessingCategorySummary> FailureReasons { get; set; } = new();
        public List<ProcessingCategorySummary> CategoryDistribution { get; set; } = new();
        public List<DashboardPatientSummary> PatientSummary { get; set; } = new();
        public List<DashboardTrendPoint> Trend { get; set; } = new();
        public List<ProcessingCategorySummary> StatusDistribution { get; set; } = new();
        public List<DetectionLevelPerformance> DetectionPerformance { get; set; } = new();
        public List<ProcessingBatchResponse> RecentBatches { get; set; } = new();
    }

    public sealed class DashboardTrendPoint
    {
        public DateTime Date { get; set; }
        public int Uploaded { get; set; }
        public int Completed { get; set; }
        public int Failed { get; set; }
        public int ReviewRequired { get; set; }
    }

    public sealed class DashboardPatientSummary
    {
        public long PatientId { get; set; }
        public string PatientName { get; set; } = "";
        public string Uhid { get; set; } = "";
        public int Uploaded { get; set; }
        public int Successful { get; set; }
        public int Failed { get; set; }
        public int ReviewRequired { get; set; }
        public long ProcessingMilliseconds { get; set; }
        public List<DashboardPatientFile> Files { get; set; } = new();
    }

    public sealed class DashboardPatientFile
    {
        public long Id { get; set; }
        public string FileName { get; set; } = "";
        public string? TrackingId { get; set; }
        public string? Category { get; set; }
        public int? SourcePageStart { get; set; }
        public int? SourcePageEnd { get; set; }
        public string Status { get; set; } = "";
        public string? ErrorMessage { get; set; }
        public DateTime UploadDate { get; set; }
    }

    public sealed class DetectionLevelPerformance
    {
        public string ProcessingLevel { get; set; } = "";
        public int TotalAttempts { get; set; }
        public int SuccessfulDocuments { get; set; }
        public int FailedDetections { get; set; }
        public decimal AverageProcessingTimeMs { get; set; }
    }

    public sealed class ProcessingBatchResponse
    {
        public long Id { get; set; }
        public string BatchNumber { get; set; } = "";
        public DateTime UploadDate { get; set; }
        public int UploadedById { get; set; }
        public string UploadedByName { get; set; } = "";
        public string Source { get; set; } = "";
        public string Status { get; set; } = "";
        public int Progress { get; set; }
        public int TotalFiles { get; set; }
        public int ProcessedFiles { get; set; }
        public int Successful { get; set; }
        public int Failed { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public long? ProcessingMilliseconds { get; set; }
        public string DuplicateAction { get; set; } = "";
        public string ProcessingLevel { get; set; } = "Moderate";
        public string IdentificationMode { get; set; } = "StickerOnly";
        public string? AiProfile { get; set; }
        public List<string> Languages { get; set; } = new();
        public int TotalPages { get; set; }
        public int ProcessedPages { get; set; }
        public ProcessingProgressResponse? CurrentProgress { get; set; }
        public long EventSequence { get; set; }
        public ProcessingSummaryResponse? Summary { get; set; }
        public List<ProcessingItemResponse>? Documents { get; set; }
    }

    public class ProcessingItemResponse
    {
        public long Id { get; set; }
        public string FileName { get; set; } = "";
        public long FileSize { get; set; }
        public int? SourcePageStart { get; set; }
        public int? SourcePageEnd { get; set; }
        public string? StoragePath { get; set; }
        public string Status { get; set; } = "";
        public string Identification { get; set; } = "";
        public string? DocumentTrackingId { get; set; }
        public string? BarcodeValue { get; set; }
        public decimal? Confidence { get; set; }
        public long? PatientId { get; set; }
        public string? PatientName { get; set; }
        public string? RegistrationNo { get; set; }
        public string? VisitNo { get; set; }
        public long? CategoryId { get; set; }
        public string? Category { get; set; }
        public string? ErrorMessage { get; set; }
        public string? FailureType { get; set; }
        public int Pages { get; set; } = 1;
        public int? DetectionRotationAngle { get; set; }
        public string? DetectionPreprocessingMethod { get; set; }
        public int? DetectionAttempts { get; set; }
        public string? ProcessingLevel { get; set; }
        public long? ProcessingMilliseconds { get; set; }
    }

    public sealed class ReviewDocumentResponse : ProcessingItemResponse
    {
        public long BatchId { get; set; }
        public string BatchNumber { get; set; } = "";
        public DateTime UploadDate { get; set; }
        public string UploadedByName { get; set; } = "";
        public string? PreviewUrl { get; set; }
        public long? SuggestedPatientId { get; set; }
        public string? SuggestedPatientName { get; set; }
        public string? SuggestedUhid { get; set; }
        public DocumentAiClassificationResponse? Classification { get; set; }
        public List<DocumentAiFieldResponse>? ExtractedFields { get; set; }
        public List<DocumentAiPatientCandidateResponse>? PatientCandidates { get; set; }
        public List<DocumentAiVisitCandidateResponse>? VisitCandidates { get; set; }
        public List<DocumentAiWarningResponse>? Warnings { get; set; }
        public List<DocumentAiEvidenceResponse>? Evidence { get; set; }
        public string? ApprovalStatus { get; set; }
        public bool Indexed { get; set; }
        public int? CurrentVersion { get; set; }
        public decimal? OcrConfidence { get; set; }
        public decimal? ClassificationConfidence { get; set; }
    }

    public sealed record DocumentAiClassificationResponse(
        long? CategoryId,
        string? Category,
        decimal? Confidence,
        string? ModelVersion);

    public sealed record DocumentAiFieldResponse(
        string Key,
        string Label,
        string? Value,
        string? MaskedValue,
        bool Sensitive,
        decimal? Confidence,
        int? PageNumber,
        DocumentAiEvidenceResponse? Evidence);

    public sealed record DocumentAiPatientCandidateResponse(
        int Rank,
        long CandidateId,
        string JobId,
        long PatientId,
        string PatientName,
        string UhidMasked,
        decimal Confidence,
        DocumentAiEvidenceResponse? Evidence);

    public sealed record DocumentAiVisitCandidateResponse(
        int Rank,
        long CandidateId,
        long JobId,
        long AdmissionId,
        long PatientId,
        string VisitNoMasked,
        decimal Confidence,
        DateTimeOffset? VisitDate,
        DocumentAiEvidenceResponse? Evidence);

    public sealed record DocumentAiWarningResponse(
        string Code,
        string Severity,
        string Message,
        int? PageNumber);

    public sealed record DocumentAiEvidenceResponse(
        int PageNumber,
        string? Excerpt,
        DocumentAiBoundingBoxResponse? BoundingBox);

    public sealed record DocumentAiBoundingBoxResponse(
        decimal X,
        decimal Y,
        decimal Width,
        decimal Height);

    public sealed class ProcessingProgressResponse
    {
        public long BatchId { get; set; }
        public string BatchNumber { get; set; } = "";
        public long Sequence { get; set; }
        public long? FileId { get; set; }
        public string? FileName { get; set; }
        public int? PageNumber { get; set; }
        public int TotalPages { get; set; }
        public int ProcessedPages { get; set; }
        public string ProcessingLevel { get; set; } = "Moderate";
        public string Stage { get; set; } = "";
        public string Status { get; set; } = "";
        public int ProgressPercentage { get; set; }
        public int? FileProgressPercentage { get; set; }
        public string? PatientName { get; set; }
        public string? RegistrationNo { get; set; }
        public string? VisitNo { get; set; }
        public string? Category { get; set; }
        public string? ErrorDetails { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public sealed class ProcessingSummaryResponse
    {
        public int TotalFiles { get; set; }
        public int TotalPages { get; set; }
        public int DocumentsCreated { get; set; }
        public int QrDetected { get; set; }
        public int BarcodeDetected { get; set; }
        public int SuccessfullyProcessed { get; set; }
        public int Failed { get; set; }
        public int ManualReviewRequired { get; set; }
        public int DuplicateDocuments { get; set; }
        public int PatientsProcessed { get; set; }
        public decimal DetectionSuccessRate { get; set; }
        public decimal FailurePercentage { get; set; }
        public string ProcessingLevel { get; set; } = "Moderate";
        public long AverageProcessingMilliseconds { get; set; }
        public long AveragePageProcessingMilliseconds { get; set; }
        public long TotalProcessingMilliseconds { get; set; }
        public List<ProcessingCategorySummary> CategorySummary { get; set; } = new();
        public List<ProcessingPatientSummary> PatientSummary { get; set; } = new();
    }

    public sealed class ProcessingCategorySummary
    {
        public string Category { get; set; } = "";
        public int Count { get; set; }
    }

    public sealed class ProcessingPatientSummary
    {
        public long PatientId { get; set; }
        public string PatientName { get; set; } = "";
        public string Uhid { get; set; } = "";
        public int Count { get; set; }
        public int Pages { get; set; }
    }

    public sealed class ProcessingAuditResponse
    {
        public long Id { get; set; }
        public string Action { get; set; } = "";
        public string ActivityType { get; set; } = "";
        public string? BatchNumber { get; set; }
        public string? TrackingId { get; set; }
        public string? PatientName { get; set; }
        public string? Category { get; set; }
        public string? FileName { get; set; }
        public string Status { get; set; } = "";
        public long UserId { get; set; }
        public string UserName { get; set; } = "";
        public DateTime Timestamp { get; set; }
        public string? Details { get; set; }
        public string? Source { get; set; }
        public string? StoragePath { get; set; }
        public int? SourcePageStart { get; set; }
        public int? SourcePageEnd { get; set; }
        public string? VisitNo { get; set; }
        public string? BarcodeValue { get; set; }
        public string? Detection { get; set; }
        public long? ProcessingMilliseconds { get; set; }
        public int? AppliedRotationAngle { get; set; }
        public string? PreprocessingMethod { get; set; }
        public int? DetectionAttempts { get; set; }
        public string? SaveStatus { get; set; }
        public string? ProcessingLevel { get; set; }
        public int? TotalFiles { get; set; }
        public int? TotalPages { get; set; }
    }

    public sealed class DocumentProcessingQuery
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? UploadedBy { get; set; }
        public string? BatchNumber { get; set; }
        public string? TrackingId { get; set; }
        public string? Patient { get; set; }
        public string? User { get; set; }
        public string? Action { get; set; }
        public string? Category { get; set; }
        public string? Status { get; set; }
        public string? Source { get; set; }
        public string? ProcessingLevel { get; set; }
        public string? FailureType { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
