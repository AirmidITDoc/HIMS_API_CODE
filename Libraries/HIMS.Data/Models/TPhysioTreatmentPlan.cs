using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TPhysioTreatmentPlan
    {
        public TPhysioTreatmentPlan()
        {
            TPhysioTreatmentPlanDetails = new HashSet<TPhysioTreatmentPlanDetail>();
            TPhysioTreatmentSessions = new HashSet<TPhysioTreatmentSession>();
        }

        public long PlanId { get; set; }
        public string PlanNo { get; set; } = null!;
        public long PhysioId { get; set; }
        public long? AssessmentId { get; set; }
        public string PlanName { get; set; } = null!;
        public DateTime PlanDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int TotalSessions { get; set; }
        public string Frequency { get; set; } = null!;
        public int SessionDuration { get; set; }
        public int TherapistId { get; set; }
        public string BillingType { get; set; } = null!;
        public string PlanStatus { get; set; } = null!;
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? Remarks { get; set; }
        public int UnitId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public virtual TPhysioAssessment? Assessment { get; set; }
        public virtual TPhysioRegistration Physio { get; set; } = null!;
        public virtual ICollection<TPhysioTreatmentPlanDetail> TPhysioTreatmentPlanDetails { get; set; }
        public virtual ICollection<TPhysioTreatmentSession> TPhysioTreatmentSessions { get; set; }
    }
}
