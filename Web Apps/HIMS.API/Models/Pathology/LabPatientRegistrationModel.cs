using FluentValidation;
using HIMS.API.Models.Inventory;
using HIMS.API.Models.OPPatient;
using HIMS.API.Validator;
using HIMS.Data.Models;

namespace HIMS.API.Models.Pathology
{
  
    public class LabPatientRegistrationModels
    {
        public long LabPatientId { get; set; }
        public DateTime? RegDate { get; set; }
        public string? RegTime { get; set; }
        public long? UnitId { get; set; }
        //public string? LabRequestNo { get; set; }
        public long? LabPatRegId { get; set; }
        public long? PrefixId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public long? GenderId { get; set; }
        public DateTime? DateofBirth { get; set; }
        public string? MobileNo { get; set; }
        public string? AgeYear { get; set; }
        public string? AgeMonth { get; set; }
        public string? AgeDay { get; set; }
        public string Address { get; set; } = null!;
        public long? AdharCardNo { get; set; }
        public long? CityId { get; set; }
        public long? StateId { get; set; }
        public long? CountryId { get; set; }
        public long? PatientTypeId { get; set; }
        public long? TariffId { get; set; }
        public long? ClassId { get; set; }
        public long? DepartmentId { get; set; }
        public long? DoctorId { get; set; }
        public long? RefDocId { get; set; }
        public long? CompanyId { get; set; }
        public long? SubCompanyId { get; set; }
        public long? CampId { get; set; }
       

        public List<TLabTestRequestModel> TLabTestRequests { get; set; }

    }
    public class LabPatientRegistrationModelsValidator : AbstractValidator<LabPatientRegistrationModels>
    {
        public LabPatientRegistrationModelsValidator()
        {
            RuleFor(x => x.RegDate).NotNull().NotEmpty().WithMessage("RegDate is required");
            RuleFor(x => x.RegTime).NotNull().NotEmpty().WithMessage("RegTime is required");


        }
    }
    public class TLabTestRequestModel
    {
        public long LabTestRequestId { get; set; }
        public long? LabPatientId { get; set; }
        public long? LabServiceId { get; set; }
        public decimal? Price { get; set; }
        public long? Qty { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public decimal? PaidAmount { get; set; }
        public int? CreatedBy { get; set; }

    }
    public class TLabTestRequestModelValidator : AbstractValidator<TLabTestRequestModel>
    {
        public TLabTestRequestModelValidator()
        {
            RuleFor(x => x.LabServiceId).NotNull().NotEmpty().WithMessage("LabServiceId is required");
            RuleFor(x => x.TotalAmount).NotNull().NotEmpty().WithMessage("TotalAmount is required");


        }
    }
    public class LabPatientRegistrationModel
    {
        public DateTime? RegDate { get; set; }
        public string? RegTime { get; set; }
        public long? UnitId { get; set; }
        public long? PrefixId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public long? GenderId { get; set; }
        public string? MobileNo { get; set; }
        public DateTime? DateofBirth { get; set; }
        public string? AgeYear { get; set; }
        public string? AgeMonth { get; set; }
        public string? AgeDay { get; set; }
        public string? Address { get; set; }
        public long? CityId { get; set; }
        public long? StateId { get; set; }
        public long? CountryId { get; set; }
        public long? PatientTypeId { get; set; }
        public long? TariffId { get; set; }
        public long? ClassId { get; set; }
        public long? DepartmentId { get; set; }
        public long? DoctorId { get; set; }
        public long? RefDocId { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long LabPatientId { get; set; }
        public long LabPatRegId { get; set; }
        public long? AdharCardNo { get; set; }
        public long? CompanyId { get; set; }
        public long? SubCompanyId { get; set; }
        public long? CampId { get; set; }
        public long? PatientType { get; set; }
        public string? Comments { get; set; }
        public string? ReferByName { get; set; }
        public long? CompanyExecutiveId { get; set; }
        public long? LabAppointmentId { get; set; }
        public long? HomeCollectionId { get; set; }
        public long? SlotId { get; set; }
        public long? EstimateId { get; set; }
        public long? PatientUserId { get; set; }
        public string IsMobile { get; set; }

    }

