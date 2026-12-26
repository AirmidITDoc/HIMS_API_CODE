using System;

namespace HIMS.Data.DTO.Pathology
{
    public class PatientEstimateListDto
    {
        public long EstimateId { get; set; }
        public long? UnitId { get; set; }
        public string? EstimateNo { get; set; }
        public long? PatientId { get; set; }
        public string? PatientName { get; set; }
        public string? PrefixName { get; set; }
        public string? GenderName { get; set; }
        public long? PrefixId { get; set; }
        public long? GenderId { get; set; }
        public string? MobileNo { get; set; }
        public string? EmailId { get; set; }
        public string? CityId { get; set; }
        public long? DoctorId { get; set; }
        public long? CompanyId { get; set; }
        public string? Comments { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? DiscAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public int? CreatedBy { get; set; }
        public string? CreatedByUserName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long? AgeYear { get; set; }
        public string? CityName { get; set; }
        public string? DoctorName { get; set; }
        public string? HospitalName { get; set; }
        public string? CompanyName { get; set; }
        public long? IsConverted { get; set; }
        public long? IsCancelled { get; set; }
        public long? IsCancelledBy { get; set; }
        public string? CancelledByUserName { get; set; }
        public DateTime? IsCancelledDate { get; set; }
        public string? CancelledReason { get; set; }
    }
}