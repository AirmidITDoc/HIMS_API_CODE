
using FluentValidation;
using HIMS.API.Validator;

namespace HIMS.API.Models.OPPatient
{
    // HEADER MODEL
    public class PhysioTreatmentSessionModel
    {
        public long SessionId { get; set; }
        public long PlanId { get; set; }
        public long PhysioId { get; set; }
        public int SessionNo { get; set; }
        public DateTime SessionDate { get; set; }
        public int TherapistId { get; set; }
        public string SessionStatus { get; set; } = null!;
        public byte? PainScoreBefore { get; set; }
        public byte? PainScoreAfter { get; set; }
        public string? PatientFeedback { get; set; }
        public string? Remarks { get; set; }
        public int UnitId { get; set; }
    }

    // DETAIL INSERT MODEL
    public class PhysioTreatmentSessionDetailModel
    {
        public long SessionDetailId { get; set; }
        public long SessionId { get; set; }
        public long PlanDetailId { get; set; }
        public int ProcedureId { get; set; }
        public int Duration { get; set; }
        public int? Sets { get; set; }
        public int? Repetitions { get; set; }
        public bool IsPerformed { get; set; }
        public string? TherapistRemarks { get; set; }
    }


    // CANCEL MODEL
    public class PhysioTreatmentSessionCancelModel
    {
        public long SessionId { get; set; }
        public string? CancelReason { get; set; }
    }
    public class PhysioSessionGenerateModel
    {
        public int PlanId { get; set; }
    }

    // HEADER VALIDATOR
    public class PhysioTreatmentSessionModelValidator
        : CommonDynamicValidator<PhysioTreatmentSessionModel>
    {
        public PhysioTreatmentSessionModelValidator()
        {
            RuleFor(x => x.PlanId)
                .GreaterThan(0).WithMessage("Treatment Plan is required");

            RuleFor(x => x.PhysioId)
                .GreaterThan(0).WithMessage("Physio registration is required");

            RuleFor(x => x.SessionNo)
                .GreaterThan(0).WithMessage("Session Number is required");

            RuleFor(x => x.SessionDate)
                .NotEmpty().WithMessage("Session Date is required");

            RuleFor(x => x.TherapistId)
                .GreaterThan(0).WithMessage("Therapist is required");

            RuleFor(x => x.SessionStatus)
                .NotNull().NotEmpty().WithMessage("Session Status is required");

            RuleFor(x => x.UnitId)
                .GreaterThan(0).WithMessage("Unit is required");

            RuleFor(x => x.PainScoreBefore)
                .InclusiveBetween((byte)0, (byte)10)
                .When(x => x.PainScoreBefore.HasValue)
                .WithMessage("Pain Score Before must be between 0 and 10");

            RuleFor(x => x.PainScoreAfter)
                .InclusiveBetween((byte)0, (byte)10)
                .When(x => x.PainScoreAfter.HasValue)
                .WithMessage("Pain Score After must be between 0 and 10");
        }
    }

    // DETAIL INSERT VALIDATOR
    public class PhysioTreatmentSessionDetailModelValidator
        : CommonDynamicValidator<PhysioTreatmentSessionDetailModel>
    {
        public PhysioTreatmentSessionDetailModelValidator()
        {
            RuleFor(x => x.SessionId)
                .GreaterThan(0).WithMessage("Treatment Session is required");

            RuleFor(x => x.PlanDetailId)
                .GreaterThan(0).WithMessage("Treatment Plan Detail is required");

            RuleFor(x => x.ProcedureId)
                .GreaterThan(0).WithMessage("Procedure is required");

            RuleFor(x => x.Duration)
                .GreaterThan(0).WithMessage("Duration is required");
        }
    }

    public class PhysioTreatmentSessionSaveModel
    {
        public long SessionId { get; set; }
        public DateTime SessionDate { get; set; }
        public int TherapistId { get; set; }
        public string SessionStatus { get; set; } = null!;
        public byte? PainScoreBefore { get; set; }
        public byte? PainScoreAfter { get; set; }
        public string? PatientFeedback { get; set; }
        public string? Remarks { get; set; }
        public List<PhysioTreatmentSessionSaveDetailModel> TPhysioTreatmentSessionDetails { get; set; } = new();
    }

    public class PhysioTreatmentSessionSaveDetailModel
    {
        public long PlanDetailId { get; set; }
        public int ProcedureId { get; set; }
        public int Duration { get; set; }
        public int? Sets { get; set; }
        public int? Repetitions { get; set; }
        public bool IsPerformed { get; set; }
        public string? TherapistRemarks { get; set; }
    }

    public class PhysioTreatmentSessionSaveModelValidator : CommonDynamicValidator<PhysioTreatmentSessionSaveModel>
    {
        public PhysioTreatmentSessionSaveModelValidator()
        {
            RuleFor(x => x.SessionId).GreaterThan(0).WithMessage("Session is required");
            RuleFor(x => x.SessionDate).NotEmpty().WithMessage("Session Date is required");
            RuleFor(x => x.TherapistId).GreaterThan(0).WithMessage("Therapist is required");
            RuleFor(x => x.SessionStatus).NotEmpty().WithMessage("Session Status is required");
            RuleFor(x => x.PainScoreBefore).InclusiveBetween((byte)0, (byte)10).When(x => x.PainScoreBefore.HasValue).WithMessage("Pain Score Before must be between 0 and 10");
            RuleFor(x => x.PainScoreAfter).InclusiveBetween((byte)0, (byte)10).When(x => x.PainScoreAfter.HasValue).WithMessage("Pain Score After must be between 0 and 10");
        }
    }

}
