using FluentValidation;
using HIMS.API.Models.Inventory;
using HIMS.API.Validator;
using System.Text.RegularExpressions;

namespace HIMS.API.Models.OutPatient
{
    public class RegistrationModel
    {
        public DateTime? RegDate { get; set; }
        public string? RegTime { get; set; }
        public long? PrefixId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public long? PinNo { get; set; }
        public DateTime? DateofBirth { get; set; }
        public string? Age { get; set; }
        public long? GenderId { get; set; }
        public string? PhoneNo { get; set; }
        public string? MobileNo { get; set; }
        public long? AddedBy { get; set; }
        public string? AgeYear { get; set; }
        public string? AgeMonth { get; set; }
        public string? AgeDay { get; set; }
        public long? CountryId { get; set; }
        public long? StateId { get; set; }
        public long? CityId { get; set; }
        public long? MaritalStatusId { get; set; }
        public bool? IsCharity { get; set; }
        public long? ReligionId { get; set; }
        public long? AreaId { get; set; }
        public bool? IsSeniorCitizen { get; set; }
        public string? AadharCardNo { get; set; }
        public string? PanCardNo { get; set; }
        public string? Photo { get; set; }
        public string? EmgContactPersonName { get; set; }
        public long? EmgRelationshipId { get; set; }
        public string? EmgMobileNo { get; set; }
        public string? EmgLandlineNo { get; set; }
        public string? EngAddress { get; set; }
        public string? EmgAadharCardNo { get; set; }
        public string? EmgDrivingLicenceNo { get; set; }
        public string? MedTourismPassportNo { get; set; }
        public DateTime? MedTourismVisaIssueDate { get; set; }
        public DateTime? MedTourismVisaValidityDate { get; set; }
        public string? MedTourismNationalityId { get; set; }
        public long? MedTourismCitizenship { get; set; }
        public string? MedTourismPortOfEntry { get; set; }
        public DateTime? MedTourismDateOfEntry { get; set; }
        public string? MedTourismResidentialAddress { get; set; }
        public string? MedTourismOfficeWorkAddress { get; set; }
        public string? EmailId { get; set; }
        public long? MembershipId { get; set; }
        public long? AbhaTranId { get; set; }
        public bool? IsMember { get; set; }
        public long RegId { get; set; }
        public long? DistrictId { get; set; }
        public List<TPatientAbhaInformationModel>? TPatientAbhaInformations { get; set; }

    }

    public class RegistrationModelValidator : CommonDynamicValidator<RegistrationModel> //AbstractValidator<RegistrationModel>
    {
        public RegistrationModelValidator()
        {
            //RuleFor(x => x.PrefixId).NotNull().NotEmpty().WithMessage("Prefix is required");
            //RuleFor(x => x.FirstName).NotNull().NotEmpty().WithMessage("FirstName is required");
            ////RuleFor(x => x.LastName).NotNull().NotEmpty().WithMessage("LastName is required");
            //RuleFor(x => x.GenderId).NotNull().NotEmpty().WithMessage("Gender is required");
            //RuleFor(x => x.CityId).NotNull().NotEmpty().WithMessage("City is required");
            //RuleFor(x => x.StateId).NotNull().NotEmpty().WithMessage("State is required");
            //RuleFor(x => x.CountryId).NotNull().NotEmpty().WithMessage("Country is required");
            //RuleFor(x => x.RegDate).NotNull().NotEmpty().WithMessage("RegDate is required");
            //RuleFor(x => x.RegTime).NotNull().NotEmpty().WithMessage("RegTime is required");
            //RuleFor(x => x.DateofBirth).NotNull().NotEmpty().WithMessage("DateofBirth is required");
            RuleFor(x => x.Age).Must(x => Regex.IsMatch(x, @"^[0-9]+$")).When(x => !string.IsNullOrWhiteSpace(x.Age)).WithMessage("Age must contain numbers only");
            RuleFor(x => x.PhoneNo).Must(x => Regex.IsMatch(x, @"^[0-9]+$")).When(x => !string.IsNullOrWhiteSpace(x.PhoneNo)).WithMessage("PhoneNo must contain numbers only");
            RuleFor(x => x.MobileNo).Matches(@"^[0-9]{10}$").When(x => !string.IsNullOrWhiteSpace(x.MobileNo)).WithMessage("MobileNo must contain exactly 10 digits");
            RuleFor(x => x.AgeYear).Must(x => Regex.IsMatch(x, @"^[0-9]+$")).When(x => !string.IsNullOrWhiteSpace(x.AgeYear)).WithMessage("AgeYear must contain numbers only");
            RuleFor(x => x.AgeMonth).Must(x => Regex.IsMatch(x, @"^[0-9]+$")).When(x => !string.IsNullOrWhiteSpace(x.AgeMonth)).WithMessage("AgeMonth must contain numbers only");
            RuleFor(x => x.AgeDay).Must(x => Regex.IsMatch(x, @"^[0-9]+$")).When(x => !string.IsNullOrWhiteSpace(x.AgeDay)).WithMessage("AgeDay must contain numbers only");
            RuleFor(x => x.EmgMobileNo).Matches(@"^[0-9]{10}$").When(x => !string.IsNullOrWhiteSpace(x.EmgMobileNo)).WithMessage("EmgMobileNo must contain exactly 10 digits");
            RuleFor(x => x.EmgLandlineNo).Must(x => Regex.IsMatch(x, @"^[0-9]+$")).When(x => !string.IsNullOrWhiteSpace(x.EmgLandlineNo)).WithMessage("EmgLandlineNo must contain numbers only");
        }
    }

