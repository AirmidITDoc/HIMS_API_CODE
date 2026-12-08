using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Data.DTO.OPPatient.PhysioTherapy
{
    public class PhysioTreatmentSessionHeaderListDto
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
        public byte? IsCancel { get; set; }
        public long? IsCancelledBy { get; set; }
        public DateTime? IsCancelledDateTime { get; set; }
        public string? CancelReason { get; set; }
        public string? TherapistName { get; set; }
        public string? CancelledByName { get; set; }
    }

    public class PhysioTreatmentSessionHeaderDetailDto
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
        public string? ProcedureName { get; set; }
        public string? CreatedByName { get; set; }

    }
}
