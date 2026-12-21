using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.OPPatient;
using HIMS.API.Models.Pathology;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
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
    public class PhysioTreatmentPlanController : BaseController
    {
        private readonly IPhysioTreatmentPlanService _service;
        private readonly IGenericService<TPhysioTreatmentPlan> _repository;

        public PhysioTreatmentPlanController(IPhysioTreatmentPlanService service, IGenericService<TPhysioTreatmentPlan> repository)
        {
            _service = service;
            _repository = repository;
        }

        [HttpPost("GetByPhysioId/{id:long}")]
        [Permission(PageCode = "PhysioSchedule", Permission = PagePermission.View)]
        public async Task<ApiResponse> GetByPhysioId(int id)
        {
            if (id == 0)
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");
            }

            var data = await _repository.GetAll(x => x.PhysioId == id);

            var result = data.Select(x => new
            {
                PlanId = x.PlanId,
                PlanNo = x.PlanNo,
                PhysioId = x.PhysioId,
                AssessmentId = x.AssessmentId,
                PlanName = x.PlanName,
                PlanDate = x.PlanDate,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                TotalSessions = x.TotalSessions,
                Frequency = x.Frequency,
                SessionDuration = x.SessionDuration,
                TherapistId = x.TherapistId,
                BillingType = x.BillingType,
                PlanStatus = x.PlanStatus,
                ApprovedBy = x.ApprovedBy,
                ApprovedDate = x.ApprovedDate,
                Remarks = x.Remarks,
                UnitId = x.UnitId,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                ModifiedBy = x.ModifiedBy,
                ModifiedDate = x.ModifiedDate
            }).ToList();

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Data loaded", result);
        }
        [HttpPost("PhysioTreatmentPlanList")]
        [Permission(PageCode = "PhysioSchedule", Permission = PagePermission.View)]
        public async Task<IActionResult> PhysioTreatmentPlanList(GridRequestModel objGrid)
        {
            IPagedList<PhysioTreatmentPlanListDto> PhysioTreatmentPlanList = await _service.PhysioTreatmentPlanListAsync(objGrid);
            return Ok(PhysioTreatmentPlanList.ToGridResponse(objGrid, "Physio Treatment Plan List "));
        }
        [HttpPost]
        [Permission(PageCode = "PhysioSchedule", Permission = PagePermission.Add)]
       // [AllowAnonymous]
        public async Task<ApiResponse> Post(PhysioTreatmentPlanModel obj)
        {
            if (obj.PlanId != 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            var model = obj.MapTo<HIMS.Data.Models.TPhysioTreatmentPlan>();
            var planId = await _service.InsertAsync(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.", planId);
        }

        [HttpPut("{id:long}")]
        [Permission(PageCode = "PhysioSchedule", Permission = PagePermission.Edit)]
        //[AllowAnonymous]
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
