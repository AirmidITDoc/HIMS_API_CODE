using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TChargesServiceDetDet
    {
        public long ChargesDetId { get; set; }
        public long ChargeId { get; set; }
        public long Opipid { get; set; }
        public long BillNo { get; set; }
        public int ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public int Qty { get; set; }
        public decimal? Price { get; set; }
        public long? VisitId { get; set; }
        public long? SpecailityId { get; set; }
        public double? CoupanDiscPer { get; set; }
        public decimal? CoupanDiscAmt { get; set; }
        public long? AvailedPatientId { get; set; }
        public long? AvailedBillId { get; set; }
        public long? DoctorId { get; set; }
        public int SeqNo { get; set; }
        public string PatientCouponNo { get; set; } = null!;
        public string ServiceCouponNo { get; set; } = null!;
        public string Status { get; set; } = null!;
        public long StatusId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
