using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Data.DTO.OPPatient.PhysioTherapy
{
    public class PhysioTreatmentPlanListDto
    {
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
        public long PlanDetailId { get; set; }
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
    }
}
