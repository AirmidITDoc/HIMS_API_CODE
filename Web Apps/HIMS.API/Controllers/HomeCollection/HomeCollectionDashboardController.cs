using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Core;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.Services.Pathlogy;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.HomeCollection
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class HomeCollectionDashboardController : BaseController
    {
        private readonly IHomeCollectionService _IHomeCollectionService;

        public HomeCollectionDashboardController(IHomeCollectionService homeCollectionService)
        {
            _IHomeCollectionService = homeCollectionService;
        }

        [HttpGet("HomeCollectionDashBoard")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> HomeCollectionDashboard(int UnitId, int PhlebotomistId, DateTime FromDate, DateTime ToDate)
        {

            var data = await _IHomeCollectionService.GetHomeCollectionDashboard(Context.UnitId, PhlebotomistId, FromDate, ToDate);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Home Collection DashBoard", data);
        }
    }
}