    public class TPatientAbhaInformationModel
    {
        public long AbhaTranId { get; set; }      // Required for Update, ignore for Insert
        public long RegId { get; set; }
        public string AbhaNumber { get; set; }
        public string AbhaFullName { get; set; } = string.Empty;
        public string AbhaAddress { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime YearOfBirth { get; set; }
        public bool Verified { get; set; }
        public bool IsActive { get; set; }
        public DateTime? VerifiedDateTime { get; set; }
        public long CreatedBy { get; set; }
    }
    public class RegistrationModel1
    {
        public DateTime? RegDate { get; set; }
        public string? RegTime { get; set; }
        public long? PrefixId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public long? PinNo { get; set; }
        public DateTime? DateofBirth { get; set; }
        public string? Age { get; set; }
        public long? GenderId { get; set; }
        public string? PhoneNo { get; set; }
        public string? MobileNo { get; set; }
        public long? AddedBy { get; set; }
        public string? AgeYear { get; set; }
        public string? AgeMonth { get; set; }
        public string? AgeDay { get; set; }
        public long? CountryId { get; set; }
        public long? StateId { get; set; }
        public long? CityId { get; set; }
        public long? MaritalStatusId { get; set; }
        public bool? IsCharity { get; set; }
        public long? ReligionId { get; set; }
        public long? AreaId { get; set; }
        public bool? IsSeniorCitizen { get; set; }
        public string? AadharCardNo { get; set; }
        public string? PanCardNo { get; set; }
        public string? Photo { get; set; }
        public string? EmgContactPersonName { get; set; }
        public long? EmgRelationshipId { get; set; }
        public string? EmgMobileNo { get; set; }
        public string? EmgLandlineNo { get; set; }
        public string? EngAddress { get; set; }
        public string? EmgAadharCardNo { get; set; }
        public string? EmgDrivingLicenceNo { get; set; }
        public string? MedTourismPassportNo { get; set; }
        public DateTime? MedTourismVisaIssueDate { get; set; }
        public DateTime? MedTourismVisaValidityDate { get; set; }
        public string? MedTourismNationalityId { get; set; }
        public long? MedTourismCitizenship { get; set; }
        public string? MedTourismPortOfEntry { get; set; }
        public DateTime? MedTourismDateOfEntry { get; set; }
        public string? MedTourismResidentialAddress { get; set; }
        public string? MedTourismOfficeWorkAddress { get; set; }
        public long RegId { get; set; }
        public string? RegNo { get; set; }
        public string? EmailId { get; set; }
        public long? AbhaTranId { get; set; }
        public long? DistrictId { get; set; }
        public string? GenderName { get; set; } 
        public List<TPatientAbhaInformationModel>? TPatientAbhaInformations { get; set; }

    }
    public class RegistrationUpdate
    {
        public long RegId { get; set; }
        public string? AadharCardNo { get; set; }
        public string? MobileNo { get; set; }
        public string? EmailId { get; set; }

        public List<TPatientAbhaInformationModel>? TPatientAbhaInformations { get; set; }

    }
}
