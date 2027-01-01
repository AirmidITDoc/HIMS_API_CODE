namespace HIMS.API.Models.Masters
{
    public class CouponTemplateModel
    {
        public long CouponTemplateId { get; set; }
        public string CouponName { get; set; } = null!;
        public string CouponDescription { get; set; } = null!;
        public int CouponDays { get; set; }
        public long GroupId { get; set; }
        public long? SubGroupId { get; set; }
        public long? ServiceId { get; set; }
        public string PackageType { get; set; } = null!;
        public double? DiscPer { get; set; }
        public decimal? DiscAmount { get; set; }
        public int Qty { get; set; }
        public decimal? Price { get; set; }
        public int? CouponEncounterCount { get; set; }
        public decimal? CouponPrice { get; set; }
        public long? CouponServiceId { get; set; }
        public long? TariffId { get; set; }
        public long? ClassId { get; set; }
    }
}
