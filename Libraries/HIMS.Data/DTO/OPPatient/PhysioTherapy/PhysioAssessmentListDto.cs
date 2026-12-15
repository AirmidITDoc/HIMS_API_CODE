using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Data.DTO.OPPatient.PhysioTherapy
{
    public class PhysioAssessmentListDto
    {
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
        public string? UserName { get; set; }
        public long? Opipid { get; set; }
        public byte? Opiptype { get; set; }
        public string? PatientName { get; set; }
        public string? RegNo { get; set; }
    }
}
