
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
    public class PhysioRegistrationController : BaseController
    {
        private readonly IGenericService<TPhysioRegistration> _repository;
        private readonly IPhysioRegistrationService _service;
        private readonly Data.Models.HIMSDbContext _context;


        public PhysioRegistrationController(IGenericService<TPhysioRegistration> repository, IPhysioRegistrationService service, HIMSDbContext context )
        {
            _repository = repository;
            _service = service;
            _context = context;
        }

        [HttpGet("{id?}")]
        [Permission(PageCode = "PhysioRegistration", Permission = PagePermission.View)]
        //[AllowAnonymous]
        public async Task<ApiResponse> Get(long id)
        {
            if (id == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");

            var data = await _repository.GetById(x => x.PhysioId == id);
            return data.ToSingleResponse<TPhysioRegistration, PhysioRegistrationModel>("Physio Registration");
        }

        [HttpPost]
        [Permission(PageCode = "PhysioRegistration", Permission = PagePermission.Add)]
        public async Task<ApiResponse> Post(PhysioRegistrationModel obj)
        {
            if (obj.PhysioId != 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            TPhysioRegistration model = obj.MapTo<TPhysioRegistration>();
            model.CreatedBy = CurrentUserId;
            model.CreatedDate = AppTime.Now;
            var numbers = await _context.TPhysioRegistrations.Where(x => x.PhysioNo != null && x.PhysioNo.StartsWith("PHY-")).Select(x => x.PhysioNo).ToListAsync();
            int nextNo = numbers.Select(x => int.TryParse(x.Substring(4), out int n) ? n : 0).DefaultIfEmpty(0).Max() + 1;
            model.PhysioNo = "PHY-" + nextNo.ToString("D3");

            await _repository.Add(model, CurrentUserId, CurrentUserName);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }

        [HttpPut("{id:long}")]
        [Permission(PageCode = "PhysioRegistration", Permission = PagePermission.Edit)]
        //[AllowAnonymous]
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

        [HttpPost("PhysioRegistrationList")]
        [Permission(PageCode = "PhysioRegistration", Permission = PagePermission.View)]
        //[AllowAnonymous]
        public async Task<IActionResult> PhysioRegistrationList(GridRequestModel objGrid)
        {
            IPagedList<PhysioRegistrationListDto> RegisrationList = await _service.PhysioRegistrationListAsync(objGrid);
            return Ok(RegisrationList.ToGridResponse(objGrid, "Physio Registration List "));
        }

        [HttpGet("auto-complete")]
        [Permission(PageCode = "PhysioRegistration", Permission = PagePermission.View)]
        public async Task<ApiResponse> GetPhysioAutoComplete(string Keyword)
        {
            var data = _service.SearchPhysioRegistration(Keyword);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK,"Physio Registration Data.",data.Select(x => new
                {
                    Text = x.PhysioNo + " | " + x.PatientName,
                    Value = x.PhysioId,
                    PhysioId = x.PhysioId,
                    OPIPID = x.OPIPID,
                    OPIPType = x.OPIPType,
                    PatientName = x.PatientName,
                    AppointmentId = x.AppointmentId
                }));
        }
    }
}
