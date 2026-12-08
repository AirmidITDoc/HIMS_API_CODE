using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TPhysioTreatmentSession
    {
        public TPhysioTreatmentSession()
        {
            TPhysioTreatmentSessionDetails = new HashSet<TPhysioTreatmentSessionDetail>();
        }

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
        public byte? IsCancel { get; set; }
        public long? IsCancelledBy { get; set; }
        public DateTime? IsCancelledDateTime { get; set; }
        public string? CancelReason { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public virtual TPhysioRegistration Physio { get; set; } = null!;
        public virtual TPhysioTreatmentPlan Plan { get; set; } = null!;
        public virtual ICollection<TPhysioTreatmentSessionDetail> TPhysioTreatmentSessionDetails { get; set; }
    }
}
