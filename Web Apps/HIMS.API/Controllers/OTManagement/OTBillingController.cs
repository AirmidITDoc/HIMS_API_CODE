using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Data.Models;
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
    }
}
