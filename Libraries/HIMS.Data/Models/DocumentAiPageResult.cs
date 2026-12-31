using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DocumentAiPageResult
    {
        public long Id { get; set; }
        public long JobId { get; set; }
        public int PageNumber { get; set; }
        public string? OcrText { get; set; }
        public string? EvidenceJson { get; set; }
        public string? ExtractionJson { get; set; }
        public string? QualityJson { get; set; }
        public decimal Confidence { get; set; }
        public string ModelName { get; set; } = null!;
        public string ConfigurationVersion { get; set; } = null!;
        public DateTime CreatedDate { get; set; }

        public virtual DocumentAiJob Job { get; set; } = null!;
    }
}
