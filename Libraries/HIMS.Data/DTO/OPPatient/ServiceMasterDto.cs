using HIMS.Data.Models;

namespace HIMS.Data.DTO.OPPatient
{
    //public partial class ServiceMasterList
    //{
    //    public decimal? ClassRate { get; set; }
    //    public long? TariffId { get; set; }
    //    public long? ClassId { get; set; }
    //}

    public class ServiceMasterDTO : ServiceMaster
    {
        public long ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public decimal ClassRate { get; set; }
        public decimal Price { get; set; }
        public long TariffId { get; set; }
        public long ClassId { get; set; }
        public string? CompanyCode { get; set; }
        public string? CompanyServicePrint { get; set; }
        public bool? IsInclusionOrExclusion { get; set; }
        public bool? IsOtherService { get; set; }
        public bool? IsAllowZeroPrice { get; set; }
        public string? TestInformationTemplate { get; set; }
        public string? ConsentDetail { get; set; }
        public string FormattedText { get { return this.ServiceName + " | Price : " + this.Price.ToString("F2"); } }
        public DateTime? EndDate { get; set; }
        public long? OfferDiscOnService { get; set; }
        public bool? IsCoupon { get; set; }
        public  long? QtyLimit { get; set; }

    }
    public class UserCashCounterMasterDTO
    {
        public long CashCounterId { get; set; }
        public string? CashCounterName { get; set; }
        public bool IsDefault { get; set; }
        public string? CashCounterType { get; set; }
        public string? BillNo { get; set; }

    }
    public class CashCounterDTO
    {
        public long CashCounterId { get; set; }
        public string? CashCounterName { get; set; }
        public string? CashCounterType { get; set; }

    }
}
