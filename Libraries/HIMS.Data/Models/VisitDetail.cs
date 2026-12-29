using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class VisitDetail
    {
        public long VisitId { get; set; }
        public long? RegId { get; set; }
        public DateTime? VisitDate { get; set; }
        public DateTime? VisitTime { get; set; }
        public long? UnitId { get; set; }
        public long? PatientTypeId { get; set; }
        public long? ConsultantDocId { get; set; }
        public long? RefDocId { get; set; }
        public string? Opdno { get; set; }
        public long? TariffId { get; set; }
        public long? CompanyId { get; set; }
        public long? ClassId { get; set; }
        public long? DepartmentId { get; set; }
        public long? PatientOldNew { get; set; }
        public long? FirstFollowupVisit { get; set; }
        public long? AppPurposeId { get; set; }
        public DateTime? FollowupDate { get; set; }
        public bool? IsMark { get; set; }
        public string? Comments { get; set; }
        public long? PhoneAppId { get; set; }
        public long? CrossConsultantDrId { get; set; }
        public bool? IsConvertRequestForIp { get; set; }
        public bool? IsXray { get; set; }
        public byte? CrossConsulFlag { get; set; }
        public string? Height { get; set; }
        public string? Pweight { get; set; }
        public string? Bmi { get; set; }
        public string? Bsl { get; set; }
        public string? SpO2 { get; set; }
        public string? Temp { get; set; }
        public string? Pulse { get; set; }
        public string? Bp { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public DateTime? ConStartTime { get; set; }
        public DateTime? ConEndTime { get; set; }
        public long? CampId { get; set; }
        public long? IsCancelledBy { get; set; }
        public bool? IsCancelled { get; set; }
        public DateTime? IsCancelledDate { get; set; }
        public long? AddedBy { get; set; }
        public long? UpdatedBy { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long? GovtCompanyId { get; set; }
        public decimal? GovtApprovedAmt { get; set; }
        public string? GovtRefNo { get; set; }
        public long? CompanyApprovedId { get; set; }
        public decimal? CompanyApprovedAmt { get; set; }
        public string? CompRefNo { get; set; }
        public string? FollowUpReason { get; set; }
        public string? FollowUpDescription { get; set; }
        public long? FollowUpDepartmentId { get; set; }
        public long? FollowUpDoctorId { get; set; }
        public long? SlotId { get; set; }
        public string? ExternalReferDoctor { get; set; }
    }
}
