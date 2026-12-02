using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.Diet;
using HIMS.API.Models.Inventory;
using HIMS.API.Models.Masters;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DTO.Inventory;
using HIMS.Data.DTO.OTManagement;
using HIMS.Data.Models;
using HIMS.Services.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.Masters.SurgeryMasterController
{

    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class SurgeryMasterController : BaseController
    {
        private readonly IGenericService<MOtSurgeryMaster> _repository;
        private readonly ISurgeryMasterService _ISurgeryMasterService;

        public SurgeryMasterController(ISurgeryMasterService repository ,IGenericService<MOtSurgeryMaster> repository1)
        {
            _ISurgeryMasterService = repository;
            _repository = repository1;

        }
        [HttpGet("GetServiceListwithSurgeryWise")]
        [Permission(PageCode = "OTManagement|SetupOtManagment", Permission = PagePermission.View)]
        public async Task<ApiResponse> GetServiceListwithSurgeryWise(int TariffId, int ClassId, bool IsProcedure, string ServiceName)
        {
            var resultList = await _ISurgeryMasterService.GetServiceListwithSurgeryWise(TariffId, ClassId, IsProcedure, ServiceName);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Get ServiceList with Surgery Wise List.", resultList);
        }


        [HttpPost("SurgeryMasterList")]
        [Permission(PageCode = "OTManagement|SetupOtManagment", Permission = PagePermission.View)]
        //[Permission]
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<SurgeryMasterListDto> SurgeryMasterList = await _ISurgeryMasterService.GetListAsync(objGrid);
            return Ok(SurgeryMasterList.ToGridResponse(objGrid, "SurgeryMaster List "));
        }
        [HttpGet]
        [Route("GetSurgeryTypeByOTSurgery")]
        [Permission(PageCode = "OTManagement|SetupOtManagment", Permission = PagePermission.View)]
        public async Task<ApiResponse> GetDropdown()
        {
            var MOttableMasterList = await _repository.GetAll(x => x.IsActive.Value);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "getlocationByOttable dropdown", MOttableMasterList.Select(x => new { x.SurgeryId, x.SiteDescId, x.SurgeryName,x.TotalDuration}));
        }
       

        [HttpGet("{id?}")]
        [Permission(PageCode = "OTManagement|SetupOtManagment", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> Get(int id)
        {
            if (id == 0)
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");
            }
            var data = await _repository.GetById(x => x.SurgeryId == id);
            return data.ToSingleResponse<MOtSurgeryMaster, SurgeryMasterModel>("SurgeryMaster");
        }
       
        [HttpGet("GetSurgeryNameBySurgeryType/{id?}")]
        [Permission(PageCode = "OTManagement|SetupOtManagment", Permission = PagePermission.View)]
        public async Task<ApiResponse> GetSurgeryName(int id)
        {
            if (id == 0)
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");
            }

            var data = _ISurgeryMasterService.GetSurgeryNameBySurgeryType(id);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Data loaded", data);
        }
       
        //Add API
        [HttpPost]
        [Permission(PageCode = "OTManagement|SetupOtManagment", Permission = PagePermission.Add)]
        public async Task<ApiResponse> Post(SurgeryMasterModel obj)
        {
            MOtSurgeryMaster model = obj.MapTo<MOtSurgeryMaster>();
            model.IsActive = true;
            if (obj.SurgeryId == 0)
            {
                model.CreatedBy = CurrentUserId;
                model.CreatedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                await _ISurgeryMasterService.InsertAsync(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record  added successfully.");
        }

        //Edit API
        [HttpPut("{id:int}")]
        [Permission(PageCode = "OTManagement|SetupOtManagment", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> Edit(SurgeryMasterModel obj)
        {
            MOtSurgeryMaster model = obj.MapTo<MOtSurgeryMaster>();
            model.IsActive = true;
            if (obj.SurgeryId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {

                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;

                await _ISurgeryMasterService.UpdateAsync(model, CurrentUserId, CurrentUserName, new string[2] { "CreatedBy", "CreatedDate" });
            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.");
        }


        //Delete API
        [HttpDelete]

        [Permission(PageCode = "OTManagement|SetupOtManagment", Permission = PagePermission.Delete)]
        public async Task<ApiResponse> Delete(int Id)
        {
            MOtSurgeryMaster? model = await _repository.GetById(x => x.SurgeryId == Id);
            if ((model?.SurgeryId ?? 0) > 0)
            {
                model.IsActive = false;
                model.ModifiedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                await _repository.SoftDelete(model, CurrentUserId, CurrentUserName);
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record deleted successfully.");
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
        }
    }
}