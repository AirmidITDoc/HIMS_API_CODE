namespace HIMS.Data.DTO.OPPatient
{
    public class BillingServiceDto
    {
        public long ServiceId { get; set; }
        public long? GroupId { get; set; }
        public string? GroupName { get; set; }
        public string? ServiceShortDesc { get; set; }
        public string? ServiceName { get; set; }
        public double? Price { get; set; }
        public bool? IsEditable { get; set; }
        public bool? CreditedtoDoctor { get; set; }
        public long? IsPathology { get; set; }
        public long? IsRadiology { get; set; }
        public bool? IsActive { get; set; }
        public long? PrintOrder { get; set; }
        public long? TariffId { get; set; }
        public string? TariffName { get; set; }
        public long? IsPackage { get; set; }
        public bool? IsEmergency { get; set; }
        public decimal? EmgAmt { get; set; }
        public double? EmgPer { get; set; }
        public long? DoctorId { get; set; }
        public bool? IsDocEditable { get; set; }
        public bool? IsServiceTaxApplicable { get; set; }
        public int? IsApplicableFor { get; set; }
        public long? SubGroupid { get; set; }
        public DateTime? EmgStartTime { get; set; }
        public DateTime? EmgEndTime { get; set; }
        public bool? IsPathOutSource { get; set; }
        public bool? IsRadOutSource { get; set; }
        public bool? IsDiscount { get; set; }
        public bool? IsProcedure { get; set; }
        public long? PackageTotalDays { get; set; }
        public long? PackageIcudays { get; set; }
        public decimal? PackageMedicineAmount { get; set; }
        public decimal? PackageConsumableAmount { get; set; }
        public bool? IsOtherService { get; set; }
        public bool? IsAllowZeroPrice { get; set; }
        public DateTime? EndDate { get; set; }
        public long? OfferDiscOnService { get; set; }
        public string? PackageType { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string? ServiceCode { get; set; }
        public long PackageExpDays { get; set; }

    }

    public class BillingServiceListDto
    {
        public long ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public decimal? Price { get; set; }
        public long? IsPathology { get; set; }
        public long? IsRadiology { get; set; }
        public long? TariffId { get; set; }
    }


    public class BillingServiceDtoList
    {
        public long ServiceId { get; set; }
        public long? GroupId { get; set; }
        public string? ServiceShortDesc { get; set; }
        public string? ServiceName { get; set; }
        public decimal? Price { get; set; }
        public bool? IsEditable { get; set; }
        public bool? CreditedtoDoctor { get; set; }
        public long? IsPathology { get; set; }
        public long? IsRadiology { get; set; }
        public long? TariffId { get; set; }
        public bool? IsActive { get; set; }
        public long? PrintOrder { get; set; }
        public long? IsPackage { get; set; }
        public long? DoctorId { get; set; }
        public bool? IsDocEditable { get; set; }
       


    }
    public class BillingServiceNewDto
    {
        public List<BillingServiceNew> Data { get; set; }
        public List<BillingServiceColumns> Columns { get; set; }
        public int TariffId { get; set; }
    }

    public class BillingServiceNew
    {
        public int ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public List<BillingServiceColumnValue> ColumnValues { get; set; }
    }
    public class BillingServiceColumns
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
    }
    public class BillingServiceColumnValue
    {
        public int ClassId { get; set; }
        public int ClassValue { get; set; }
    }
    public class PathologyServiceComboDto
    {
        public long ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public string? Status { get; set; }

    }
    public class RadiologyServiceComboDto
    {
        public long ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public string? Status { get; set; }

    }
    public class BillingServiceNewListDto
    {
        public List<BillingServiceList> Data { get; set; }
        public List<BillingServiceColumns> Columns { get; set; }
        public int TariffId { get; set; }
    }

    public class BillingServiceList
    {
        public int TotalCount { get; set; }
        public int ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public List<BillingServiceColumnValue> ColumnValues { get; set; }
    }


    public class CouponTemplateDetailsDto
    {
        public long ServiceId { get; set; }
        public long CouponTemplateId { get; set; }
        public string PackageType { get; set; }
        public string CouponDescription { get; set; }
        public int CouponDays { get; set; }
        public long GroupId { get; set; }
        public string GroupName { get; set; }
        public long SubGroupId { get; set; }
        public string SubGroupName { get; set; }
        public string ServiceName { get; set; }
        public double? DiscPer { get; set; }
        public decimal? DiscAmount { get; set; }
        public int Qty { get; set; }
        public decimal? Price { get; set; }
        public int CouponEncounterCount { get; set; }
        public decimal? CouponPrice { get; set; }
        public long? TariffId { get; set; }
        public long? ClassId { get; set; }
        public long? CouponServiceId { get; set; }
    }

    public class ServicePackageDto
    {
        public long ServiceId { get; set; }
        public long GroupId { get; set; }
        public string GroupName { get; set; }
        public long SubGroupId { get; set; }
        public string SubGroupName { get; set; }
        public string ServiceShortDesc { get; set; }
        public string ServiceName { get; set; }
        public long? IsPackage { get; set; }
        public string PackageType { get; set; }
        public string CouponName { get; set; } = null!;
        public string CouponDescription { get; set; } = null!;
        public int CouponDays { get; set; }
        public int? CouponEncounterCount { get; set; }
        public long CouponTemplateId { get; set; }
        public long PackageId { get; set; }
        public long? PackageTotalDays { get; set; }
        public long? PackageIcudays { get; set; }
        public decimal? PackageMedicineAmount { get; set; }
        public decimal? PackageConsumableAmount { get; set; }
        public int? PackageExpDays { get; set; }
    }
}
