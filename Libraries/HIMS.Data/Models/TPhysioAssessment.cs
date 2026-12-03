using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TPhysioAssessment
    {
        public TPhysioAssessment()
        {
            TPhysioTreatmentPlans = new HashSet<TPhysioTreatmentPlan>();
        }

        public long AssessmentId { get; set; }
        public long PhysioId { get; set; }
        public string AssessmentNo { get; set; } = null!;
        public string AssessmentType { get; set; } = null!;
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
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public virtual TPhysioRegistration Physio { get; set; } = null!;
        public virtual ICollection<TPhysioTreatmentPlan> TPhysioTreatmentPlans { get; set; }
    }
}
