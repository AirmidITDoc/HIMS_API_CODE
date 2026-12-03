using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.Masters;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.Models;
using HIMS.Services.Masters;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.Masters.PhysioMaster
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class PhysioTherapyMasterController : BaseController
    {
        private readonly IGenericService<MPhysioTherapy> _repository;
        private readonly IPhysioTherapyService _physioTherapyService;

        public PhysioTherapyMasterController(IGenericService<MPhysioTherapy> repository, IPhysioTherapyService physioTherapyService)
        {
            _repository = repository;
            _physioTherapyService = physioTherapyService;
        }

        [HttpPost]
        [Route("[action]")]
        [Permission(PageCode = "PhysioTherapyMaster", Permission = PagePermission.View)]
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<MPhysioTherapy> list = await _physioTherapyService.GetAllPagedAsync(objGrid);
            return Ok(list.ToGridResponse(objGrid, "Physio Therapy List"));
        }

        [HttpGet("{id?}")]
        [Permission(PageCode = "PhysioTherapyMaster", Permission = PagePermission.View)]
        public async Task<ApiResponse> Get(long id)
        {
            if (id == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");

            var data = await _repository.GetById(x => x.TherapyId == id);
            return data.ToSingleResponse<MPhysioTherapy, PhysioTherapyModel>("Physio Therapy");
        }

        [HttpPost]
        [Permission(PageCode = "PhysioTherapyMaster", Permission = PagePermission.Add)]
        public async Task<ApiResponse> Post(PhysioTherapyModel obj)
        {
            if (obj.TherapyId != 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            MPhysioTherapy model = obj.MapTo<MPhysioTherapy>();
            model.IsActive = true;
            model.CreatedBy = CurrentUserId;
            model.CreatedDate = AppTime.Now;
            await _repository.Add(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }

        [HttpPut("{id:long}")]
        [Permission(PageCode = "PhysioTherapyMaster", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> Edit(PhysioTherapyModel obj)
        {
            if (obj.TherapyId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            MPhysioTherapy model = obj.MapTo<MPhysioTherapy>();
            model.IsActive = true;
            model.ModifiedBy = CurrentUserId;
            model.ModifiedDate = AppTime.Now;
            await _repository.Update(model, CurrentUserId, CurrentUserName, new[] { "CreatedBy", "CreatedDate" });

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.");
        }

        [HttpDelete]
        [Permission(PageCode = "PhysioTherapyMaster", Permission = PagePermission.Delete)]
        public async Task<ApiResponse> Delete(long id)
        {
            MPhysioTherapy? model = await _repository.GetById(x => x.TherapyId == id);
            if ((model?.TherapyId ?? 0) == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            model.IsActive = model.IsActive != true;
            model.ModifiedBy = CurrentUserId;
            model.ModifiedDate = AppTime.Now;
            await _repository.SoftDelete(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record deleted successfully.");
        }
    }
}
