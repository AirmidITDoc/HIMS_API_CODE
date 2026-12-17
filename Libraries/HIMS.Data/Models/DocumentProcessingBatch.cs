using System.ComponentModel.DataAnnotations.Schema;

namespace HIMS.Data.Models
{
    public partial class DocumentProcessingBatch
    {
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
        public virtual ICollection<DocumentProcessingItem> Items { get; set; } = new List<DocumentProcessingItem>();
    }

    public partial class DocumentProcessingItem
    {
        public long Id { get; set; }
        public long BatchId { get; set; }
        public string FileName { get; set; } = null!;
        public long FileSize { get; set; }
        public int? SourcePageStart { get; set; }
        public int? SourcePageEnd { get; set; }
        public string? FileHash { get; set; }
        public string Status { get; set; } = null!;
        public string Identification { get; set; } = null!;
        public string? DocumentTrackingId { get; set; }
        public string? BarcodeValue { get; set; }
        public decimal? Confidence { get; set; }
        public long? PatientId { get; set; }
        public string? PatientName { get; set; }
        public string? RegistrationNo { get; set; }
        public long? AdmissionId { get; set; }
        public string? VisitNo { get; set; }
        public long? CategoryId { get; set; }
        public string? Category { get; set; }
        public string? ErrorMessage { get; set; }
        public long? ProcessingMilliseconds { get; set; }
        public long? DocumentId { get; set; }
        public string? PhysicalStoragePath { get; set; }
        public string? OcrText { get; set; }
        public long? SuggestedPatientId { get; set; }
        public string? SuggestedPatientName { get; set; }
        public string? SuggestedUhid { get; set; }
        [NotMapped] public int? DetectionRotationAngle { get; set; }
        [NotMapped] public string? DetectionPreprocessingMethod { get; set; }
        [NotMapped] public int? DetectionAttempts { get; set; }
        public virtual DocumentProcessingBatch Batch { get; set; } = null!;
    }

    public partial class DocumentSticker
    {
        public long Id { get; set; }
        public string DocumentTrackingId { get; set; } = null!;
        public long PatientId { get; set; }
        public string PatientName { get; set; } = null!;
        public string Uhid { get; set; } = null!;
        public string RegistrationNo { get; set; } = null!;
        public long AdmissionId { get; set; }
        public string VisitNo { get; set; } = null!;
        public long CategoryId { get; set; }
        public string Category { get; set; } = null!;
        public string Payload { get; set; } = null!;
        public int GeneratedById { get; set; }
        public string GeneratedByName { get; set; } = null!;
        public DateTime GeneratedDate { get; set; }
    }
}
