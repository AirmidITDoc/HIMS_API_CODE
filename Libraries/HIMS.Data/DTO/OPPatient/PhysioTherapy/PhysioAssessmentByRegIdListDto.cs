using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Data.DTO.OPPatient.PhysioTherapy
{
    public class PhysioAssessmentByRegIdListDto
    {
        
        public long? RegNo { get; set; }
        public string? PatientName { get; set; }
        public string? GenderName { get; set; }
        public DateTime? DateofBirth { get; set; }
        public string? MobileNo { get; set; }
        public string? Address { get; set; }
        public string? PatientType { get; set; }

        
        public string? PhysioNo { get; set; }
        public DateTime? PhysioRegDate { get; set; }
        public DateTime? PhysioRegTime { get; set; } 
        public string? UnitName { get; set; }
        public string? RegistrationType { get; set; }
        public string? ReferredDoctorName { get; set; }
        public string? TherapistName { get; set; }
        public string? Priority { get; set; }
        public string? RegistrationStatus { get; set; }

       
        public string? AssessmentNo { get; set; }
        public string? AssessmentType { get; set; }
        public DateTime? AssessmentDate { get; set; }
        public string? ChiefComplaint { get; set; }
        public string? PainLocation { get; set; }
        public string? PainDuration { get; set; }
        public int? PainScore { get; set; } 
        public string? MobilityStatus { get; set; }
        public string? MuscleStrength { get; set; }
        public string? RangeOfMotion { get; set; }
    }
}
