using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Core.Domain.Dashboard
{

    public class OTDashboard
    {
        public OTDashboardData OTDashboardData { get; set; } = new();
        public List<OTDashboardWorkflowSummary> WorkflowSummary { get; set; } = new();
        public List<OTDashboardSurgerySummary> SurgerySummary { get; set; } = new();
        public List<OTDashboardTableSummary> TableSummary { get; set; } = new();
        public List<OTDashboardSurgeonSummary> SurgeonSummary { get; set; } = new();
        public List<OTDashboardSurgeryDetails> SurgeryDetails { get; set; } = new();
    }
    public class OTDashboardData
        {
            public int? TotalScheduled { get; set; }
            public int? InOT { get; set; }
            public int? SurgeryCompleted { get; set; }
            public int? Pending { get; set; }
        }

        public class OTDashboardWorkflowSummary
        {
            public string WorkFlowName { get; set; }
            public int? CompletedCount { get; set; }
        }

        public class OTDashboardSurgerySummary
        {
            public long? SurgeryId { get; set; }
            public string? SurgeryName { get; set; }
            public int? SurgeryCount { get; set; }
        }

        public class OTDashboardTableSummary
        {
            public long? OTTable { get; set; }
            public string? OTTableName { get; set; }
            public int? TableCount { get; set; }
        }

        public class OTDashboardSurgeonSummary
        {
            public long? SurgeonId { get; set; }
            public string? DoctorName { get; set; }
            public int? SurgeonDrCount { get; set; }
        }

        public class OTDashboardSurgeryDetails
        {
            public long? OPIPID { get; set; }
            public DateTime? OTReservationDate { get; set; }
            public DateTime? OTReservationTime { get; set; }
            public DateTime? SurgeryFromTime { get; set; }
            public DateTime? SurgeryEndTime { get; set; }
            public string? SurgeryName { get; set; }
            public string? SiteDescriptionName { get; set; }
            public string? OTTableName { get; set; }
            public string? SpecialtyName { get; set; }
            public string? SubSpecialtyName { get; set; }
            public string? SurgeryCategoryName { get; set; }
            public string? PatientName { get; set; }
            public string? AgeYear { get; set; }
            public string? GenderName { get; set; }
            public string? MobileNo { get; set; }
            public string? RegNo { get; set; }
            public DateTime? AdmissionDate { get; set; }
            public DateTime? AdmissionTime { get; set; }
            public string? AdmittedDoctorName { get; set; }
            public string? RoomName { get; set; }
            public string? BedName { get; set; }
            public string? SurgeonName { get; set; }
            public string? AnesthetistId { get; set; }
            public double? SurgeryDuration { get; set; }
            public bool? IsPrimary { get; set; }
            public string? SurgryStatus { get; set; }
        }
    
}
