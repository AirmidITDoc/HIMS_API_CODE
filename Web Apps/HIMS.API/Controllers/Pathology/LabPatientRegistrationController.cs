using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.DoctorPayout;
using HIMS.API.Models.Inventory;
using HIMS.API.Models.OutPatient;
using HIMS.API.Models.Pathology;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.Inventory;
using HIMS.Data.DTO.OPPatient;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Models;
using HIMS.Services.DoctorPayout;
using HIMS.Services.Pathlogy;
using Microsoft.AspNetCore.Mvc;
using HIMS.API.Models.Pathology;
using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;


namespace HIMS.API.Controllers.Pathology
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class LabPatientRegistrationController : BaseController
    {
        private readonly ILabPatientRegistrationService _ILabPatientRegistrationService;
        private readonly IGenericService<TLabPatientRegistration> _repository;
        private readonly IGenericService<TLabPatientRegisteredMaster> _repository1;
        private readonly IGenericService<MConstant> _repository2;



        public LabPatientRegistrationController(ILabPatientRegistrationService repository, IGenericService<TLabPatientRegistration> repository1, IGenericService<TLabPatientRegisteredMaster> repository2, IGenericService<MConstant> repository3)
        {
            _ILabPatientRegistrationService = repository;
            _repository = repository1;
            _repository1 = repository2;
            _repository2 = repository3;



        }
        [HttpGet("{id?}")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
       // [Permission]
        public async Task<ApiResponse> Get(int id)
        {
            var data = await _repository.GetById(x => x.LabPatRegId == id);
            return data.ToSingleResponse<TLabPatientRegistration, TLabPatientRegistrationModel>("LabPatientRegistration");
        }
        [HttpGet("GetLabPatientRegisteredMaster")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "Registration", Permission = PagePermission.View)]
       // [Permission]
        public async Task<ApiResponse> GetLab(int id)
        {
            var data = await _repository1.GetById(x => x.LabPatRegId == id);
            return data.ToSingleResponse<TLabPatientRegisteredMaster, LabPatientRegistrationMasterModels>("TLabPatientRegisteredMaster");
        }
        [HttpGet("GetMConstant")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<ApiResponse> GetMConstant(string ConstantType)
        {
            var data = await _ILabPatientRegistrationService.GetMConstant(ConstantType);
            return new ApiResponse { Data = data, StatusCode = 200, Message = "MConstant" };
        }
        [HttpPost("PrevLabDoctorVisitList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<IActionResult> OPPrevDrVisistList(GridRequestModel objGrid)
        {
            IPagedList<PrevDrVisistListDto> Oplist = await _ILabPatientRegistrationService.GeOPPreviousDrVisitListAsync(objGrid);
            return Ok(Oplist.ToGridResponse(objGrid, "OP Prev Lab Dr Visit List"));
        }

        [HttpPost("List")]
        //[Permission]

        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            //  long UnitId = 1;
            long UnitId = Context.UnitId;

            IPagedList<LabPatientRegistrationListDto> LabPatientRegistrationList = await _ILabPatientRegistrationService.GetListAsync(objGrid, UnitId);
            return Ok(LabPatientRegistrationList.ToGridResponse(objGrid, "Lab Patient Registration List"));
        }

       

        [HttpPost("LabSampleCollectionList")]

        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<IActionResult> LabSamColList(GridRequestModel objGrid)
        {

            //long UnitId = 1;
            long UnitId = Context.UnitId;
            IPagedList<LabSampleCollectionListDto> LabSampleCollectionList = await _ILabPatientRegistrationService.GetSamColListAsync(objGrid, UnitId);
            return Ok(LabSampleCollectionList.ToGridResponse(objGrid, "Lab sample Collection List"));
        }

        [HttpPost("LabSampleCollectionDetailList")]

        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<IActionResult> LabSamColDetailList(GridRequestModel objGrid)
        {
            IPagedList<LabSampleCollectionDetailListDto> LabSampleCollectionDetailList = await _ILabPatientRegistrationService.GetSamColListDetailAsync(objGrid);
            return Ok(LabSampleCollectionDetailList.ToGridResponse(objGrid, "Lab sample Collection Detail List"));
        }

        [HttpPost("LabBillDetailList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
       // [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<IActionResult> BillDetailList(GridRequestModel objGrid)
        {
            IPagedList<LabregBilldetailListDto> LabPatientBillList = await _ILabPatientRegistrationService.GetBillDetailListAsync(objGrid);
            return Ok(LabPatientBillList.ToGridResponse(objGrid, "Lab Patient Bill Detail List"));
        }

        [HttpPost("LabResultList")]
        
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<IActionResult> LabResultList(GridRequestModel objGrid)
        {

              //long UnitId = 1;
            long UnitId = Context.UnitId;
            IPagedList<LabResultListDto> LabResultList = await _ILabPatientRegistrationService.LabResultListAsync(objGrid, UnitId);
            return Ok(LabResultList.ToGridResponse(objGrid, " Lab Result List "));
        }
        [HttpPost("LabResultDetailsList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<IActionResult> LabResultDetailsList(GridRequestModel objGrid)
        {
            IPagedList<LabResultDetailsListDto> LabResultDetailsList = await _ILabPatientRegistrationService.LabResultDetailsListAsynch(objGrid);
            return Ok(LabResultDetailsList.ToGridResponse(objGrid, " Lab ResultDetails List "));
        }

        [HttpPost("LabResultPrintedList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<IActionResult> LabResultPrintedList(GridRequestModel objGrid)
        {
            IPagedList<LabResultPrintedListDto> LabResultPrintedList = await _ILabPatientRegistrationService.LabResultPrintedListAsync(objGrid);
            return Ok(LabResultPrintedList.ToGridResponse(objGrid, " Lab Result Printed List "));
        }
        [HttpPost("LabSamcollectionTestwiseList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission]
        public async Task<IActionResult> LabSamcollectionTestwiseList(GridRequestModel objGrid)
        {
            long UnitId = Context.UnitId;
            //long UnitId = 1;


            IPagedList<LabSamcollectionTestwiseListDto> LabSamcollectionTestwiseList = await _ILabPatientRegistrationService.LabSamcollectionTestwiseListAsynch(objGrid, UnitId);
            return Ok(LabSamcollectionTestwiseList.ToGridResponse(objGrid, " LabSamcollectionTestwise List"));
        }


        [HttpGet("CompanyComboList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission]
        public ApiResponse CompanyComboList(string? keywoard)
        {
            var data = _ILabPatientRegistrationService.CompanyComboList(keywoard);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "CompanyCombo List", data);
        }

        [HttpPost("Insert")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.Add)]
        public async Task<ApiResponse> Insert(LabPatientRegistrationModels obj)
        {
            TLabPatientRegistration model = obj.MapTo<TLabPatientRegistration>();
            if (obj.LabPatientId == 0)
            {
                model.CreatedDate = AppTime.Now;
                model.CreatedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _ILabPatientRegistrationService.InsertAsync(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }

        [HttpPost("PatientRegistrationcreditbill")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.Add)]
        
        public async Task<ApiResponse> InsertSP(LabRegistrationModels obj)
        {
            TLabPatientRegistration model = obj.LabPatientRegistration.MapTo<TLabPatientRegistration>();
            Bill model2 = obj.OPBillIngModels.MapTo<Bill>();
            Payment objPayment = obj.OPBillIngModels.Payments.MapTo<Payment>();
            List<AddCharge> ObjPackagecharge = obj.OPBillIngModels.Packcagecharges.MapTo<List<AddCharge>>();
            List<TPayment> ObjTPayment = obj.TPayments.MapTo<List<TPayment>>();

            if (obj.LabPatientRegistration.LabPatientId == 0)
            {
                model.CreatedDate = AppTime.Now;
                model.CreatedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _ILabPatientRegistrationService.InsertAsyncSP(model, model2, objPayment, ObjPackagecharge, ObjTPayment, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.",model2.BillNo);
        }
        [HttpPost("PatientRegistrationPaidBill")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.Add)]
       
        public async Task<ApiResponse> InsertPaidBill(LabRegistrationModels obj)
        {
            TLabPatientRegistration model = obj.LabPatientRegistration.MapTo<TLabPatientRegistration>();
            Bill model2 = obj.OPBillIngModels.MapTo<Bill>();
            Payment objPayment = obj.OPBillIngModels.Payments.MapTo<Payment>();
            List<AddCharge> ObjPackagecharge = obj.OPBillIngModels.Packcagecharges.MapTo<List<AddCharge>>();
            List<TPayment> ObjTPayment = obj.TPayments.MapTo<List<TPayment>>();

            if (obj.LabPatientRegistration.LabPatientId == 0)
            {
                model.CreatedDate = AppTime.Now;
                model.CreatedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _ILabPatientRegistrationService.InsertPaidBillAsync(model, model2, objPayment, ObjPackagecharge, ObjTPayment, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.",model2.BillNo);
        }

        [HttpPost("PatientRegLabVisit")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.Add)]
        [AllowAnonymous]
        public async Task<ApiResponse> InsertPatientRegistration(LabPatientRegistrationModel obj)
        {
            TLabPatientRegistration model = obj.MapTo<TLabPatientRegistration>();

            if (obj.LabPatientId == 0)
            {
                model.CreatedDate = AppTime.Now;
                model.CreatedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _ILabPatientRegistrationService.InsertPatientRegistration(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }


        [HttpPut("Edit/{id:int}")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> Edit(LabPatientRegnewModel obj)
        {
            TLabPatientRegisteredMaster model = obj.LabPatientRegistrationMaster.MapTo<TLabPatientRegisteredMaster>();
            TLabPatientRegistration model1 = obj.LabPatientRegModel.MapTo<TLabPatientRegistration>();

            if (obj.LabPatientRegistrationMaster.LabPatRegId == 0)

                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {
                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _ILabPatientRegistrationService.UpdateAsync(model, model1, CurrentUserId, CurrentUserName);

            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.");
        }
       

        [HttpGet("search-patient-1")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission]
        public ApiResponse SearchPatientNew( [FromQuery] long UnitId,  [FromQuery] string Keyword)
        {
            var data = _ILabPatientRegistrationService.SearchlabRegistration(UnitId, Keyword);
            return ApiResponseHelper.GenerateResponse( ApiStatusCode.Status200OK, "Patient Visit data", data  );
        }


        [HttpGet("Labauto-complete")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<ApiResponse> GetAutoComplete(string Keyword)
        {
            var data = await _ILabPatientRegistrationService.SearchLabRegistration(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Lab Registration Data.", data.Select(x => new
            {
                Text = x.FirstName + " " + x.LastName + " | " + x.MobileNo,
                Value = x.LabPatientId,
                MobileNo = x.MobileNo,
                AgeYear = x.AgeYear,
                AgeMonth = x.AgeMonth,
                AgeDay = x.AgeDay,
                PatientName = x.FirstName + " " + x.MiddleName + " " + x.LastName
            }));
        }



        [HttpPost("LabPatientWhatsappSendoutList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "Sales", Permission = PagePermission.View)]
        public async Task<IActionResult> LabPaienWhatsappList(GridRequestModel objGrid)
        {
            IPagedList<WhatsAppsendOutListDto> List = await _ILabPatientRegistrationService.GetLabPatientWhatsAppconfig(objGrid);
            return Ok(List.ToGridResponse(objGrid, "Whatsapp Send List"));
        }

        [HttpPost("LabPatientEmailOutgoingList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "Sales", Permission = PagePermission.View)]
        public async Task<IActionResult> LabPatientemailList(GridRequestModel objGrid)
        {
            IPagedList<EmailSendoutListDto> List = await _ILabPatientRegistrationService.GetLabPatientEmailSconfig(objGrid);
            return Ok(List.ToGridResponse(objGrid, "Email Send List"));
        }

        [HttpPost("LabApprovaltList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<IActionResult> LabApprovalResultList(GridRequestModel objGrid)
        {
            IPagedList<LabResultDetailsListDto> LabResultList = await _ILabPatientRegistrationService.LabApprovalResultListAsync(objGrid);
            return Ok(LabResultList.ToGridResponse(objGrid, " Lab Result List "));
        }


        [HttpPost("LabDiscountDetailList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
       // [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<IActionResult> LabDiscountDetailList(GridRequestModel objGrid)
        {
            IPagedList<LabDiscountDetailListDto> LabDiscountDetailList = await _ILabPatientRegistrationService.LabDiscountDetailListAsync(objGrid);
            return Ok(LabDiscountDetailList.ToGridResponse(objGrid, "Lab Discount Detail List"));
        }

        [HttpPost("LabPaymentDetailList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<IActionResult> LabPaymentDetailList(GridRequestModel objGrid)
        {
            IPagedList<LabPaymentDetailListDto> LabPaymentDetailList = await _ILabPatientRegistrationService.LabPaymentDetailListAsync(objGrid);
            return Ok(LabPaymentDetailList.ToGridResponse(objGrid, "Lab Payment Detail List"));
        }

        [HttpPost("LabCreditDetailList")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        public async Task<IActionResult> LabCreditDetailList(GridRequestModel objGrid)
        {
            IPagedList<LabCreditDetailDto> LabCreditDetailList = await _ILabPatientRegistrationService.LabCreditDetailListAsync(objGrid);
            return Ok(LabCreditDetailList.ToGridResponse(objGrid, "Lab Credit Detail List"));
        }

        [HttpPost("DiscApprovalDetails")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.Add)]
        public async Task<ApiResponse> InsertDiscApprovalDetails(DiscApprovalDetailsModel obj)
        {
            TDiscApprovalDetail model = obj.MapTo<TDiscApprovalDetail>();
            if (obj.DiscSeqId == 0)
            {
               
                await _ILabPatientRegistrationService.InsertAsync(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }
        [HttpGet("search-LabServiceListwithTraiff")]
        [Permission(PageCode = "LabPatientRegistration", Permission = PagePermission.View)]
        //[Permission(PageCode = "Appointment", Permission = PagePermission.View)]
        public ApiResponse SearchGetServiceListwithTraiff(int TariffId, int ClassId, int GroupId, int SubGroupId,int IsPackage, string SrvcName)
        {
            var data = _ILabPatientRegistrationService.SearchLabServiceListwithTraiff(TariffId, ClassId, GroupId, SubGroupId, IsPackage, SrvcName);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, " Lab Service List.", data);
        }

    }
}