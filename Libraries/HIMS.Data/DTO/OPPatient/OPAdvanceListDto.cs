namespace HIMS.Data.DTO.OPPatient
{
    public class OPAdvanceListDto
    {
        public long RegID { get; set; }
        public string? RegNo { get; set; }
        public string? PatientName { get; set; }
        public string? TariffName { get; set; }
        public string? HospitalName { get; set; }
        public string? MobileNo { get; set; }
        public string? AgeYear { get; set; }

        public long AdvanceDetailID { get; set; }
        public DateTime? Date { get; set; }
        public long? AdvanceId { get; set; }
        public string? AdvanceNo { get; set; }
        public long? OpdIpdId { get; set; }
        public byte? OpdIpdType { get; set; }
        public decimal? AdvanceAmount { get; set; }
        public decimal? UsedAmount { get; set; }
        public decimal? BalanceAmount { get; set; }
        public decimal? RefundAmount { get; set; }
        public long? AddedBy { get; set; }
        public bool? IsCancelled { get; set; }
        public string? Reason { get; set; }

        public long PaymentId { get; set; }
        public string? ReceiptNo { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DateTime? PaymentTime { get; set; }
        public decimal? CashPayAmount { get; set; }
        public decimal? ChequePayAmount { get; set; }
        public string? ChequeNo { get; set; }
        public string? BankName { get; set; }
        public DateTime? ChequeDate { get; set; }
        public decimal? CardPayAmount { get; set; }
        public string? CardNo { get; set; }
        public string? CardBankName { get; set; }
        public DateTime? CardDate { get; set; }
        public decimal? NEFTPayAmount { get; set; }
        public decimal? PayTMAmount { get; set; }
        public long? TransactionType { get; set; }

        public string? UserName { get; set; }
        public string? DoctorName { get; set; }
        public string? RefDoctorName { get; set; }
    }
}