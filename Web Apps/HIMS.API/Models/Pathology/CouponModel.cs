namespace HIMS.API.Models.Pathology
{
    public class CouponModel
    {
        public long BillNo { get; set; }
        public long OPIPID { get; set; }
    }

    public class ChargesServiceDetUpdateModel
    {
        public long ChargesDetId { get; set; }
        public long OPIPId { get; set; }
        public long BillNo { get; set; }
        public decimal? Price { get; set; }
        public int SpecailityId { get; set; }
        public double? CoupanDiscPer { get; set; }
        public decimal? CoupanDiscAmt { get; set; }
    }
}
