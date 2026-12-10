using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.Masters;
using HIMS.API.Models.OutPatient;
using HIMS.API.Models.Pathology;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DTO.Inventory;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Models;
using HIMS.Services.Pathlogy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static HIMS.API.Models.OTManagement.OtbookingModelValidator;

namespace HIMS.API.Controllers.Pathology
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class HomeCollectionController : BaseController
    {
        private readonly IHomeCollectionService _IHomeCollectionService;
        private readonly IGenericService<THomeCollectionRegistrationInfo> _repository;

        public HomeCollectionController(IHomeCollectionService repository, IGenericService<THomeCollectionRegistrationInfo> repository1)
        {
            _IHomeCollectionService = repository;
            _repository = repository1;


        }
        //List API Get By Id
        [HttpGet("{id?}")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
       // [Permission]
        public async Task<ApiResponse> Get(int id)
        {
            if (id == 0)
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");
            }
            var data = await _repository.GetById(x => x.HomeCollectionId == id);
            return data.ToSingleResponse<THomeCollectionRegistrationInfo, HomeCollectionModel>("THomeCollectionRegistrationInfo");
        }



        [HttpGet("PhlebotomistCombo")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<ApiResponse> GetAutoComplete(string Keyword)
        {
            if (string.IsNullOrWhiteSpace(Keyword) || Keyword == "%")
            {
                Keyword = string.Empty;
            }

            var data = await _IHomeCollectionService.SearchCollection(Keyword);
            return ApiResponseHelper.GenerateResponse( ApiStatusCode.Status200OK,"Phlebotomist List",data.Select(x => new {x.PhlebotomistId,x.PhlebotomistName}));
        }



        [HttpPost("homeCollectionDetList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission]
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<homeCollectionDetListDto> homeCollectionDetList = await _IHomeCollectionService.GetListAsync(objGrid);
            return Ok(homeCollectionDetList.ToGridResponse(objGrid, "homeCollectionDet List"));
        }



        [HttpPost("homeCollectionDetListMobile")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
     //   [AllowAnonymous]
        public async Task<IActionResult> Lists(GridRequestModel objGrid)
        {
            IPagedList<HomeCollectionDetListMobileDto> homeCollectionDetList = await _IHomeCollectionService.GetListM(objGrid);
            return Ok(homeCollectionDetList.ToGridResponse(objGrid, "homeCollectionDet List"));
        }

        [HttpPost("homeCollectionPatientCountList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
       // [Permission]
        public async Task<IActionResult> PatientList(GridRequestModel objGrid)
        {
            IPagedList<HomeCollectionPatientListDto> homeCollectionPatientList = await _IHomeCollectionService.HomeGetListAsync(objGrid);
            return Ok(homeCollectionPatientList.ToGridResponse(objGrid, "homeCollectionPatient total Count List"));
        }

        [HttpPost("HomeCollectionRegistrationInfoList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
      //  [Permission]
        public async Task<IActionResult> ListHomeCollection(GridRequestModel objGrid)
        {
            long UnitId = Context.UnitId;
            //long UnitId = 1;
            IPagedList<HomeCollectionRegistrationInfoListDto> HomeCollectionRegistrationInfoList = await _IHomeCollectionService.HomeCollectionListAsync(objGrid, UnitId);
            return Ok(HomeCollectionRegistrationInfoList.ToGridResponse(objGrid, "HomeCollectionRegistrationInfo List"));
        }

        [HttpPost("Insert")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.Add)]
        //[Permission]
        //[Permission]
        public async Task<ApiResponse> Insert(HomeCollectionModel obj)
        {
            THomeCollectionRegistrationInfo model = obj.MapTo<THomeCollectionRegistrationInfo>();
            if (obj.HomeCollectionId == 0)
            {
                foreach (var q in model.THomeCollectionServiceDetails)
                {
                    q.CreatedBy = CurrentUserId;
                    q.CreatedDate = AppTime.Now;

                }
                model.CreatedDate = AppTime.Now;
                model.CreatedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _IHomeCollectionService.InsertAsync(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.", model.HomeCollectionId);
        }

        [HttpPut("Edit/{id:int}")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.Edit)]
        //[Permission]
        public async Task<ApiResponse> Edit(HomeCollectionModel obj)
        {
            THomeCollectionRegistrationInfo model = obj.MapTo<THomeCollectionRegistrationInfo>();
            if (obj.HomeCollectionId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {
                foreach (var q in model.THomeCollectionServiceDetails)
                {
                    if (q.HomeCollectionId == 0)
                    {
                        q.CreatedBy = CurrentUserId;
                        q.CreatedDate = AppTime.Now;
                    }
                    q.ModifiedBy = CurrentUserId;
                    q.ModifiedDate = AppTime.Now;
                    q.HomeCollectionId = 0;
                }


                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _IHomeCollectionService.UpdateAsync(model, CurrentUserId, CurrentUserName, new string[2] { "CreatedBy", "CreatedDate" });

            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.", model.HomeCollectionId);
        }
        [HttpPost("Cancel")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.Delete)]
       // [Permission]
        public ApiResponse Cancel(HomeCollectionCancel obj)
        {
            THomeCollectionRegistrationInfo model = obj.MapTo<THomeCollectionRegistrationInfo>();
            if (obj.HomeCollectionId != 0)
            {
                model.HomeCollectionId = obj.HomeCollectionId;
                _IHomeCollectionService.Cancel(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record Canceled successfully.");
        }
        [HttpPut("updatePhlebotomist{id:int}")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.Edit)]
        public ApiResponse Update(HomeCollectionupdatePhlebotomistModel obj)
        {
            THomeCollectionRegistrationInfo model = obj.MapTo<THomeCollectionRegistrationInfo>();
            if (obj.HomeCollectionId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {
                _IHomeCollectionService.updatePhlebotomistAsynch(model, CurrentUserId, CurrentUserName);
            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.");
        }

    }
}