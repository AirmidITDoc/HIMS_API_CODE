using Asp.Versioning;
using DocumentFormat.OpenXml.EMMA;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.OPPatient;
using HIMS.API.Models.OTManagement;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data.Models;
using HIMS.Services.OPPatient;
using HIMS.Services.OTManagment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.OTManagement
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class OTBillingController : BaseController
    {

        private readonly IOTBillingService _IOTBillingService;

        public OTBillingController(IOTBillingService otBillingService)
        {
            _IOTBillingService = otBillingService
                ?? throw new ArgumentNullException(nameof(otBillingService));
        }

        //List API
        [HttpPost("OTBillList")]
        [Permission(PageCode = "OTBilling", Permission = PagePermission.View)]
        //[AllowAnonymous]
        public async Task<ApiResponse> OTBillingList(GridRequestModel objGrid)
        {
            var result = await _IOTBillingService.OTBillingListAsync(objGrid);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "OT Bill List", result);
        }


        [HttpPost("Insert")]
        [Permission(PageCode = "OTBilling", Permission = PagePermission.Add)]
        //[AllowAnonymous]
        public async Task<ApiResponse> Insert(OTBillingModel obj)
        {
            TOtBilling model = obj.MapTo<TOtBilling>();

            if (obj.otbillingId == 0)
            {
                model.CreatedBy = 1;
                model.CreatedDate = AppTime.Now;
                await _IOTBillingService.Insert(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }

        [HttpPost("Update")]
        [Permission(PageCode = "OTBilling", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> Update(OTBillingModel obj)
        {
            TOtBilling model = obj.MapTo<TOtBilling>();

            if (obj.otbillingId != 0)
            {
                model.ModifiedBy = 1;
                model.ModifiedDate = AppTime.Now;

                // Update detail audit fields
                if (model.TOtBillingDetails != null)
                {
                    foreach (var item in model.TOtBillingDetails)
                    {
                        item.ModifiedBy = 1;
                        item.ModifiedDate = AppTime.Now;
                    }
                }

                await _IOTBillingService.Update(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.");
        }
    }
}
