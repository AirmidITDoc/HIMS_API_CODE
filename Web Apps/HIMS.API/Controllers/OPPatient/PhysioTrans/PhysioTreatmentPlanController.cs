using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.OPPatient;
using HIMS.Core;
using HIMS.Core.Infrastructure;
using HIMS.Services.OPPatient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.OPPatient.PhysioTrans
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class PhysioTreatmentPlanController : BaseController
    {
        private readonly IPhysioTreatmentPlanService _service;

        public PhysioTreatmentPlanController(IPhysioTreatmentPlanService service)
        {
            _service = service;
        }

        [HttpPost]
        //[Permission(PageCode = "PhysioTreatmentPlan", Permission = PagePermission.Add)]
        [AllowAnonymous]
        public async Task<ApiResponse> Post(PhysioTreatmentPlanModel obj)
        {
            if (obj.PlanId != 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            var model = obj.MapTo<HIMS.Data.Models.TPhysioTreatmentPlan>();
            var planId = await _service.InsertAsync(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.", planId);
        }

        [HttpPut("{id:long}")]
        //[Permission(PageCode = "PhysioTreatmentPlan", Permission = PagePermission.Edit)]
        [AllowAnonymous]
        public async Task<ApiResponse> Edit(PhysioTreatmentPlanModel obj)
        {
            if (obj.PlanId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            var model = obj.MapTo<HIMS.Data.Models.TPhysioTreatmentPlan>();
            await _service.UpdateAsync(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.", model.PlanId);
        }
    }
}
