using Asp.Versioning;
using DocumentFormat.OpenXml.EMMA;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.OPPatient;
using HIMS.API.Models.OTManagement;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.OTManagement;
using HIMS.Data.Models;
using HIMS.Services.OPPatient;
using HIMS.Services.OTManagment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.OTManagement
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class OTBillingController : BaseController
    {

        private readonly IOTBillingService _IOTBillingService;

        public OTBillingController(IOTBillingService otBillingService)
        {
            _IOTBillingService = otBillingService
                ?? throw new ArgumentNullException(nameof(otBillingService));
        }

        //List API
        [HttpPost("OTBillList")]
        [Permission(PageCode = "OTBilling", Permission = PagePermission.View)]
        //[AllowAnonymous]
        public async Task<ApiResponse> OTBillingList(GridRequestModel objGrid)
        {
            var result = await _IOTBillingService.OTBillingListAsync(objGrid);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "OT Bill List", result);
        }


        [HttpPost("Insert")]
        [Permission(PageCode = "OTBilling", Permission = PagePermission.Add)]
       //[AllowAnonymous]
        public async Task<ApiResponse> Insert([FromBody] OTBillingRequest request)
        {
            var obj = request?.Otbilling;
            if (obj == null)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "otbilling is required");

            if (obj.otbillingId != 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            // 0 id la null kara, mhanje FK error yenar nahi
            if (obj.AnathesiaId == 0) obj.AnathesiaId = null;
            if (obj.SurgeonId == 0) obj.SurgeonId = null;
            if (obj.TOtBillingDetails != null)
                foreach (var d in obj.TOtBillingDetails)
                    if (d.DoctorId == 0) d.DoctorId = null;

            TOtBilling model = obj.MapTo<TOtBilling>();

            int userId = CurrentUserId > 0 ? CurrentUserId : obj.CreatedBy;
            model.CreatedBy = userId;
            model.CreatedDate = AppTime.Now;

            if (model.TOtBillingDetails != null)
                foreach (var d in model.TOtBillingDetails)
                {
                    d.CreatedBy = userId;
                    d.CreatedDate = AppTime.Now;
                }

            //await _IOTBillingService.Insert(model, CurrentUserId, CurrentUserName);
            var doctorInfos = obj.TOtBillingDoctorInfos?.Where(x => x.DoctorId > 0).Select(x => new TOtBillingDoctorInfo
            {
                OtbillingDetId = x.OtbillingDetId,
                SurgeryId = x.SurgeryId,
                ServiceId = x.ServiceId,
                DoctorId = x.DoctorId,
                NetAmount = x.NetAmount,
                IsPrimary = x.IsPrimary,
                DoctorPercentage = x.DoctorPercentage,
                DoctorShareAmt = x.DoctorShareAmt,
                CreatedBy = userId,
                CreatedDate = AppTime.Now
            }).ToList() ?? new List<TOtBillingDoctorInfo>();

            await _IOTBillingService.Insert(model, CurrentUserId, CurrentUserName, doctorInfos);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.",model.OtbillingId);
        }

        [HttpPost("Update")]
        [Permission(PageCode = "OTBilling", Permission = PagePermission.Edit)]
        //[AllowAnonymous]
        public async Task<ApiResponse> Update([FromBody] OTBillingRequest request)
        {
            var obj = request?.Otbilling;
            if (obj == null)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "otbilling is required");

            if (obj.otbillingId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");

            // 0 che null kara, mhanje FK error yenar nahi
            if (obj.AnathesiaId == 0) obj.AnathesiaId = null;
            if (obj.SurgeonId == 0) obj.SurgeonId = null;
            if (obj.TOtBillingDetails != null)
                foreach (var d in obj.TOtBillingDetails)
                    if (d.DoctorId == 0) d.DoctorId = null;

            TOtBilling model = obj.MapTo<TOtBilling>();

            int userId = CurrentUserId > 0 ? CurrentUserId : obj.CreatedBy;
            var now = AppTime.Now;

            model.CreatedBy = userId;      // proc ha value ModifiedBy madhe takto
            model.ModifiedBy = userId;
            model.ModifiedDate = now;

            if (model.TOtBillingDetails != null)
            {
                foreach (var item in model.TOtBillingDetails)
                {
                    item.ModifiedBy = userId;
                    item.ModifiedDate = now;

                    // navin row sathi Created fields
                    if (item.OtbillingDetId == 0)
                    {
                        item.CreatedBy = userId;
                        item.CreatedDate = now;
                    }
                }
            }

            //await _IOTBillingService.Update(model, CurrentUserId, CurrentUserName);

            var doctorInfos = obj.TOtBillingDoctorInfos?
                .Where(x => x.DoctorId > 0)
                .Select(x => new TOtBillingDoctorInfo
                {
                    OtbillDetDetId = x.OtbillDetDetId,   
                    OtbillingId = obj.otbillingId,
                    OtbillingDetId = x.OtbillingDetId,   
                    SurgeryId = x.SurgeryId,
                    ServiceId = x.ServiceId,
                    DoctorId = x.DoctorId,
                    NetAmount = x.NetAmount,
                    IsPrimary = x.IsPrimary,
                    DoctorPercentage = x.DoctorPercentage,
                    DoctorShareAmt = x.DoctorShareAmt,
                    CreatedBy = userId
                }).ToList() ?? new List<TOtBillingDoctorInfo>();

            await _IOTBillingService.Update(model, CurrentUserId, CurrentUserName, doctorInfos);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.",model.OtbillingId);
        }

        [HttpPost("OtBillingDoctorInfoList")]
        [Permission(PageCode = "OTBilling", Permission = PagePermission.View)]
        public async Task<IActionResult> OtBillingDoctorInfoList(GridRequestModel objGrid)
        {
            IPagedList<OtBillingDoctorInfoListDto> OtBillingDoctorInfoList = await _IOTBillingService.OtBillingDoctorInfoListAsync(objGrid);
            return Ok(OtBillingDoctorInfoList.ToGridResponse(objGrid, "OtBillingDoctorInfo List "));
        }
    }
}
