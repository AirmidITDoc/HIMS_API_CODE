using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class MCouponTemplateDetail
    {
        public long CouponTemplateId { get; set; }
        public string PackageType { get; set; } = null!;
        public string CouponName { get; set; } = null!;
        public string CouponDescription { get; set; } = null!;
        public int CouponDays { get; set; }
        public long GroupId { get; set; }
        public long? SubGroupId { get; set; }
        public long? ServiceId { get; set; }
        public double? DiscPer { get; set; }
        public decimal? DiscAmount { get; set; }
        public int Qty { get; set; }
        public decimal? Price { get; set; }
        public int? CouponEncounterCount { get; set; }
        public decimal? CouponPrice { get; set; }
        public long? CouponServiceId { get; set; }
        public long? TariffId { get; set; }
        public long? ClassId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