    public class LabPatientRegistrationModelValidator : CommonDynamicValidator<LabPatientRegistrationModel>
    {
        public LabPatientRegistrationModelValidator()
        {
            RuleFor(x => x.PrefixId).NotNull().NotEmpty().WithMessage("PrefixId is required");
            RuleFor(x => x.RegDate).NotNull().NotEmpty().WithMessage("RegDate is required");
            RuleFor(x => x.GenderId).NotNull().NotEmpty().WithMessage("GenderId is required");
            RuleFor(x => x.FirstName).NotNull().NotEmpty().WithMessage("FirstName is required");
            RuleFor(x => x.PatientTypeId).NotNull().NotEmpty().WithMessage("PatientTypeId is required");
            RuleFor(x => x.TariffId).NotNull().NotEmpty().WithMessage("TariffId is required");
            RuleFor(x => x.ClassId).NotNull().NotEmpty().WithMessage("ClassId is required");
            RuleFor(x => x.LabPatRegId).NotNull().NotEmpty().WithMessage("LabPatRegId is required");
        }
    }
    public class OPBillIngLabModel
    {
        public int? OpdIpdId { get; set; }
        public long? RegNo { get; set; }
        public string? PatientName { get; set; }
        public string? Ipdno { get; set; }
        public long? AgeYear { get; set; }
        public long? AgeMonth { get; set; }
        public long? AgeDays { get; set; }
        public long? DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public long? WardId { get; set; }
        public long? BedId { get; set; }
        public bool? PatientType { get; set; }
        public string? CompanyName { get; set; }
        public decimal? CompanyAmt { get; set; }
        public decimal? PatientAmt { get; set; }
        public float? TotalAmt { get; set; }
        public float? ConcessionAmt { get; set; }
        public float? NetPayableAmt { get; set; }
        public float? PaidAmt { get; set; }
        public float? BalanceAmt { get; set; }
        public string? BillDate { get; set; }
        public int? OpdIpdType { get; set; }
        public int? AddedBy { get; set; }
        public float? TotalAdvanceAmount { get; set; }
        public decimal? AdvanceUsedAmount { get; set; }
        public string? BillTime { get; set; }
        public int? ConcessionReasonId { get; set; }
        public bool? IsSettled { get; set; }
        public bool? IsPrinted { get; set; }
        public bool? IsFree { get; set; }
        public int? CompanyId { get; set; }
        public int? TariffId { get; set; }
        public int? UnitId { get; set; }
        public int? InterimOrFinal { get; set; }
        public int? CompanyRefNo { get; set; }
        public int? ConcessionAuthorizationName { get; set; }
        public float? SpeTaxPer { get; set; }
        public float? SpeTaxAmt { get; set; }
        public int? CompDiscAmt { get; set; }
        public string? DiscComments { get; set; }
        public long? CashCounterId { get; set; }
        public long? CreatedBy { get; set; }
        public int BillNo { get; set; }
        public decimal? GovtApprovedAmt { get; set; }
        public List<ChargesModel> AddCharges { get; set; }
        public List<BillDetailsModel> BillDetails { get; set; }
        public List<Packcagechargesmodel?> Packcagecharges { get; set; }
        public OPPaymentModel? Payments { get; set; }
    }
    public class LabRegistrationModels
    {
        public LabPatientRegistrationModel LabPatientRegistration {  get; set; }
        public OPBillIngLabModel OPBillIngModels { get; set; }
        public List<TPaymentModel> TPayments { get; set; }


    }
    public  class TLabPatientRegistrationModel
    {
        public long LabPatientId { get; set; }
        public DateTime? RegDate { get; set; }
        public DateTime? RegTime { get; set; }
        public long? UnitId { get; set; }
        public string? LabRequestNo { get; set; }
        public long? LabPatRegId { get; set; }
        public long? PrefixId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public long? GenderId { get; set; }
        public DateTime? DateofBirth { get; set; }
        public string? MobileNo { get; set; }
        public string? AgeYear { get; set; }
        public string? AgeMonth { get; set; }
        public string? AgeDay { get; set; }
        public string Address { get; set; } = null!;
        public long? AdharCardNo { get; set; }
        public long? CityId { get; set; }
        public long? StateId { get; set; }
        public long? CountryId { get; set; }
        public long? PatientTypeId { get; set; }
        public long? TariffId { get; set; }
        public long? ClassId { get; set; }
        public long? DepartmentId { get; set; }
        public long? DoctorId { get; set; }
        public long? RefDocId { get; set; }
        public long? CompanyId { get; set; }
        public long? SubCompanyId { get; set; }
        public long? CampId { get; set; }
    }
    
}
