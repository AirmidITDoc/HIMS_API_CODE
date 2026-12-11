namespace HIMS.API.Models.OTManagement
{
    public class OTBillingDetailsModel
    {
        public long OtbillingDetId { get; set; }
        public long OtbillingId { get; set; }
        public long SurgeryId { get; set; }
        public long ServiceId { get; set; }
        public decimal SurgeryAmount { get; set; }
        public double? Percentage { get; set; }
        public decimal? Amount { get; set; }
        public double? DiscPer { get; set; }
        public decimal? DiscAmount { get; set; }
        public decimal? EmgAmount { get; set; }
        public decimal? HighRiskAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public int? SequenceNo { get; set; }
        public long? DoctorId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}