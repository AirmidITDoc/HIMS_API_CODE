using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DocumentVersion
    {
        public DocumentVersion()
        {
            DocumentAiJobs = new HashSet<DocumentAiJob>();
            DocumentMetadataValues = new HashSet<DocumentMetadataValue>();
            InverseParentVersion = new HashSet<DocumentVersion>();
            InverseReplacesVersion = new HashSet<DocumentVersion>();
        }

        public long Id { get; set; }
        public long DocumentId { get; set; }
        public int VersionNumber { get; set; }
        public long? ParentVersionId { get; set; }
        public long? ReplacesVersionId { get; set; }
        public string FileLocator { get; set; } = null!;
        public string ContentHash { get; set; } = null!;
        public long FileSize { get; set; }
        public string? MimeType { get; set; }
        public string Source { get; set; } = null!;
        public int CreatedById { get; set; }
        public string CreatedByName { get; set; } = null!;
        public DateTime CreatedDate { get; set; }
        public string? Reason { get; set; }
        public bool LegalHold { get; set; }

        public virtual DocumentFile Document { get; set; } = null!;
        public virtual DocumentVersion? ParentVersion { get; set; }
        public virtual DocumentVersion? ReplacesVersion { get; set; }
        public virtual ICollection<DocumentAiJob> DocumentAiJobs { get; set; }
        public virtual ICollection<DocumentMetadataValue> DocumentMetadataValues { get; set; }
        public virtual ICollection<DocumentVersion> InverseParentVersion { get; set; }
        public virtual ICollection<DocumentVersion> InverseReplacesVersion { get; set; }
    }
}
