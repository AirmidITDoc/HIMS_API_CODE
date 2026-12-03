using FluentValidation;
using HIMS.API.Validator;

namespace HIMS.API.Models.Masters
{
    public class PhysioProcedureModel
    {
        public long ProcedureId { get; set; }
        public long TherapyId { get; set; }
        public string? ProcedureCode { get; set; }
        public string? ProcedureName { get; set; }
        public int DefaultDuration { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }

    public class PhysioProcedureModelValidator : CommonDynamicValidator<PhysioProcedureModel>
    {
        public PhysioProcedureModelValidator()
        {
            RuleFor(x => x.TherapyId).GreaterThan(0).WithMessage("Therapy is required");
            RuleFor(x => x.ProcedureCode).NotNull().NotEmpty().WithMessage("Procedure Code is required");
            RuleFor(x => x.ProcedureName).NotNull().NotEmpty().WithMessage("Procedure Name is required");
            RuleFor(x => x.DefaultDuration).GreaterThanOrEqualTo(0).WithMessage("Enter valid duration");
        }
    }
}
