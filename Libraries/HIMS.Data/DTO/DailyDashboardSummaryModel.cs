using HIMS.Data.Models;

namespace HIMS.Data.DTO
{
    public class DailyDashboardSummaryModel
    {
        public string Title { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public int Count { get; set; }
        public string SelfLbl { get; set; } = string.Empty;
        public int SelfCnt { get; set; }
        public string CompanyLbl { get; set; } = string.Empty;
        public int CompayCnt { get; set; }
    }

    public class OPDepartmentRangeChartRequestModel
    {
        public string DateRange { get; set; } = string.Empty;
    }

    public class OPDepartmentRangeChartModel
    {
        public string Name { get; set; } = string.Empty;
        public int Value { get; set; }
        public int TotalCount { get; set; }
        public int DischargeCount { get; set; }
    }
    public class IPAdemissionDischargeCountModel
    {
        public int AppointmentCount { get; set; }
        public int TotalAdmittedPatientCount { get; set; }
        public int SelfPatient { get; set; }
        public int CompnayPatient { get; set; }
        public int TodayAdmittedPatient { get; set; }
        public int TodayDischargePatient { get; set; }
        public int TodaySelfPatient { get; set; }
        public int TodayOtherPatient { get; set; }
    }

    public class OPVisitCountRequestModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
    public class OPVisitCountList
    {
        public int? CompanyPatientCount { get; set; }
        public int? CrossConsultantPatCount { get; set; }
        public int? NewPatientCount { get; set; }
        public int? OldPatientCount { get; set; }
        public int TotalVisitCount { get; set; }
    }

    public class IPAdmissCountList
    {
        public int? CompanyPatientCount { get; set; }
        public int? OPToIPConvertCount { get; set; }
        public int TotalAdmissionCount { get; set; }
    }

    public class DashboardConversationContext
    {
        public string LastIntent { get; set; }
        public string LastModule { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public string LastLanguage { get; set; }
    }

    public class AIReplyModel
    {
        public string Id { get; set; }
        public string Role { get; set; }
        public string Text { get; set; }
        public string Language { get; set; }
        public DateTime CreatedAt { get; set; }

        public AIMenuResponse MenuData { get; set; }
    }

    public class AIResponseModel
    {
        public string Answer { get; set; }
        public string SourceLabel { get; set; }

        public AIMenuResponse MenuData { get; set; }
    }

    public class AIMenuResponse
    {
        public List<MenuMasterModel> MenuItems { get; set; }
    }

    public class MenuMasterModel
    {
        public string LinkName { get; set; }
        public string LinkAction { get; set; }
    }

    ////public class AIChatResponse
    ////{
    ////    public string ConversationId { get; set; }

    ////    public ReplyModel Reply { get; set; }

    ////    public List<SourceModel> Sources { get; set; }
    ////}

    ////public class ReplyModel
    ////{
    ////    public string Id { get; set; }
    ////    public string Role { get; set; }
    ////    public string Text { get; set; }
    ////    public string Language { get; set; }
    ////    public DateTime CreatedAt { get; set; }
    ////}

}
