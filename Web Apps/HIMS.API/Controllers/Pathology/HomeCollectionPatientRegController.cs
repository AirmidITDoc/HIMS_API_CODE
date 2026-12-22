using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.IPPatient;
using HIMS.API.Models.Masters;
using HIMS.API.Models.Pathology;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Models;
using HIMS.Services.Pathlogy;
using HIMS.Services.Pharmacy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HIMS.API.Controllers.Pathology
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class HomeCollectionPatientRegController : BaseController
    {

        private readonly IHomeCollectionPatientRegService _IHomeCollectionPatientRegService;
        private readonly IGenericService<THomeCollectionPatientRegistartion> _repository;
        private readonly HIMSDbContext _db;


        public HomeCollectionPatientRegController(
            IHomeCollectionPatientRegService repository,
            IGenericService<THomeCollectionPatientRegistartion> repository1,
            HIMSDbContext db)
        {
            _IHomeCollectionPatientRegService = repository;
            _repository = repository1;
            _db = db;
        }
        [HttpPost("HomeCollectionPatientRegistartionList")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        //[Permission(PageCode = "InPatient", Permission = PagePermission.View)]
      //  [Permission]
        public async Task<IActionResult> salesbrowselist(GridRequestModel objGrid)
        {
            IPagedList<HomeCollectionPatientRegistartionListDto> salesbrowselist = await _IHomeCollectionPatientRegService.GetListAsync(objGrid);
            return Ok(salesbrowselist.ToGridResponse(objGrid, "HomeCollectionPatientRegistartion List"));
        }
        //List API Get By Id
        [HttpGet("{id?}")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        //[Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
      //  [Permission]
        public async Task<ApiResponse> Get(int id)
        {
            if (id == 0)
            {
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status400BadRequest, "No data found.");
            }
            var data = await _repository.GetById(x => x.PatientRegId == id);
            return data.ToSingleResponse<THomeCollectionPatientRegistartion, HomeCollectionPatientRegModel>("THomeCollectionPatientRegistartion");
        }

      
        [HttpPost("Insert")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.Add)]
        //[Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.Add)]
        //[Permission]

        public async Task<ApiResponse> Insert(HomeCollectionPatientRegModel obj)
        {
            THomeCollectionPatientRegistartion model = obj.MapTo<THomeCollectionPatientRegistartion>();

            model.PatientRegId = 0;  

            if (obj.PatientRegId == 0)
            {
                await _IHomeCollectionPatientRegService.InsertAsync(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse( ApiStatusCode.Status500InternalServerError, "Invalid params");

            return ApiResponseHelper.GenerateResponse(  ApiStatusCode.Status200OK,  "Record added successfully.",  model.PatientRegId);
        }



        [HttpPut("UpdateHomecollection/{id:int}")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.Edit)]
        // [Permission(PageCode = "MedicalRecords", Permission = PagePermission.Edit)]
        public async Task<ApiResponse> Edit(HomeCollectionPatientRegModel obj)
        {
            THomeCollectionPatientRegistartion model = obj.MapTo<THomeCollectionPatientRegistartion>();
            if (obj.PatientRegId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {
           
                foreach (var q in model.THomeCollectionPatientRegDetails)
                {
                    if (q.PatientRegDetId == 0)
                    {
                        //q.CreatedBy = CurrentUserId;
                        //q.CreatedDate = AppTime.Now;
                    }
                    //q.ModifiedBy = CurrentUserId;
                    //q.ModifiedDate = AppTime.Now;
                    //q.IppreId = 0;
                }
                await _IHomeCollectionPatientRegService.UpdateAsync(model, CurrentUserId, CurrentUserName);
            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record  updated successfully.");
        }


        [HttpPost("HomeCollectionPatientInsert")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.Add)]
        public async Task<ApiResponse> HomeInsert(HomeCollectionPatientRegistrationModel obj)
        {
            THomeCollectionPatientRegistartion model = obj.MapTo<THomeCollectionPatientRegistartion>();
            if (obj.PatientRegId == 0)
            {
                foreach (var q in model.THomeCollectionPatientRegDetails)
                {
                  
                }
               
             await _IHomeCollectionPatientRegService.InsertAsync(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.", model.PatientRegId);
        }

        [HttpPost("/api/v{version:apiVersion}/Patient/patientDummyDataInsert")]
        [HttpPost("/api/v{version:apiVersion}/mobile/patient/register")]
        [AllowAnonymous]
        public async Task<IActionResult> MobilePatientRegistration(HomeCollectionPatientRegistrationModel obj)
        {
            string mobileNo = obj.MobileNo?.Trim() ?? string.Empty;
            if (obj.PatientRegId != 0 ||
                !obj.DateofBirth.HasValue ||
                mobileNo.Length < 10 ||
                mobileNo.Length > 15 ||
                string.IsNullOrWhiteSpace(obj.FirstName) ||
                string.IsNullOrWhiteSpace(obj.LastName))
            {
                return BadRequest(new
                {
                    statusCode = (int)ApiStatusCode.Status400BadRequest,
                    message = "Invalid params"
                });
            }

            if (await _db.PatientUsers.AnyAsync(x => x.MobileNo == mobileNo))
                return Conflict(new
                {
                    statusCode = (int)ApiStatusCode.Status409Conflict,
                    message = "A patient account already exists for this mobile number."
                });

            await using var transaction = await _db.Database.BeginTransactionAsync();
            //THomeCollectionPatientRegistartion? legacyPatient = await _db
            //    .THomeCollectionPatientRegistartions
            //    .FirstOrDefaultAsync(x => x.MobileNo == mobileNo);
            //if (legacyPatient == null)
            //{
            //    legacyPatient = new THomeCollectionPatientRegistartion
            //    {
            //        PrefixId = obj.PrefixId,
            //        FirstName = obj.FirstName.Trim(),
            //        MiddleName = obj.MiddleName?.Trim(),
            //        LastName = obj.LastName.Trim(),
            //        GenderId = obj.GenderId,
            //        DateofBirth = obj.DateofBirth.Value,
            //        AgeY = obj.AgeY,
            //        AgeM = obj.AgeM,
            //        AgeD = obj.AgeD,
            //        MobileNo = mobileNo,
            //        Address = obj.Address?.Trim(),
            //        PatRegId = obj.PatRegId
            //    };
            //    _db.THomeCollectionPatientRegistartions.Add(legacyPatient);
            //    await _db.SaveChangesAsync();
            //}

            var patientUser = new PatientUser
            {
                PatientRegId = 0,//legacyPatient.PatientRegId,
                UnitId = obj.UnitId > 0 ? obj.UnitId : 1,
                PrefixId = obj.PrefixId,
                FirstName = obj.FirstName.Trim(),
                MiddleName = obj.MiddleName?.Trim(),
                LastName = obj.LastName.Trim(),
                GenderId = obj.GenderId,
                DateofBirth = obj.DateofBirth.Value.Date,
                AgeY = obj.AgeY,
                AgeM = obj.AgeM,
                AgeD = obj.AgeD,
                MobileNo = mobileNo,
                Address = obj.Address?.Trim(),
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };
            _db.PatientUsers.Add(patientUser);
            await _db.SaveChangesAsync();

            patientUser.PatientRegId = 0;//legacyPatient.PatientRegId;
            patientUser.ModifiedAtUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                statusCode = (int)ApiStatusCode.Status200OK,
                message = "Patient registered successfully",
                data = new
                {
                    patientUserId = patientUser.PatientUserId,
                    patientRegId = 0,//legacyPatient.PatientRegId,
                    mobileNo
                }
            });
        }
    }
}