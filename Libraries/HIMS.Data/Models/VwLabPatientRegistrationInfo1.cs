using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class VwLabPatientRegistrationInfo1
    {
        public long LabPatientId { get; set; }
        public long? LabPatRegId { get; set; }
        public string? LabRequestNo { get; set; }
        public string? RegNo { get; set; }
        public string? RegDate { get; set; }
        public string? RegTime { get; set; }
        public string? PatientName { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? AgeYear { get; set; }
        public string? AgeMonth { get; set; }
        public string? AgeDay { get; set; }
        public string? MobileNo { get; set; }
        public string Address { get; set; } = null!;
        public string? DateofBirth { get; set; }
        public string? GenderName { get; set; }
        public string? HospitalName { get; set; }
        public string? DepartmentName { get; set; }
        public string? CompanyName { get; set; }
    }
}
