using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DocumentAiJob
    {
        public DocumentAiJob()
        {
            DocumentAiCandidates = new HashSet<DocumentAiCandidate>();
            DocumentAiChunks = new HashSet<DocumentAiChunk>();
            DocumentAiPageResults = new HashSet<DocumentAiPageResult>();
        }

        public long Id { get; set; }
        public long? DocumentId { get; set; }
        public long? DocumentVersionId { get; set; }
        public string JobType { get; set; } = null!;
        public string QueueName { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string Stage { get; set; } = null!;
        public int Priority { get; set; }
        public string? LeaseOwner { get; set; }
        public DateTime? LeaseExpiresDate { get; set; }
        public DateTime? HeartbeatDate { get; set; }
        public int Attempts { get; set; }
        public string ConfigurationVersion { get; set; } = null!;
        public string? IdempotencyKey { get; set; }
        public string? LastErrorCode { get; set; }
        public DateTime RequestedDate { get; set; }
        public int RequestedById { get; set; }
        public string RequestedByName { get; set; } = null!;
        public DateTime? StartedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DateTime? NextAttemptDate { get; set; }
        public byte[] RowVersion { get; set; } = null!;
        public long? ProcessingItemId { get; set; }
        public string? LastErrorMessage { get; set; }
        public string? AiProfile { get; set; }
        public string? LanguagesJson { get; set; }
        public string? ModelName { get; set; }
        public string? EmbeddingModelName { get; set; }
        public string? ReviewState { get; set; }
        public DateTime? ReviewedDate { get; set; }
        public int? ReviewedById { get; set; }
        public string? ReviewedByName { get; set; }

        public virtual DocumentFile? Document { get; set; }
        public virtual DocumentVersion? DocumentVersion { get; set; }
        public virtual DocumentProcessingItem? ProcessingItem { get; set; }
        public virtual ICollection<DocumentAiCandidate> DocumentAiCandidates { get; set; }
        public virtual ICollection<DocumentAiChunk> DocumentAiChunks { get; set; }
        public virtual ICollection<DocumentAiPageResult> DocumentAiPageResults { get; set; }
    }
}
