
using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.OPPatient;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.OPPatient.PhysioTherapy;
using HIMS.Data.Models;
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

        [HttpPost("Header")]
        [Permission(PageCode = "PhysioSchedule", Permission = PagePermission.Add)]
        //[AllowAnonymous]
        public async Task<ApiResponse> Post(List<PhysioTreatmentSessionModel> obj)
        {
            if (obj == null || obj.Count == 0 || obj.Any(x => x.SessionId != 0))
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            var model = obj.Select(x => x.MapTo<HIMS.Data.Models.TPhysioTreatmentSession>()).ToList();

            var sessionIds = await _service.InsertAsync(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Records added successfully.", sessionIds);
        }

        [HttpPut("Header/{id:int}")]
        [Permission(PageCode = "PhysioSchedule", Permission = PagePermission.Edit)]
        //[AllowAnonymous]
        public async Task<ApiResponse> Edit(List<PhysioTreatmentSessionModel> obj)
        {
            if (obj == null || obj.Count == 0 || obj.Any(x => x.SessionId == 0))
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            var model = obj.Select(x => x.MapTo<HIMS.Data.Models.TPhysioTreatmentSession>()).ToList();

            await _service.UpdateAsync(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Records updated successfully.");
        }

        [HttpPost("Detail")]
        [Permission(PageCode = "PhysioSchedule", Permission = PagePermission.Add)]
        //[AllowAnonymous]
        public async Task<ApiResponse> PostDetail(List<PhysioTreatmentSessionDetailModel> obj)
        {
            if (obj == null || obj.Count == 0 || obj.Any(x => x.SessionDetailId != 0))
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            var model = obj.Select(x => x.MapTo<HIMS.Data.Models.TPhysioTreatmentSessionDetail>()).ToList();

            var detailIds = await _service.InsertDetailAsync(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Details added successfully.", detailIds);
        }

        [HttpPut("Detail/{id:int}")]
        [Permission(PageCode = "PhysioSchedule", Permission = PagePermission.Edit)]
        //[AllowAnonymous]
        public async Task<ApiResponse> EditDetail(List<PhysioTreatmentSessionDetailModel> obj)
        {
            if (obj == null || obj.Count == 0 || obj.Any(x => x.SessionDetailId == 0))
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            var model = obj.Select(x => x.MapTo<HIMS.Data.Models.TPhysioTreatmentSessionDetail>()).ToList();

            await _service.UpdateDetailAsync(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Details updated successfully.");
        }

        [HttpPut("Cancel")]
        [Permission(PageCode = "PhysioSchedule", Permission = PagePermission.Delete)]
        //[AllowAnonymous]
        public async Task<ApiResponse> Cancel(PhysioTreatmentSessionCancelModel obj)
        {
            if (obj == null || obj.SessionId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            await _service.CancelAsync(obj.SessionId, obj.CancelReason, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Session cancelled successfully.", obj.SessionId);
        }

        [HttpPost("PhysioTreatmentSessionList")]
        [Permission(PageCode = "PhysioSchedule", Permission = PagePermission.View)]
        //[AllowAnonymous]
        public async Task<IActionResult> PhysioTreatmentSessionList(GridRequestModel objGrid)
        {
            IPagedList<PhysioTreatmentSessionHeaderListDto> sessionList = await _service.PhysioTreatmentSessionListAsync(objGrid);
            return Ok(sessionList.ToGridResponse(objGrid, "Physio Treatment Session List "));
        }

        [HttpPost("PhysioTreatmentSessionDetailList")]
        [Permission(PageCode = "PhysioSchedule", Permission = PagePermission.View)]
        //[AllowAnonymous]
        public async Task<IActionResult> PhysioTreatmentSessionDetailList(GridRequestModel objGrid)
        {
            IPagedList<PhysioTreatmentSessionHeaderDetailDto> sessionList = await _service.PhysioTreatmentSessionDetailListAsync(objGrid);
            return Ok(sessionList.ToGridResponse(objGrid, "Physio Treatment Session Detail List "));
        }

        [HttpPost("GenerateSessions")]
        [Permission(PageCode = "PhysioTreatmentSession", Permission = PagePermission.Add)]
        [AllowAnonymous]
        public async Task<ApiResponse> GenerateSessions(PhysioSessionGenerateModel obj)
        {
            if (obj.PlanId <= 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            await _service.GenerateSessions(obj.PlanId, CurrentUserId);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Sessions generated successfully.");
        }


        [HttpPost("SessionUpdate/{id:int}")]
        //[AllowAnonymous]
        [Permission(PageCode = "PhysioTreatmentSession", Permission = PagePermission.Add)]
        public async Task<ApiResponse> Save(PhysioTreatmentSessionSaveModel obj)
        {
            if (obj == null || obj.SessionId <= 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            var model = obj.MapTo<TPhysioTreatmentSession>();

            foreach (var d in model.TPhysioTreatmentSessionDetails)
            {
                d.SessionDetailId = 0;
                d.SessionId = obj.SessionId;
                d.CreatedBy = CurrentUserId;
                d.CreatedDate = AppTime.Now;
            }

            await _service.SaveSessionAsync(model, CurrentUserId, CurrentUserName);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Session saved successfully.", model.SessionId);
        }
    }
}
