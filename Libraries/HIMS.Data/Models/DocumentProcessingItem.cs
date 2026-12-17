using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIMS.Data.Models
{
    public partial class DocumentProcessingItem
    {
        public long Id { get; set; }
        public long BatchId { get; set; }
        public string FileName { get; set; } = null!;
        public long FileSize { get; set; }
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
        public int? SourcePageStart { get; set; }
        public int? SourcePageEnd { get; set; }
        public string ProcessingLevel { get; set; } = "Moderate";
        [NotMapped] public int? DetectionRotationAngle { get; set; }
        [NotMapped] public string? DetectionPreprocessingMethod { get; set; }
        [NotMapped] public int? DetectionAttempts { get; set; }

        public virtual DocumentProcessingBatch Batch { get; set; } = null!;
    }
}
