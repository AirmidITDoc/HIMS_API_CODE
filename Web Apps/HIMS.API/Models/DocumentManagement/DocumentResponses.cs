using HIMS.Data.DTO.OPPatient;
using HIMS.Data.Models;
using System.Globalization;
using System.Text.Json.Serialization;

namespace HIMS.API.Models.DocumentManagement
{
    public sealed class DocumentSearchItem
    {
        public long Id { get; set; }
        public long AdmissionId { get; set; }
        public long DocCatId { get; set; }
        public string OrgFileName { get; set; } = "";
        public string SavedFileName { get; set; } = "";
        public string? FileTags { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string DocNo { get; set; } = "";
        public string FileKind { get; set; } = "";
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public long? FileSize { get; set; }
        public string? CategoryName { get; set; }
        public long? PatientId { get; set; }
        public string? RegistrationNo { get; set; }
        public string? VisitNo { get; set; }
        public string? OriginalFileName { get; set; }
        public string? DocumentType { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public string? UploadedBy { get; set; }
        public DateTime? UploadDateTime { get; set; }
        public string? FileExtension { get; set; }
        public string? ScanUploadSource { get; set; }

        public static DocumentSearchItem FromDocument(DocumentFile d) => new()
        {
            Id = d.Id, AdmissionId = d.AdmissionId, DocCatId = d.DocCatId,
            OrgFileName = d.OrgFileName, SavedFileName = d.SavedFileName, FileTags = d.FileTags,
            IsActive = d.IsActive, IsDeleted = d.IsDeleted, CreatedBy = d.CreatedBy, CreatedDate = d.CreatedDate,
            DocNo = d.DocNo, FileKind = d.FileKind,
            FileSize = long.TryParse(d.FileSize, NumberStyles.Integer, CultureInfo.InvariantCulture, out var size) && size >= 0 ? size : null,
            CategoryName = d.CategoryName, PatientId = d.PatientId, RegistrationNo = d.RegistrationNo,
            VisitNo = d.VisitNo, OriginalFileName = d.OriginalFileName, DocumentType = d.DocumentType,
            UploadedBy = d.UploadedBy, UploadDateTime = d.UploadDateTime,
            FileExtension = d.FileExtension, ScanUploadSource = d.ScanUploadSource
        };
    }

    public sealed class DocumentPatient
    {
        public long Id { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)] public string? FirstName { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)] public string? LastName { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)] public string? MiddleName { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)] public string? RegNo { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)] public string? MobileNo { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)] public int? AgeYear { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)] public string? Gender { get; set; }
        public string PhotoInitials { get; set; } = "";
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)] public DateTime? DateofBirth { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)] public DateTime? LastVisitDate { get; set; }
        public string? Mobile { get; set; }
        public string? AgeMonth { get; set; }
        public string? AgeDay { get; set; }
        public string? EmailId { get; set; }
        public long RegId { get; set; }
        public string? AadharCardNo { get; set; }
        public long? GenderId { get; set; }
        public long? AbhaTranId { get; set; }

        public static DocumentPatient FromRegistration(RegistrationAutoCompleteDto p) => new()
        {
            Id = p.Id, FirstName = p.FirstName, LastName = p.LastName, MiddleName = p.MiddleName,
            RegNo = p.RegNo, MobileNo = p.MobileNo,
            AgeYear = int.TryParse(p.AgeYear, NumberStyles.Integer, CultureInfo.InvariantCulture, out var age) && age >= 0 ? age : null,
            Gender = p.Gender, PhotoInitials = p.PhotoInitials ?? "",
            DateofBirth = p.DateofBirth, LastVisitDate = p.LastVisitDate,
            Mobile = p.Mobile, AgeMonth = p.AgeMonth, AgeDay = p.AgeDay, EmailId = p.EmailId,
            RegId = p.RegId, AadharCardNo = p.AadharCardNo, GenderId = p.GenderId, AbhaTranId = p.AbhaTranId
        };
    }

    public sealed class DocumentAuditItem
    {
        public long Id { get; set; }
        public long? DocumentId { get; set; }
        public string Action { get; set; } = "";
        public string? FileName { get; set; }
        public string? Details { get; set; }
        public long ActionById { get; set; }
        public string? ActionByName { get; set; }
        public DateTime ActionDate { get; set; }
        public static DocumentAuditItem FromAudit(DocumentAuditLog item) => new()
        {
            Id = item.Id, DocumentId = item.DocumentId, Action = item.Action,
            FileName = item.FileName, Details = item.Details, ActionById = item.ActionById,
            ActionByName = item.ActionByName, ActionDate = item.ActionDate
        };
    }
}
