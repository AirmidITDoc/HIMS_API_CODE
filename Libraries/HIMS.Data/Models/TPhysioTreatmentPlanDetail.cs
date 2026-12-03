using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TPhysioTreatmentPlanDetail
    {
        public TPhysioTreatmentPlanDetail()
        {
            TPhysioTreatmentSessionDetails = new HashSet<TPhysioTreatmentSessionDetail>();
        }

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
        public bool? IsActive { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public virtual TPhysioTreatmentPlan Plan { get; set; } = null!;
        public virtual ICollection<TPhysioTreatmentSessionDetail> TPhysioTreatmentSessionDetails { get; set; }
    }
}
