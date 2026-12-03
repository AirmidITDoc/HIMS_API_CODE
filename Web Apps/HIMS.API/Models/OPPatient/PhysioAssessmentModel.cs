using FluentValidation;
using HIMS.API.Validator;

namespace HIMS.API.Models.OPPatient
{
    public class PhysioAssessmentModel
    {
        public long AssessmentId { get; set; }
        public long PhysioId { get; set; }
        public string? AssessmentNo { get; set; }
        public string? AssessmentType { get; set; }
        public DateTime AssessmentDate { get; set; }
        public string? ChiefComplaint { get; set; }
        public string? PainLocation { get; set; }
        public string? PainDuration { get; set; }
        public byte? PainScore { get; set; }
        public long? MobilityStatusId { get; set; }
        public long? MuscleStrengthId { get; set; }
        public long? RangeOfMotionId { get; set; }
        public string? MedicalHistory { get; set; }
        public string? ClinicalFindings { get; set; }
        public string? AssessmentRemarks { get; set; }
        public string? RecommendedTreatment { get; set; }
        public int TherapistId { get; set; }
        public int UnitId { get; set; }
    }

    public class PhysioAssessmentModelValidator : CommonDynamicValidator<PhysioAssessmentModel>
    {
        public PhysioAssessmentModelValidator()
        {
            RuleFor(x => x.PhysioId).GreaterThan(0).WithMessage("Physio registration is required");
            RuleFor(x => x.AssessmentNo).NotNull().NotEmpty().WithMessage("Assessment No is required");
            RuleFor(x => x.AssessmentType).NotNull().NotEmpty().WithMessage("Assessment Type is required");
            RuleFor(x => x.AssessmentDate).NotEmpty().WithMessage("Assessment Date is required");
            RuleFor(x => x.PainScore).InclusiveBetween((byte)0, (byte)10).When(x => x.PainScore.HasValue).WithMessage("Pain score must be between 0 and 10");
            RuleFor(x => x.TherapistId).GreaterThan(0).WithMessage("Therapist is required");
            RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("Unit is required");
        }
    }
}
