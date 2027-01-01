using FluentValidation;
using HIMS.API.Validator;

namespace HIMS.API.Models.OTManagement
{
    // Wrapper: frontend { "otbilling": { ... } } pathavto
    public class OTBillingRequest
    {
        public OTBillingModel? Otbilling { get; set; }
    }

    public class OTBillingModel
    {
        public long otbillingId { get; set; }
        public long Opipid { get; set; }
        public byte Opiptype { get; set; }
        public DateTime OtbillDate { get; set; }
        public string? OtbillTime { get; set; }
        public long OtbookingId { get; set; }
        public decimal SurgeryAmount { get; set; }
        public decimal? DiscPerc { get; set; }
        public decimal? DiscAmount { get; set; }
        public decimal? EmgAmount { get; set; }
        public decimal? HighRiskAmount { get; set; }
        public decimal SurgeryTotalAmount { get; set; }
        public long? SurgeonId { get; set; }
        public long? AnathesiaId { get; set; }
        public int CreatedBy { get; set; }
        public long? ChargeId { get; set; }
        public ICollection<OTBillingDetailsModel>? TOtBillingDetails { get; set; } = new List<OTBillingDetailsModel>();
        public ICollection<OTBillingDoctorInfoModel>? TOtBillingDoctorInfos { get; set; } = new List<OTBillingDoctorInfoModel>();
    }

    public class OTBillingModelValidator : CommonDynamicValidator<OTBillingModel>
    {
        public OTBillingModelValidator()
        {
            RuleFor(x => x.Opipid).GreaterThan(0).WithMessage("Opipid is required");
            RuleFor(x => x.Opiptype).InclusiveBetween((byte)0, (byte)1).WithMessage("OP IP Type is required");
            RuleFor(x => x.OtbillDate).NotEmpty().WithMessage("OtbillDate is required");
            RuleFor(x => x.OtbillTime).NotEmpty().WithMessage("OtbillTime is required");
            RuleFor(x => x.OtbookingId).GreaterThan(0).WithMessage("OtbookingId is required");
            RuleFor(x => x.TOtBillingDetails).NotEmpty().WithMessage("At least one billing detail is required");
        }
    }

    public class OTBillingRequestValidator : CommonDynamicValidator<OTBillingRequest>
    {
        public OTBillingRequestValidator()
        {
            RuleFor(x => x.Otbilling).NotNull().WithMessage("otbilling is required")
                .SetValidator(new OTBillingModelValidator()!);
        }
    }
    public class OTBillingDoctorInfoModel
    {
        public long OtbillDetDetId { get; set; }
        public long OtbillingDetId { get; set; }
        public long SurgeryId { get; set; }
        public long? ServiceId { get; set; }
        public long DoctorId { get; set; }
        public decimal? NetAmount { get; set; }
        public bool? IsPrimary { get; set; }
        public double? DoctorPercentage { get; set; }
        public decimal? DoctorShareAmt { get; set; }
    }
    public class OTBillingDoctorInfoModelValidator : CommonDynamicValidator<OTBillingDoctorInfoModel>
    {
        public OTBillingDoctorInfoModelValidator()
        {
            RuleFor(x => x.SurgeryId).GreaterThan(0).WithMessage("SurgeryId is required");
            RuleFor(x => x.DoctorId).GreaterThan(0).WithMessage("DoctorId is required");
            RuleFor(x => x.ServiceId).NotEmpty().WithMessage("ServiceId is required");
        }
    }
}