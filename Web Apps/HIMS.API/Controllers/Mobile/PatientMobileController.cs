using Asp.Versioning;
using HIMS.API.Extensions;
using HIMS.Api.Models.Common;
using HIMS.Core.Domain.Grid;
using HIMS.Core;
using HIMS.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.InkML;
using HIMS.ABHA.Configuration;
using HIMS.API.Utility;
using HIMS.Services.Report;
using HIMS.Services.Utilities;
using HIMS.API.Models.Pathology;
using HIMS.Core.Infrastructure;
using HIMS.Services.Pathlogy;
using HIMS.Api.Controllers;


namespace HIMS.API.Controllers.Mobile
{
    [Route("api/v{version:apiVersion}/mobile/patient")]
    [ApiController]
    [ApiVersion("1")]
    public sealed class PatientMobileController : BaseController
    {
        private readonly HIMSDbContext _db;
        private readonly IHomeCollectionTrackingService _IHomeCollectionTracking;
        private readonly IReportService _reportService;
      
        public readonly IConfiguration _configuration;
        private readonly ILabPatientRegistrationService _ILabPatientRegistrationService;
        private readonly IHomeCollectionService _IHomeCollectionService;

        public PatientMobileController(HIMSDbContext db, IFileUtility fileUtility,
            IReportService reportService,  IConfiguration Configuration, IHomeCollectionTrackingService IHomeCollectionTracking, IHomeCollectionService IHomeCollectionService, ILabPatientRegistrationService ILabPatientRegistrationService)
        {
            _db = db;
            
            _reportService = reportService;
            _configuration = Configuration;

            _IHomeCollectionTracking = IHomeCollectionTracking;
            _IHomeCollectionService = IHomeCollectionService;
            _ILabPatientRegistrationService = ILabPatientRegistrationService;

        }

        [HttpGet("signup-options")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSignupOptions()
        {
            var prefixes = await GetPrefixesAsync();
            var genders = await GetGendersAsync(); ;
            return Ok(new
            {
                statusCode = 200,
                message = "Patient signup options retrieved successfully.",
                data = new
                {
                    prefixes,
                    genders
                }
            });
        }
        [HttpGet("dropdown/city")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCitie()
        {
            var cities = await GetCitiesAsync();

            return Ok(new
            {
                statusCode = 200,
                message = "Cities retrieved successfully.",
                data = cities
            });
        }
        [HttpGet("dropdown/State")]
        [AllowAnonymous]
        public async Task<IActionResult> GetState()
        {
            var cities = await GetStateAsync();

            return Ok(new
            {
                statusCode = 200,
                message = "State retrieved successfully.",
                data = cities
            });
        }
        [HttpGet("prefixes")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPrefixes()
        {
            return Ok(new
            {
                statusCode = 200,
                message = "Patient prefixes retrieved successfully.",
                data = await GetPrefixesAsync()
            });
        }

        [HttpGet("genders")]
        [AllowAnonymous]
        public async Task<IActionResult> GetGenders()
        {
            return Ok(new
            {
                statusCode = 200,
                message = "Patient genders retrieved successfully.",
                data = await GetGendersAsync()
            });
        }
        [HttpGet("cities")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCities()
        {
            return Ok(new
            {
                statusCode = 200,
                message = "Patient cities retrieved successfully.",
                data = await GetCitiesAsync()
            });
        }

        private async Task<List<object>> GetPrefixesAsync()
        {
            var prefixes = await _db.DbPrefixMasters
                .AsNoTracking()
                .Where(prefix => prefix.IsActive == true &&
                                 prefix.PrefixName != null)
                .OrderBy(prefix => prefix.PrefixId)
                .Select(prefix => new
                {
                    prefixId = prefix.PrefixId,
                    sexId = prefix.SexId,
                    prefixName = prefix.PrefixName
                })
                .ToListAsync();
            return prefixes.Cast<object>().ToList();
        }

        private async Task<List<object>> GetGendersAsync()
        {
            var genders = await _db.DbGenderMasters
                .AsNoTracking()
                .Where(gender => gender.IsActive == true &&
                                 gender.GenderName != null)
                .OrderBy(gender => gender.GenderId)
                .Select(gender => new
                {
                    genderId = gender.GenderId,
                    genderName = gender.GenderName
                })
                .ToListAsync();
            return genders.Cast<object>().ToList();
        }
        private async Task<List<object>> GetCitiesAsync()
        {
            var cities = await _db.MCityMasters
                .AsNoTracking()
                .Where(city => city.IsActive == true &&
                               city.CityName != null)
                .OrderBy(city => city.CityName)
                .Select(city => new
                {
                    value = city.CityId,
                    text = city.CityName
                })
                .ToListAsync();

            return cities.Cast<object>().ToList();
        }


        private async Task<List<object>> GetStateAsync()
        {
            var cities = await (
                from city in _db.MCityMasters.AsNoTracking()
                join state in _db.MStateMasters.AsNoTracking()
                    on city.StateId equals state.StateId into stateGroup
                from state in stateGroup.DefaultIfEmpty()

                join country in _db.MCountryMasters.AsNoTracking()
                    on state.CountryId equals country.CountryId into countryGroup
                from country in countryGroup.DefaultIfEmpty()

                select new
                {
                    value = city.CityId,
                    text = city.CityName,
                    StateName = state != null ? state.StateName : null,
                    StateId = state != null ? state.StateId : (long?)null,
                    CountryId = country != null ? country.CountryId : (long?)null,
                    CountryName = country != null ? country.CountryName : null
                }
            ).ToListAsync();

            return cities.Cast<object>().ToList();
        }

        [HttpPost("MobileViewReportFromDB")]
        [AllowAnonymous]
        public async Task<IActionResult> ViewReportFromDB(ReportRequestModel model)
        {
            Tuple<byte[], string> byteFile = null;

            try
            {
                // Unit and Store
                //long UnitId = 1;
                //long StoreId = 2;

                //long StoreId = Context.StoreId;
                //long UnitId = Context.UnitId;
                // Read Report Settings from appsettings.json
                model.BaseUrl = _configuration["ReportSettings:BaseUrl"];
                model.StorageBaseUrl = _configuration["ReportSettings:StorageBaseUrl"];

                string PdfFontPath = _configuration["ReportSettings:PdfFontPath"];

                byteFile = await _reportService.GetReportSetByProcDB(
                    model,
                    PdfFontPath
                    //UnitId,
                    //StoreId
                );

                if (byteFile?.Item1 == null || byteFile.Item1.Length < 100)
                {
                    throw new Exception(
                        $"Invalid PDF generated. Size: {byteFile?.Item1?.Length ?? 0} bytes."
                    );
                }

                var base64 = Convert.ToBase64String(byteFile.Item1);

                return Ok(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK,
                    "Report.",
                    new { base64 }
                ));
            }
            finally
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(byteFile?.Item2) &&
                        System.IO.File.Exists(byteFile.Item2))
                    {
                        System.IO.File.Delete(byteFile.Item2);
                    }
                }
                catch { }
            }
        }



