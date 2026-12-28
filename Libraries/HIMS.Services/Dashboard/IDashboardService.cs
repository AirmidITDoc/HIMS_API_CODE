using HIMS.Core.Domain.Dashboard;
using HIMS.Data.DTO;

namespace HIMS.Services.Dashboard
{
    public partial interface IDashboardService
    {
        Task<List<DailyDashboardSummaryModel>> GetDailyDashboardSummary();
        Task<List<OPDepartmentRangeChartModel>> GetOPDepartmentRangeChart(OPDepartmentRangeChartRequestModel model);
        IPAdemissionDischargeCountModel GetIPAdemissionDischargeCount();
        OPVisitCountList GetOPVisitCount(OPVisitCountRequestModel model);
        IPAdmissCountList GetIPAdmissionCount(OPVisitCountRequestModel model);
        AIMenuResponse GetMenuList(MenuMasterModel menuMasterModel);
        Task<PathologyDashboard> GetPathologyDashboard(int UnitId, DateTime FromDate, DateTime ToDate);
        Task<FinancialDashboard> GetFinancialDashBoard(int UnitId, DateTime FromDate, DateTime ToDate);
        Task<RadiologyDashboard> GetRadiologyDashboard(int UnitId, DateTime FromDate, DateTime ToDate);
        Task<PharmacyDashboard> GetPharmacyDashboard(int UnitId, DateTime FromDate, DateTime ToDate);
        Task<DailyDashboard> GetDailyDashboard(int UnitId, DateTime FromDate, DateTime ToDate);
        Task<CashlessDashboard> GetCashlessDashboard(int UnitId, DateTime FromDate, DateTime ToDate);
        Task<LabFinancialDashboard> GetLabFinancialDashboard(int UnitId, DateTime FromDate, DateTime ToDate);
        Task<List<LabDepartmentSummary>> GetLabFinancialDepartmentSummary(int UnitId, int GroupId, DateTime FromDate, DateTime ToDate);
        Task<ProcurementDashboard> GetProcurementDashboard(int UnitId);
        Task<DailyDashBoardIPSubModule> GetDailyDashBoardIPSubModuleDashBoard(int UnitId, DateTime FromDate, DateTime ToDate);
        Task<DailyDashBoardOpSubModule> GetDailyDashBoardOPSubModuleDashBoard(int UnitId, DateTime FromDate, DateTime ToDate);
        Task<DietDashboard> GetDietDashboard(DateTime FromDate, DateTime ToDate, string SearchText = null, int? WardId = null, int? DietTypeId = null);
        Task<MobileFinancialDashboard> GetFinancialDashboard(int UnitId, DateTime FromDate, DateTime ToDate, int OPIPType);
        Task<MobilePharmacyDashboard> GetMobilePharmacyDashboard(DateTime FromDate, DateTime ToDate, int Storeid, int OPIPType);
        Task<OTDashboard> GetOTDashboard(DateTime FromDate, DateTime ToDate);
        Task<PhysioDashboard> GetPhysioDashboard(DateTime? FromDate = null, DateTime? ToDate = null, int? UnitId = null, int TopRows = 8);

    }
}