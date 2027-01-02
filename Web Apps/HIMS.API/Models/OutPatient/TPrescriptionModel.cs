using FluentValidation;
using HIMS.Data.Models;

namespace HIMS.API.Models.OutPatient
{
    public class TPrescriptionModel
    {
        public long? OpdIpdIp { get; set; }
        public byte? OpdIpdType { get; set; }
        public DateTime? Date { get; set; }
        public string? Ptime { get; set; }
        public long? ClassId { get; set; }
        public long? GenericId { get; set; }
        public long? DrugId { get; set; }
        public long? DoseId { get; set; }
        public long? Days { get; set; }
        public string? Instruction { get; set; }
        public string? Remark { get; set; }
        public long? DoseOption2 { get; set; }
        public long? DaysOption2 { get; set; }
        public long? DoseOption3 { get; set; }
        public long? DaysOption3 { get; set; }
        public long? InstructionId { get; set; }
        public double? QtyPerDay { get; set; }
        public double? TotalQty { get; set; }
        public bool? IsClosed { get; set; }
        public bool? IsEnglishOrIsMarathi { get; set; }
        public string? ChiefComplaint { get; set; }
        public string? Diagnosis { get; set; }
        public string? Examination { get; set; }
        public string? Height { get; set; }
        public string? Pweight { get; set; }
        public string? Bmi { get; set; }
        public string? Bsl { get; set; }
        public string? SpO2 { get; set; }
        public string? Temp { get; set; }
        public string? Pulse { get; set; }
        public string? Bp { get; set; }
        public long? StoreId { get; set; }
        public long? PatientReferDocId { get; set; }
        public string? Advice { get; set; }
        public long? IsAddBy { get; set; }
        public string? Allergy { get; set; }
        public string? BloodGroup { get; set; }
        public long? DepartmentId { get; set; }
        public string? HistoryOfIllness { get; set; }
        public long? PrescDoctorId { get; set; }
        public string? DrugAllergy { get; set; }
        public string? AllergyRemark { get; set; }
        public long? RouteId { get; set; }
        public long? MethodId { get; set; }
        public string? ExternalReferDoctor { get; set; }
        public string? PresentHistoryOfIllness { get; set; }



    }
    public class RTPrescriptionModelValidator : AbstractValidator<TPrescriptionModel>
    {
        public RTPrescriptionModelValidator()
        {
            RuleFor(x => x.OpdIpdIp).NotNull().NotEmpty().WithMessage("OpdIpdIp is required");
            RuleFor(x => x.OpdIpdType).NotNull().NotEmpty().WithMessage("OpdIpdType is required");
            RuleFor(x => x.ClassId).NotNull().NotEmpty().WithMessage("ClassId is required");
            RuleFor(x => x.GenericId).NotNull().NotEmpty().WithMessage("GenericId is required");

        }
    }
    public class VisitFollowupDateUpdate
    {
        public long VisitId { get; set; }
        public DateTime FollowupDate { get; set; }
        public string? FollowUpReason { get; set; }
        public string? FollowUpDescription { get; set; }
        public long? FollowUpDepartmentId { get; set; }
        public long? FollowUpDoctorId { get; set; }

    }
    public class TOPRequestListModel
    {

        public long? OpIpId { get; set; }
        public long? ServiceId { get; set; }
    }
    public class TOPRequestListModelValidator : AbstractValidator<TOPRequestListModel>
    {
        public TOPRequestListModelValidator()
        {
            RuleFor(x => x.ServiceId).NotNull().NotEmpty().WithMessage("ServiceId is required");


        }
    }
    public class MOPCasepaperDignosisMasterModel
    {

        public long? VisitId { get; set; }
        public string? DescriptionName { get; set; }
        public string? DescriptionType { get; set; }
        public string? Icdcode { get; set; }
        public string? DiagnosisName { get; set; }

    }
    public class MOPCasepaperDignosisMasterModelValidator : AbstractValidator<MOPCasepaperDignosisMasterModel>
    {
        public MOPCasepaperDignosisMasterModelValidator()
        {
            RuleFor(x => x.DescriptionType).NotNull().NotEmpty().WithMessage("DescriptionType is required");
            RuleFor(x => x.DescriptionName).NotNull().NotEmpty().WithMessage("DescriptionName is required");
            RuleFor(x => x.Icdcode).NotNull().NotEmpty().WithMessage("Icdcode is required");
            RuleFor(x => x.DiagnosisName).NotNull().NotEmpty().WithMessage("DiagnosisName is required");



        }
    }

    public class ModelTPrescription
    {
        public List<TPrescriptionModel> TPrescription { get; set; }
        public VisitFollowupDateUpdate VisitDetails { get; set; }
        public List<TOPRequestListModel> TOPRequestList { get; set; }
        public List<MOPCasepaperDignosisMasterModel> MOPCasepaperDignosisMaster { get; set; }
        public OpprescriptionTemplate OpprescriptionTemplate { get; set; }
    }
    public class UpdatePrescriptionModel
    {
        public long PrecriptionId { get; set; }
        public long DoseId { get; set; }

    }
    public class UpdatePrescription
    {
        public long PrecriptionId { get; set; }
        public long GenericId { get; set; }

    }
    public class OpprescriptionTemplate
    {
        public long Opipid { get; set; }
        public int Opiptype { get; set; }
        public string PresTemplateDescription { get; set; } = null!;
        public string PresShortName { get; set; } = null!;
        public long VisitingDocId { get; set; }
        public long CreatedBy { get; set; }
        public long PresTemplateId { get; set; }
    }
    public class OpprescriptionTemplateModelValidator : AbstractValidator<TOpprescriptionTemplate>
    {
        public OpprescriptionTemplateModelValidator()
        {
            RuleFor(x => x.Opipid).NotNull().NotEmpty().WithMessage("Opipid is required");
            RuleFor(x => x.Opiptype).NotNull().NotEmpty().WithMessage("Opiptype is required");
            RuleFor(x => x.PresTemplateDescription).NotNull().NotEmpty().WithMessage("PresTemplateDescription is required");
            RuleFor(x => x.PresShortName).NotNull().NotEmpty().WithMessage("PresShortName is required");
            RuleFor(x => x.VisitingDocId).NotNull().NotEmpty().WithMessage("VisitingDocId is required");

        }
    }

}
