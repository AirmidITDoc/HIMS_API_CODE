using FluentValidation;
using HIMS.API.Validator;
using HIMS.Data.Models;

namespace HIMS.API.Models.OTManagement
{
    public class OTBillingModel
    {
        public long otbillingId { get; set; }
        public long Opipid { get; set; }
        public byte Opiptype { get; set; }
        public DateTime OtbillDate { get; set; }
        public string OtbillTime { get; set; }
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
        public virtual ICollection<OTBillingDetailsModel> TOtBillingDetails { get; set; }
    }
    public class OTBillingModelValidator : CommonDynamicValidator<OTBillingModel>
    {
        public OTBillingModelValidator()
        {

            RuleFor(x => x.Opipid).NotNull().NotEmpty().WithMessage("Opipid is required");
            RuleFor(x => x.Opiptype).NotNull().NotEmpty().WithMessage("OP IP Type is required");
            RuleFor(x => x.OtbillDate).NotNull().NotEmpty().WithMessage("OtbillDate is required");
            RuleFor(x => x.OtbillTime).NotNull().NotEmpty().WithMessage("OtbillTime is required");
            RuleFor(x => x.OtbookingId).NotNull().NotEmpty().WithMessage("OtbookingId is required");
            RuleFor(x => x.CreatedBy).NotNull().NotEmpty().WithMessage("CreatedBy is required");
        }
    }
}
