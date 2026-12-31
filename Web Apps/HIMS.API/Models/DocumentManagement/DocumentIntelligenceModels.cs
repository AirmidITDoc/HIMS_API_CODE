namespace HIMS.API.Models.DocumentManagement
{
    /// <summary>Describes the locally configured document intelligence capabilities.</summary>
    public sealed record DocumentIntelligenceCapabilitiesResponse(
        string ContractVersion,
        bool Enabled,
        bool Available,
        string Phase,
        string Status,
        string ProcessingMode,
        string ConfigurationVersion,
        DocumentIntelligenceModelResponse Models,
        DocumentIntelligenceConfigurationResponse Configuration,
        IReadOnlyList<string> Features,
        IReadOnlyList<DocumentAiProfileResponse> IdentityProfiles,
        IReadOnlyList<string> Languages,
        DocumentAiWorkerHealthResponse WorkerHealth);

    /// <summary>Describes a supported identity-document profile.</summary>
    public sealed record DocumentAiProfileResponse(
        string Id,
        string Label,
        string? Description);

    /// <summary>Reports the last SQL lease heartbeat without exposing private endpoints.</summary>
    public sealed record DocumentAiWorkerHealthResponse(
        string Status,
        bool Configured,
        bool OllamaReachable,
        DateTimeOffset? LastHeartbeat,
        int QueuedJobs);

    /// <summary>Exposes non-sensitive model identifiers used for provenance.</summary>
    public sealed record DocumentIntelligenceModelResponse(
        string Ocr,
        string Classification,
        string Extraction,
        string Vision,
        string Embedding);

    /// <summary>Exposes non-secret processing limits and language configuration.</summary>
    public sealed record DocumentIntelligenceConfigurationResponse(
        string QueueName,
        IReadOnlyList<string> SupportedLanguages,
        long MaxFileBytes,
        int MaxPages,
        int MaxRetryAttempts,
        bool InferenceEnabled);

    /// <summary>Explains why a capability-gated document intelligence operation is unavailable.</summary>
    public sealed record DocumentIntelligenceUnavailableResponse(
        string State,
        string Code,
        string Message,
        string RequestId);

    /// <summary>Represents a configured dynamic metadata field.</summary>
    public sealed record DocumentMetadataDefinitionResponse(
        long Id,
        string Scope,
        long? HospitalId,
        long? UnitId,
        long? DocumentCategoryId,
        string FieldKey,
        string Label,
        string DataType,
        bool IsRequired,
        bool IsSensitive,
        string? MaskPolicy,
        int DisplayOrder);

    /// <summary>Represents an approved or pending dynamic value for one immutable version.</summary>
    public sealed record DocumentMetadataValueResponse(
        long Id,
        long DocumentVersionId,
        long DefinitionId,
        string FieldKey,
        string Label,
        string? Value,
        string? NormalizedValue,
        string Source,
        decimal? Confidence,
        bool IsApproved,
        DateTimeOffset CreatedAt);

    /// <summary>Represents an immutable document version.</summary>
    public sealed record DocumentVersionResponse(
        long Id,
        long DocumentId,
        int VersionNumber,
        long? ParentVersionId,
        long? ReplacesVersionId,
        string ContentHash,
        long FileSize,
        string? MimeType,
        string Source,
        int CreatedById,
        string CreatedByName,
        DateTimeOffset CreatedAt,
        string? Reason,
        bool LegalHold);

    /// <summary>Represents the durable state of an analysis job.</summary>
    public sealed record DocumentAiJobResponse(
        long Id,
        long? DocumentId,
        long? DocumentVersionId,
        long? ProcessingItemId,
        string JobType,
        string Status,
        string Stage,
        int Attempts,
        string ConfigurationVersion,
        string? LastErrorCode,
        DateTimeOffset RequestedAt,
        DateTimeOffset? StartedAt,
        DateTimeOffset? CompletedAt,
        DateTimeOffset? NextAttemptAt,
        string? AiProfile,
        IReadOnlyList<string> Languages,
        string? ReviewState,
        IReadOnlyList<DocumentAiPageResultResponse> Pages,
        IReadOnlyList<DocumentAiCandidateResponse> Candidates);

    /// <summary>Represents OCR, extraction, quality and evidence for one rendered page.</summary>
    public sealed record DocumentAiPageResultResponse(
        int PageNumber,
        string? OcrText,
        string EvidenceJson,
        string ExtractionJson,
        string QualityJson,
        decimal Confidence,
        string ModelName,
        string ConfigurationVersion);

    /// <summary>Represents a ranked patient candidate. Candidates are never auto-merged.</summary>
    public sealed record DocumentAiCandidateResponse(
        long Id,
        int Rank,
        long? PatientId,
        long? AdmissionId,
        string? PatientName,
        string? RegistrationNo,
        decimal Score,
        string EvidenceJson,
        string Status);

    /// <summary>Approves or rejects a ranked identity candidate.</summary>
    public sealed record ReviewDocumentAiCandidateRequest
    {
        public bool Approve { get; init; }
        public long? CategoryId { get; init; }
        public string? Reason { get; init; }
    }

    /// <summary>Records an Angular review decision without exposing persistence entities.</summary>
    public sealed record ReviewDocumentDecisionRequest
    {
        public string Decision { get; init; } = string.Empty;
        public string? Reason { get; init; }
        public long? CandidateId { get; init; }
        public string? JobId { get; init; }
        public long? CategoryId { get; init; }
    }

    /// <summary>Requests an authorized hybrid search of approved indexed documents.</summary>
    public sealed record IndexedDocumentSearchRequest
    {
        public string Query { get; init; } = string.Empty;
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }

    /// <summary>Represents one approved indexed document search result.</summary>
    public sealed record IndexedDocumentSearchItemResponse(
        long DocumentId,
        string FileName,
        string PatientNameMasked,
        string? Category,
        DateTimeOffset ApprovedAt,
        decimal Relevance,
        IReadOnlyList<DocumentQuestionCitationResponse> Citations);

    /// <summary>Returns a paged list of authorized approved indexed documents.</summary>
    public sealed record IndexedDocumentSearchResponse(
        IReadOnlyList<IndexedDocumentSearchItemResponse> Items,
        int TotalCount);

    /// <summary>Requests private, permission-scoped semantic document QA.</summary>
    public sealed record DocumentQuestionRequest
    {
        public string Question { get; init; } = string.Empty;
        public IReadOnlyList<long>? DocumentIds { get; init; }
        public long? DocumentId { get; init; }
        public int TopK { get; init; } = 5;
    }

    /// <summary>A grounded answer backed only by authorized document citations.</summary>
    public sealed record DocumentQuestionResponse(
        string Answer,
        bool EvidenceFound,
        IReadOnlyList<DocumentQuestionCitationResponse> Citations);

    /// <summary>One evidence citation returned to an authorized caller.</summary>
    public sealed record DocumentQuestionCitationResponse(
        long DocumentId,
        int PageNumber,
        string Excerpt);

    /// <summary>Requests a durable analysis job without performing inference in the API request.</summary>
    public sealed record QueueDocumentAnalysisRequest
    {
        public string? JobType { get; init; }
        public string? IdempotencyKey { get; init; }
    }
}
