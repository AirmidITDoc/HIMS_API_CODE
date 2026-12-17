using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.OTManagement;
using HIMS.API.Models.Pathology;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Models;
using HIMS.Services.Pathlogy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.Pathology
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class HomeCollectionTrackingController : BaseController
    {
        private readonly IHomeCollectionTrackingService _IHomeCollectionTracking;
        private readonly IGenericService<THomeCollectionTracking> _repository;
        public HomeCollectionTrackingController(IHomeCollectionTrackingService repository, IGenericService<THomeCollectionTracking> repository1)
        {
            _IHomeCollectionTracking = repository;
            _repository = repository1;


        }
        [HttpGet("{id?}")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<ApiResponse> Get(int id)
        {
            if (id == 0)
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");
            }
            var data = await _repository.GetById(x => x.HctrackingId == id);
            return data.ToSingleResponse<THomeCollectionTracking, HomeCollectionTrackingModel>("THomeCollectionTracking");
        }
        [HttpGet("ByHCId/{id?}")]
        [Permission(PageCode = "LabPatientRegistration|ExternalInvestigation", Permission = PagePermission.Add)]
        public async Task<ApiResponse> GetByHCId(int id)
        {
            if (id == 0)
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");
            }

            var data = await _repository.GetAll(x => x.Hcid == id);

            var result = data.Select(x => new HomeCollectionTrackingModel
            {
                HctrackingId = x.HctrackingId,
                Hcid = x.Hcid,
                PatientId = x.PatientId,
                StatusId = x.StatusId,
                Status = x.Status,
                TranDatetime = x.TranDatetime
            }).ToList();

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Data loaded", result);
        }


        [HttpPost("Insert")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.Add)]
        public async Task<ApiResponse> Insert(HomeCollectionTrackingModel obj)
        {
            THomeCollectionTracking model = obj.MapTo<THomeCollectionTracking>();

            if (obj.HctrackingId == 0)
            {
              
                model.CreatedDate = AppTime.Now;
                model.CreatedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _IHomeCollectionTracking.InsertAsync(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.", model.HctrackingId);
        }
        [HttpPut("Edit/{id:int}")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> Edit(HomeCollectionTrackingModel obj)
        {
            THomeCollectionTracking model = obj.MapTo<THomeCollectionTracking>();
        
            if (obj.HctrackingId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {



                model.CreatedBy = CurrentUserId;
                model.CreatedDate = AppTime.Now;

                model.ModifiedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                

                await _IHomeCollectionTracking.UpdateAsync(model, CurrentUserId, CurrentUserName, new string[2] { "CreatedBy", "CreatedDate" });

            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.", model.HctrackingId);
        }
    }
}