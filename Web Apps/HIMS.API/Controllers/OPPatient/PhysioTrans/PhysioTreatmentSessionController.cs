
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
    public class PhysioTreatmentSessionController : BaseController
    {
        private readonly IPhysioTreatmentSessionService _service;
        public PhysioTreatmentSessionController(IPhysioTreatmentSessionService service)
        {
            _service = service;
        }

        [HttpPost]
        //[Permission(PageCode = "PhysioTreatmentSession", Permission = PagePermission.Add)]
        [AllowAnonymous]
        public async Task<ApiResponse> Post(PhysioTreatmentSessionModel obj)
        {
            if (obj.SessionId != 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            var model = obj.MapTo<HIMS.Data.Models.TPhysioTreatmentSession>();

            var sessionId = await _service.InsertAsync(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK,"Record added successfully.",sessionId);
        }

        [HttpPut("{id:long}")]
        //[Permission(PageCode = "PhysioTreatmentSession", Permission = PagePermission.Edit)]
        [AllowAnonymous]
        public async Task<ApiResponse> Edit(long id, PhysioTreatmentSessionModel obj)
        {
            if (obj.SessionId == 0 || obj.SessionId != id)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            var model = obj.MapTo<HIMS.Data.Models.TPhysioTreatmentSession>();

            await _service.UpdateAsync(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK,"Record updated successfully.",model.SessionId);
        }
    }
}
