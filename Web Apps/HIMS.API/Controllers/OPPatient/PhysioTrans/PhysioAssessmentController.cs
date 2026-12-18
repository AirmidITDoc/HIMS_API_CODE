using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.OPPatient;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DTO.OPPatient.PhysioTherapy;
using HIMS.Data.Models;
using HIMS.Services.OPPatient;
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
        private readonly IPhysioAssessmentService _service;
        private readonly Data.Models.HIMSDbContext _context;

        public PhysioAssessmentController(IGenericService<TPhysioAssessment> repository, IPhysioAssessmentService service, HIMSDbContext context)
        {
            _repository = repository;
            _service = service;
            _context = context;
        }

        [HttpPost("PhysioAssessmentByRegId")]
        [Permission(PageCode = "PhysioAssessment", Permission = PagePermission.View)]
        //[AllowAnonymous]
        public async Task<IActionResult> PhysioAssessmentByRegId(GridRequestModel objGrid)
        {
            IPagedList<PhysioAssessmentByRegIdListDto> assessmentList = await _service.PhysioAssessmentByRegIdAsync(objGrid);
            return Ok(assessmentList.ToGridResponse(objGrid, "PhysioAssessmentByRegId "));
        }


        [HttpGet("{id?}")]
        //[AllowAnonymous]
        [Permission(PageCode = "PhysioAssessment", Permission = PagePermission.View)]
        public async Task<ApiResponse> Get(long id)
        {
            if (id == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");

            var data = await _repository.GetById(x => x.AssessmentId == id);
            return data.ToSingleResponse<TPhysioAssessment, PhysioAssessmentModel>("Physio Assessment");
        }

        [HttpPost]
        [Permission(PageCode = "PhysioAssessment", Permission = PagePermission.Add)]
        public async Task<ApiResponse> Post(PhysioAssessmentModel obj)
        {
            if (obj.AssessmentId != 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            TPhysioAssessment model = obj.MapTo<TPhysioAssessment>();
            model.CreatedBy = CurrentUserId;
            model.CreatedDate = AppTime.Now;
            var numbers = await _context.TPhysioAssessments.Where(x => x.AssessmentNo != null && x.AssessmentNo.StartsWith("ASM-")).Select(x => x.AssessmentNo).ToListAsync();
            int nextNo = numbers.Select(x => int.TryParse(x.Substring(4), out int n) ? n : 0).DefaultIfEmpty(0).Max() + 1;
            model.AssessmentNo = "ASM-" + nextNo.ToString("D3");
            await _repository.Add(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }

        [HttpPut("{id:long}")]
        //[AllowAnonymous]
        [Permission(PageCode = "PhysioAssessment", Permission = PagePermission.Edit)]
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

        [HttpPost("PhysioAssessmentList")]
        [Permission(PageCode = "PhysioAssessment", Permission = PagePermission.View)]
        //[AllowAnonymous]
        public async Task<IActionResult> PhysioAssessmentList(GridRequestModel objGrid)
        {
            IPagedList<PhysioAssessmentListDto> assessmentList = await _service.PhysioAssessmentListAsync(objGrid);
            return Ok(assessmentList.ToGridResponse(objGrid, "Physio Assessment List "));
        }
    }
}
