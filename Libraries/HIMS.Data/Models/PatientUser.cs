namespace HIMS.Data.Models
{
    public partial class PatientUser
    {
        public long PatientUserId { get; set; }
        public long? PatientRegId { get; set; }
        public long? LabPatientId { get; set; }
        public int UnitId { get; set; }
        public long? PrefixId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public long? GenderId { get; set; }
        public DateTime DateofBirth { get; set; }
        public long? AgeY { get; set; }
        public long? AgeM { get; set; }
        public long? AgeD { get; set; }
        public string MobileNo { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? OtpDetailsJson { get; set; }
        public string? AuthorisedToken { get; set; }
        public DateTime? TokenExpiresAtUtc { get; set; }
        public DateTime? LastLoginAtUtc { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? ModifiedAtUtc { get; set; }
    }
}
