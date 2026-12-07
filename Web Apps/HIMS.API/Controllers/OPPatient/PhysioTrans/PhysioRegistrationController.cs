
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
    public class PhysioRegistrationController : BaseController
    {
        private readonly IGenericService<TPhysioRegistration> _repository;

        public PhysioRegistrationController(IGenericService<TPhysioRegistration> repository)
        {
            _repository = repository;
        }

        [HttpGet("{id?}")]
        // [Permission(PageCode = "PhysioRegistration", Permission = PagePermission.View)]
        [AllowAnonymous]
        public async Task<ApiResponse> Get(long id)
        {
            if (id == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");

            var data = await _repository.GetById(x => x.PhysioId == id);
            return data.ToSingleResponse<TPhysioRegistration, PhysioRegistrationModel>("Physio Registration");
        }

        [HttpPost]
       // [Permission(PageCode = "PhysioRegistration", Permission = PagePermission.Add)]
        [AllowAnonymous]
        public async Task<ApiResponse> Post(PhysioRegistrationModel obj)
        {
            if (obj.PhysioId != 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            TPhysioRegistration model = obj.MapTo<TPhysioRegistration>();
            model.CreatedBy = CurrentUserId;
            model.CreatedDate = AppTime.Now;

            await _repository.Add(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }

        [HttpPut("{id:long}")]
        // [Permission(PageCode = "PhysioRegistration", Permission = PagePermission.Edit)]
        [AllowAnonymous]
        public async Task<ApiResponse> Edit(PhysioRegistrationModel obj)
        {
            if (obj.PhysioId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            TPhysioRegistration model = obj.MapTo<TPhysioRegistration>();
            model.ModifiedBy = CurrentUserId;
            model.ModifiedDate = AppTime.Now;

            await _repository.Update(model, CurrentUserId, CurrentUserName, new[] { "CreatedBy", "CreatedDate" });

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.");
        }
    }
}
