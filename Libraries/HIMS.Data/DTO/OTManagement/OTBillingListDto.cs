using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Data.DTO.OTManagement
{
    public class OTBillingListDto
    {
        public long OPIPID { get; set; }
        public string PatientName { get; set; }
        public string RegNo { get; set; }
        public DateTime OTBillDate { get; set; }  
        public string OTBillNo { get; set; }
        public decimal SurgeryAmount { get; set; }
        public decimal? DiscPerc { get; set; }
        public decimal? DiscAmount { get; set; }
        public decimal? EmgAmount { get; set; }
        public decimal? HighRiskAmount { get; set; }
        public decimal SurgeryTotalAmount { get; set; }
        public long? SurgeonId { get; set; }
        public long? AnathesiaId { get; set; }
        public string SurgeonName { get; set; }
        public string AnathesiaDoctorName { get; set; }
        public long OTBillingDetId { get; set; }
        public long OTBillingId { get; set; }
        public long ServiceId { get; set; }
        public string ServiceName { get; set; }
        public decimal DetSurgeryAmount { get; set; }
        public double? Percentage { get; set; }
        public decimal? Amount { get; set; }
        public double? DiscPer { get; set; }
        public decimal? DetDiscAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public long? DoctorId { get; set; }
        public string ServiceDoctorName { get; set; }
        public int? SequenceNo { get; set; }
        public long? ChargeId { get; set; }
        public decimal? DetEmgAmount { get; set; }
        public decimal? DetHighRiskAmount { get; set; }
        public string? SurgeryName { get; set; }
        public long SurgeryId { get; set; }

        public long ServiceDoctorId { get; set; }
        public decimal? TotalAmt { get; set; }

    }

    public class OtBillingDoctorInfoListDto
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
        public bool? IsPrimary { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? SurgeryName { get; set; }
        public string? ServiceName { get; set; }
        public string? DoctorName { get; set; }
        public double? DoctorPercentage { get; set; }
        public decimal? DoctorShareAmt { get; set; }
    }
}
