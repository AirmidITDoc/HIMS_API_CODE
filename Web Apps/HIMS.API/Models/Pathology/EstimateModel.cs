using FluentValidation;
using HIMS.API.Models.Masters;
using HIMS.API.Validator;

namespace HIMS.API.Models.Pathology
{
    public class EstimateModel
    {
        public long EstimateId { get; set; }
        public long? UnitId { get; set; }
        public long? PrefixId { get; set; }
        public long? GenderId { get; set; }
        public long? PatientId { get; set; }
        public string? PatientName { get; set; }
        public string? MobileNo { get; set; }
        public string? EmailId { get; set; }
        public long? AgeYear { get; set; }
        public long? CityId { get; set; }
        public long? DoctorId { get; set; }
        public long? CompanyId { get; set; }
        public string? Comments { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? DiscAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public long? IsConverted { get; set; }
        public List<EstimateDetailModel> TEstimateDetails { get; set; }

    }
    public class EstimateModelModelValidator : CommonDynamicValidator<EstimateModel>
    {
        public EstimateModelModelValidator()
        {
            RuleFor(x => x.UnitId).NotNull().NotEmpty().WithMessage("UnitId is required");
            RuleFor(x => x.PrefixId).NotNull().NotEmpty().WithMessage("PrefixId is required");
            RuleFor(x => x.GenderId).NotNull().NotEmpty().WithMessage("GenderId is required");
            //RuleFor(x => x.PatientName).NotNull().NotEmpty().WithMessage("PatientName is required");
            RuleFor(x => x.MobileNo).NotNull().NotEmpty().WithMessage("MobileNo is required");
            RuleFor(x => x.AgeYear).NotNull().NotEmpty().WithMessage("AgeYear is required");
            RuleFor(x => x.TotalAmount).NotNull().NotEmpty().WithMessage("TotalAmount is required");
            RuleFor(x => x.NetAmount).NotNull().NotEmpty().WithMessage("NetAmount is required");
        }
    }

    public class EstimateDetailModel
    {
        public long EstimateDetId { get; set; }
        public long? EstimateId { get; set; }
        public long? ServiceId { get; set; }
        public decimal? Price { get; set; }
        public long? Qty { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? DiscAmount { get; set; }
        public decimal? NetAmount { get; set; }

    }

    public class EstimateDetailModelValidator : CommonDynamicValidator<EstimateDetailModel>
    {
        public EstimateDetailModelValidator()
        {
            RuleFor(x => x.EstimateId).NotNull().NotEmpty().WithMessage("EstimateId is required");
            RuleFor(x => x.ServiceId).NotNull().NotEmpty().WithMessage("ServiceId is required");
        }
    }

    public class EstimateCancelModel
    {
        public long EstimateId { get; set; }
        public long? IsCancelledBy { get; set; }
        public string? CancelledReason { get; set; }

    }
    public class EstimateCancelModelValidator : CommonDynamicValidator<EstimateCancelModel>
    {
        public EstimateCancelModelValidator()
        {
            RuleFor(x => x.EstimateId).NotNull().NotEmpty().WithMessage("EstimateId is required");
            RuleFor(x => x.IsCancelledBy).NotNull().NotEmpty().WithMessage("IsCancelledBy is required");
            RuleFor(x => x.CancelledReason).NotNull().NotEmpty().WithMessage("CancelledReason is required");
        }
    }
}
