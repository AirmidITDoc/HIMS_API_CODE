using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.API.Extensions;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Data;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Models;
using HIMS.Services.Pathlogy;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.Pathology
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class BranchController : BaseController
    {
        private readonly IBranchService _IBranchService;
        public BranchController(IBranchService repository)
        {
            _IBranchService = repository;

        }

        [HttpPost("UnitBranchWiseRevenueSummary")]

        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        public async Task<IActionResult> UnitBranchWiseRevenueSummaryList(GridRequestModel objGrid)
        {
            //  long UnitId = 1;
            long UnitId = Context.UnitId;

            IPagedList<UnitBranchWiseRevenueSummaryDto> UnitBranchWiseRevenueSummaryList = await _IBranchService.UnitBranchWiseRevenueSummaryListAsync(objGrid, UnitId);
            return Ok(UnitBranchWiseRevenueSummaryList.ToGridResponse(objGrid, "Unit Branch Wise Revenue Summary List"));
        }


        [HttpPost("UnitBranchWiseTestSummary")]

        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        public async Task<IActionResult> UnitBranchWiseTestSummaryList(GridRequestModel objGrid)
        {
            //  long UnitId = 1;
            long UnitId = Context.UnitId;
            IPagedList<UnitBranchWiseTestSummaryDto> UnitBranchWiseTestSummaryList = await _IBranchService.UnitBranchWiseTestSummaryListAsync(objGrid, UnitId);
            return Ok(UnitBranchWiseTestSummaryList.ToGridResponse(objGrid, "Unit Branch Wise Test Summary List"));
        }
        [HttpPost("UnitBranchWiseCategorySummary")]

        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        public async Task<IActionResult> UnitBranchWiseCategorySummaryList(GridRequestModel objGrid)
        {

            //  long UnitId = 1;
            long UnitId = Context.UnitId;
            IPagedList<UnitCategoryTestSummaryDto> UnitBranchWiseCategorySummaryList = await _IBranchService.UnitBranchWiseCateGorySummaryListAsync(objGrid, UnitId);
            return Ok(UnitBranchWiseCategorySummaryList.ToGridResponse(objGrid, "UnitBranchWiseCategorySummary List"));
        }
        [HttpPost("UnitBranchWiseDoctorSummary")]

        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        public async Task<IActionResult> UnitBranchWiseDoctorSummaryList(GridRequestModel objGrid)
        {

            //  long UnitId = 1;
            long UnitId = Context.UnitId;
            IPagedList<UnitDoctorTestSummaryDto> UnitBranchWiseCategorySummaryList = await _IBranchService.UnitBranchWiseDoctorSummaryListAsync(objGrid, UnitId);
            return Ok(UnitBranchWiseCategorySummaryList.ToGridResponse(objGrid, "UnitBranchWiseDoctorSummary List"));
        }
        [HttpPost("UnitBranchWiseCompanySummary")]

        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        public async Task<IActionResult> UnitBranchWiseCompanySummaryList(GridRequestModel objGrid)
        {

            //  long UnitId = 1;
            long UnitId = Context.UnitId;
            IPagedList<UnitCompanyTestSummaryDto> UnitBranchWiseCompanySummaryList = await _IBranchService.UnitBranchWiseCompanySummaryListAsync(objGrid, UnitId);
            return Ok(UnitBranchWiseCompanySummaryList.ToGridResponse(objGrid, "UnitBranchWiseDoctorSummary List"));
        }


        [HttpPost("BranchWiseTestSummaryList")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        public async Task<IActionResult> BranchWiseTestSummaryList(GridRequestModel objGrid)
        {
            long UnitId = Context.UnitId;
            IPagedList<BranchWiseTestSummaryDto> BranchWiseTestSummaryList = await _IBranchService.BranchWiseTestSummaryList(objGrid, UnitId);
            return Ok(BranchWiseTestSummaryList.ToGridResponse(objGrid, "BranchWiseTestSummary List"));
        }

        [HttpPost("BranchWiseDoctorSummaryList")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        public async Task<IActionResult> BranchWiseDoctorSummaryList(GridRequestModel objGrid)
        {
            long UnitId = Context.UnitId;
            IPagedList<BranchWiseDoctorSummaryDto> BranchWiseDoctorSummaryList = await _IBranchService.BranchWiseDoctorSummaryList(objGrid, UnitId);
            return Ok(BranchWiseDoctorSummaryList.ToGridResponse(objGrid, "BranchWiseDoctorSummary List"));
        }


        [HttpPost("BranchWiseCompanySummaryList")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        public async Task<IActionResult> BranchWiseCompanySummaryList(GridRequestModel objGrid)
        {
            long UnitId = Context.UnitId;
            IPagedList<BranchWiseCompanySummaryDto> BranchWiseCompanySummaryList = await _IBranchService.BranchWiseCompanySummaryList(objGrid, UnitId);
            return Ok(BranchWiseCompanySummaryList.ToGridResponse(objGrid, "BranchWiseCompanySummary List"));
        }

        [HttpPost("BranchWiseCategorySummaryList")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        public async Task<IActionResult> BranchWiseCategorySummaryList(GridRequestModel objGrid)
        {
            long UnitId = Context.UnitId;
            IPagedList<BranchWiseCategorySummaryDto> BranchWiseCategorySummaryList = await _IBranchService.BranchWiseCategorySummaryList(objGrid, UnitId);
            return Ok(BranchWiseCategorySummaryList.ToGridResponse(objGrid, "BranchWiseCategorySummary List"));
        }
        [HttpPost("DailyCollectionDetailList")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        public async Task<IActionResult> DailyCollectionDetailList(GridRequestModel objGrid)
        {

            //  long UnitId = 1;
            long UnitId = Context.UnitId;

            IPagedList<DailyCollectionDetailList> DailyCollectionDetailList = await _IBranchService.DailyCollectionDetailList(objGrid, UnitId);
            return Ok(DailyCollectionDetailList.ToGridResponse(objGrid, "Daily Collection Detail List"));
        }





    }
}