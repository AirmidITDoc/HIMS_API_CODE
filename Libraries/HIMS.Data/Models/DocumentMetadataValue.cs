using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DocumentMetadataValue
    {
        public long Id { get; set; }
        public long DocumentVersionId { get; set; }
        public long DefinitionId { get; set; }
        public string? RawValue { get; set; }
        public string? NormalizedValue { get; set; }
        public string Source { get; set; } = null!;
        public decimal? Confidence { get; set; }
        public int? ReviewedById { get; set; }
        public string? ReviewedByName { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public virtual DocumentMetadataDefinition Definition { get; set; } = null!;
        public virtual DocumentVersion DocumentVersion { get; set; } = null!;
    }
}
