using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DocumentFile
    {
        public DocumentFile()
        {
            DocumentAiJobs = new HashSet<DocumentAiJob>();
            DocumentVersions = new HashSet<DocumentVersion>();
        }

        public long Id { get; set; }
        public long AdmissionId { get; set; }
        public long DocCatId { get; set; }
        public string OrgFileName { get; set; } = null!;
        public string SavedFileName { get; set; } = null!;
        public string? FileTags { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string DocNo { get; set; } = null!;
        public string FileKind { get; set; } = null!;
        public string FileSize { get; set; } = null!;
        public int? DocRunningNo { get; set; }
        public long? PatientId { get; set; }
        public string? RegistrationNo { get; set; }
        public string? VisitNo { get; set; }
        public string? OriginalFileName { get; set; }
        public string? PhysicalStoragePath { get; set; }
        public string? DocumentType { get; set; }
        public string? UploadedBy { get; set; }
        public DateTime? UploadDateTime { get; set; }
        public string? FileExtension { get; set; }
        public string? ScanUploadSource { get; set; }

        public virtual Admission Admission { get; set; } = null!;
        public virtual DocumentCategory DocCat { get; set; } = null!;
        public virtual ICollection<DocumentAiJob> DocumentAiJobs { get; set; }
        public virtual ICollection<DocumentVersion> DocumentVersions { get; set; }
    }
}
