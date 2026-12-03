using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TPhysioTreatmentSessionDetail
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
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public virtual TPhysioTreatmentPlanDetail PlanDetail { get; set; } = null!;
        public virtual TPhysioTreatmentSession Session { get; set; } = null!;
    }
}
