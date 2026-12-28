using HIMS.Core.Domain.Dashboard;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO;
using HIMS.Data.Models;
using HIMS.Services.Masters;
using LinqToDB;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using static HIMS.Core.Domain.Dashboard.MobileFinancialDashboard;
using static LinqToDB.Common.Configuration;

namespace HIMS.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly Data.Models.HIMSDbContext _context;
        public DashboardService(HIMSDbContext HIMSDbContext)
        {
            _context = HIMSDbContext;
        }

        public async Task<List<DailyDashboardSummaryModel>> GetDailyDashboardSummary()
        {
            var query1 = (from M in _context.VisitDetails
                          where M.VisitDate.Value.Year == AppTime.Now.Year && M.VisitDate.Value.Month == AppTime.Now.Month && M.VisitDate.Value.Day == AppTime.Now.Day
                          select new DailyDashboardSummaryModel()
                          {
                              Title = "OPD",
                              Label = "Todays",
                              Count = _context.VisitDetails.Count(),
                              SelfLbl = "Self",
                              SelfCnt = _context.VisitDetails.Where(sub => sub.CompanyId == 0 && (sub.VisitDate.Value.Year == AppTime.Now.Year && sub.VisitDate.Value.Month == AppTime.Now.Month && sub.VisitDate.Value.Day == AppTime.Now.Day)).Count(),
                              CompanyLbl = "Company",
                              CompayCnt = _context.VisitDetails.Where(sub => sub.CompanyId != 0 && (sub.VisitDate.Value.Year == AppTime.Now.Year && sub.VisitDate.Value.Month == AppTime.Now.Month && sub.VisitDate.Value.Day == AppTime.Now.Day)).Count()
                          });

            var query2 = (from M in _context.Admissions
                          where M.IsDischarged == 0 && M.IsCancelled == false
                          select new DailyDashboardSummaryModel()
                          {
                              Title = "IPD",
                              Label = "Currently Admitted",
                              Count = _context.Admissions.Count(),
                              SelfLbl = "Admission",
                              SelfCnt = _context.Admissions.Where(sub => sub.IsCancelled == false && (sub.AdmissionDate.Value.Year == AppTime.Now.Year && sub.AdmissionDate.Value.Month == AppTime.Now.Month && sub.AdmissionDate.Value.Day == AppTime.Now.Day)).Count(),
                              CompanyLbl = "Discharge",
                              CompayCnt = _context.Admissions.Where(sub => sub.IsCancelled != false && (sub.AdmissionDate.Value.Year == AppTime.Now.Year && sub.AdmissionDate.Value.Month == AppTime.Now.Month && sub.AdmissionDate.Value.Day == AppTime.Now.Day)).Count()
                          });


            var query3 = (from M in _context.TSalesHeaders
                          where M.Date.Value.Year == AppTime.Now.Year && M.Date.Value.Month == AppTime.Now.Month && M.Date.Value.Day == AppTime.Now.Day
                          select new DailyDashboardSummaryModel()
                          {
                              Title = "Pharmacy",
                              Label = "Pharmacy",
                              Count = _context.TSalesHeaders.Count(),
                              SelfLbl = "OP Patient",
                              SelfCnt = _context.TSalesHeaders.Where(sub => (sub.OpIpType == 0 || sub.OpIpType == 2) && (sub.Date.Value.Year == AppTime.Now.Year && sub.Date.Value.Month == AppTime.Now.Month && sub.Date.Value.Day == AppTime.Now.Day)).Count(),
                              CompanyLbl = "IP Patient",
                              CompayCnt = _context.TSalesHeaders.Where(sub => sub.OpIpType == 1 && (sub.Date.Value.Year == AppTime.Now.Year && sub.Date.Value.Month == AppTime.Now.Month && sub.Date.Value.Day == AppTime.Now.Day)).Count(),
                          });

            var cnt = (from M in _context.VisitDetails
                       join F in _context.MDepartmentMasters on M.DepartmentId equals F.DepartmentId
                       where M.VisitDate.Value.Year == AppTime.Now.Year && M.VisitDate.Value.Month == AppTime.Now.Month && M.VisitDate.Value.Day == AppTime.Now.Day //&& F.DepartmentId == 7
                       select M.VisitId).Count();

            var query4 = (from M in _context.VisitDetails
                          join F in _context.MDepartmentMasters on M.DepartmentId equals F.DepartmentId
                          where M.VisitDate.Value.Year == AppTime.Now.Year && M.VisitDate.Value.Month == AppTime.Now.Month && M.VisitDate.Value.Day == AppTime.Now.Day //&& F.DepartmentId == 7
                          select new DailyDashboardSummaryModel()
                          {
                              Title = "Dialysis",
                              Label = "Dialysis",
                              Count = cnt,//_context.VisitDetails.Count(),
                              SelfLbl = "OP Patient",
                              SelfCnt = cnt,// _context.VisitDetails.Count(),
                              CompanyLbl = "IP Patient",
                              CompayCnt = 0,
                          });

            //var allResults = query1;
            var allResults = query1.Concat(query2).Concat(query3).Concat(query4);
            return await allResults.ToListAsync();
        }

        public async Task<List<OPDepartmentRangeChartModel>> GetOPDepartmentRangeChart(OPDepartmentRangeChartRequestModel model)
        {
            int daysInMonth = DateTime.DaysInMonth(AppTime.Now.Year, AppTime.Now.Month);
            var firstDay = new DateTime(AppTime.Now.Year, AppTime.Now.Month, 1);
            var lastDay = new DateTime(AppTime.Now.Year, AppTime.Now.Month, daysInMonth);

            DateTime StartDate = firstDay.AddMonths(-1);
            DateTime EndDate = lastDay.AddMonths(-1);
            DateTime TodaysDate = AppTime.Now;

            DateTime WeekStartDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + (int)DayOfWeek.Monday).AddDays(-7);
            DateTime WeekEndDate = WeekStartDate.AddDays(6);

            var query = (IQueryable<OPDepartmentRangeChartModel>)null;
            if (model.DateRange == "Todays")
            {
                query = (from M in _context.VisitDetails
                         join F in _context.MDepartmentMasters on M.DepartmentId equals F.DepartmentId
                         where M.VisitDate.Value.Year == TodaysDate.Year && M.VisitDate.Value.Month == TodaysDate.Month && M.VisitDate.Value.Day == TodaysDate.Day
                         group F by F.DepartmentName into pg
                         select new OPDepartmentRangeChartModel()
                         {
                             Name = pg.FirstOrDefault().DepartmentName,
                             Value = pg.Count(),
                             TotalCount = _context.VisitDetails.Count(),
                             DischargeCount = 0
                         });
            }
            else if (model.DateRange == "Last Weeks")
            {
                query = (from M in _context.VisitDetails
                         join F in _context.MDepartmentMasters on M.DepartmentId equals F.DepartmentId
                         where M.VisitDate >= WeekStartDate && M.VisitDate <= WeekEndDate
                         group F by F.DepartmentName into pg
                         select new OPDepartmentRangeChartModel()
                         {
                             Name = pg.FirstOrDefault().DepartmentName,
                             Value = pg.Count(),
                             TotalCount = _context.VisitDetails.Where(M => M.VisitDate >= WeekStartDate && M.VisitDate <= WeekEndDate).Count(),
                             DischargeCount = 0
                         });
            }
            else if (model.DateRange == "Last Months")
            {
                query = (from M in _context.VisitDetails
                         join F in _context.MDepartmentMasters on M.DepartmentId equals F.DepartmentId
                         where M.VisitDate >= StartDate && M.VisitDate <= EndDate
                         group F by F.DepartmentName into pg
                         select new OPDepartmentRangeChartModel()
                         {
                             Name = pg.FirstOrDefault().DepartmentName,
                             Value = pg.Count(),
                             TotalCount = _context.VisitDetails.Where(M => M.VisitDate >= StartDate && M.VisitDate <= EndDate).Count(),
                             DischargeCount = 0
                         });
            }
            return await query.ToListAsync();
        }

        public IPAdemissionDischargeCountModel GetIPAdemissionDischargeCount()
        {
            IPAdemissionDischargeCountModel res = new()
            {
                AppointmentCount = _context.VisitDetails.Where(M => M.VisitDate.Value.Year == AppTime.Now.Year && M.VisitDate.Value.Month == AppTime.Now.Month && M.VisitDate.Value.Day == AppTime.Now.Day).Count(),
                SelfPatient = _context.Admissions.Where(M => M.IsDischarged == 0 && M.IsCancelled == false && M.PatientTypeId == 1).Count(),
                CompnayPatient = _context.Admissions.Where(M => M.IsDischarged == 0 && M.IsCancelled == false && M.PatientTypeId > 1).Count(),
                TodayAdmittedPatient = _context.Admissions.Where(M => M.AdmissionDate.Value.Year == AppTime.Now.Year && M.AdmissionDate.Value.Month == AppTime.Now.Month && M.AdmissionDate.Value.Day == AppTime.Now.Day && M.IsCancelled == false).Count(),
                TodayDischargePatient = _context.Discharges.Where(M => M.DischargeDate.Value.Year == AppTime.Now.Year && M.DischargeDate.Value.Month == AppTime.Now.Month && M.DischargeDate.Value.Day == AppTime.Now.Day && M.IsCancelled == 0).Count(),
                TodaySelfPatient = _context.Admissions.Where(M => M.AdmissionDate.Value.Year == AppTime.Now.Year && M.AdmissionDate.Value.Month == AppTime.Now.Month && M.AdmissionDate.Value.Day == AppTime.Now.Day && M.IsCancelled == false && M.PatientTypeId == 1).Count(),
                TodayOtherPatient = _context.Admissions.Where(M => M.AdmissionDate.Value.Year == AppTime.Now.Year && M.AdmissionDate.Value.Month == AppTime.Now.Month && M.AdmissionDate.Value.Day == AppTime.Now.Day && M.IsCancelled == false && M.PatientTypeId > 1).Count()
            };
            res.TotalAdmittedPatientCount = res.AppointmentCount + res.SelfPatient + res.CompnayPatient + res.TodayAdmittedPatient + res.TodayDischargePatient + res.TodaySelfPatient + res.TodayOtherPatient;
            return res;
        }

        public OPVisitCountList GetOPVisitCount(OPVisitCountRequestModel model)
        {
            var visits = _context.VisitDetails
            .AsNoTracking()
            .Where(v => v.VisitDate >= model.FromDate &&
                        v.VisitDate < model.ToDate);

            var result = new OPVisitCountList
            {
                TotalVisitCount = visits.Count(),
                NewPatientCount = visits.Count(v => v.PatientOldNew == 1),
                OldPatientCount = visits.Count(v => v.PatientOldNew == 2),
                CompanyPatientCount = visits.Count(v => v.CompanyId > 1),
                CrossConsultantPatCount = visits.Count(v => v.CrossConsulFlag == 1)
            };
            return result;
        }

        public IPAdmissCountList GetIPAdmissionCount(OPVisitCountRequestModel model)
        {
            var visits = _context.Admissions
            .AsNoTracking()
            .Where(v => v.AdmissionDate >= model.FromDate &&
                        v.AdmissionDate < model.ToDate);

            var result = new IPAdmissCountList
            {
                TotalAdmissionCount = visits.Count(),
                OPToIPConvertCount = visits.Count(v => v.ConvertId > 1),
                CompanyPatientCount = visits.Count(v => v.CompanyId > 1),
            };
            return result;
        }
        public AIMenuResponse GetMenuList(MenuMasterModel model)
        {

            string searchText = model.LinkName?.Trim().ToLower() ?? "";

            string[] removeWords =
            {
                "go to ",
                "open ",
                "show ",
                "navigate to ",
                "take me to ",
                "menu "
            };

            foreach (var word in removeWords)
            {
                searchText = searchText.Replace(word, "").Trim();
            }

            var Menulists = _context.MenuMasters
            .AsNoTracking()
            .Where(m => m.LinkName.Contains(searchText) && m.IsDisplay == true);

            var result = Menulists.Select(m => new MenuMasterModel
            {
                LinkName = m.LinkName,
                LinkAction = m.LinkAction
            }).ToList();
            return new AIMenuResponse
            {
                MenuItems = result
            };
        }

        public async Task<PathologyDashboard> GetPathologyDashboard(int UnitId, DateTime FromDate, DateTime ToDate)
        {
            DatabaseHelper sql = new();
            SqlParameter[] para = new SqlParameter[3];
            para[0] = new SqlParameter("@UnitId", SqlDbType.Int) { Value = UnitId };
            para[1] = new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = FromDate };
            para[2] = new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = ToDate };

            var data = await sql.Get2ResultsFromSp<PathologyCountSummary, PathologyValume, DailyTestCount, PathologyReport, PathologyOrderedTest, PathologyWorkload, PathologyReportStatus, WeeklyTestReport>("ps_rtrv_PathologyDashBoard", para);

            return new PathologyDashboard()
            {
                CountSummary = data.Item1.FirstOrDefault() ?? new PathologyCountSummary(),
                PathologyValumes = data.Item2 ?? new List<PathologyValume>(),
                DailyTestCounts = data.Item3 ?? new List<DailyTestCount>(),
                RecentPathologyReports = data.Item4 ?? new List<PathologyReport>(),
                MostOrderedTests = data.Item5 ?? new List<PathologyOrderedTest>(),
                PathologyWorkloads = data.Item6 ?? new List<PathologyWorkload>(),
                PathologyReportStatus = data.Item7 ?? new List<PathologyReportStatus>(),
                WeeklyTestReport = data.Item8 ?? new List<WeeklyTestReport>()
            };
        }
        public async Task<DailyDashBoardIPSubModule> GetDailyDashBoardIPSubModuleDashBoard(int UnitId, DateTime FromDate, DateTime ToDate)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[3];

            para[0] = new SqlParameter("@UnitId", SqlDbType.BigInt)
            {
                Value = UnitId
            };
            para[1] = new SqlParameter("@FromDate", SqlDbType.DateTime)
            {
                Value = FromDate
            };
            para[2] = new SqlParameter("@ToDate", SqlDbType.DateTime)
            {
                Value = ToDate
            };  

            var data = await sql.Get13ResultsFromSp<TodayvsYesterdayModel, IPBillCashCreditModel, IPCollectionModel, RevenueCollectionModel, AdmissionAgeWiseModel, CompanyWiseCountModel, ReferDoctorWiseCountModel, DoctorWiseCountModel, DepartmentWiseDischargeRevenueModel, WardWiseOccupancyModel, DischargeCountTrendModel, RevenueTrendModel, AdmissionTrendModel>("ps_Daily_DashBoard_IP_SubModule_OverView", para);

            return new DailyDashBoardIPSubModule()
            {
                TodayvsYesterdayModel = data.Item1 ?? new List<TodayvsYesterdayModel>(),

                IPBillCashCreditModel = data.Item2 ?? new List<IPBillCashCreditModel>(),

                IPCollectionModel = data.Item3 ?? new List<IPCollectionModel>(),

                RevenueCollectionModel = data.Item4 ?? new List<RevenueCollectionModel>(),

                AdmissionAgeWiseModel = data.Item5 ?? new List<AdmissionAgeWiseModel>(),

                CompanyWiseCountModel = data.Item6 ?? new List<CompanyWiseCountModel>(),

                ReferDoctorWiseCountModel = data.Item7 ?? new List<ReferDoctorWiseCountModel>(),

                DoctorWiseCountModel = data.Item8 ?? new List<DoctorWiseCountModel>(),

                DepartmentWiseDischargeRevenueModel = data.Item9 ?? new List<DepartmentWiseDischargeRevenueModel>(),

                WardWiseOccupancyModel = data.Item10 ?? new List<WardWiseOccupancyModel>(),

                DischargeCountTrendModel = data.Item11 ?? new List<DischargeCountTrendModel>(),

                RevenueTrendModel = data.Item12 ?? new List<RevenueTrendModel>(),

                AdmissionTrendModel = data.Item13 ?? new List<AdmissionTrendModel>()
            };
        }
        public async Task<FinancialDashboard> GetFinancialDashBoard(int UnitId, DateTime FromDate, DateTime ToDate)
        {
            DatabaseHelper sql = new();
            SqlParameter[] para = new SqlParameter[3];
            para[0] = new SqlParameter("@UnitId", SqlDbType.Int) { Value = UnitId };
            para[1] = new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = FromDate };
            para[2] = new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = ToDate };

            var data = await sql.Get8ResultsFromSp<BedOccupancyCountSummary, ServiceCharges, ReceiptPayment, BillSummary, ReceiptOPIP, AdvanceOPIP, RefundOPIP, PharmacyReturn, TypeOfVisit, DoctorWisePatientCount, DoctorWiseTotalBusiness, GroupWiseCollectionOP, GroupWiseCollectionIP,
                 FinancialOPExistingPatientCount, FinancialIPExistingPatientCount, IPRefDoctorCount, PharmacySaleOP, PharmacySaleIP, FinancialAdvanceBalance, PackagePatientCount, FinancialOutStandingOPIP, OutandingwithdateCaverage, InsuranceCaverageAdequacy>("ps_rtrv_FinancialDashBoard", para);

            return new FinancialDashboard()
            {
                BedOccupancyCountSummary = data.Item1 ?? new List<BedOccupancyCountSummary>(),
                ServiceCharges = data.Item2 ?? new List<ServiceCharges>(),
                ReceiptPayment = data.Item3 ?? new List<ReceiptPayment>(),
                BillSummary = data.Item4 ?? new List<BillSummary>(),
                ReceiptOPIP = data.Item5 ?? new List<ReceiptOPIP>(),
                AdvanceOPIP = data.Item6 ?? new List<AdvanceOPIP>(),
                RefundOPIP = data.Item7 ?? new List<RefundOPIP>(),
                PharmacyReturn = data.Item8 ?? new List<PharmacyReturn>(),
                TypeOfVisit = data.Item9 ?? new List<TypeOfVisit>(),
                DoctorWisePatientCount = data.Item10 ?? new List<DoctorWisePatientCount>(),
                DoctorWiseTotalBusiness = data.Item11 ?? new List<DoctorWiseTotalBusiness>(),
                GroupWiseCollectionOP = data.Item12 ?? new List<GroupWiseCollectionOP>(),
                GroupWiseCollectionIP = data.Item13 ?? new List<GroupWiseCollectionIP>(),

                FinancialOPExistingPatientCount = data.Item14 ?? new List<FinancialOPExistingPatientCount>(),
                FinancialIPExistingPatientCount = data.Item15 ?? new List<FinancialIPExistingPatientCount>(),
                IPRefDoctorCount = data.Item16 ?? new List<IPRefDoctorCount>(),
                //PharmacyOPDPatientSale = data.Item14 ?? new List<PharmacyOPDPatientSale>(),
                PharmacySaleOP = data.Item17 ?? new List<PharmacySaleOP>(),
                PharmacySaleIP = data.Item18 ?? new List<PharmacySaleIP>(),
                FinancialAdvanceBalance = data.Item19 ?? new List<FinancialAdvanceBalance>(),
                PackagePatientCount = data.Item20 ?? new List<PackagePatientCount>(),
                FinancialOutStandingOPIP = data.Item21 ?? new List<FinancialOutStandingOPIP>(),
                OutandingwithdateCaverage = data.Item22 ?? new List<OutandingwithdateCaverage>(),
                InsuranceCaverageAdequacy = data.Item23 ?? new List<InsuranceCaverageAdequacy>()



            };
        }
        public async Task<RadiologyDashboard> GetRadiologyDashboard(int UnitId, DateTime FromDate, DateTime ToDate)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[3];
            para[0] = new SqlParameter("@UnitId", SqlDbType.Int) { Value = UnitId };
            para[1] = new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = FromDate };
            para[2] = new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = ToDate };

            var data = await sql.Get6ResultsFromSp<
                RadiologyCountSummary,
                RadiologyVolume,
                RadiologyDailyTestCount,
                RadiologyReport,
                RadiologyOrderedTest,
                RadiologyWorkload,
                RadWeeklyTestReport>
                ("ps_rtrv_RadiologyDashBoard", para);

            return new RadiologyDashboard()
            {
                CountSummary = data.Item1.FirstOrDefault() ?? new RadiologyCountSummary(),
                RadiologyVolumes = data.Item2 ?? new List<RadiologyVolume>(),
                DailyTestCounts = data.Item3 ?? new List<RadiologyDailyTestCount>(),
                RecentRadiologyReports = data.Item4 ?? new List<RadiologyReport>(),
                TopOrderedTests = data.Item5 ?? new List<RadiologyOrderedTest>(),
                RadiologyWorkloads = data.Item6 ?? new List<RadiologyWorkload>(),
                RadWeeklyTestReport = data.Item7 ?? new List<RadWeeklyTestReport>()
            };
        }

        public async Task<PharmacyDashboard> GetPharmacyDashboard(int UnitId, DateTime FromDate, DateTime ToDate)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[3];
            para[0] = new SqlParameter("@UnitId", SqlDbType.Int) { Value = UnitId };
            para[1] = new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = FromDate };
            para[2] = new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = ToDate };

            var data = await sql.Get2iResultsFromSp<TodaysCollectionSummary, TodaysPaymentSummary, PatientCategoryWiseSummary, CurrentStockSummary, TopSellingMedicines, ExpiringMedicines>("ps_rtrv_PharmacyDashBoard", para);

            return new PharmacyDashboard()
            {
                CollectionCountSummary = data.Item1.FirstOrDefault() ?? new TodaysCollectionSummary(),
                PaymentCountSummary = data.Item2.FirstOrDefault() ?? new TodaysPaymentSummary(),
                PatientCategoryWiseSummary = data.Item3 ?? new List<PatientCategoryWiseSummary>(),
                CurrentStockSummary = data.Item4.FirstOrDefault() ?? new CurrentStockSummary(),
                TopSellingMedicines = data.Item5 ?? new List<TopSellingMedicines>(),
                ExpiringMedicines = data.Item6 ?? new List<ExpiringMedicines>(),
            };
        }
        public async Task<MobilePharmacyDashboard> GetMobilePharmacyDashboard(DateTime FromDate, DateTime ToDate, int Storeid, int OPIPType)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[4];
            para[0] = new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = FromDate };
            para[1] = new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = ToDate };
            para[2] = new SqlParameter("@Storeid", SqlDbType.Int) { Value = Storeid };
            para[3] = new SqlParameter("@OPIPType", SqlDbType.Int) { Value = OPIPType };

            var data = await sql.Get2ResultsFromSp<MobileTodaysCollectionSummary, MobileTodaysPaymentSummary, MobileCurrentStockSummary, MobileTopSellingMedicines, MobileExpiringMedicines>("ps_rtrv_Mobile_PharmacyDashBoard", para);

            return new MobilePharmacyDashboard()
            {
                CollectionCountSummary = data.Item1.FirstOrDefault() ?? new MobileTodaysCollectionSummary(),
                PaymentCountSummary = data.Item2.FirstOrDefault() ?? new MobileTodaysPaymentSummary(),
                CurrentStockSummary = data.Item3.FirstOrDefault() ?? new MobileCurrentStockSummary(),
                TopSellingMedicines = data.Item4 ?? new List<MobileTopSellingMedicines>(),
                ExpiringMedicines = data.Item5 ?? new List<MobileExpiringMedicines>(),
            };
        }
        public async Task<DailyDashboard> GetDailyDashboard(int UnitId, DateTime FromDate, DateTime ToDate)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[3];
            para[0] = new SqlParameter("@UnitId", SqlDbType.Int) { Value = UnitId };
            para[1] = new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = FromDate };
            para[2] = new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = ToDate };

            var data = await sql.Get4ResultsFromSp<DailyTrend, PatientSummary, DashboardSummary, PaymentOverview>
            ("ps_DailyDashboard", para);

            return new DailyDashboard()
            {
                Trend = data.Item1 ?? new List<DailyTrend>(),
                PatientSummary = data.Item2.FirstOrDefault() ?? new PatientSummary(),
                DashboardSummary = data.Item3.FirstOrDefault() ?? new DashboardSummary(),
                PaymentOverview = data.Item4.FirstOrDefault() ?? new PaymentOverview()
            };
        }
        public async Task<CashlessDashboard> GetCashlessDashboard(int UnitId, DateTime FromDate, DateTime ToDate)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[3];
            para[0] = new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId };
            para[1] = new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = FromDate };
            para[2] = new SqlParameter("@Todate", SqlDbType.DateTime) { Value = ToDate };

            var data = await sql.Get2iResultsFromSp
            <CashlessPatientSummary, CompanyPatientCount, CompanyBillSummary, CashlessDailyTrend, CashlessRevenueSummary, CashlessCollectionSummary>
            ("ps_rtrv_CashlessCompanyDashBoard", para);

            return new CashlessDashboard()
            {
                CashlessPatientSummary = data.Item1 ?? new List<CashlessPatientSummary>(),
                CompanyPatientCounts = data.Item2 ?? new List<CompanyPatientCount>(),
                CompanyBillSummaries = data.Item3 ?? new List<CompanyBillSummary>(),
                DailyTrend = data.Item4 ?? new List<CashlessDailyTrend>(),
                RevenueSummaries = data.Item5 ?? new List<CashlessRevenueSummary>(),
                CollectionSummaries = data.Item6 ?? new List<CashlessCollectionSummary>()
            };
        }
        public async Task<LabFinancialDashboard> GetLabFinancialDashboard(int UnitId, DateTime FromDate, DateTime ToDate)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[3];
            para[0] = new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId };
            para[1] = new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = FromDate };
            para[2] = new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = ToDate };

            var data = await sql.Get9ResultsFromSp<
                LabTopBox,
                HospitalBranch,
                DepartmentWiseSales,
                DailySalesTrend,
                RefDoctorWiseSales,
                CPWiseSales,
                ExecutiveWiseSales,
               RadiologyDailySales,
               DepartmentSummary
            >("ps_LabFinacialDashboard", para);

            return new LabFinancialDashboard
            {
                TopBoxes = data.Item1.FirstOrDefault() ?? new LabTopBox(),
                BranchList = data.Item2 ?? new List<HospitalBranch>(),
                DepartmentWiseSales = data.Item3 ?? new List<DepartmentWiseSales>(),
                DailySalesTrend = data.Item4 ?? new List<DailySalesTrend>(),
                RefDoctorWiseSales = data.Item5 ?? new List<RefDoctorWiseSales>(),
                CPWiseSales = data.Item6 ?? new List<CPWiseSales>(),
                ExecutiveWiseSales = data.Item7 ?? new List<ExecutiveWiseSales>(),
                RadiologySales = data.Item8 ?? new List<RadiologyDailySales>(),
                DepartmentSummary = data.Item9 ?? new List<DepartmentSummary>()
            };
        }

        public async Task<List<LabDepartmentSummary>> GetLabFinancialDepartmentSummary(int UnitId, int GroupId, DateTime FromDate, DateTime ToDate)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para =
            {
                new SqlParameter("@Unitid", SqlDbType.BigInt) { Value = UnitId },
                new SqlParameter("@GroupId", SqlDbType.BigInt) { Value = GroupId },
                new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = FromDate },
                new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = ToDate }
            };

            return await sql.Get1ResultFromSp<LabDepartmentSummary>("ps_LabFinacialDashboarddept", para) ?? new List<LabDepartmentSummary>();
        }


        public async Task<ProcurementDashboard> GetProcurementDashboard(int UnitId)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId };


            var data = await sql.Get9ResultsFromSp<
                POModel,
                IndentModel,
                GRNModel,
                PurchaseModel,
                SupplierModel,
                ItemModel,
                TrendModel,
               PurchaseTrendModel,
               IndentTrendModel
            >("ps_DashBoard_Procurement_SubModule", para);

            return new ProcurementDashboard
            {
                POModel = data.Item1.FirstOrDefault() ?? new POModel(),
                IndentModel = data.Item2.FirstOrDefault() ?? new IndentModel(),
                GRNModel = data.Item3.FirstOrDefault() ?? new GRNModel(),
                PurchaseModel = data.Item4.FirstOrDefault() ?? new PurchaseModel(),
                SupplierModel = data.Item5.FirstOrDefault() ?? new SupplierModel(),
                ItemModel = data.Item6.FirstOrDefault() ?? new ItemModel(),
                TrendModel = data.Item7 ?? new List<TrendModel>(),
                PurchaseTrendModel = data.Item8 ?? new List<PurchaseTrendModel>(),
                IndentTrendModel = data.Item9 ?? new List<IndentTrendModel>(),
            };
        }


        public async Task<DietDashboard> GetDietDashboard(DateTime FromDate, DateTime ToDate, string? SearchText, int? WardId, int? DietTypeId)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[5];

            para[0] = new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = FromDate };

            para[1] = new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = ToDate };

            para[2] = new SqlParameter("@SearchText", SqlDbType.NVarChar, 100) { Value = string.IsNullOrWhiteSpace(SearchText) ? DBNull.Value : SearchText };

            para[3] = new SqlParameter("@WardId", SqlDbType.Int) { Value = WardId.HasValue && WardId.Value > 0 ? WardId.Value : DBNull.Value };

            para[4] = new SqlParameter("@DietTypeId", SqlDbType.Int) { Value = DietTypeId.HasValue && DietTypeId.Value > 0 ? DietTypeId.Value : DBNull.Value };

            var data = await sql.Get7ResultsFromSp<
                DietCountSummary,
                DietOrdersByMealType,
                DietOrdersByDietType,
                DailyDietOrderCount,
                TodaysDietOrder,
                FoodPreferenceDistributionDto,
                MealPreparationStatusDto>(
                    "ps_rpt_DietDashboard",
                    para
                );

            return new DietDashboard()
            {
                CountSummary = data.Item1.FirstOrDefault() ?? new DietCountSummary(),
                DietOrdersByMealTypes = data.Item2 ?? new List<DietOrdersByMealType>(),
                DietOrdersByDietTypes = data.Item3 ?? new List<DietOrdersByDietType>(),
                DailyDietOrderCounts = data.Item4 ?? new List<DailyDietOrderCount>(),
                TodaysDietOrders = data.Item5 ?? new List<TodaysDietOrder>(),
                FoodPreferenceDistributions = data.Item6 ?? new List<FoodPreferenceDistributionDto>(),
                MealPreparationStatuses = data.Item7 ?? new List<MealPreparationStatusDto>()
            };
        }


        public async Task<DailyDashBoardOpSubModule> GetDailyDashBoardOPSubModuleDashBoard(int UnitId, DateTime FromDate, DateTime ToDate)
        {
            DatabaseHelper sql = new();
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@UnitId", SqlDbType.Int) { Value = UnitId };
            para[1] = new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = FromDate };
            para[2] = new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = ToDate };

            var data = await sql.Get10ResultsFromSp<
                OpTopCountersModel,
                OpAppointmentCountModel,
                OpBillOverviewModel,
                OpCollectionModel,
                RegistrationAgeWiseModel,
                ConsultingDoctorWiseModel,
                ReferralDoctorWiseModel,
                DepartmentWiseRevenueModel,
                RegistrationTrendModel,
                OpRevenueTrendModel
            >("ps_Daily_DashBoard_OP_SubModule_OverView", para);

            return new DailyDashBoardOpSubModule()
            {
                OpTopCountersModel = data.Item1 ?? new List<OpTopCountersModel>(),
                OpAppointmentCountModel = data.Item2 ?? new List<OpAppointmentCountModel>(),
                OpBillOverviewModel = data.Item3 ?? new List<OpBillOverviewModel>(),
                OpCollectionModel = data.Item4 ?? new List<OpCollectionModel>(),
                RegistrationAgeWiseModel = data.Item5 ?? new List<RegistrationAgeWiseModel>(),
                ConsultingDoctorWiseModel = data.Item6 ?? new List<ConsultingDoctorWiseModel>(),
                ReferralDoctorWiseModel = data.Item7 ?? new List<ReferralDoctorWiseModel>(),
                DepartmentWiseRevenueModel = data.Item8 ?? new List<DepartmentWiseRevenueModel>(),
                RegistrationTrendModel = data.Item9 ?? new List<RegistrationTrendModel>(),
                OpRevenueTrendModel = data.Item10 ?? new List<OpRevenueTrendModel>()
            };
        }


        public async Task<MobileFinancialDashboard> GetFinancialDashboard(int UnitId, DateTime FromDate, DateTime ToDate, int OPIPType)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[4];
            para[0] = new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId };
            para[1] = new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = FromDate };
            para[2] = new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = ToDate };
            para[3] = new SqlParameter("@OPIPType", SqlDbType.Int) { Value = OPIPType };

            var data = await sql.Get11ResultsFromSp<
                ServiceWiseCharges,
                PaymentModeSummary,
                ReceiptAdvanceSummary,
                DoctorWiseBusiness,
                GroupWiseCollection,
                PharmacySaleSummary,
                MobilePackagePatientCount,
                OutstandingSummary,
                InsuranceSummary,
                CompanyWiseOutstanding,
                DepartmentWiseSummary
            >("ps_rtrv_FinancialDashBoard_V2", para);

            return new MobileFinancialDashboard
            {
                ServiceWiseCharges = data.Item1 ?? new List<ServiceWiseCharges>(),
                PaymentModeSummary = data.Item2?.FirstOrDefault() ?? new PaymentModeSummary(),
                ReceiptAdvanceSummary = data.Item3?.FirstOrDefault() ?? new ReceiptAdvanceSummary(),
                DoctorWiseBusiness = data.Item4 ?? new List<DoctorWiseBusiness>(),
                GroupWiseCollection = data.Item5 ?? new List<GroupWiseCollection>(),
                PharmacySaleSummary = data.Item6?.FirstOrDefault() ?? new PharmacySaleSummary(),
                PackagePatientCount = data.Item7 ?? new List<MobilePackagePatientCount>(),
                OutstandingSummary = data.Item8?.FirstOrDefault() ?? new OutstandingSummary(),
                InsuranceSummary = data.Item9?.FirstOrDefault() ?? new InsuranceSummary(),
                CompanyWiseOutstandings = data.Item10 ?? new List<CompanyWiseOutstanding>(),
                DepartmentWiseSummaries = data.Item11 ?? new List<DepartmentWiseSummary>()
            };
        }

        public async Task<OTDashboard> GetOTDashboard(DateTime FromDate, DateTime ToDate)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[2];

            para[0] = new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = FromDate };
            para[1] = new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = ToDate };

            var data = await sql.Get2iResultsFromSp<
                OTDashboardData,
                OTDashboardWorkflowSummary,
                OTDashboardSurgerySummary,
                OTDashboardTableSummary,
                OTDashboardSurgeonSummary,
                OTDashboardSurgeryDetails
            >("ps_OT_Dashboard", para);

            return new OTDashboard
            {
                OTDashboardData = data.Item1?.FirstOrDefault() ?? new OTDashboardData(),
                WorkflowSummary = data.Item2 ?? new List<OTDashboardWorkflowSummary>(),
                SurgerySummary = data.Item3 ?? new List<OTDashboardSurgerySummary>(),
                TableSummary = data.Item4 ?? new List<OTDashboardTableSummary>(),
                SurgeonSummary = data.Item5 ?? new List<OTDashboardSurgeonSummary>(),
                SurgeryDetails = data.Item6 ?? new List<OTDashboardSurgeryDetails>()
            };
        }

        public async Task<PhysioDashboard> GetPhysioDashboard(DateTime? FromDate = null, DateTime? ToDate = null, int? UnitId = null, int TopRows = 8)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[4];
            para[0] = new SqlParameter("@FromDate", SqlDbType.Date) { Value = FromDate.HasValue ? FromDate.Value.Date : DBNull.Value };
            para[1] = new SqlParameter("@ToDate", SqlDbType.Date) { Value = ToDate.HasValue ? ToDate.Value.Date : DBNull.Value };
            para[2] = new SqlParameter("@UnitId", SqlDbType.Int) { Value = UnitId.HasValue && UnitId.Value > 0 ? UnitId.Value : DBNull.Value };
            para[3] = new SqlParameter("@TopRows", SqlDbType.Int) { Value = TopRows > 0 ? TopRows : 8 };

            var data = await sql.Get6ResultsFromSp<
                PhysioCountSummary,
                PhysioRegistrationStatus,
                PhysioAssessmentType,
                PhysioTreatmentPlanStatus,
                PhysioTherapistWorkload,
                PhysioRecentRegistration
            >("ps_Rtrv_PhysioDashboard", para);

            return new PhysioDashboard
            {
                CountSummary = data.Item1?.FirstOrDefault() ?? new PhysioCountSummary(),
                RegistrationStatuses = data.Item2 ?? new List<PhysioRegistrationStatus>(),
                AssessmentTypes = data.Item3 ?? new List<PhysioAssessmentType>(),
                TreatmentPlanStatuses = data.Item4 ?? new List<PhysioTreatmentPlanStatus>(),
                TherapistWorkloads = data.Item5 ?? new List<PhysioTherapistWorkload>(),
                RecentRegistrations = data.Item6 ?? new List<PhysioRecentRegistration>()
            };
        }
    }


}