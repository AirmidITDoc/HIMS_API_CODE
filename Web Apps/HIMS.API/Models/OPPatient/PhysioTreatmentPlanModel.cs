using FluentValidation;
using HIMS.API.Validator;

namespace HIMS.API.Models.OPPatient
{
    public class PhysioTreatmentPlanModel
    {
        public long PlanId { get; set; }
        public string? PlanNo { get; set; }
        public long PhysioId { get; set; }
        public long? AssessmentId { get; set; }
        public string? PlanName { get; set; }
        public DateTime PlanDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int TotalSessions { get; set; }
        public string? Frequency { get; set; }
        public int SessionDuration { get; set; }
        public int TherapistId { get; set; }
        public string? BillingType { get; set; }
        public string? PlanStatus { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? Remarks { get; set; }
        public int UnitId { get; set; }
        public List<PhysioTreatmentPlanDetailModel> TPhysioTreatmentPlanDetails { get; set; } = new();
    }

    public class PhysioTreatmentPlanDetailModel
    {
        public long PlanDetailId { get; set; }
        public long PlanId { get; set; }
        public int TherapyId { get; set; }
        public int ProcedureId { get; set; }
        public string? BodyPart { get; set; }
        public string? Side { get; set; }
        public int Duration { get; set; }
        public int SessionsPlanned { get; set; }
        public int? Sets { get; set; }
        public int? Repetitions { get; set; }
        public string? Instructions { get; set; }
        public int SequenceNo { get; set; }
        public bool IsActive { get; set; }
    }

    public class PhysioTreatmentPlanModelValidator : CommonDynamicValidator<PhysioTreatmentPlanModel>
    {
        public PhysioTreatmentPlanModelValidator()
        {
            RuleFor(x => x.PhysioId).GreaterThan(0).WithMessage("Physio registration is required");
            RuleFor(x => x.PlanName).NotNull().NotEmpty().WithMessage("Plan Name is required");
            RuleFor(x => x.PlanDate).NotEmpty().WithMessage("Plan Date is required");
            RuleFor(x => x.StartDate).NotEmpty().WithMessage("Start Date is required");
            RuleFor(x => x.TotalSessions).GreaterThan(0).WithMessage("Total Sessions is required");
            RuleFor(x => x.Frequency).NotNull().NotEmpty().WithMessage("Frequency is required");
            RuleFor(x => x.SessionDuration).GreaterThan(0).WithMessage("Session Duration is required");
            RuleFor(x => x.TherapistId).GreaterThan(0).WithMessage("Therapist is required");
            RuleFor(x => x.BillingType).NotNull().NotEmpty().WithMessage("Billing Type is required");
            RuleFor(x => x.PlanStatus).NotNull().NotEmpty().WithMessage("Plan Status is required");
            RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("Unit is required");
            RuleFor(x => x.TPhysioTreatmentPlanDetails).NotEmpty().WithMessage("At least one treatment detail is required");
        }
    }

    public class PhysioTreatmentPlanDetailModelValidator : CommonDynamicValidator<PhysioTreatmentPlanDetailModel>
    {
        public PhysioTreatmentPlanDetailModelValidator()
        {
            RuleFor(x => x.TherapyId).GreaterThan(0).WithMessage("Therapy is required");
            RuleFor(x => x.ProcedureId).GreaterThan(0).WithMessage("Procedure is required");
            RuleFor(x => x.Duration).GreaterThan(0).WithMessage("Duration is required");
            RuleFor(x => x.SessionsPlanned).GreaterThan(0).WithMessage("Sessions planned is required");
        }
    }
}
