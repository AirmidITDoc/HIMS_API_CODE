using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.OutPatient;
using HIMS.API.Utility;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DTO.OPPatient;
using HIMS.Data.DTO.OTManagement;
using HIMS.Data.Models;
using HIMS.Services.OPPatient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.OPPatient
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class OutPatientController : BaseController
    {
        private readonly IRegistrationService _IRegistrationService;
        private readonly IGenericService<Registration> _repository;
        private readonly IFileUtility _FileUtility;
        private readonly IGenericService<DbGenderMaster> _genderRepository;

        public OutPatientController(IRegistrationService repository, IGenericService<Registration> repository1, IFileUtility fileUtility, IGenericService<DbGenderMaster> genderRepository)
        {
            _IRegistrationService = repository;
            _repository = repository1;
            _FileUtility = fileUtility;
            _genderRepository = genderRepository;
        }

        [HttpPost("RegistrationList")]
        [Permission(PageCode = "Registration", Permission = PagePermission.View)]
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<RegistrationListDto> RegistrationList = await _IRegistrationService.GetListAsync(objGrid);
            return Ok(RegistrationList.ToGridResponse(objGrid, "Registration List"));
        }


        [HttpPost("WorkflowInfoList")]
        [Permission(PageCode = "Registration|OTReservation", Permission = PagePermission.View)]
        
        public async Task<IActionResult> WorkflowInfoList(GridRequestModel objGrid)
        {
            IPagedList<WorkflowInfoListDTO> WorkflowInfoList = await _IRegistrationService.GetWorkflowInfoListAsync(objGrid);
            return Ok(WorkflowInfoList.ToGridResponse(objGrid, "Workflow Info List"));
        }





        //[HttpGet("{id?}")]
        //[AllowAnonymous]
        ////[Permission(PageCode = "Registration|OPDPatient|IPDPatient|Bill|LabPatientRegistration|ExternalInvestigation", Permission = PagePermission.View)]
        //public async Task<ApiResponse> Get(int id)
        //{
        //    var data = await _repository.GetById(x => x.RegId == id);
        //    return data.ToSingleResponse<Registration, RegistrationModel1>("Registration");
        //}

        [HttpGet("{id?}")]
        [Permission(PageCode = "Registration|OPDPatient|IPDPatient|Bill|LabPatientRegistration|ExternalInvestigation", Permission = PagePermission.View)]
        public async Task<ApiResponse> Get(int id)
        {
            var data = await _repository.GetById(x => x.RegId == id);
            if (data is null)
                return data.ToSingleResponse<Registration, RegistrationModel1>("Registration");

            var gender = await _genderRepository.GetById(x => x.GenderId == data.GenderId);
            try
            {
                var model = data.MapTo<RegistrationModel1>();   
                model.GenderName = gender?.GenderName ?? "";
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Data loaded", model);
            }
            catch (Exception)
            {
                return new ApiResponse();   
            }
        }

        [HttpPost("RegistrationInsert")]
        [Permission(PageCode = "Registration", Permission = PagePermission.Add)]
        public async Task<ApiResponse> Insert(RegistrationModel obj)
        {
            Registration model = obj.MapTo<Registration>();
            if (obj.RegId == 0)
            {
                model.RegDate = Convert.ToDateTime(obj.RegDate);
                model.RegTime = Convert.ToDateTime(obj.RegTime);
                model.DateofBirth = Convert.ToDateTime(obj.DateofBirth);
                model.AddedBy = CurrentUserId;
                model.CreatedDate = AppTime.Now;
                model.CreatedBy = CurrentUserId;
                await _IRegistrationService.InsertAsyncSP(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.", model);
        }

        // Create  by Ashutosh 12 Jun 2025
        [HttpPost("InsertEDMX")]
        [Permission(PageCode = "Registration", Permission = PagePermission.Add)]
        public async Task<ApiResponse> InsertEDMX(RegistrationModel obj)
        {

            if (!string.IsNullOrWhiteSpace(obj.Photo))
                obj.Photo = _FileUtility.SaveImageFromBase64(obj.Photo, "Persons\\Photo");
            Registration model = obj.MapTo<Registration>();
            if (obj.RegId == 0)
            {
                model.CreatedBy = CurrentUserId;
                model.CreatedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                model.AddedBy = CurrentUserId;
                await _IRegistrationService.InsertAsync(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.");
        }

        [HttpPost("RegistrationUpdate")]
        [Permission(PageCode = "Registration", Permission = PagePermission.Add)]

        public async Task<ApiResponse> Update(RegistrationModel obj)
        {
            Registration model = obj.MapTo<Registration>();
            if (obj.RegId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {
                model.RegDate = Convert.ToDateTime(obj.RegDate);
                model.RegTime = Convert.ToDateTime(obj.RegTime);
                model.UpdatedBy = CurrentUserId;
                //model.ModifiedDate = AppTime.Now;
                model.ModifiedDate = DateTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _IRegistrationService.UpdateAsyncSP(model, CurrentUserId, CurrentUserName);
            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.", model);
        }
        //[HttpGet("auto-complete")]
        //[Permission]
        //public async Task<ApiResponse> GetAutoComplete(string Keyword)
        //{
        //    var data = await _IRegistrationService.SearchRegistration(Keyword);
        //    return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Registration Data.", data.Select(x => new
        //    {
        //        //Text = x.FirstName + " " + x.LastName + " | " + x.RegNo + " | " + x.Mobile,
        //        Text = x.FirstName + " " + x.MiddleName + " " + x.LastName + " | " + x.RegNo + " | " + x.Mobile,
        //        Value = x.Id,
        //        RegNo = x.RegNo,
        //        MobileNo = x.MobileNo,
        //        AgeYear = x.AgeYear,
        //        AgeMonth = x.AgeMonth,
        //        AgeDay = x.AgeDay,
        //        PatientName = x.FirstName + " " + x.MiddleName + " " + x.LastName,     
        //        EmailId = x.EmailId,
        //        RegId =x.RegId,
        //        AadharCardNo = x.AadharCardNo,
        //        DateofBirth = x.DateofBirth,
        //        GenderId = x.GenderId,
        //        AbhaTranId = x.AbhaTranId

        //    }));
        //}
        [HttpGet("auto-complete")]
        //[Permission(PageCode = "Registration", Permission = PagePermission.View)]
        [AnyPermission(Permission = PagePermission.View)]
        // [Permission]
        public ApiResponse GetAutoComplete(string Keyword)
        {
            var data = _IRegistrationService.SearchRegistration(Keyword);

            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK,"Registration Data.",
                data.Select(x => new
                {
                    Text = x.FirstName + " " + x.MiddleName + " " + x.LastName
                           + " | " + x.RegNo + " | " + x.Mobile,
                    Value = x.Id,
                    RegNo = x.RegNo,
                    MobileNo = x.MobileNo,
                    AgeYear = x.AgeYear,
                    AgeMonth = x.AgeMonth,
                    AgeDay = x.AgeDay,
                    PatientName = x.FirstName + " " + x.MiddleName + " " + x.LastName,
                    EmailId = x.EmailId,
                    RegId = x.RegId,
                    AadharCardNo = x.AadharCardNo,
                    DateofBirth = x.DateofBirth,
                    GenderId = x.GenderId,
                    AbhaTranId = x.AbhaTranId
                })
            );
        }
        [HttpPut("UpdateReg{id:int}")]
        [Permission(PageCode = "Registration", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> BilldatetimeUpdate(RegistrationUpdate obj)
        {
            Registration model = obj.MapTo<Registration>();
            if (obj.RegId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {

                await _IRegistrationService.RegUpdateAsync(model, CurrentUserId, CurrentUserName);
            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.");
        }

        // Create  by Ashutosh 12 Jun 2025
        [HttpGet("get-file")]
        //[Permission(PageCode = "Registration", Permission = PagePermission.View)]
        [AnyPermission(Permission = PagePermission.View)]
        public ApiResponse DownloadFiles(string FileName)
        {
            var data = _FileUtility.GetBase64FromFolder("Persons\\Photo", FileName);
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "File", data.Result);
        }

    }
}