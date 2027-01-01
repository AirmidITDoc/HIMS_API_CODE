using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TOtBillingDoctorInfo
    {
        public long OtbillDetDetId { get; set; }
        public long Opipid { get; set; }
        public byte Opiptype { get; set; }
        public long OtbillingDetId { get; set; }
        public long OtbillingId { get; set; }
        public long SurgeryId { get; set; }
        public long? ServiceId { get; set; }
        public long DoctorId { get; set; }
        public decimal? NetAmount { get; set; }
        public double? DoctorPercentage { get; set; }
        public decimal? DoctorShareAmt { get; set; }
        public bool? IsPrimary { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
