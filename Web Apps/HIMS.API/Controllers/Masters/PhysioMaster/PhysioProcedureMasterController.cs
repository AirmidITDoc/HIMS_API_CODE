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
    public class PhysioProcedureMasterController : BaseController
    {
        private readonly IGenericService<MPhysioProcedure> _repository;
        private readonly IPhysioProcedureService _physioProcedureService;

        public PhysioProcedureMasterController(IGenericService<MPhysioProcedure> repository, IPhysioProcedureService physioProcedureService)
        {
            _repository = repository;
            _physioProcedureService = physioProcedureService;
        }

        [HttpPost]
        [Route("[action]")]
        [Permission(PageCode = "PhysioProcedureMaster", Permission = PagePermission.View)]
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<MPhysioProcedure> list = await _physioProcedureService.GetAllPagedAsync(objGrid);
            return Ok(list.ToGridResponse(objGrid, "Physio Procedure List"));
        }

        [HttpGet("{id?}")]
        [Permission(PageCode = "PhysioProcedureMaster", Permission = PagePermission.View)]
        public async Task<ApiResponse> Get(long id)
        {
            if (id == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");

            var data = await _repository.GetById(x => x.ProcedureId == id);
            return data.ToSingleResponse<MPhysioProcedure, PhysioProcedureModel>("Physio Procedure");
        }

        [HttpPost]
        [Permission(PageCode = "PhysioProcedureMaster", Permission = PagePermission.Add)]
        public async Task<ApiResponse> Post(PhysioProcedureModel obj)
        {
            if (obj.ProcedureId != 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            MPhysioProcedure model = obj.MapTo<MPhysioProcedure>();
            model.IsActive = true;
            model.CreatedBy = CurrentUserId;
            model.CreatedDate = AppTime.Now;
            await _repository.Add(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }

        [HttpPut("{id:long}")]
        [Permission(PageCode = "PhysioProcedureMaster", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> Edit(PhysioProcedureModel obj)
        {
            if (obj.ProcedureId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            MPhysioProcedure model = obj.MapTo<MPhysioProcedure>();
            model.IsActive = true;
            model.ModifiedBy = CurrentUserId;
            model.ModifiedDate = AppTime.Now;
            await _repository.Update(model, CurrentUserId, CurrentUserName, new[] { "CreatedBy", "CreatedDate" });

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.");
        }

        [HttpDelete]
        [Permission(PageCode = "PhysioProcedureMaster", Permission = PagePermission.Delete)]
        public async Task<ApiResponse> Delete(long id)
        {
            MPhysioProcedure? model = await _repository.GetById(x => x.ProcedureId == id);
            if ((model?.ProcedureId ?? 0) == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            model.IsActive = model.IsActive != true;
            model.ModifiedBy = CurrentUserId;
            model.ModifiedDate = AppTime.Now;
            await _repository.SoftDelete(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record deleted successfully.");
        }
    }
}
