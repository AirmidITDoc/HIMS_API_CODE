using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Data.DTO.Pathology
{
    public class CouponPatientListDto
    {
        public long BillNo { get; set; }
        public string? PatientName { get; set; }
        public long? RegNo { get; set; }
        public long? AgeYear { get; set; }
        public byte? OpdIpdType { get; set; }
        public long? OpdIpdId { get; set; }
        public DateTime? BillDate { get; set; }
        public string? PrintBillNo { get; set; }
        public string? PbillNo { get; set; }
        public string? ServiceName { get; set; }
        public string? CouponSummary { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool? IsCoupon { get; set; }
    }
    public class CouponDetailListDto
    {
        public long ChargesId { get; set; }
        public long? OpdIpdId { get; set; }
        public long? ServiceId { get; set; }
        public double? Qty { get; set; }
        public string? ServiceName { get; set; }

    }
    public class CouponServiceDetailListDto
    {
        public long ChargesDetId { get; set; }
        public long? ChargeId { get; set; }
        public long? PatientId { get; set; }
        public int? ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public int? Qty { get; set; }
        public long? VisitId { get; set; }
        public long? AvailedPatientId { get; set; }
        public long? DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public string? PatientCouponNo { get; set; }
        public string? ServiceCouponNo { get; set; }
        public string? Status { get; set; }
        public long? StatusId { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public decimal? Price { get; set; }
        public double? CoupanDiscPer { get; set; }
        public decimal? CoupanDiscAmt { get; set; }
    }
}
