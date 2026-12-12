using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TOtBilling
    {
        public TOtBilling()
        {
            TOtBillingDetails = new HashSet<TOtBillingDetail>();
        }

        public long OtbillingId { get; set; }
        public long Opipid { get; set; }
        public byte Opiptype { get; set; }
        public DateTime OtbillDate { get; set; }
        public DateTime OtbillTime { get; set; }
        public long OtbookingId { get; set; }
        public decimal SurgeryAmount { get; set; }
        public decimal? DiscPerc { get; set; }
        public decimal? DiscAmount { get; set; }
        public decimal? EmgAmount { get; set; }
        public decimal? HighRiskAmount { get; set; }
        public decimal SurgeryTotalAmount { get; set; }
        public long? SurgeonId { get; set; }
        public long? AnathesiaId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long? ChargeId { get; set; }

        public virtual ICollection<TOtBillingDetail> TOtBillingDetails { get; set; }
    }
}
