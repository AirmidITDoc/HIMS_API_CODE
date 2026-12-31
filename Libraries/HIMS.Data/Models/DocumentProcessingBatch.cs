using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DocumentProcessingBatch
    {
        public DocumentProcessingBatch()
        {
            DocumentProcessingItems = new HashSet<DocumentProcessingItem>();
        }

        public long Id { get; set; }
        public string BatchNumber { get; set; } = null!;
        public DateTime UploadDate { get; set; }
        public int UploadedById { get; set; }
        public string UploadedByName { get; set; } = null!;
        public string Source { get; set; } = null!;
        public string Status { get; set; } = null!;
        public int Progress { get; set; }
        public int TotalFiles { get; set; }
        public int ProcessedFiles { get; set; }
        public int Successful { get; set; }
        public int Failed { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public long? ProcessingMilliseconds { get; set; }
        public string DuplicateAction { get; set; } = null!;
        public string ProcessingLevel { get; set; } = null!;
        public int TotalPages { get; set; }
        public int ProcessedPages { get; set; }
        public long? CurrentFileId { get; set; }
        public string? CurrentFileName { get; set; }
        public int? CurrentPage { get; set; }
        public string? CurrentStage { get; set; }
        public long EventSequence { get; set; }
        public string IdentificationMode { get; set; } = null!;
        public string? AiProfile { get; set; }
        public string? LanguagesJson { get; set; }

        public virtual ICollection<DocumentProcessingItem> DocumentProcessingItems { get; set; }
    }
}
