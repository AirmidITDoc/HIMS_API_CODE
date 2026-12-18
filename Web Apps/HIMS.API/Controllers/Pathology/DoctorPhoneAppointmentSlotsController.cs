using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.Pathology;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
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
    public class DoctorPhoneAppointmentSlotsController : BaseController
    {
        private readonly IDoctorPhoneAppointmentSlotsService _slotService;
        private readonly IGenericService<TDoctorPhoneAppointmentSlot> _repository;

        public DoctorPhoneAppointmentSlotsController(IDoctorPhoneAppointmentSlotsService slotService, IGenericService<TDoctorPhoneAppointmentSlot> repository)
        {
            _slotService = slotService;
            _repository = repository;
        }

        [HttpPost("DoctorPhoneAppointmentSlotsList")]
        [Permission(PageCode = "DoctorPhoneAppointmentSlots", Permission = PagePermission.View)]
        //[AllowAnonymous]
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<DoctorAppointmentSlotsListDto> list = await _slotService.GetListAsync(objGrid);
            return Ok(list.ToGridResponse(objGrid, "Doctor Phone Appointment Slots List"));
        }

        [HttpPost("Insert")]
        [Permission(PageCode = "DoctorPhoneAppointmentSlots", Permission = PagePermission.Add)]
        public async Task<ApiResponse> Insert(DoctorAppointmentSlotsModel obj)
        {
            TDoctorPhoneAppointmentSlot model = obj.MapTo<TDoctorPhoneAppointmentSlot>();
            if (obj.DoctorId != 0)
            {
                model.CreatedBy = CurrentUserId;
                await _slotService.Insert(model, obj.SlotDuration, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record Added successfully.");
        }

        [HttpPost("Cancel")]
        [Permission(PageCode = "DoctorPhoneAppointmentSlots", Permission = PagePermission.Delete)]
        public async Task<ApiResponse> Cancel(DoctorPhoneAppointmentSlotsCancelModel obj)
        {
            TDoctorPhoneAppointmentSlot model = obj.MapTo<TDoctorPhoneAppointmentSlot>();
            if (obj.PhoneAppSlotId != 0)
            {
                model.IsCancelledBy = CurrentUserId;
                await _slotService.Cancel(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record Cancelled successfully.");
        }

    }
}
