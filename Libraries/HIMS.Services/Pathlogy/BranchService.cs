using HIMS.Core.Domain.Grid;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WkHtmlToPdfDotNet;

namespace HIMS.Services.Pathlogy
{
    public class BranchService : IBranchService
    {
        private readonly Data.Models.HIMSDbContext _context;
        public BranchService(HIMSDbContext HIMSDbContext)
        {
            _context = HIMSDbContext;
        }

        public virtual async Task<IPagedList<UnitBranchWiseRevenueSummaryDto>> UnitBranchWiseRevenueSummaryListAsync(GridRequestModel model,long UnitId)
        {
            var extraParams = new List<SqlParameter>
            {
                new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId }
            };
            return await DatabaseHelper.GetGridDataBySp<UnitBranchWiseRevenueSummaryDto>(model, "ps_UnitBranchWiseRevenueSummary", extraParams);
        }
        public virtual async Task<IPagedList<UnitBranchWiseTestSummaryDto>> UnitBranchWiseTestSummaryListAsync(GridRequestModel model,long UnitId)
        {
            var extraParams = new List<SqlParameter>
            {
                new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId }
            };
            return await DatabaseHelper.GetGridDataBySp<UnitBranchWiseTestSummaryDto>(model, "ps_UnitBranchWise_TestSummary", extraParams);
        }
        public virtual async Task<IPagedList<UnitCategoryTestSummaryDto>> UnitBranchWiseCateGorySummaryListAsync(GridRequestModel model,long UnitId)
        {
            var extraParams = new List<SqlParameter>
            {
                new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId }
            };
            return await DatabaseHelper.GetGridDataBySp<UnitCategoryTestSummaryDto>(model, "ps_UnitBranchWise_CategorySummary", extraParams);
        }
        public virtual async Task<IPagedList<UnitDoctorTestSummaryDto>> UnitBranchWiseDoctorSummaryListAsync(GridRequestModel model, long UnitId)
        {
            var extraParams = new List<SqlParameter>
            {
                new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId }
            };
            return await DatabaseHelper.GetGridDataBySp<UnitDoctorTestSummaryDto>(model, "ps_UnitBranchWise_DoctorSummary", extraParams);
        }
        public virtual async Task<IPagedList<UnitCompanyTestSummaryDto>> UnitBranchWiseCompanySummaryListAsync(GridRequestModel model,long UnitId)
        {
            var extraParams = new List<SqlParameter>
            {
                new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId }
            };
            return await DatabaseHelper.GetGridDataBySp<UnitCompanyTestSummaryDto>(model, "ps_UnitBranchWise_CompanySummary", extraParams);
        }


        public virtual async Task<IPagedList<BranchWiseTestSummaryDto>> BranchWiseTestSummaryList(GridRequestModel model, long UnitId)
        {
            var extraParams = new List<SqlParameter>
            {
                new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId }
            };
            return await DatabaseHelper.GetGridDataBySp<BranchWiseTestSummaryDto>(model, "ps_BranchWiseTest__Summary", extraParams);
        }

        public virtual async Task<IPagedList<BranchWiseDoctorSummaryDto>> BranchWiseDoctorSummaryList(GridRequestModel model, long UnitId)
        {
            var extraParams = new List<SqlParameter>
            {
                new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId }
            };
            return await DatabaseHelper.GetGridDataBySp<BranchWiseDoctorSummaryDto>(model, "ps_BranchWise__DoctorSummary", extraParams);
        }

        public virtual async Task<IPagedList<BranchWiseCompanySummaryDto>> BranchWiseCompanySummaryList(GridRequestModel model, long UnitId)
        {
            var extraParams = new List<SqlParameter>
            {
                new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId }
            };
            return await DatabaseHelper.GetGridDataBySp<BranchWiseCompanySummaryDto>(model, "ps_BranchWise__CompanySummary", extraParams);
        }
        public virtual async Task<IPagedList<BranchWiseCategorySummaryDto>> BranchWiseCategorySummaryList(GridRequestModel model, long UnitId)
        {
            var extraParams = new List<SqlParameter>
            {
                new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId }
            };
            return await DatabaseHelper.GetGridDataBySp<BranchWiseCategorySummaryDto>(model, "ps_BranchWise__CategorySummary", extraParams);
        }
        public virtual async Task<IPagedList<DailyCollectionDetailList>> DailyCollectionDetailList(GridRequestModel model, long UnitId)
        {
            var extraParams = new List<SqlParameter>
            {
                new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId }
            };
            return await DatabaseHelper.GetGridDataBySp<DailyCollectionDetailList>(model, "ps_rtrv_DailyCollectionList", extraParams);
        }

    }
}
