using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HIMS.Api.Models.Login
{
    public sealed class SendPatientOtpRequest
    {
        [RegularExpression(@"^[0-9]{10,15}$")]
        [JsonPropertyName("mobileNo")]
        public string? MobileNo { get; set; }

        [JsonPropertyName("hospital_id")]
        public string? HospitalId { get; set; }

        [RegularExpression(@"^[0-9]{10,15}$")]
        [JsonPropertyName("mobile_number")]
        public string? LegacyMobileNumber { get; set; }

        [JsonIgnore]
        public string MobileNumber =>
            !string.IsNullOrWhiteSpace(MobileNo) ? MobileNo : LegacyMobileNumber ?? string.Empty;
    }

    public sealed class VerifyPatientOtpRequest
    {
        [RegularExpression(@"^[0-9]{10,15}$")]
        [JsonPropertyName("mobileNo")]
        public string? MobileNo { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{4,10}$")]
        [JsonPropertyName("otp")]
        public string Otp { get; set; } = string.Empty;

        [JsonPropertyName("reference_id")]
        public string? ReferenceId { get; set; }

        [RegularExpression(@"^[0-9]{10,15}$")]
        [JsonPropertyName("mobile_number")]
        public string? LegacyMobileNumber { get; set; }

        [JsonIgnore]
        public string MobileNumber =>
            !string.IsNullOrWhiteSpace(MobileNo) ? MobileNo : LegacyMobileNumber ?? string.Empty;
    }

    public sealed class PatientOtpStatusResponse
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("reference_id")]
        public string? ReferenceId { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("login_method")]
        public string? LoginMethod { get; set; }

        [JsonPropertyName("requires_otp")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? RequiresOtp { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("token")]
        public string? Token { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("patient")]
        public object? Patient { get; set; }
    }

    public sealed class PatientOtpDetails
    {
        public string? Code { get; set; }
        public string ReferenceId { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
        public string Channel { get; set; } = "Default";
        public bool Verified { get; set; }
        public DateTime? VerifiedAtUtc { get; set; }
    }

    public sealed class PatientProfileOption
    {
        public string ProfileId { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public long RecordId { get; set; }
        public long? PatientRegId { get; set; }
        public long? LabPatientId { get; set; }
        public long? LabPatRegId { get; set; }
        public int UnitId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? MobileNo { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public long? AgeYear { get; set; }
        public long? AgeMonth { get; set; }
        public long? AgeDay { get; set; }
        public string? Address { get; set; }
        public DateTime? LastActivityAtUtc { get; set; }
        public bool IsDefault { get; set; }
        public long? PrefixId { get; set; }
        public long? GenderId { get; set; }
    }
}
