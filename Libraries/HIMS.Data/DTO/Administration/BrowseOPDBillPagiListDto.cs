using System;

namespace HIMS.Data.DTO.Administration
{
    public class BrowseOPDBillPagiListDto
    {
        public DateTime BillDate { get; set; }
        public string? PBillNo { get; set; }
        public string? BillTime { get; set; }
        public string? RegNo { get; set; }
        public string? PatientName { get; set; }
        public string? PatientAge { get; set; }
        public string? MobileNo { get; set; }
        public DateTime VisitDate { get; set; }
        public string? DoctorName { get; set; }
        public string? RefDoctorName { get; set; }
        public string? HospitalName { get; set; }
        public string? TariffName { get; set; }
        public string? CompanyName { get; set; }
        public string? DepartmentName { get; set; }
        public decimal TotalAmt { get; set; }
        public double ConcessionAmt { get; set; }
        public decimal NetPayableAmt { get; set; }
        public long OPDIPDID { get; set; }
        public bool? IsCancelled { get; set; }
        public byte OPD_IPD_Type { get; set; }
        public decimal PaidAmt { get; set; }
        public decimal BalanceAmt { get; set; }
        public decimal CashPay { get; set; }
        public decimal ChequePay { get; set; }
        public decimal CardPay { get; set; }
        public decimal AdvUsedPay { get; set; }
        public decimal OnlinePay { get; set; }
        public int PayCount { get; set; }
        public decimal RefundAmount { get; set; }
        public int RefundCount { get; set; }
        public string? CashCounterName { get; set; }
        public long BillNo { get; set; }
        public long CompanyId { get; set; }
        public long PaymentId { get; set; }
        public string? Opdno { get; set; }
        public string? PatientType { get; set; }
        public string? AadharCardNo { get; set; }
        public string? EmailId { get; set; }
        public decimal? GovtApprovedAmt { get; set; }
        public decimal? CompanyApprovedAmt { get; set; }
        public string? GovtCompanyName { get; set; }
        public string? CompanyApprovedName { get; set; }
        public long? GovtCompanyId { get; set; }
        public string? GovtRefNo { get; set; }
        public long? CompanyApprovedId { get; set; }
        public string? CompRefNo { get; set; }
        public long? RegId { get; set; }
    }
}