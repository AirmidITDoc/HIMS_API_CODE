using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.IPPatient;
using HIMS.API.Models.OTManagement;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DTO.OTManagement;
using HIMS.Data.Models;
using HIMS.Services.IPPatient;
using HIMS.Services.OTManagment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.OTManagement
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class OTCheckListController : BaseController
    {
        private readonly IGenericService<TOtCheckList> _repository;
        private readonly IOTCheckListService _IOTCheckListService;

        public OTCheckListController(IGenericService<TOtCheckList> repository, IOTCheckListService iOTCheckListService)
        {
            _repository = repository;
            _IOTCheckListService = iOTCheckListService;
        }

        //List API
        [HttpPost]
        [Route("[action]")]
        [Permission(PageCode = "OTReservation|OTManagement", Permission = PagePermission.View)]
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<TOtCheckList> OTCheckList = await _repository.GetAllPagedAsync(objGrid);
            return Ok(OTCheckList.ToGridResponse(objGrid, "OTCheckList "));
        }

        [HttpGet("{id?}")]
        [Permission(PageCode = "OTReservation|OTManagement", Permission = PagePermission.View)]

        public async Task<ApiResponse> Get(int id)
        {

            var data1 = await _repository.GetById(x => x.OtcheckListId == id);
            return data1.ToSingleResponse<TOtCheckList, OTCheckListModel>("TOtCheckList");
        }


        [HttpPost("OTChecklist")]
         [Permission(PageCode = "OTReservation|OTManagement", Permission = PagePermission.View)]
       
        public async Task<IActionResult> Lists(GridRequestModel objGrid)
        {
            IPagedList<TOtCheckListDto> TOtCheckListDtolist = await _IOTCheckListService.TOtCheckListAsync(objGrid);
            return Ok(TOtCheckListDtolist.ToGridResponse(objGrid, "TOtCheck List "));
        }


        [HttpPost]
        [Permission(PageCode = "OTReservation|OTManagement", Permission = PagePermission.Add)]
        //[AllowAnonymous]
        public async Task<ApiResponse> Post(List<OTCheckListModel> objList)
        {
            if (objList == null || objList.Count == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data received");

            var addedIds = new List<long>();

            foreach (var obj in objList)
            {
                if (obj.OtcheckListId != 0)
                    return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid params");

                TOtCheckList model = obj.MapTo<TOtCheckList>();
                await _IOTCheckListService.InsertAsync(model, CurrentUserId, CurrentUserName);
                addedIds.Add(model.OtcheckListId);
            }

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Records added successfully.", addedIds);
        }

        [HttpPut]
        [Permission(PageCode = "OTReservation|OTManagement", Permission = PagePermission.Edit)]
       // [AllowAnonymous]
        public async Task<ApiResponse> Edit(List<OTCheckListModel> objList)
        {
            if (objList == null || objList.Count == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data received");

            var updatedIds = new List<long>();

            foreach (var obj in objList)
            {
                if (obj.OtcheckListId == 0)
                    continue;

                TOtCheckList model = obj.MapTo<TOtCheckList>();
                await _IOTCheckListService.UpdateAsync(model, CurrentUserId, CurrentUserName, new[] { "CreatedBy", "CreatedDate" });
                updatedIds.Add(model.OtcheckListId);
            }

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Records updated successfully.", updatedIds);
        }
    }
}