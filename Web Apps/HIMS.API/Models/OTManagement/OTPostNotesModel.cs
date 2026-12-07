using FluentValidation;
using HIMS.API.Validator;

namespace HIMS.API.Models.OTManagement
{
    public class OTPostNotesModel
    {
        public long? OtpostNotesId { get; set; }
        public long OtbookingId { get; set; }
        public long Opipid { get; set; }
        public byte Opiptype { get; set; }
        public string? Otprocedure { get; set; }
        public string? Findings { get; set; }
        public string? Diagnosis { get; set; }
        public string? Complications { get; set; }
        public string? Drain { get; set; }
        public string? Dressing { get; set; }
        public string? Instructions { get; set; }

    }
    public class OTPostNotesModelValidator : CommonDynamicValidator<OTPostNotesModel>
    {
        public OTPostNotesModelValidator()
        {

            RuleFor(x => x.Opipid).NotNull().NotEmpty().WithMessage("Opipid is required");
            RuleFor(x => x.OtpostNotesId).NotNull().NotEmpty().WithMessage("OtpostNotesId is required");
            RuleFor(x => x.OtbookingId).NotNull().NotEmpty().WithMessage("OtbookingId is required");
            RuleFor(x => x.Otprocedure).NotNull().NotEmpty().WithMessage("Otprocedure is required");
            RuleFor(x => x.Diagnosis).NotNull().NotEmpty().WithMessage("Diagnosis is required");
            RuleFor(x => x.Opiptype).NotNull().NotEmpty().WithMessage("Opiptype is required");
        }
    }
}
