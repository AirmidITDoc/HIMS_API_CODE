using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.Masters;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DTO.OTManagement;
using HIMS.Data.Models;
using HIMS.Services.OTManagment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static HIMS.API.Models.OTManagement.OtbookingModelValidator;

namespace HIMS.API.Controllers.IPPatient
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]

    public class OTReservationController : BaseController
    {

        private readonly IOTService _OTService;
        private readonly IGenericService<TOtReservationHeader> _repository;
        private readonly IGenericService<TOtReservationDiagnosis> _repository1;
        private readonly IGenericService<TOtReservationCheckInOut> _repository2;



        public OTReservationController(IOTService repository, IGenericService<TOtReservationHeader> repository1, IGenericService<TOtReservationDiagnosis> repository2, IGenericService<TOtReservationCheckInOut> repository3)
        {
            _OTService = repository;
            _repository = repository1;
            _repository1 = repository2;
            _repository2 = repository3;



        }
        [HttpGet("{id?}")]

        [Permission(PageCode = "OTReservation", Permission = PagePermission.View)]
        public async Task<ApiResponse> Get(int id)
        {

            var data1 = await _repository.GetById(x => x.OtreservationId == id);
            return data1.ToSingleResponse<TOtReservationHeader, ReservationGetModel>("TOtReservationHeader");
        }

        [HttpGet("GetReservationDiagnosisList")]
        //[Permission(PageCode = "OTReservation", Permission = PagePermission.View)]/
        [Permission(PageCode = "OTReservation", Permission = PagePermission.View)]
        public async Task<ApiResponse> GetReservationDiagnosisList(string DescriptionType)
        {
            var result = await _OTService.GetDiagnosisListAsync(DescriptionType);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Get Diagnosis List", result);
        }

        [HttpPost("OTReservationlist")]

        [Permission(PageCode = "OTReservation", Permission = PagePermission.View)]
        public async Task<IActionResult> Reservationlist(GridRequestModel objGrid)
        {
            IPagedList<OTReservationListDto> ReservationAttendingDetailList = await _OTService.GetListOtReservationAsync(objGrid);
            return Ok(ReservationAttendingDetailList.ToGridResponse(objGrid, "OTReservation List"));
        }

        [HttpPost("OtReservationDiagnosisList")]


        [Permission(PageCode = "OTReservation", Permission = PagePermission.View)]
        public async Task<IActionResult> List4(GridRequestModel objGrid)
        {
            IPagedList<TOtReservationDiagnosis> OtReservationDiagnosisList = await _repository1.GetAllPagedAsync(objGrid);
            return Ok(OtReservationDiagnosisList.ToGridResponse(objGrid, "OT Request Diagnosis List "));
        }


        [HttpPost("OtReservationAttendingDetailList")]

        [Permission(PageCode = "OTReservation", Permission = PagePermission.View)]
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<requestAttendentListDto> ReservationAttendingDetailList = await _OTService.OTGetListAsync(objGrid);
            return Ok(ReservationAttendingDetailList.ToGridResponse(objGrid, "ReservationAttendingDetail List "));
        }
        [HttpPost("OtReservationSurgeryDetailList")]

        [Permission(PageCode = "OTReservation", Permission = PagePermission.View)]
        public async Task<IActionResult> Listot(GridRequestModel objGrid)
        {
            IPagedList<ReservationSurgeryDetailListDto> OtReservationSurgeryDetailList = await _OTService.OTreservationGetListAsync(objGrid);
            return Ok(OtReservationSurgeryDetailList.ToGridResponse(objGrid, "OtReservationSurgeryDetail List "));
        }

        [HttpGet("search-patient-OTRequest")]
        [Permission(PageCode = "OTReservation", Permission = PagePermission.View)]
        public ApiResponse SearchPatientNew(string Keyword)
        {
            var data = _OTService.SearchPatient(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "OT Request List data", data);
        }

        [HttpPost("OtReservationCalanderList")]

        [Permission(PageCode = "OTReservation", Permission = PagePermission.View)]
     
        public async Task<IActionResult> ListotReservation(GridRequestModel objGrid)
        {
            IPagedList<OtListCalendarDto> OtReservationlList = await _OTService.OTreservationListAsync(objGrid);
            return Ok(OtReservationlList.ToGridResponse(objGrid, "OtReservation List "));
        }



        [HttpPost("OTbillTemplatedetaillist")]

        [Permission(PageCode = "OTReservation", Permission = PagePermission.View)]
       

        public async Task<IActionResult> OTbillTemplatedetaillist(GridRequestModel objGrid)
        {
            IPagedList<OTbillTemplatedetaillistDTO> OTbillTemplatedetaillist = await _OTService.OTbillTemplatedetaillistAsync(objGrid);
            return Ok(OTbillTemplatedetaillist.ToGridResponse(objGrid, "OTbillTemplatedetail List "));
        }




        [HttpPost("WorkflowInfoList")]

        [Permission(PageCode = "OTReservation", Permission = PagePermission.View)]
     

        public async Task<IActionResult> WorkflowInfoList(GridRequestModel objGrid)
        {
            IPagedList<WorkflowInfolistDto> WorkflowInfolist = await _OTService.WorkflowInfoList(objGrid);
            return Ok(WorkflowInfolist.ToGridResponse(objGrid, "WorkflowInfo List "));
        }



        [HttpPost("Insert")]

        [Permission(PageCode = "OTReservation", Permission = PagePermission.Add)]
        public async Task<ApiResponse> Insert(ReservationModel obj)
        {
            TOtReservationHeader model = obj.MapTo<TOtReservationHeader>();
            if (obj.OtreservationId == 0)
            {
                foreach (var q in model.TOtReservationAttendingDetails)
                {
                    q.Createdby = CurrentUserId;
                    q.CreatedDate = AppTime.Now;

                }
                foreach (var q in model.TOtReservationSurgeryDetails)
                {
                    q.Createdby = CurrentUserId;
                    q.CreatedDate = AppTime.Now;

                }
                foreach (var q in model.TOtReservationDiagnoses)
                {
                    q.Createdby = CurrentUserId;
                    q.CreatedDate = AppTime.Now;

                }

                model.CreatedDate = AppTime.Now;
                model.Createdby = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _OTService.InsertAsync(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.", model.OtreservationId);
        }

        [HttpPut("Edit/{id:int}")]

        [Permission(PageCode = "OTReservation", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> Edit(ReservationModel obj)
        {
            TOtReservationHeader model = obj.MapTo<TOtReservationHeader>();
            if (obj.OtreservationId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {
                foreach (var q in model.TOtReservationAttendingDetails)
                {
                    if (q.OtreservationAttendingDetId == 0)
                    {
                        q.Createdby = CurrentUserId;
                        q.CreatedDate = AppTime.Now;
                    }
                    q.ModifiedBy = CurrentUserId;
                    q.ModifiedDate = AppTime.Now;
                    q.OtreservationAttendingDetId = 0;
                }

                foreach (var v in model.TOtReservationSurgeryDetails)
                {
                    if (v.OtreservationSurgeryDetId == 0)
                    {
                        v.Createdby = CurrentUserId;
                        v.CreatedDate = AppTime.Now;
                    }
                    v.ModifiedBy = CurrentUserId;
                    v.ModifiedDate = AppTime.Now;
                    v.OtreservationSurgeryDetId = 0;
                }
                foreach (var v in model.TOtReservationDiagnoses)
                {
                    if (v.OtreservationDiagnosisDetId == 0)
                    {
                        v.Createdby = CurrentUserId;
                        v.CreatedDate = AppTime.Now;
                    }
                    v.ModifiedBy = CurrentUserId;
                    v.ModifiedDate = AppTime.Now;
                    v.OtreservationDiagnosisDetId = 0;
                }
                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _OTService.UpdateAsync(model, CurrentUserId, CurrentUserName, new string[2] { "Createdby", "CreatedDate" });

            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.", model.OtreservationId);
        }
        //List API Get By Id
        [HttpGet("Getcheckinout/{id?}")]

        [Permission(PageCode = "OTReservation", Permission = PagePermission.View)]
        public async Task<ApiResponse> Getcheckinout(int id)
        {
            if (id == 0)
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");
            }
            var data = await _repository2.GetById(x => x.OtcheckInId == id);
            return data.ToSingleResponse<TOtReservationCheckInOut, ReservationCheckInOutModel>("TOtReservationCheckInOut");
        }

        //Add API
        [HttpPost("OtReservationCheckInOut")]
        [AllowAnonymous]
       // [Permission(PageCode = "OTReservation", Permission = PagePermission.Add)]
        public async Task<ApiResponse> Post(ReservationCheckInOutModel obj)
        {
            TOtReservationCheckInOut model = obj.MapTo<TOtReservationCheckInOut>();
            //model.IsActive = true;
            if (obj.OtcheckInId == 0)
            {
                model.CreatedBy = CurrentUserId;
                model.CreatedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                await _OTService.InsertAsync(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record  added successfully.", model.OtcheckInId);
        }

        //Edit API
        [HttpPut("OtReservationCheckInOut")]
        [AllowAnonymous]
        //[Permission(PageCode = "OTReservation", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> Edit(ReservationCheckInOutModel obj)
        {
            TOtReservationCheckInOut model = obj.MapTo<TOtReservationCheckInOut>();
            //model.IsActive = true;
            if (obj.OtcheckInId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {
                model.ModifiedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                await _OTService.UpdateAsync(model, CurrentUserId, CurrentUserName, new string[2] { "CreatedBy", "CreatedDate" });
            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record  updated successfully.", model.OtcheckInId);
        }

        [HttpPost("Cancel")]

        [Permission(PageCode = "OTReservation", Permission = PagePermission.Delete)]
        public ApiResponse Cancel(OTReservationCancel obj)
        {
            TOtReservationHeader model = obj.MapTo<TOtReservationHeader>();
            if (obj.OtreservationId != 0)
            {
                model.OtreservationId = obj.OtreservationId;
                _OTService.Cancel(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record Canceled successfully.");
        }

        [HttpPost("OTBookingPostPone")]

        [Permission(PageCode = "OTReservation", Permission = PagePermission.Add)]
        public ApiResponse Insert(OTBookingPostPoneModel obj)
        {
            TOtReservationHeader model = obj.MapTo<TOtReservationHeader>();
            if (obj.NewOTReservationId == 0)
            {
                //model.OtreservationDate = Convert.ToDateTime(obj.OtreservationDate);
                model.CreatedDate = AppTime.Now;
                model.Createdby = CurrentUserId;
                _OTService.InsertSP(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }

        [HttpPost("UpdateOTReservationHeader")]

        [Permission(PageCode = "OTReservation", Permission = PagePermission.Add)]
        public ApiResponse UpdateSP(UpdateOTReservationHeaderModel obj)
        {
            TOtReservationHeader model = obj.MapTo<TOtReservationHeader>();
            if (obj.OtreservationId != 0)
            {
                //model.OtreservationDate = Convert.ToDateTime(obj.OtreservationDate);
                model.CreatedDate = AppTime.Now;
                model.Createdby = CurrentUserId;
                _OTService.UpdateSP(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record Updated successfully.");
        }



        [HttpGet("get-Reservation")]
        [Permission(PageCode = "OTReservation", Permission = PagePermission.View)]
   

        //public async Task<ApiResponse> GetAppoinments(int OtTable, DateTime FromDate, DateTime ToDate)
        //{
        //    var data = await _OTService.GetAppoinments(OtTable, FromDate, ToDate);

        //    return ApiResponseHelper.GenerateResponse(
        //        ApiStatusCode.Status200OK,
        //        "OT Reservation Data.",
        //        data.Select(x => new
        //        {
        //            Id = x.OtreservationId,
        //            OtTableId = x.OtTableId,
        //            OtTableName = x.OtTableName,

        //            Start = x.Start,
        //            End = x.End,

        //            Title = $"{x.PatientName} ({x.MobileNo})",
        //            PatientName = x.PatientName,
        //            SurgeryName = x.SurgeryName,

        //            Status = x.Status,

        //            Resizable = new
        //            {
        //                BeforeStart = true,
        //                AfterEnd = true
        //            },

        //            Draggable = true,

        //            Color = new
        //            {
        //                Primary = "#ad2121",
        //                Secondary = "#FAE3E3"
        //            }
        //        })
        //    );
        //  }


        public async Task<ApiResponse> GetAppoinments(
    int OtTable,
    DateTime FromDate,
    DateTime ToDate)
        {
            var data = await _OTService.GetAppoinments(
                OtTable,
                FromDate,
                ToDate);

            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK,
                "OT Reservation Data.",
                data.Select(x => new
                {
                    // Reservation Details
                    Id = x.OtreservationId,
                    OPIPType = x.OPIPType,
                    OPIPID = x.OPIPID,

                    // OT Details
                    OtTableId = x.OtTableId,
                    OtTableName = x.OtTableName,

                    // Surgery Details
                    Start = x.Start,
                    End = x.End,
                    SurgeryName = x.SurgeryName,

                    // Patient Details
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    PatientName = x.PatientName,
                    MobileNo = x.MobileNo,
                    RegNo = x.RegNo,

                    // Other Details
                    Title = x.Title,
                    Status = x.Status,
                    DepartmentName = x.DepartmentName,
                    CompanyName = x.CompanyName,

                    // IPD Details
                    BedName = x.BedName,
                    RoomName = x.RoomName,
                    DoctorName = x.DoctorName,

                    // OT Status IDs
                    OTCheckListId = x.OTCheckListId,
                    OTCheckInId = x.OTCheckInId,
                    AnaesthesiaClearanceId = x.AnaesthesiaClearanceId,
                    MaterialConsumptionId = x.MaterialConsumptionId,
                    AnesthesiaId = x.AnesthesiaId,

                    // Calendar Properties
                    Resizable = new
                    {
                        BeforeStart = true,
                        AfterEnd = true
                    },

                    Draggable = true,

                    Color = new
                    {
                        Primary = "#ad2121",
                        Secondary = "#FAE3E3"
                    }
                })
            );
        }
    }
}