        [HttpPost("MobileHomeCollectionTrackingInsert")]
        [AllowAnonymous]
        public async Task<ApiResponse> Insert(HomeCollectionTrackingModel obj)
        {
            THomeCollectionTracking model = obj.MapTo<THomeCollectionTracking>();

            if (obj.HctrackingId == 0)
            {

                model.CreatedDate = AppTime.Now;
                model.CreatedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _IHomeCollectionTracking.InsertAsync(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.", model.HctrackingId);
        }
        [HttpPut("MobileHomeCollectionTrackingEdit/{id:int}")]
        [AllowAnonymous]
        public async Task<ApiResponse> Edit(HomeCollectionTrackingModel obj)
        {
            THomeCollectionTracking model = obj.MapTo<THomeCollectionTracking>();

            if (obj.HctrackingId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {



                model.CreatedBy = CurrentUserId;
                model.CreatedDate = AppTime.Now;

                model.ModifiedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;


                await _IHomeCollectionTracking.UpdateAsync(model, CurrentUserId, CurrentUserName, new string[2] { "CreatedBy", "CreatedDate" });

            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.", model.HctrackingId);
        }



        [HttpPost("MobileHomeCollectionRegistrationInsert")]
        [AllowAnonymous]

        public async Task<ApiResponse> Insert(HomeCollectionModel obj)
        {
            THomeCollectionRegistrationInfo model = obj.MapTo<THomeCollectionRegistrationInfo>();
            if (obj.HomeCollectionId == 0)
            {
                foreach (var q in model.THomeCollectionServiceDetails)
                {
                    q.CreatedBy = CurrentUserId;
                    q.CreatedDate = AppTime.Now;

                }
                model.CreatedDate = AppTime.Now;
                model.CreatedBy = CurrentUserId;
                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _IHomeCollectionService.InsertAsync(model, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.", model.HomeCollectionId);
        }

        [HttpPut("MobileHomeCollectionRegistrationEdit/{id:int}")]
        [AllowAnonymous]

        public async Task<ApiResponse> Edit(HomeCollectionModel obj)
        {
            THomeCollectionRegistrationInfo model = obj.MapTo<THomeCollectionRegistrationInfo>();
            if (obj.HomeCollectionId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {
                foreach (var q in model.THomeCollectionServiceDetails)
                {
                    if (q.HomeCollectionId == 0)
                    {
                        q.CreatedBy = CurrentUserId;
                        q.CreatedDate = AppTime.Now;
                    }
                    q.ModifiedBy = CurrentUserId;
                    q.ModifiedDate = AppTime.Now;
                    q.HomeCollectionId = 0;
                }


                model.ModifiedDate = AppTime.Now;
                model.ModifiedBy = CurrentUserId;
                await _IHomeCollectionService.UpdateAsync(model, CurrentUserId, CurrentUserName, new string[2] { "CreatedBy", "CreatedDate" });

            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record updated successfully.", model.HomeCollectionId);
        }
        [HttpPost("MobilePatientRegistrationPaidBill")]
        [AllowAnonymous]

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
                await _ILabPatientRegistrationService.InsertPaidBillAsync(model, model2, objPayment, ObjPackagecharge, ObjTPayment, obj.LabPatientRegistration.PatientUserId ?? 0, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.", model2.BillNo);
        }

        [HttpPost("MobilePatientRegistrationcreditbill")]
        [AllowAnonymous]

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
                await _ILabPatientRegistrationService.InsertAsyncSP(model, model2, objPayment, ObjPackagecharge, ObjTPayment, obj.LabPatientRegistration.PatientUserId ?? 0, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record added successfully.", model2.BillNo);
        }
        [HttpPut("Edit/{id:int}")]
        [AllowAnonymous]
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
    }

}
