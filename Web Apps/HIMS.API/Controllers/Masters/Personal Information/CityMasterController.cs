using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.Masters;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DTO.Administration;
using HIMS.Data.Models;
using HIMS.Services.Administration;
using HIMS.Services.Masters;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.Masters.Personal_Information
{

    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class CityMasterController : BaseController
    {
        private readonly ICityMasterServie _ICityMasterService;
        private readonly IGenericService<MCityMaster> _repository;
        public CityMasterController(IGenericService<MCityMaster> repository, ICityMasterServie cityMasterService)
        {
            _repository = repository;
            _ICityMasterService = cityMasterService;
        }
        //List API
        [HttpPost]
        [Route("[action]")]

        [Permission(PageCode = "CityMaster", Permission = PagePermission.View)]
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<MCityMaster> MCityMasterList = await _repository.GetAllPagedAsync(objGrid);
            return Ok(MCityMasterList.ToGridResponse(objGrid, "City List"));
        }

        [HttpGet("{id?}")]
        //[Permission(PageCode = "CityMaster", Permission = PagePermission.View)]
        [AnyPermission(Permission = PagePermission.View)]
        
        public async Task<ApiResponse> Get(int id)
        {
            if (id == 0)
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");
            }
            var data = await _repository.GetById(x => x.CityId == id);
            return data.ToSingleResponse<MCityMaster, CityMasterModel>("CityMaster");
        }
        //[HttpPost("DistrictLgdcode")]
        //public async Task<IActionResult> GetByDistrictLgdcode(GridRequestModel objGrid)
        //{
        //    IPagedList<MCityMaster> MCityMasterList = await _repository.GetAllPagedAsync(objGrid);
        //    return Ok(MCityMasterList.ToGridResponse(objGrid, "City List"));
        //}
        [HttpPost("DistrictLgdcode")]
        [Permission(PageCode = "CityMaster", Permission = PagePermission.Add)]
        public async Task<IActionResult> GetByDistrictLgdcode(GridRequestModel objGrid)
        {
            IPagedList<DistrictLGDCodeDto> DistrictLGDCodeList = await _ICityMasterService.DistrictLGDCodeListAsync(objGrid);
            return Ok(DistrictLGDCodeList.ToGridResponse(objGrid, "DistrictLGDCode List "));
        }
        //Add API
        [HttpPost]

        [Permission(PageCode = "CityMaster", Permission = PagePermission.Add)]
        public async Task<ApiResponse> Post(CityMasterModel obj)
        {
            MCityMaster model = obj.MapTo<MCityMaster>();
            model.IsActive = true;
            if (obj.CityId == 0)
            {
                model.CreatedBy = CurrentUserId;
                model.CreatedDate = AppTime.Now;
                await _repository.Add(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }

        //Edit API
        [HttpPut("{id:int}")]

        [Permission(PageCode = "CityMaster", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> Edit(CityMasterModel obj)
        {
            MCityMaster model = obj.MapTo<MCityMaster>();
            if (obj.CityId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {
                model.ModifiedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                await _repository.Update(model, CurrentUserId, CurrentUserName, new string[2] { "CreatedBy", "CreatedDate" });
            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.");
        }
        //Delete API
        [HttpDelete]

        [Permission(PageCode = "CityMaster", Permission = PagePermission.Delete)]
        public async Task<ApiResponse> Delete(int Id)
        {
            MCityMaster model = await _repository.GetById(x => x.CityId == Id);
            if ((model?.CityId ?? 0) > 0)
            {
                model.IsActive = model.IsActive == true ? false : true;
                model.ModifiedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                await _repository.SoftDelete(model, CurrentUserId, CurrentUserName);
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record deleted successfully.");
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
        }

        [HttpGet]
        [AnyPermission(Permission = PagePermission.View)]
        //[Permission(PageCode = "CityMaster|CompanyMaster|SupplierMaster|ExternalInvestigation|GRN", Permission = PagePermission.View)]
        [Route("get-cities")]
       // [Permission]
        public async Task<ApiResponse> GetDropdown()
        {
            var McityMasterList = await _repository.GetAll(x => x.IsActive.Value);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "City dropdown", McityMasterList.Select(x => new { x.CityId, x.StateId, x.CityName }));
        }
    }
}