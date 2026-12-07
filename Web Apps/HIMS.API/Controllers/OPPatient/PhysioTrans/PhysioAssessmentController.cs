using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.OPPatient;
using HIMS.Core;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.OPPatient.PhysioTrans
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class PhysioAssessmentController : BaseController
    {
        private readonly IGenericService<TPhysioAssessment> _repository;

        public PhysioAssessmentController(IGenericService<TPhysioAssessment> repository)
        {
            _repository = repository;
        }

        [HttpGet("{id?}")]
        [AllowAnonymous]
        //[Permission(PageCode = "PhysioAssessment", Permission = PagePermission.View)]
        public async Task<ApiResponse> Get(long id)
        {
            if (id == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");

            var data = await _repository.GetById(x => x.AssessmentId == id);
            return data.ToSingleResponse<TPhysioAssessment, PhysioAssessmentModel>("Physio Assessment");
        }

        [HttpPost]
       // [Permission(PageCode = "PhysioAssessment", Permission = PagePermission.Add)]
        [AllowAnonymous]
        public async Task<ApiResponse> Post(PhysioAssessmentModel obj)
        {
            if (obj.AssessmentId != 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            TPhysioAssessment model = obj.MapTo<TPhysioAssessment>();
            model.CreatedBy = CurrentUserId;
            model.CreatedDate = AppTime.Now;
            await _repository.Add(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }

        [HttpPut("{id:long}")]
        [AllowAnonymous]
        //[Permission(PageCode = "PhysioAssessment", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> Edit(PhysioAssessmentModel obj)
        {
            if (obj.AssessmentId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            TPhysioAssessment model = obj.MapTo<TPhysioAssessment>();
            model.ModifiedBy = CurrentUserId;
            model.ModifiedDate = AppTime.Now;
            await _repository.Update(model, CurrentUserId, CurrentUserName, new[] { "CreatedBy", "CreatedDate" });

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.");
        }
    }
}
