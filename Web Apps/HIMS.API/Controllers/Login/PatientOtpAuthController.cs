using Asp.Versioning;
using HIMS.Api.Models.Login;
using HIMS.API.Extensions;
using HIMS.API.Security;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace HIMS.API.Controllers.Login
{
    [Route("api/v{version:apiVersion}/auth")]
    [ApiController]
    [ApiVersion("1")]
    public sealed class PatientOtpAuthController : ControllerBase
    {
        private readonly HIMSDbContext _db;
        private readonly IConfiguration _configuration;
        private readonly ILoginV2KeyProvider _loginKeyProvider;

        public PatientOtpAuthController(HIMSDbContext db, IConfiguration configuration, ILoginV2KeyProvider loginKeyProvider)
        {
            _db = db;
            _configuration = configuration;
            _loginKeyProvider = loginKeyProvider;
        }

        [HttpPost("send-otp")]
        [AllowAnonymous]
        public async Task<IActionResult> SendOtp([FromBody] SendPatientOtpRequest request)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(request.MobileNumber))
                return BadRequest(new PatientOtpStatusResponse { Status = "error", Message = "Invalid request." });

            if (!long.TryParse(request.MobileNumber, out _))
                return BadRequest(new PatientOtpStatusResponse { Status = "error", Message = "Invalid mobile number." });

            PatientUser? patientUser = await _db.PatientUsers
                .FirstOrDefaultAsync(x => x.MobileNo == request.MobileNumber && x.IsActive==true);
            if (patientUser == null)
                return NotFound(new PatientOtpStatusResponse
                {
                    Status = "error",
                    Message = "Patient not found. Please sign up."
                });

            PatientLoginMethod loginMethod = GetConfiguredLoginMethod();
            if (loginMethod == PatientLoginMethod.DateOfBirth)
            {
                return Ok(new PatientOtpStatusResponse
                {
                    Status = "success",
                    Message = "Enter your date of birth in ddMMyy format.",
                    LoginMethod = loginMethod.ToString(),
                    RequiresOtp = false
                });
            }

            var delivery = await ResolveOtpDeliveryAsync();
            bool offlineMode = !delivery.SmsEnabled && !delivery.WhatsAppEnabled;
            string otp = offlineMode
                ? GetConfiguredDefaultOtp()
                : RandomNumberGenerator.GetInt32(100000, 1000000).ToString("D6");
            int otpExpiryMinutes = _configuration.GetValue("PatientOtp:OtpExpiryMinutes", 5);
            if (otpExpiryMinutes < 1) otpExpiryMinutes = 5;

            string referenceId = "req-" + Guid.NewGuid().ToString("N");
            patientUser.OtpDetailsJson = JsonSerializer.Serialize(new PatientOtpDetails
            {
                Code = otp,
                ReferenceId = referenceId,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(otpExpiryMinutes),
                Channel = offlineMode ? "Default" : delivery.SmsEnabled ? "SMS" : "WhatsApp"
            });
            patientUser.ModifiedAtUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            SsSmsConfig? smsConfig = await _db.SsSmsConfigs.AsNoTracking().FirstOrDefaultAsync(x => true);
            string smsUrl = delivery.SmsEnabled
                ? BuildSmsUrl(smsConfig, request.MobileNumber, otp)
                : string.Empty;
            if (!string.IsNullOrWhiteSpace(smsUrl))
            {
                try
                {
                    using var client = new HttpClient();
                    using var response = await client.GetAsync(smsUrl);
                    _db.TSmsOutgoings.Add(new TSmsOutgoing
                    {
                        MobileNumber = request.MobileNumber,
                        Smsstring = "Your OTP is " + otp,
                        Smstype = "PATIENT_LOGIN_OTP",
                        Smsflag = response.IsSuccessStatusCode ? "SENT" : "FAILED",
                        Smsdate = DateTime.Now,
                        Smsurl = smsUrl,
                        Status = response.IsSuccessStatusCode ? 1 : -1,
                        Retry = 0
                    });
                }
                catch (Exception)
                {
                    _db.TSmsOutgoings.Add(new TSmsOutgoing
                    {
                        MobileNumber = request.MobileNumber,
                        Smsstring = "Your OTP is " + otp,
                        Smstype = "PATIENT_LOGIN_OTP",
                        Smsflag = "FAILED",
                        Smsdate = DateTime.Now,
                        Smsurl = smsUrl,
                        Status = -2,
                        Retry = 0
                    });
                }
                await _db.SaveChangesAsync();
            }

            if (delivery.WhatsAppEnabled && string.IsNullOrWhiteSpace(smsUrl))
            {
                _db.TWhatsAppSmsOutgoings.Add(new TWhatsAppSmsOutgoing
                {
                    MobileNumber = request.MobileNumber,
                    Smsstring = "Your OTP is " + otp,
                    Smstype = "PATIENT_LOGIN_OTP",
                    Smsflag = "QUEUED",
                    Smsdate = DateTime.Now,
                    IsSent = false,
                    Status = 0,
                    Retry = 0,
                    CreatedOn = DateTime.Now
                });
                await _db.SaveChangesAsync();
            }

            return Ok(new PatientOtpStatusResponse
            {
                Status = "success",
                Message = offlineMode
                    ? loginMethod == PatientLoginMethod.OtpOrDateOfBirth
                        ? "Use the configured default OTP or your date of birth in ddMMyy format."
                        : "Use the configured default OTP."
                    : "OTP sent successfully",
                ReferenceId = referenceId,
                LoginMethod = loginMethod.ToString(),
                RequiresOtp = true
            });
        }

        [HttpPost("verify-otp")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyPatientOtpRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new PatientOtpStatusResponse { Status = "error", Message = "Invalid OTP or OTP expired" });

            if (!long.TryParse(request.MobileNumber, out _))
                return BadRequest(new PatientOtpStatusResponse { Status = "error", Message = "Invalid OTP or OTP expired" });

            PatientUser? patientUser = await _db.PatientUsers
                .FirstOrDefaultAsync(x => x.MobileNo == request.MobileNumber && x.IsActive == true);
            if (patientUser == null)
                return NotFound(new PatientOtpStatusResponse { Status = "error", Message = "Patient not found. Please sign up." });

            PatientLoginMethod loginMethod = GetConfiguredLoginMethod();
            bool isValidCredential = false;
            PatientOtpDetails? otpDetails = ReadOtpDetails(patientUser.OtpDetailsJson);
            DateTime utcNow = DateTime.UtcNow;
            bool otpMatches = loginMethod != PatientLoginMethod.DateOfBirth &&
                              otpDetails != null &&
                              !otpDetails.Verified &&
                              string.Equals(
                                  otpDetails.Code,
                                  request.Otp,
                                  StringComparison.Ordinal) &&
                              (string.IsNullOrWhiteSpace(request.ReferenceId) ||
                               string.Equals(
                                   otpDetails.ReferenceId,
                                   request.ReferenceId,
                                   StringComparison.Ordinal));

            if (otpMatches && otpDetails!.ExpiresAtUtc.ToUniversalTime() > utcNow)
            {
                isValidCredential = true;
            }
            else if (otpMatches)
            {
                otpDetails!.Code = null;
                patientUser.OtpDetailsJson = JsonSerializer.Serialize(otpDetails);
                patientUser.ModifiedAtUtc = utcNow;
                await _db.SaveChangesAsync();
            }

            if (!isValidCredential &&
                !otpMatches &&
                loginMethod != PatientLoginMethod.Otp)
            {
                isValidCredential = patientUser.DateofBirth
                    .ToString("ddMMyy", CultureInfo.InvariantCulture) == request.Otp;
            }

            if (!isValidCredential)
                return BadRequest(new PatientOtpStatusResponse { Status = "error", Message = "Invalid OTP or OTP expired" });

            var patient = await _db.SsMobileAppLogins
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CustomerMobileNo == request.MobileNumber);

            var homeCollectionPatient = await _db.THomeCollectionPatientRegistartions
                .AsNoTracking()
                .Where(x => x.MobileNo == request.MobileNumber)
                .OrderByDescending(x => x.PatientRegId)
                .FirstOrDefaultAsync(HttpContext.RequestAborted);

            var labPatient = await _db.TLabPatientRegistrations
                .AsNoTracking()
                .Where(x => x.MobileNo == request.MobileNumber)
                .OrderByDescending(x => x.ModifiedDate ?? x.CreatedDate ?? x.RegDate)
                .ThenByDescending(x => x.LabPatientId)
                .FirstOrDefaultAsync(HttpContext.RequestAborted);

            string homeCollectionPatientName = string.Join(" ", new[]
            {
                homeCollectionPatient?.FirstName,
                homeCollectionPatient?.MiddleName,
                homeCollectionPatient?.LastName
            }.Where(x => !string.IsNullOrWhiteSpace(x))).Trim();

            string labPatientName = string.Join(" ", new[]
            {
                labPatient?.FirstName,
                labPatient?.MiddleName,
                labPatient?.LastName
            }.Where(x => !string.IsNullOrWhiteSpace(x))).Trim();

            long customerId = patientUser.PatientUserId;
            long registrationId = patient?.CustomerId
                ?? homeCollectionPatient?.PatientRegId
                ?? labPatient?.LabPatientId
                ?? patientUser.PatientRegId
                ?? patientUser.PatientUserId;

            string customerName = string.Join(" ", new[]
                {
                    patientUser.FirstName,
                    patientUser.MiddleName,
                    patientUser.LastName
                }.Where(x => !string.IsNullOrWhiteSpace(x))).Trim();
            if (string.IsNullOrWhiteSpace(customerName))
                customerName = patient?.CustomerName
                ?? (string.IsNullOrWhiteSpace(homeCollectionPatientName) ? labPatientName : homeCollectionPatientName)
                ?? string.Empty;

            var profile = new
            {
                patientUserId = patientUser.PatientUserId,
                patientRegId = homeCollectionPatient?.PatientRegId ?? patientUser.PatientRegId,
                unitId = patientUser.UnitId,
                customerId,
                customerName,
                mobileNumber = request.MobileNumber,
                address = patient?.CustomerAddress ?? homeCollectionPatient?.Address ?? labPatient?.Address,
                email = labPatient?.EmailId,
                regId = registrationId,
                regNo = labPatient?.LabRequestNo,
                dateOfBirth = patientUser.DateofBirth.ToString("yyyy-MM-dd"),
                gender = (int?)null,
                pinCode = (string?)null
            };

            DateTime tokenExpiresAtUtc = GetPatientTokenExpiryUtc();
            string token = GeneratePatientToken(
                customerId,
                request.MobileNumber,
                customerName,
                tokenExpiresAtUtc);

            patientUser.AuthorisedToken = token;
            patientUser.TokenExpiresAtUtc = tokenExpiresAtUtc;
            patientUser.LastLoginAtUtc = utcNow;
            patientUser.ModifiedAtUtc = utcNow;
            patientUser.PatientRegId = homeCollectionPatient?.PatientRegId ?? patientUser.PatientRegId;
           // patientUser.LabPatientId = labPatient?.LabPatientId ?? patientUser.LabPatientId;
            if (otpDetails != null)
            {
                otpDetails.Verified = true;
                otpDetails.VerifiedAtUtc = utcNow;
                patientUser.OtpDetailsJson = JsonSerializer.Serialize(otpDetails);
            }
            await _db.SaveChangesAsync();

            return Ok(new PatientOtpStatusResponse
            {
                Status = "success",
                Message = "Login successful",
                Token = token,
                Patient = profile
            });
        }

        [HttpGet("profiles")]
        [HttpGet("/api/v{version:apiVersion}/mobile/patient/profiles")]
        [Authenticated]

        public async Task<IActionResult> GetPatientProfiles()
        {
            string mobileNumber =  User.FindFirst("mobile")?.Value ?? string.Empty;
            if (string.IsNullOrWhiteSpace(mobileNumber))
                return Unauthorized();

            PatientUser? patientUser = await _db.PatientUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MobileNo == mobileNumber && x.IsActive == true);
            if (patientUser == null)
                return NotFound(new
                {
                    status = "error",
                    message = "Patient not found. Please sign up."
                });

            //var homeCollectionProfiles = await _db.THomeCollectionPatientRegistartions
            //    .AsNoTracking()
            //    .Where(x => x.MobileNo == mobileNumber)
            //    .ToListAsync();
            var labProfiles = await _db.PatientUsers
                .AsNoTracking()
                .Where(x => x.MobileNo == mobileNumber)
                .ToListAsync();
            var registeredProfiles = await _db.TLabPatientRegisteredMasters
            .AsNoTracking()
            .Where(x => x.ParentPatientId == patientUser.PatientUserId)
            .ToListAsync();

            //var profiles = homeCollectionProfiles.Select(profile => new PatientProfileOption
            //    {
            //        ProfileId = $"HomeCollection-{profile.PatientRegId}",
            //        Source = "HomeCollection",
            //        RecordId = profile.PatientRegId,
            //        PatientRegId = profile.PatientRegId,
            //        UnitId = patientUser.UnitId,
            //        FirstName = profile.FirstName,
            //        MiddleName = profile.MiddleName,
            //        LastName = profile.LastName,
            //        MobileNo = profile.MobileNo,
            //        DateOfBirth = profile.DateofBirth,
            //        AgeYear = profile.AgeY?.ToString(),
            //        AgeMonth = profile.AgeM?.ToString(),
            //        AgeDay = profile.AgeD?.ToString(),
            //        Address = profile.Address,
            //        LastActivityAtUtc = profile.PatientRegId == patientUser.PatientRegId
            //            ? patientUser.LastLoginAtUtc
            //            : null
            //    })
            var profiles = labProfiles.Select(profile => new PatientProfileOption
            {
                ProfileId = $"Lab-{profile.PatientUserId}",
                Source = "Lab",
                RecordId = profile.PatientUserId,
                LabPatientId = profile.LabPatientId,
                LabPatRegId = profile.LabPatientId,
                UnitId = profile.UnitId,
                FirstName = profile.FirstName,
                MiddleName = profile.MiddleName,
                LastName = profile.LastName,
                MobileNo = profile.MobileNo,
                DateOfBirth = profile.DateofBirth,
                AgeYear = profile.AgeY,
                AgeMonth = profile.AgeM,
                AgeDay = profile.AgeD,
                Address = profile.Address,
                PrefixId = profile.PrefixId,
                GenderId = profile.GenderId,
                LastActivityAtUtc = profile.ModifiedAtUtc ?? profile.CreatedAtUtc 
            }).ToList();

            profiles.AddRange(registeredProfiles.Select(profile => new PatientProfileOption
            {
                ProfileId = $"LabReg-{profile.ParentPatientId}",
                Source = "Lab",
                RecordId = profile.ParentPatientId ?? 0,
                LabPatientId = profile.LabPatRegId,
                LabPatRegId = profile.LabPatRegId,
                UnitId = (int)(profile.UnitId ?? 0),
                FirstName = profile.FirstName,
                MiddleName = profile.MiddleName,
                LastName = profile.LastName,
                MobileNo = profile.MobileNo,
                DateOfBirth = profile.DateofBirth,
                AgeYear = long.TryParse(profile.AgeYear, out var ageYear) ? ageYear : null,
                AgeMonth = long.TryParse(profile.AgeMonth, out var ageMonth) ? ageMonth : null,
                AgeDay = long.TryParse(profile.AgeDay, out var ageDay) ? ageDay : null,
                Address = profile.Address,
                PrefixId = profile.PrefixId,
                GenderId = profile.GenderId,
                LastActivityAtUtc = profile.ModifiedDate ?? profile.CreatedDate
            }));

            profiles = profiles
            .OrderByDescending(x => x.LastActivityAtUtc ?? DateTime.MinValue)
            .ThenByDescending(x => x.RecordId)
            .ToList();
            //.OrderByDescending(profile => profile.LastActivityAtUtc ?? DateTime.MinValue)
            //.ThenByDescending(profile => profile.RecordId)
            //.ToList();

            if (profiles.Count > 0)
            {
                PatientProfileOption? linkedLatest = profiles.FirstOrDefault(profile =>
                    (profile.PatientRegId.HasValue &&
                     profile.PatientRegId.Value == patientUser.PatientRegId) ||
                    (profile.LabPatientId.HasValue &&
                     profile.LabPatientId.Value == patientUser.LabPatientId));

                if (linkedLatest != null)
                {
                    profiles.Remove(linkedLatest);
                    linkedLatest.IsDefault = true;
                    profiles.Insert(0, linkedLatest);
                }
                else
                {
                    profiles[0].IsDefault = true;
                }
            }

            return Ok(new
            {
                statusCode = 200,
                message = profiles.Count > 0
                    ? "Patient profiles retrieved successfully."
                    : "No linked patient profiles found.",
                data = profiles
            });
        }

        private string GeneratePatientToken(
            long customerId,
            string mobileNumber,
            string customerName,
            DateTime expiresAtUtc)
        {
            if (!_loginKeyProvider.IsConfigured)
                throw new InvalidOperationException(_loginKeyProvider.ConfigurationError ?? "Patient OTP JWT is not configured.");

            LoginV2Key key = _loginKeyProvider.Current;
            string issuer = _configuration["AuthenticationSettings:Issuer"] ?? string.Empty;
            string audience = _configuration["AuthenticationSettings:Audience"] ?? string.Empty;
            var rsaKey = new RsaSecurityKey(key.Rsa) { KeyId = key.Kid };
            var claims = new[]
            {
                new Claim("sub", customerId.ToString()),
                new Claim("patientId", customerId.ToString()),
                new Claim("mobile", mobileNumber),
                new Claim("authType", "PatientOtp"),
                new Claim("name", customerName)
            };

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = issuer,
                Audience = audience,
                Subject = new ClaimsIdentity(claims),
                Expires = expiresAtUtc,
                SigningCredentials = new SigningCredentials(rsaKey, SecurityAlgorithms.RsaSha256)
            };

            var handler = new JwtSecurityTokenHandler();
            return handler.WriteToken(handler.CreateToken(descriptor));
        }

        private DateTime GetPatientTokenExpiryUtc()
        {
            int configuredDays = _configuration.GetValue(
                "LoginV2:MobileSessionDays",
                LoginSessionPolicy.DefaultMobileSessionDays);
            int mobileSessionDays = Math.Clamp(
                configuredDays,
                LoginSessionPolicy.MinimumMobileSessionDays,
                LoginSessionPolicy.MaximumMobileSessionDays);
            return DateTime.UtcNow.AddDays(mobileSessionDays);
        }

        private PatientLoginMethod GetConfiguredLoginMethod()
        {
            string? configured = _configuration["PatientOtp:LoginMethod"];
            return Enum.TryParse<PatientLoginMethod>(
                       configured,
                       true,
                       out PatientLoginMethod loginMethod)
                ? loginMethod
                : PatientLoginMethod.Otp;
        }

        private static PatientOtpDetails? ReadOtpDetails(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
                return JsonSerializer.Deserialize<PatientOtpDetails>(json);
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private string GetConfiguredDefaultOtp()
        {
            string configuredDefaultOtp = _configuration["PatientOtp:DefaultOtp"] ?? "123456";
            return configuredDefaultOtp.Length >= 4 ? configuredDefaultOtp : "123456";
        }

        private async Task<(bool SmsEnabled, bool WhatsAppEnabled)> ResolveOtpDeliveryAsync()
        {
            string? smsSetting = _configuration["PatientOtp:EnableSms"];
            string? whatsappSetting = _configuration["PatientOtp:EnableWhatsApp"];

            bool smsEnabled = bool.TryParse(smsSetting, out bool configuredSms)
                ? configuredSms
                : await _db.MSmsModuleWiseConfigurations.AsNoTracking().AnyAsync(x =>
                    x.IsActive == true &&
                    x.IsSms &&
                    (x.ModuleName.Contains("PATIENT") ||
                     x.ModuleName.Contains("OTP")));

            bool whatsappEnabled = bool.TryParse(whatsappSetting, out bool configuredWhatsapp)
                ? configuredWhatsapp
                : await _db.MSmsModuleWiseConfigurations.AsNoTracking().AnyAsync(x =>
                    x.IsActive == true &&
                    x.IsWhatsApp &&
                    (x.ModuleName.Contains("PATIENT") ||
                     x.ModuleName.Contains("OTP")));

            return (smsEnabled, whatsappEnabled);
        }

        private static string BuildSmsUrl(SsSmsConfig? config, string mobile, string otp)
        {
            if (config == null || string.IsNullOrWhiteSpace(config.Url))
                return string.Empty;

            string message = Uri.EscapeDataString("Your OTP is " + otp);
            string url = config.Url
                .Replace("{mobile}", Uri.EscapeDataString(mobile), StringComparison.OrdinalIgnoreCase)
                .Replace("{mobile_number}", Uri.EscapeDataString(mobile), StringComparison.OrdinalIgnoreCase)
                .Replace("{otp}", Uri.EscapeDataString(otp), StringComparison.OrdinalIgnoreCase)
                .Replace("{message}", message, StringComparison.OrdinalIgnoreCase)
                .Replace("{username}", Uri.EscapeDataString(config.UserName ?? ""), StringComparison.OrdinalIgnoreCase)
                .Replace("{password}", Uri.EscapeDataString(config.Spassword ?? ""), StringComparison.OrdinalIgnoreCase)
                .Replace("{sender_id}", Uri.EscapeDataString(config.SenderId ?? ""), StringComparison.OrdinalIgnoreCase)
                .Replace("{campaign}", Uri.EscapeDataString(config.Campaign ?? ""), StringComparison.OrdinalIgnoreCase)
                .Replace("{keys}", Uri.EscapeDataString(config.Keys ?? ""), StringComparison.OrdinalIgnoreCase)
                .Replace("{route_id}", Uri.EscapeDataString(config.Routeid?.ToString() ?? ""), StringComparison.OrdinalIgnoreCase);

            if (url.Contains('{') || url.Contains('}'))
                return string.Empty;

            return url;
        }

        private enum PatientLoginMethod
        {
            Otp,
            DateOfBirth,
            OtpOrDateOfBirth
        }
    }
}
