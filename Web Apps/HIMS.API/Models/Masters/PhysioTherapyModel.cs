using FluentValidation;
using HIMS.API.Validator;

namespace HIMS.API.Models.Masters
{
    public class PhysioTherapyModel
    {
        public long TherapyId { get; set; }
        public string? TherapyCode { get; set; }
        public string? TherapyName { get; set; }
        public string? TherapyDescription { get; set; }
        public bool IsActive { get; set; }
    }

    public class PhysioTherapyModelValidator : CommonDynamicValidator<PhysioTherapyModel>
    {
        public PhysioTherapyModelValidator()
        {
            RuleFor(x => x.TherapyCode).NotNull().NotEmpty().WithMessage("Therapy Code is required");
            RuleFor(x => x.TherapyName).NotNull().NotEmpty().WithMessage("Therapy Name is required");
        }
    }
}