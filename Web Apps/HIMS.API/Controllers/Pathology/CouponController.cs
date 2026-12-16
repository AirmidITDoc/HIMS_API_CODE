using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.Pathology;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Models;
using HIMS.Services.IPPatient;
using HIMS.Services.Nursing;
using HIMS.Services.Pathlogy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.Pathology
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class CouponController : BaseController
    {
        private readonly ICouponService _ICouponService;
        public CouponController(ICouponService ICouponService)
        {
            _ICouponService = ICouponService;
        }

        [HttpPost("CouponPatientList")]
        [AllowAnonymous]
        //[Permission(PageCode = "TallyInterface", Permission = PagePermission.View)]
        public async Task<IActionResult> CouponPatientList(GridRequestModel objGrid)
        {
            IPagedList<CouponPatientListDto> CouponPatientList = await _ICouponService.CouponPatientListAsync(objGrid);
            return Ok(CouponPatientList.ToGridResponse(objGrid, "Coupon Patient List "));
        }
        [HttpPost("CouponDetailList")]
        [AllowAnonymous]
        //[Permission(PageCode = "TallyInterface", Permission = PagePermission.View)]
        public async Task<IActionResult> CouponDetailList(GridRequestModel objGrid)
        {
            IPagedList<CouponDetailListDto> CouponDetailList = await _ICouponService.CouponDetailListAsync(objGrid);
            return Ok(CouponDetailList.ToGridResponse(objGrid, "Coupon Detail List "));
        }
        [HttpPost("CouponServiceDetailList")]
        [AllowAnonymous]
        //[Permission(PageCode = "TallyInterface", Permission = PagePermission.View)]
        public async Task<IActionResult> CouponServiceDetailList(GridRequestModel objGrid)
        {
            IPagedList<CouponServiceDetailListDto> CouponServiceDetailList = await _ICouponService.CouponServiceDetailListAsync(objGrid);
            return Ok(CouponServiceDetailList.ToGridResponse(objGrid, "Coupon Service Detail List "));
        }

        [HttpPost("Insert")]
        [AllowAnonymous]
        public async Task<ApiResponse> Insert(CouponModel obj)
        {
            if (obj.BillNo != 0)
            {
                await _ICouponService.Insert(obj.BillNo, obj.OPIPID);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record Added successfully.");
        }

    }
}
