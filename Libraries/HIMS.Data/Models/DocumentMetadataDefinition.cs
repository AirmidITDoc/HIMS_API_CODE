using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DocumentMetadataDefinition
    {
        public DocumentMetadataDefinition()
        {
            DocumentMetadataValues = new HashSet<DocumentMetadataValue>();
        }

        public long Id { get; set; }
        public string Scope { get; set; } = null!;
        public long? HospitalId { get; set; }
        public long? UnitId { get; set; }
        public long? DocumentCategoryId { get; set; }
        public string FieldKey { get; set; } = null!;
        public string Label { get; set; } = null!;
        public string DataType { get; set; } = null!;
        public bool IsRequired { get; set; }
        public string? ValidationExpression { get; set; }
        public string? OptionsJson { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsSensitive { get; set; }
        public string? MaskPolicy { get; set; }
        public bool? IsActive { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public int CreatedById { get; set; }
        public string CreatedByName { get; set; } = null!;
        public DateTime CreatedDate { get; set; }

        public virtual ICollection<DocumentMetadataValue> DocumentMetadataValues { get; set; }
    }
}
