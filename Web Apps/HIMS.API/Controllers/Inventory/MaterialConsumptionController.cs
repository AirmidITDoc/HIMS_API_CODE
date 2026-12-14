using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.Inventory;
using HIMS.API.Models.Pathology;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DTO.Inventory;
using HIMS.Data.Models;
using HIMS.Services.Inventory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.Inventory
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class MaterialConsumptionController : BaseController
    {
        private readonly IMaterialConsumption _IMaterialConsumption;
        private readonly IGenericService<TMaterialConsumptionHeader> _repository;
        public MaterialConsumptionController(IMaterialConsumption repository, IGenericService<TMaterialConsumptionHeader> repository1)
        {
            _IMaterialConsumption = repository;
            _repository = repository1;
        }
        [HttpPost("MaterialConsumptionList")]
        [Permission(PageCode = "MaterialConsumption", Permission = PagePermission.View)]


        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<MaterialConsumptionListDto> MaterialConsumptionList = await _IMaterialConsumption.MaterialConsumptionList(objGrid);
            return Ok(MaterialConsumptionList.ToGridResponse(objGrid, "MaterialConsumption App List"));
        }
        [HttpPost("MaterialConsumptionDetailsList")]

        [Permission(PageCode = "MaterialConsumption", Permission = PagePermission.View)]
        public async Task<IActionResult> MaterialConsumptionDetailList(GridRequestModel objGrid)
        {
            IPagedList<MaterialConsumDetailListDto> MaterialConsumptionList = await _IMaterialConsumption.MaterialConsumptiondetailList(objGrid);
            return Ok(MaterialConsumptionList.ToGridResponse(objGrid, "MaterialConsumption Detail App List"));
        }


        [HttpGet("{id?}")]
         [Permission(PageCode = "MaterialConsumption", Permission = PagePermission.View)]
     //   [AllowAnonymous]
  
        public async Task<ApiResponse> Get(int id)
        {
            if (id == 0)
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");
            }
            var data = await _repository.GetById(x => x.AdmId  == id);
            return data.ToSingleResponse<TMaterialConsumptionHeader, MaterialConsumptionHeaderModel>("TMaterialConsumptionHeader");
        }

        [HttpPost("InsertEDMX")]

        [Permission(PageCode = "MaterialConsumption", Permission = PagePermission.Add)]
        public async Task<ApiResponse> InsertEDMX(MaterialConsumptionHeader obj)
        {
            TMaterialConsumptionHeader model = obj.MaterialConsumption.MapTo<TMaterialConsumptionHeader>();
            List<TCurrentStock> ObjCurrentStock = obj.CurrentStockUpdate.MapTo<List<TCurrentStock>>();
            if (obj.MaterialConsumption.MaterialConsumptionId == 0)
            {
                
                model.AddedBy = CurrentUserId;
                await _IMaterialConsumption.InsertAsync(model, ObjCurrentStock, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Material Consumption  added successfully.", model.MaterialConsumptionId);
        }


        [HttpPost("UpdateEDMX")]
        [Permission(PageCode = "MaterialConsumption", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> UpdateEDMX(MaterialConsumptionHeader obj)
        {
            if (obj.MaterialConsumption.MaterialConsumptionId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            TMaterialConsumptionHeader model = obj.MaterialConsumption.MapTo<TMaterialConsumptionHeader>();
            List<TCurrentStock> ObjCurrentStock = obj.CurrentStockUpdate.MapTo<List<TCurrentStock>>();

            model.ModifiedBy = CurrentUserId;
            await _IMaterialConsumption.UpdateAsync(model, ObjCurrentStock, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK,"Material Consumption updated successfully.", model.MaterialConsumptionId);
        }


    }
}