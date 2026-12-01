using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.Administration;
using HIMS.API.Models.Masters;
using HIMS.API.Models.OutPatient;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.Inventory;
using HIMS.Data.Models;
using HIMS.Services.Administration;
using Microsoft.AspNetCore.Mvc;
using static HIMS.API.Models.Administration.NewTPaymentModel;
using static HIMS.API.Models.OTManagement.OtbookingModelValidator;

namespace HIMS.API.Controllers.Administration
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class PaymentModeController : BaseController
    {
        private readonly IPaymentModeService _IPaymentModeService;

        public PaymentModeController(IPaymentModeService repository)
        {
            _IPaymentModeService = repository;

        }
        [HttpPost("OPBillListForPaymentModeChangeList")]
        [Permission(PageCode = "Payment|LabPayModeChanges|Cancellation|Paymentmodechanges", Permission = PagePermission.View)]
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<OPBillListForPaymentModeChangeListDto> OPBillListForPaymentModeChangeList = await _IPaymentModeService.GetListAsync(objGrid);
            return Ok(OPBillListForPaymentModeChangeList.ToGridResponse(objGrid, "OPBillListForPaymentModeChange List"));
        }

        [HttpPost("OPBillListForPaymentModeChangeListBillNoWise")]
        [Permission(PageCode = "Payment|LabPayModeChanges|Cancellation|Paymentmodechanges", Permission = PagePermission.View)]
        //[Permission(PageCode = "Payment", Permission = PagePermission.View)]
        public async Task<IActionResult> BillNoWiseList(GridRequestModel objGrid)
        {
            IPagedList<OPBillListForPaymentModeChangeListBillNoWiseDto> OPBillListForPaymentModeChangeListBillNoWise = await _IPaymentModeService.GetBillListAsync(objGrid);
            return Ok(OPBillListForPaymentModeChangeListBillNoWise.ToGridResponse(objGrid, "OPBillListForPaymentModeChangeListBillNoWise List"));
        }
        //Need To Delete This API 
        [HttpPut("Edit/{id:int}")]
        [Permission(PageCode = "Payment|LabPayModeChanges|Cancellation|Paymentmodechanges", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> Edit(PaymentModeModel obj)
        {
            Payment model = obj.MapTo<Payment>();
            if (obj.PaymentId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {
                model.PaymentTime = Convert.ToDateTime(obj.PaymentTime);
                model.PaymentDate = Convert.ToDateTime(obj.PaymentDate);
                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _IPaymentModeService.UpdateAsync(model, CurrentUserId, CurrentUserName, new string[2] { "CreatedBy", "CreatedDate" });
            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record  updated successfully.");
        }
        [HttpPut("PaymentMode{id:int}")]
        [Permission(PageCode = "Payment|LabPayModeChanges|Cancellation|Paymentmodechanges", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> PaymentdatetimeUpdate(paymentUpdateModel obj)
        {
            if (obj == null || obj.TpaymentUpdate == null || !obj.TpaymentUpdate.Any())
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid params");
            }
            List<TPayment> models = obj.TpaymentUpdate.MapTo<List<TPayment>>();

            foreach (var model in models)
            {
                if (model.BillNo == 0 || model.PaymentId == 0)
                {
                    return ApiResponseHelper.GenerateResponse( ApiStatusCode.Status400BadRequest,"Invalid BillNo or PaymentId");
                }

                await _IPaymentModeService.PaymentUpdateAsync(new List<TPayment> { model },CurrentUserId, CurrentUserName);
            }
             return ApiResponseHelper.GenerateResponse( ApiStatusCode.Status200OK, "Record updated successfully.");
        }
       
        [HttpPut("NewPaymentMode{id:int}")]
        [Permission(PageCode = "Payment|LabPayModeChanges|Cancellation|Paymentmodechanges", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> PaymentUpdate(NewPaymentModel obj)
        {
            if (obj == null || obj.PaymentModel == null || !obj.PaymentModel.Any())
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid params");
            }

            List<TPayment> models = obj.PaymentModel.MapTo<List<TPayment>>();

            foreach (var model in models)
            {
                if (model.BillNo == 0)

                {
                    return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid BillNo");
                }
            await _IPaymentModeService.NewPaymentUpdateAsync(new List<TPayment> { model }, CurrentUserId, CurrentUserName);
            }

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.");
        }
        [HttpPut("PaymentPharmacyMode{id:int}")]
        [Permission(PageCode = "Payment|LabPayModeChanges|Cancellation|Paymentmodechanges", Permission = PagePermission.Edit)]
        public async Task<ApiResponse>datetimeUpdate(paymentUpdateModel obj)
        {
            if (obj == null || obj.TpaymentUpdate == null || !obj.TpaymentUpdate.Any())
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid params");
            }
            List<TPaymentPharmacy> models = obj.TpaymentUpdate.MapTo<List<TPaymentPharmacy>>();

            foreach (var model in models)
            {
                if (model.BillNo == 0 || model.PaymentId == 0)
                {
                    return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "Invalid BillNo or PaymentId");
                }

                await _IPaymentModeService.PaymentPharmacyUpdateAsync(new List<TPaymentPharmacy> { model }, CurrentUserId, CurrentUserName);
            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.");
        }
        [HttpPut("PaymentModeChange/{id:int}")]
        [Permission(PageCode = "Payment|LabPayModeChanges|Cancellation|Paymentmodechanges", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> Edit(paymentpharmacyUpdateModel obj)
        {
            PaymentPharmacy model = obj.MapTo<PaymentPharmacy>();
            if (obj.PaymentId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {

                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _IPaymentModeService.NewUpdateAsync(model, (int)obj.Type, CurrentUserId, CurrentUserName, new string[2] { "CreatedBy", "CreatedDate" });
            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.");
        }

        [HttpPost("Cancel")]
        [Permission(PageCode = "Payment|LabPayModeChanges|Cancellation|Paymentmodechanges", Permission = PagePermission.Delete)]
        public ApiResponse Cancel(PaymentCancel obj)
        {
            TPayment model = obj.MapTo<TPayment>();
            if (obj.PaymentId != 0)
            {
                model.PaymentId = obj.PaymentId;
                _IPaymentModeService.Cancel(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record Canceled successfully.");
        }

    }
}