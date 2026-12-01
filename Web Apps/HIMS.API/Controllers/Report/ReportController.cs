using Asp.Versioning;
using HIMS.Core;
using DocumentFormat.OpenXml.Wordprocessing;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Utility;
using HIMS.Core.Domain.Common;
using HIMS.Core.Domain.Grid;
using HIMS.Data;
using HIMS.Data.DTO.Administration;
using HIMS.Data.Models;
using HIMS.Services.Masters;
using HIMS.Services.OPPatient;
using HIMS.Services.Report;
using HIMS.Services.Utilities;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using static HIMS.Core.Domain.Grid.ListRequestModel;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;
using Microsoft.AspNetCore.Authorization;

namespace HIMS.API.Controllers.Report
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class ReportController : BaseController
    {
        private readonly IRegistrationService _IRegistrationService;
        private readonly IDoctorMasterService _IDoctorMasterService;
        private readonly IGenericService<MReportConfig> _reportlistRepository;
        private readonly IGenericService<MItemGenericNameMaster> _reportlistRepository1;

        private readonly IReportService _reportService;
        public readonly IPdfUtility _pdfUtility;
        public readonly IFileUtility _FileUtility;
        public ReportController(IRegistrationService repository, IDoctorMasterService doctorRepository,
            IGenericService<MReportConfig> reportlistRepository, IGenericService<MItemGenericNameMaster> reportlistRepository1, IFileUtility fileUtility,
            IReportService reportService, IPdfUtility pdfUtility)
        {
            _IRegistrationService = repository;
            _IDoctorMasterService = doctorRepository;
            _reportlistRepository = reportlistRepository;
            _reportlistRepository1 = reportlistRepository1;

            _reportService = reportService;
            _pdfUtility = pdfUtility;
            _FileUtility = fileUtility;
        }



        [HttpPost("ReportList")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<IActionResult> ReportList(GridRequestModel objGrid)
        {
            IPagedList<MReportConfig> ReportList = await _reportlistRepository.GetAllPagedAsync(objGrid);
            return Ok(ReportList.ToGridResponse(objGrid, "Report List"));
        }

        [HttpPost("NewList")]
        [AnyPermission(Permission = PagePermission.View)]
        //   [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<IActionResult> MReportListDto(GridRequestModel objGrid)
        {
            objGrid.Filters.Add(new SearchGrid() { FieldName = "Id", FieldValue = "0" });
            IPagedList<MReportListDto> MReportConfigList = await _reportService.MReportListDto(objGrid);
            return Ok(MReportConfigList.ToGridResponse(objGrid, "MReportConfig  List"));
        }

        [HttpGet("UserList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetUserListAutoComplete(string Keyword)
        {
            if (string.IsNullOrWhiteSpace(Keyword) || Keyword == "%")
            {
                Keyword = string.Empty;
            }
            var data = await _reportService.SearchLoginUser(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "User Data.", data.Select(x => new { Text = x.FirstName + " " + x.LastName, Value = x.UserId }));
        }
        [HttpGet("DoctorList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetDoctorListAutoComplete(string Keyword)
        {
            var data = await _IDoctorMasterService.SearchDoctor(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Doctor Data.", data.Select(x => new { Text = x.FirstName + " " + x.LastName, Value = x.DoctorId }));
        }
        [HttpGet("RefDoctorList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetDoctorListAutoCompletes(string Keyword)
        {
            if (string.IsNullOrWhiteSpace(Keyword) || Keyword == "%")
            {
                Keyword = string.Empty;
            }
            var data = await _reportService.SearchDoctor(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Doctor Data.", data.Select(x => new { Text = x.FirstName + " " + x.LastName, Value = x.DoctorId }));
        }
        [HttpGet("ServiceList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetServiceListAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchService(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Service Data.", data.Select(x => new { Text = x.ServiceName, Value = x.ServiceId }));
        }
        [HttpGet("DepartmentList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetDepartmentListAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchDepartment(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Department Data.", data.Select(x => new { Text = x.DepartmentName, Value = x.DepartmentId }));
        }
        [HttpGet("CashCounterList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetCashCounterListAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchCashCounter(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "CashCounter Data.", data.Select(x => new { Text = x.CashCounterName, Value = x.CashCounterId }));
        }

        [HttpGet("WardList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetWardListAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchWard(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchWard Data.", data.Select(x => new { Text = x.RoomName, Value = x.RoomId }));
        }
        //[HttpGet("AdmissionList/auto-complete")]
        ////[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //public async Task<ApiResponse> GetAdmissionListAutoComplete(string Keyword)
        //{
        //    var data = await _reportService.SearchAdmission(Keyword);
        //    return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchAdmission Data.", data.Select(x => new { Text = x.Admissions, Value = x.AdmissionId }));
        //}
        [HttpGet("CompanyList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetCompanyListAutoComplete(string Keyword)
        {
            if (string.IsNullOrWhiteSpace(Keyword) || Keyword == "%")
            {
                Keyword = string.Empty;
            }
            var data = await _reportService.SearchCompany(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchCompany Data.", data.Select(x => new { Text = x.CompanyName, Value = x.CompanyId }));
        }

        [HttpGet("DischargeTypeList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetDischargeTypeListAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchDischargeType(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchDischargeType Data.", data.Select(x => new { Text = x.DischargeTypeName, Value = x.DischargeTypeId }));
        }

        [HttpGet("GroupMasterList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetGroupMasterListAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchGroupMaster(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchGroupMaster Data.", data.Select(x => new { Text = x.GroupName, Value = x.GroupId }));
        }

        [HttpGet("ClassMasterList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetClassMasterListAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchClassMaster(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchClassMaster Data.", data.Select(x => new { Text = x.ClassName, Value = x.ClassId }));
        }

        [HttpGet("MStoreMasterList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetMStoreMasterListAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchMStoreMaster(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchMStoreMaster Data.", data.Select(x => new { Text = x.StoreName, Value = x.StoreId }));
        }

        [HttpGet("MSupplierMasterList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetMSupplierMasterListAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchMSupplierMaster(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchMSupplierMaster Data.", data.Select(x => new { Text = x.SupplierName, Value = x.SupplierId }));
        }


        [HttpGet("MItemDrugTypeMasterList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetMItemDrugTypeMasterListAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchMItemDrugTypeMaster(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchMItemDrugTypeMaster Data.", data.Select(x => new { Text = x.DrugTypeName, Value = x.ItemDrugTypeId }));
        }

        [HttpGet("MCreditReasonMasterList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.Edit)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetMCreditReasonMasterListAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchMCreditReasonMaster(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchMCreditReasonMaster Data.", data.Select(x => new { Text = x.CreditReason, Value = x.CreditId }));
        }


        [HttpGet("MItemMasterList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetMItemMasterListAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchMItemMaster(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchMItemMaster Data.", data.Select(x => new { Text = x.ItemName, Value = x.ItemId }));
        }

        [HttpGet("MItemMasterList/auto-complete-by-content")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetMItemMasterListAutoCompleteByContent(string Keyword)
        {
            var data = await _reportService.SearchMItemMasterByContent(Keyword);
            return ApiResponseHelper.GenerateResponse(  ApiStatusCode.Status200OK, "SearchMItemMasterByContent Data.",data.Select(x => new { Text = x.Content, Value = x.ItemId })
            );
        }
        [HttpGet("Expensesheadmaster/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetExpensesheadmasterAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchMExpensesHeadMaster(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Searchmexpensesheadmaster Data.", data.Select(x => new { Text = x.HeadName, Value = x.ExpHedId }));
        }

        [HttpGet("MExpensesCategoryMaster/auto-complete")]

        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        public async Task<ApiResponse> GetMExpensesCategoryMasterAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchMExpensesCategoryMaster(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchMExpensesCategoryMaster Data.", data.Select(x => new { Text = x.CategoryName, Value = x.ExpCatId }));
        }

        [HttpGet("MModeOfPaymentList/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetMModeofpaymentListAutoComplete(string Keyword)
        {
            var data = await _reportService.SearchMModeOfPayment(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchMModeOfPayment Data.", data.Select(x => new { Text = x.ModeOfPayment, Value = x.Id }));
        }


        [HttpGet("HospitalMaster/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetHospitalMasterAutoComplete(string Keyword)
        {
            if (string.IsNullOrWhiteSpace(Keyword) || Keyword == "%")
            {
                Keyword = string.Empty;
            }
            var data = await _reportService.SearchHospitalMaster(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "SearchHospitalMaster Data.", data.Select(x => new { Text = x.HospitalName, Value = x.HospitalId }));
        }

        [HttpGet("MCompanyEmployeInfo/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetCompanyEmployeInfoAutoComplete(string Keyword)
        {
            if (string.IsNullOrWhiteSpace(Keyword) || Keyword == "%")
            {
                Keyword = string.Empty;
            }
            var data = await _reportService.SearchCompanyEmployeInfo(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "CompanyEmployeInfo Data.", data.Select(x => new { Text = x.FirstName + " " + x.LastName, Value = x.ExecutiveId }));
        }


        [HttpGet("MItemCategorymaster/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetMItemCategorymasterAutoComplete(string Keyword)
        {
            if (string.IsNullOrWhiteSpace(Keyword) || Keyword == "%")
            {
                Keyword = string.Empty;
            }
            var data = await _reportService.SearchMItemCategoryMaster(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "ItemCategory Data.", data.Select(x => new { Text = x.ItemCategoryName, Value = x.ItemCategoryId }));
        }




        [HttpGet("LoginUser/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> SearchLoginUser(string Keyword)
        {
            if (string.IsNullOrWhiteSpace(Keyword) || Keyword == "%")
            {
                Keyword = string.Empty;
            }
            var data = await _reportService.SearchLoginUser(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Search Login User", data.Select(x => new { Text = x.FirstName + " " + x.LastName, Value = x.UserId }));
        }


        [HttpGet("SearchPatient/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> SearchPatient(string Keyword)
        {
            if (string.IsNullOrWhiteSpace(Keyword) || Keyword == "%")
            {
                Keyword = string.Empty;
            }
            var data = await _reportService.SearchPatient(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Search Patient", data.Select(x => new { Text = x.FirstName + " " + x.LastName, Value = x.LabPatRegId }));
        }

        [HttpGet("SearchRegNo/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> SearchRegNo(string Keyword)
        {
            if (string.IsNullOrWhiteSpace(Keyword) || Keyword == "%")
            {
                Keyword = string.Empty;
            }
            var data = await _reportService.SearchRegNo(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Search RegNo", data.Select(x => new { Text = x.LabRequestNo, Value = x.LabPatientId }));
        }

        [HttpGet]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        [Route("get-MItemGenericNameMaster")]
        //[Permission]
        public async Task<ApiResponse> GetDropdown()
        {
            var MItemGenericNameMasterList = await _reportlistRepository1.GetAll(x => x.IsActive.Value);
            return ApiResponseHelper.GenerateResponse( ApiStatusCode.Status200OK, "MItemGenericNameMaster dropdown", MItemGenericNameMasterList.DistinctBy(x => x.ItemGenericName).Select(x => new{ x.ItemGenericName, x.ItemGenericNameId }));
        }

        [HttpGet("PatientTypeMaster/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> SearchPatientType(string Keyword)
        {
            if (string.IsNullOrWhiteSpace(Keyword) || Keyword == "%")
            {
                Keyword = string.Empty;
            }
            var data = await _reportService.SearchPatientType(Keyword);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Search PatientType ", data.Select(x => new { Text = x.PatientType, Value = x.PatientTypeId }));
        }

        [HttpGet("LabReportStatus/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> SearchLabReportStatus(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword) || keyword == "%")
            {
                keyword = string.Empty;
            }
            var data = await _reportService.SearchLabReportStatus(keyword);

            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK,
                "Search Status",
                data
            );
        }


        [HttpGet("PatientStatus/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> SearchReportStatus(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword) || keyword == "%")
            {
                keyword = string.Empty;
            }
            var data = await _reportService.SearchReportStatus(keyword);

            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK,
                "Search Status",
                data
            );
        }

        [HttpGet("Paymentmode/auto-complete")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> SearchPaymentmode(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword) || keyword == "%")
            {
                keyword = string.Empty;
            }
            var data = await _reportService.SearchPaymentmode(keyword);

            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK,
                "Search Status",
                data
            );
        }


        [HttpGet("{mode?}")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> Get(string mode)
        {
            if (string.IsNullOrEmpty(mode))
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");
            }
            var data = await _reportlistRepository.GetAll(x => x.IsActive.Value);
            var sdata = data.Where(x => x.ReportMode == mode).FirstOrDefault();
            return sdata.ToSingleResponse<MReportConfig, MReportConfig>("Report");
        }
        [HttpPost("ViewReport")]
        [AnyPermission(Permission = PagePermission.View)]
        //[Permission]
        public async Task<IActionResult> ViewReport(ReportRequestModel model)
        {
            switch (model.Mode)
            {
                #region"OP Reports"
                case "RegistrationForm":
                case "OPStickerPrint":

                case "OPRefundReceipt":
                case "OPPaymentReceipt":
                case "LabPaymentReceipt":
                case "AppointmentReceipt":
                case "AppointmentReceiptWithoutHeader":

                case "AppointmentReceiptWithTemplate":

                case "OpBillReceipt":
                case "OpBillReceiptT":
                case "OPBillWithPackagePrint":
                case "GRNReport":
                case "GRNReturnReport":
                case "KenyaGRNReport":
                case "OpDraftBillReceipt":
                case "OpDraftPharmacyReceipt":
                case "OpDraftPatientStatement":
                case "EstimatePrint":
                case "PatientBillStatement":
                case "LabBillReceipt":
                case "OPLabPaymentReceipt":
                case "LabRefundReceipt":
                case "LabMoneyReceipt":
                case "LabMoneyReceiptWithoutHeader":
                case "LabMoneyReceiptWithImage":

                case "LabSlipReport":

                case "OpBillReceiptTestingOnly":
                case "PurchaseRequisitionReport":
                case "PcndtProcessForm":
                case "TrustMembershipRegistrationForm":
                case "AppointmentCancelReport":
                case "MedicolegalCertificateReport":
                case "DeathCertificateReport":












                //case "IndentwiseReport":
                case "OPCasePaper":
                //case "OPDSpineCasePaper":
                case "OPPrescription":
                case "OPPrescriptionA5":
                case "OPGastrologyPrescription":
                case "OPGastrologyPrescriptionWithoutHeader":


                case "OPPrescriptionwithoutHeader":
                case "OPPrescriptionwithoutHeaderA5":

                case "CertificateInformationReport":
                case "Certificate":
                case "EmergencyPrint":
                case "EmergencyPrescription":
                case "ConsentInformation":
                case "ConsentInformationWithoutHeader":
                case "LabregisterBillReceipt":

                #endregion



                #region"Nursing Reports"

                case "DoctorNotesReceipt":
                case "NursingNotesReceipt":
                case "DoctorPatientHandoverReceipt":
                case "NursingPatientHandoverReceipt":

                case "NurMaterialConsumption":
                case "NurLabRequestTest":
                case "CanteenRequestprint":
                case "CanteenBillReceiptT":
                case "PatientDietRequestPrint":
                
                case "DoctorNoteandNursingNoteReport":

                //OT
                //case "OTOprativereport":

                #endregion

                #region"IP Reports"

                case "IpCasepaperReport":
                case "IpBabyCasepaperReport":

                case "IPStickerPrint":

                case "IptemplateCasepaperReport":
                case "AdmissionList":
                case "WardWiseAdmissionList":
                case "IpDraftBillGroupWise"://Namechange
                case "IpDraftBillGroupWiseA5":
                case "IpDraftBillClassWise"://Namechange
                case "IpDraftBillClassWiseA5"://
                case "IpDraftBillDateWise"://


                case "IpFinalBillNew":
                case "IPFinalBillClassWise"://Namechanges
                case "IPFinalBillClassServiceWise"://Namechange
                case "IPFinalBillChargesDateWise":
                case "IPFinalBillChargesDateWisegroupwise":
                case "IPFinalBillChargesDateWisegroupwisewithoutadvance":


                case "IPFinalBillGroupwise"://Namechanges
                case "IpCreditBill":
                case "IPDInterimBill"://change
                case "IPDInterimBillA5"://change


                case "IpPaymentReceipt":
                case "IpAdvanceRefundReceipt":
                case "OpAdvanceRefundReceipt":      
                case "IpBillRefundReceipt":
                case "IpDischargeReceipt":
                case "BedTransferReceipt":
                case "AdmissionCancleReport":



                //DISCHARGE Summary Reports
                case "IpDischargeSummaryReport":
                case "IpDischargeSummaryReportWithoutHeader":
                case "IpDischargeSummaryTemplate":
                case "IpDischargeSummaryTemplateWithoutHeader":
                case "IpDischargeSummaryTemplatewithPatientHeader":
                case "IpDischargeSummaryTemplatepatientWithoutHeader":

                case "IPDRefrancefDoctorwise":
                case "IPDCurrentrefDoctorAdmissionList":
                case "IPDDoctorWiseCountSummaryList":
                case "IPDCurrentwardwisecharges":
                case "Dischargetypewise":
                case "Dischargetypecompanywise":
                case "DepartmentwiseCount":
                case "IPDDischargewithmarkstatus":
                case "IpMLCCasePaperPrint":


                // OT
                case "OTAnaesthesiaRecord":
                case "OTCheckInOutPatientWise":
                case "OTInOperationReport":
                case "OTPreOperationReport":
                case "OTRequestReport":
                case "OTOperativeNotesReport":
                case "OTReservation":


                //PATHOLOGY   

                case "PathologyReportWithHeader":
                case "PathologyReportWithOutHeader":
                case "PathologyReportTemplateWithHeader":
                case "PathologyReportTemplateWithOutHeader":

                case "PathologyReportTemplateWithImgHeader":
                case "PathologyReportWithImgHeader":

                case "PathologySampleBarcode":
                case "PathologyTestDetailForDischargeSummary":





                //Radiology 
                case "RadiologyTemplateReportWithHeader":
                case "RadiologyTemplateReportWithoutHeader":
                case "RadiologyTemplateReportWithImgHeader":

                //Advance Page Printouts
                case "IpAdvanceReceipt":
                case "OpAdvanceReceipt":

                case "IpAdvanceStatement":
                case "NurIPprescriptionReport":
                case "NurIPprescriptionReturnReport":
                case "DischargSummary":
                //case "IpDischargeSummaryReportTesting":

                //Inventory
                case "Purchaseorder":
                case "PathTemplateHeaderReport":
                case "IndentWiseReport":
                case "IndentverifyReport":
                case "Issutodeptissuewise":
                case "Issutodeptsummarywise":
                case "OpeningBalance":
                case "WorkOrder":
                case "MaterialReceivedByDept":
                case "GRNStickerPrint":
                case "OPDPatientSticker":
                case "IPDPatientSticker":
                case "PathologyStickerPrint":



                //Pharmacy
                case "PharmacyPatientStatement":
                case "PharmacySalesDetails":
                case "PharamcySalesBill":
                case "PharamcySalesReturn":
                case "PharamcyAdvanceReceipt":
                case "PharamcyAdvanceReturnReceipt":

                case "SalesReturnBill":
                case "ExpenseVoucharPrint":
                case "LabMoneyReceiptPatientCopy":


                //PharmacyKenya
                case "PharamcySalesReturnKenya":
                case "PharamcyInPatientSalesBillKenya":
                case "PharamcyInPatientSalesReturnKenya":
                case "PharmacyInPatientSalesDetails":
                case "PharmacyInPatientStatement":

                //Clinical Care
                case "NursingVitalsReport":

                case "SupplierPaymentReciept":
                case "SupplierPaymentRecieptByPayment":


                //Labrequest Detail
                case "LabRegistrationListReport":
                case "CommonTemplateReport":
                case "LabStickerPrint":
                case "IPStickerPrintV1":

                //MRD?
                case "MrdPatinetFileView":

                //DIET MENU

                case "DietAssessmentPrint":
                case "DietPlanSchedulePrint":



                #endregion


                default:
                    break;
            }
            // PLEASE COMMENT THE SECOUND UNIITID DECLARATION AND UNCOMMENT THE FIRST ONE WHILE CHECKING FROM SWAGGER AND BEFORE PUSHING CODE UNDO THE CHANGES
      //    long UnitId = 1;
          long UnitId = Context.UnitId;
            model.BaseUrl = AppSettings.Settings.BaseUrl;
            model.StorageBaseUrl = AppSettings.Settings.StorageBaseUrl;
            var byteFile = await _reportService.GetReportSetByProc(model, AppSettings.Settings.PdfFontPath, UnitId);
            return Ok(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Report.", new { base64 = Convert.ToBase64String(byteFile.Item1) }));
        }
             //OLD 30/11/2026 
        //[HttpPost("ViewReportFromDB")]
        //[AnyPermission(Permission = PagePermission.View)]
        //public async Task<IActionResult> ViewReportFromDB(ReportRequestModel model)
        //{
        //    try
        //    {

        //        // PLEASE COMMENT THE SECOUND UNIITID DECLARATION AND UNCOMMENT THE FIRST ONE WHILE CHECKING FROM SWAGGER AND BEFORE PUSHING CODE UNDO THE CHANGES
        //        //long UnitId = 1;
        //        //long StoreId = 2;
        //        long UnitId = Context.UnitId;
        //        long StoreId = Context.StoreId;

        //        model.BaseUrl = AppSettings.Settings.BaseUrl;
        //        model.StorageBaseUrl = AppSettings.Settings.StorageBaseUrl;
        //        var byteFile = await _reportService.GetReportSetByProcDB(model, AppSettings.Settings.PdfFontPath, UnitId, StoreId);
        //        if (byteFile?.Item1 == null || byteFile.Item1.Length < 100)
        //            throw new Exception($"Invalid PDF generated. Size: {byteFile?.Item1?.Length ?? 0} bytes.");
        //        return Ok(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Report.", new { base64 = Convert.ToBase64String(byteFile.Item1) }));
        //        // return File(byteFile.Item1, "application/pdf", "report.pdf");
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}


        [HttpPost("ViewReportFromDB")]
        [AnyPermission(Permission = PagePermission.View)]
        public async Task<IActionResult> ViewReportFromDB(ReportRequestModel model)
        {
            Tuple<byte[], string> byteFile = null;
            try
            {
                //long UnitId = 1;
                //long StoreId = 2;
                long UnitId = Context.UnitId;
                long StoreId = Context.StoreId;
                model.BaseUrl = AppSettings.Settings.BaseUrl;
                model.StorageBaseUrl = AppSettings.Settings.StorageBaseUrl;

                byteFile = await _reportService.GetReportSetByProcDB(model, AppSettings.Settings.PdfFontPath, UnitId, StoreId);

                if (byteFile?.Item1 == null || byteFile.Item1.Length < 100)
                    throw new Exception($"Invalid PDF generated. Size: {byteFile?.Item1?.Length ?? 0} bytes.");

                var base64 = Convert.ToBase64String(byteFile.Item1);

                return Ok(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Report.", new { base64 }));
            }
            finally
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(byteFile?.Item2) && System.IO.File.Exists(byteFile.Item2))
                        System.IO.File.Delete(byteFile.Item2);
                }
                catch {  }
            }
        }




        [HttpPost("ViewMultipleReportFromDB")]
        [AnyPermission(Permission = PagePermission.View)]
        public async Task<IActionResult> ViewMultipleReportFromDB( [FromBody] MultiReportRequestModel request)
        {
            if (request?.Reports == null || request.Reports.Count == 0)
                return BadRequest("Reports list is empty.");

            if (request.Reports.Count > 50)
                return BadRequest("Maximum 50 reports allowed at once.");

            try
            {

                //long UnitId = 1;
                //long StoreId = 2;
                long UnitId = Context.UnitId;
                long StoreId = Context.StoreId;

                foreach (var report in request.Reports)
                {
                    if (report == null || string.IsNullOrWhiteSpace(report.Mode))
                        return BadRequest("Invalid report request.");

                    report.BaseUrl = AppSettings.Settings.BaseUrl;
                    report.StorageBaseUrl = AppSettings.Settings.StorageBaseUrl;
                }

                var result = await _reportService.GetMultipleReportMergedPdf(
                    request.Reports,
                    AppSettings.Settings.PdfFontPath,
                    UnitId,
                    StoreId);

                if (result.Pdf == null || result.Pdf.Length < 100)
                    throw new Exception("Invalid PDF generated.");

                return Ok(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK,
                    "Multiple reports generated successfully.",
                    new
                    {
                        base64 = Convert.ToBase64String(result.Pdf),
                        info = result.Info
                    }));
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPost("get-report-html")]
        [AnyPermission(Permission = PagePermission.View)]
        //[Permission]
        public async Task<ApiResponse> GetBarcodeHtml(ReportRequestModel model)
        {
            var data = await _reportService.GetPatientBarcode(model);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Barcode Data.", new { html = data.Item1, title = data.Item2 });
        }

        [HttpPost("NewViewReport")]
        //[AnyPermission(Permission = PagePermission.View)]
        //[Permission]
        [AllowAnonymous]
        public async Task<IActionResult> NewViewReport(NewReportRequestDto request)
        {
            //if (!CommonExtensions.CheckPermission("OPReports", PagePermission.View))
            //    return Unauthorized("You don't have permission to access this report.");
            //model.BaseUrl = Convert.ToString(_configuration["BaseUrl"]);
            ReportConfigDto model = new();
            GridRequestModel objGrid = new() { Filters = new List<SearchGrid>() };
            objGrid.Filters.Add(new SearchGrid() { FieldName = "Id", FieldValue = request.ReportId.ToString() });
            objGrid.Filters.Add(new SearchGrid() { FieldName = "MenuId", FieldValue = "0" });
            objGrid.First = 0;
            objGrid.Rows = 0;

            //  long StoreId = 2;
            //long UnitId = 1;
            long StoreId = Context.StoreId;
            long UnitId = Context.UnitId;

            IPagedList<MReportListDto> MReportConfigList = await _reportService.MReportListDto(objGrid);
            if (MReportConfigList.Count > 0)
            {
                model.colList = MReportConfigList[0].ReportColumn.Split(',');
                model.SearchFields = request.SearchFields;
                model.Mode = MReportConfigList[0].ReportMode;
                model.RepoertName = MReportConfigList[0].ReportName;
                model.headerList = MReportConfigList[0].ReportHeader.Split(',');
                model.totalFieldList = MReportConfigList[0].ReportTotalField.Split(',');
                model.groupByLabel = MReportConfigList[0].ReportGroupByLabel;
                model.summaryLabel = MReportConfigList[0].SummaryLabel;
                model.columnWidths = MReportConfigList[0].ReportColumnWidth.Split(',');
                model.htmlFilePath = MReportConfigList[0].ReportBodyFile;
                model.htmlHeaderFilePath = MReportConfigList[0].ReportHeaderFile;
                model.SPName = MReportConfigList[0].ReportSpname;
                model.FolderName = MReportConfigList[0].ReportFolderName;
                model.FileName = MReportConfigList[0].ReportFileName;
                model.vPageOrientation = MReportConfigList[0].ReportPageOrientation;
            }
            model.StorageBaseUrl = AppSettings.Settings.StorageBaseUrl;
            var tuple = _reportService.GetNewReportSetByProc(model, StoreId, UnitId);
            string byteFile = Convert.ToBase64String(tuple.Item1);
            return Ok(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Report.", new { base64 = byteFile }));
        }
        [HttpPost("NewExportExcelReport")]
        [AnyPermission(Permission = PagePermission.Export)]
        //[Permission]
        public async Task<IActionResult> NewExcelReport(NewReportRequestDto request)
        {
            ReportConfigDto model = new();
            GridRequestModel objGrid = new() { Filters = new List<SearchGrid>() };
            objGrid.Filters.Add(new SearchGrid() { FieldName = "Id", FieldValue = request.ReportId.ToString() });
            objGrid.Filters.Add(new SearchGrid() { FieldName = "MenuId", FieldValue = "0" });
            objGrid.First = 0;
            objGrid.Rows = 0;
            IPagedList<MReportListDto> MReportConfigList = await _reportService.MReportListDto(objGrid);
            if (MReportConfigList.Count > 0)
            {
                model.colList = MReportConfigList[0].ReportColumn.Split(',');
                model.SearchFields = request.SearchFields;
                model.Mode = MReportConfigList[0].ReportMode;
                model.RepoertName = MReportConfigList[0].ReportName;
                model.headerList = MReportConfigList[0].ReportHeader.Split(',');
                model.totalFieldList = MReportConfigList[0].ReportTotalField.Split(',');
                model.groupByLabel = MReportConfigList[0].ReportGroupByLabel;
                model.summaryLabel = MReportConfigList[0].SummaryLabel;
                model.columnWidths = MReportConfigList[0].ReportColumnWidth.Split(',');
                model.htmlFilePath = MReportConfigList[0].ReportBodyFile;
                model.htmlHeaderFilePath = MReportConfigList[0].ReportHeaderFile;
                model.SPName = MReportConfigList[0].ReportSpname;
                model.FolderName = MReportConfigList[0].ReportFolderName;
                model.FileName = MReportConfigList[0].ReportFileName;
                model.vPageOrientation = MReportConfigList[0].ReportPageOrientation;
            }
            //Uncomment this below line if the new code gives problem and comment the rest of code in this method from below to end of method
            //return Ok(ReportExcelHelper.GetExcel(model, dt));

            DataTable dt = _reportService.GetReportDataBySp(model);
            var folderPath = AppSettings.Settings.StorageBaseUrl;
            Directory.CreateDirectory(folderPath);
            var safeName = string.Join("_", model.RepoertName.Split(Path.GetInvalidFileNameChars()));
            var fileName = $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            var fullPath = Path.Combine(folderPath, fileName);
            var stream = ReportExcelHelper.GetExcel(model, dt);
            using (var fileStream = new FileStream(fullPath, FileMode.Create))
            {
                stream.CopyTo(fileStream);
            }
            stream.Position = 0;
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }


        [HttpGet("view-AdmissionTemplate")]
        [Permission(PageCode = "Report", Permission = PagePermission.View)]
        //[Permission]
        public IActionResult viewAdmissionTemplate(int AdmissionId)
        {
            // string htmlFilePath = Path.Combine(_hostingEnvironment.WebRootPath, "PdfTemplates", "PrimeAdmissionPaper.html");


            // Hospital Header 
            //string Hospitalheader = _pdfUtility.GetHeader(1, 1);// hospital header
            //Hospitalheader = Hospitalheader.Replace("{{BaseUrl}}", _configuration.GetValue<string>("BaseUrl").Trim('/'));

            ////Report content
            //string Admissiontemplate = _pdfUtility.GetTemplateHeader(2);// Admission header
            //Admissiontemplate = Admissiontemplate.Replace("{{BaseUrl}}", _configuration.GetValue<string>("BaseUrl").Trim('/'));

            //DataTable dt = _Admission.GetDataForReport(AdmissionId);
            //var html = _Admission.ViewAdmissiontemplatePaper(dt, Admissiontemplate, Hospitalheader);
            //html = html.Replace("{{NewHeader}}", Hospitalheader);

            //var tuple = _pdfUtility.GeneratePdfFromHtml(html, "IPAdmission", "IPAdmission" + AdmissionId, Wkhtmltopdf.NetCore.Options.Orientation.Portrait);

            //return Ok(new { base64 = Convert.ToBase64String(tuple.Item1) });
            return Ok();

        }

        [HttpPost("new-vimal-html-pdf")]
        [AnyPermission(Permission = PagePermission.View)]
        //[Permission]
        public async Task<IActionResult> NewVimalHtmlPdf()
        {
            string byteFile = _reportService.GeneratePdfFromSp("ps_getMultipleTabForReport", AppSettings.Settings.StorageBaseUrl);
            return Ok(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Report.", new { base64 = byteFile }));
        }

        //[HttpPost("NewMultiReport")]
        //public async Task<IActionResult> NewMultiReport(long OPIPID,long ReservationId, long OPIPType)
        //{
        //    string StorageBaseUrl = Convert.ToString(_configuration["StorageBaseUrl"]);
        //    string byteFile = _reportService.GeneratePdfFromSpV1("ps_rpt_OTMultiTabReport_V1", StorageBaseUrl, OPIPID, ReservationId, OPIPType);

        //    return Ok(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Report.", new { base64 = byteFile }));
        //}

        [HttpPost("NewMultiReport")]
        [AnyPermission(Permission = PagePermission.View)]
        //[Permission]
        public async Task<IActionResult> NewMultiReport(ReportRequestModel model)
        {
            switch (model.Mode)
            {
                case "OTMultiTabReport":
                    break;

                case "OTMultiTabReport_V1":
                    break;

                case "BranchWiseStatement":
                    break;

                default:
                    break;
            }
            model.BaseUrl = AppSettings.Settings.BaseUrl;
            model.StorageBaseUrl = AppSettings.Settings.StorageBaseUrl;
            var byteFile = _reportService.GeneratePdfFromSpV1(model, AppSettings.Settings.PdfFontPath);
            return Ok(ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Report.", new { base64 = byteFile }));
        }
        [HttpPost("GetReportPlaceholders")]
        [AnyPermission(Permission = PagePermission.View)]
        //[Permission]
        public async Task<IActionResult> GetReportPlaceholders(ReportRequestModel model)
        {
            var result = await _reportService.GetReportPlaceholders(model);
            return Ok(result);
        }
    }
}