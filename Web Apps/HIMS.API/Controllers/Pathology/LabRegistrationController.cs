using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.Pathology;
using HIMS.Core;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.Models;
using HIMS.Services.Pathlogy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.Pathology
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class LabRegistrationController : BaseController
    {
        private readonly ILabRegistrationService _ILabRegistrationService;

        public LabRegistrationController(ILabRegistrationService repository)
        {
            _ILabRegistrationService = repository;
        }

        [HttpPost("Insert")]
        //[Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.Add)]
        [AllowAnonymous]
        public async Task<ApiResponse> Insert(LabPatientRegisteredMasterModel obj)
        {
            TLabPatientRegisteredMaster model = obj.MapTo<TLabPatientRegisteredMaster>();
            if (obj.LabPatRegId == 0)
            {
                model.CreatedDate = AppTime.Now;
                model.CreatedBy = CurrentUserId;
                await _ILabRegistrationService.InsertAsync(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }
    }
}
