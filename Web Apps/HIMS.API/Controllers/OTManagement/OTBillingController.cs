using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.OPPatient;
using HIMS.API.Models.OTManagement;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Data.Models;
using HIMS.Services.OPPatient;
using HIMS.Services.OTManagment;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.OTManagement
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class OTBillingController : BaseController
    {

        private readonly IOTBillingService _IOTBillingService;

        //List API
        [HttpPost("OTBillList")]
        [Permission(PageCode = "OTBilling", Permission = PagePermission.View)]
        public async Task<ApiResponse> OTBillingList(GridRequestModel objGrid)
        {
            var result = await _IOTBillingService.OTBillingListAsync(objGrid);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "OT Bill List", result);
        }


        [HttpPost("Insert")]
        [Permission(PageCode = "OTBilling", Permission = PagePermission.Add)]
        public async Task<ApiResponse> InsertSP(OTBillingModel obj)
        {
            TOtBilling model = obj.MapTo<TOtBilling>();
            //List<TRefundDetail> objTRefundDetail = obj.TRefundDetails.MapTo<List<TRefundDetail>>();

            if (obj.OtbookingId == 0)
            {
                //model.OTBillTime = Convert.ToDateTime(obj.OTBillTime);
                model.CreatedBy = CurrentUserId;

                await _IOTBillingService.Insert(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }

    }
}
