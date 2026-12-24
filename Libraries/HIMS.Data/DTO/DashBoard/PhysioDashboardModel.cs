namespace HIMS.Core.Domain.Dashboard
{
    public class PhysioDashboard
    {
        public PhysioCountSummary CountSummary { get; set; } = new();
        public List<PhysioRegistrationStatus> RegistrationStatuses { get; set; } = new();
        public List<PhysioAssessmentType> AssessmentTypes { get; set; } = new();
        public List<PhysioTreatmentPlanStatus> TreatmentPlanStatuses { get; set; } = new();
        public List<PhysioTherapistWorkload> TherapistWorkloads { get; set; } = new();
        public List<PhysioRecentRegistration> RecentRegistrations { get; set; } = new();
    }

    public class PhysioCountSummary
    {
        public int Registrations { get; set; }
        public int OPPatients { get; set; }
        public int IPPatients { get; set; }
        public int Assessments { get; set; }
        public decimal AvgPainScore { get; set; }
        public int TreatmentPlans { get; set; }
        public int ActivePlans { get; set; }
        public int CompletedPlans { get; set; }
    }

    public class PhysioRegistrationStatus
    {
        public string? StatusName { get; set; }
        public int TotalCount { get; set; }
        public int Percentage { get; set; }
    }

    public class PhysioAssessmentType
    {
        public string? AssessmentType { get; set; }
        public int TotalCount { get; set; }
        public int Percentage { get; set; }
    }

    public class PhysioTreatmentPlanStatus
    {
        public string? PlanStatus { get; set; }
        public int TotalCount { get; set; }
        public int Percentage { get; set; }
    }

    public class PhysioTherapistWorkload
    {
        public long TherapistId { get; set; }
        public string? TherapistName { get; set; }
        public int TotalCount { get; set; }
        public int Percentage { get; set; }
    }

    public class PhysioRecentRegistration
    {
        public long PhysioId { get; set; }
        public string? PhysioNo { get; set; }
        public long? Opipid { get; set; }
        public byte? Opiptype { get; set; }
        public string? OPIP { get; set; }
        public DateTime? PhysioRegDate { get; set; }
        public DateTime? PhysioRegTime { get; set; }
        public string? UHID { get; set; }
        public string? PatientName { get; set; }
        public string? RegistrationType { get; set; }
        public string? ReferredByDoctor { get; set; }
        public string? TherapistName { get; set; }
        public string? RegistrationStatus { get; set; }
    }
}