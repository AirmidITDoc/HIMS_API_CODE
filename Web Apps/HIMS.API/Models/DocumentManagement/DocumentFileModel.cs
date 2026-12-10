using FluentValidation;
using HIMS.API.Models.Common;
using HIMS.Data.Models;

namespace HIMS.API.Models.DocumentManagement
{
    public class DocumentFileModel
    {
        public long Id { get; set; }
        public long AdmissionId { get; set; }
        public long PatientId { get; set; }
        public string RegistrationNo { get; set; } = string.Empty;
        public string VisitNo { get; set; } = string.Empty;
        public long DocCatId { get; set; }
        public IFormFile? Document { get; set; }
        public long DocAdmissionId { get; set; }
        public string? OrgFileName { get; set; }
        public string? OriginalFileName { get; set; }
        public string? SavedFileName { get; set; }
        public string? FileTags { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int CreatedBy { get; set; }
        public string? UploadedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UploadDateTime { get; set; }
        public string? DocNo { get; set; } = null!;
        public string? FileKind { get; set; }
        public string? FileSize { get; set; }
        public string? FileExtension { get; set; }
        public string? DocumentType { get; set; }
        public string? ScanUploadSource { get; set; }
    }
    public class DocumentFileModelValidator : AbstractValidator<DocumentFileModel>
    {
        public DocumentFileModelValidator()
        {
            RuleFor(x => x.AdmissionId).GreaterThan(0).WithMessage("AdmissionId is required.");
            RuleFor(x => x.PatientId).GreaterThan(0).WithMessage("PatientId is required.");
            RuleFor(x => x.RegistrationNo).NotEmpty().WithMessage("RegistrationNo is required.");
            RuleFor(x => x.VisitNo).NotEmpty().WithMessage("VisitNo is required.");
            RuleFor(x => x.DocCatId).GreaterThan(0).WithMessage("DocCatId is required.");
            RuleFor(x => x.FileTags).MaximumLength(250);
            RuleFor(x => x.Document).NotNull().WithMessage("Document is required.").When(x => x.Id == 0);
            RuleFor(x => x).Must(x => !string.IsNullOrWhiteSpace(x.OrgFileName) ||
                                      !string.IsNullOrWhiteSpace(x.OriginalFileName) ||
                                      !string.IsNullOrWhiteSpace(x.Document?.FileName))
                .WithMessage("Original file name is required.").When(x => x.Id == 0);
            RuleFor(x => x).Must(x => !string.IsNullOrWhiteSpace(x.DocumentType) ||
                                      !string.IsNullOrWhiteSpace(x.FileKind))
                .WithMessage("DocumentType is required.").When(x => x.Id == 0);
        }
    }
}
