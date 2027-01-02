using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace HIMS.Data.Models
{
    public partial class HIMSDbContext : DbContext
    {
        //public HIMSDbContext()
        //{
        //}

        //public HIMSDbContext(DbContextOptions<HIMSDbContext> options)
        //    : base(options)
        //{
        //}

        public virtual DbSet<AddCharge> AddCharges { get; set; } = null!;
        public virtual DbSet<Admission> Admissions { get; set; } = null!;
        public virtual DbSet<AdmittedPatientBalanceAmount> AdmittedPatientBalanceAmounts { get; set; } = null!;
        public virtual DbSet<AdvRefundDetail> AdvRefundDetails { get; set; } = null!;
        public virtual DbSet<AdvanceDetail> AdvanceDetails { get; set; } = null!;
        public virtual DbSet<AdvanceHeader> AdvanceHeaders { get; set; } = null!;
        public virtual DbSet<AllOutStanding> AllOutStandings { get; set; } = null!;
        public virtual DbSet<AllOutStandingPatientWise> AllOutStandingPatientWises { get; set; } = null!;
        public virtual DbSet<AllOutStandingPatientWiseLedger> AllOutStandingPatientWiseLedgers { get; set; } = null!;
        public virtual DbSet<AppSetting> AppSettings { get; set; } = null!;
        public virtual DbSet<AuditLog> AuditLogs { get; set; } = null!;
        public virtual DbSet<AuditLog1> AuditLogs1 { get; set; } = null!;
        public virtual DbSet<BarcodeConfigMaster> BarcodeConfigMasters { get; set; } = null!;
        public virtual DbSet<BarcodeConfigMasterHtmlCode> BarcodeConfigMasterHtmlCodes { get; set; } = null!;
        public virtual DbSet<Bedmaster> Bedmasters { get; set; } = null!;
        public virtual DbSet<Bill> Bills { get; set; } = null!;
        public virtual DbSet<BillDetail> BillDetails { get; set; } = null!;
        public virtual DbSet<CasePaper> CasePapers { get; set; } = null!;
        public virtual DbSet<CashCounter> CashCounters { get; set; } = null!;
        public virtual DbSet<ClassMaster> ClassMasters { get; set; } = null!;
        public virtual DbSet<ClinicalQuesDetail> ClinicalQuesDetails { get; set; } = null!;
        public virtual DbSet<ClinicalQuesHeader> ClinicalQuesHeaders { get; set; } = null!;
        public virtual DbSet<CompanyMaster> CompanyMasters { get; set; } = null!;
        public virtual DbSet<CompanyTypeMaster> CompanyTypeMasters { get; set; } = null!;
        public virtual DbSet<ConfigSetting> ConfigSettings { get; set; } = null!;
        public virtual DbSet<DatabaseTableChangeLog> DatabaseTableChangeLogs { get; set; } = null!;
        public virtual DbSet<DbGenderMaster> DbGenderMasters { get; set; } = null!;
        public virtual DbSet<DbPrefixMaster> DbPrefixMasters { get; set; } = null!;
        public virtual DbSet<DbPurposeMaster> DbPurposeMasters { get; set; } = null!;
        public virtual DbSet<Discharge> Discharges { get; set; } = null!;
        public virtual DbSet<DischargeSummary> DischargeSummaries { get; set; } = null!;
        public virtual DbSet<DischargeTypeMaster> DischargeTypeMasters { get; set; } = null!;
        public virtual DbSet<DoctorMaster> DoctorMasters { get; set; } = null!;
        public virtual DbSet<DoctorName> DoctorNames { get; set; } = null!;
        public virtual DbSet<DoctorShare> DoctorShares { get; set; } = null!;
        public virtual DbSet<DoctorTypeMaster> DoctorTypeMasters { get; set; } = null!;
        public virtual DbSet<DocumentAiCandidate> DocumentAiCandidates { get; set; } = null!;
        public virtual DbSet<DocumentAiChunk> DocumentAiChunks { get; set; } = null!;
        public virtual DbSet<DocumentAiJob> DocumentAiJobs { get; set; } = null!;
        public virtual DbSet<DocumentAiPageResult> DocumentAiPageResults { get; set; } = null!;
        public virtual DbSet<DocumentAiWorkerHeartbeat> DocumentAiWorkerHeartbeats { get; set; } = null!;
        public virtual DbSet<DocumentAuditLog> DocumentAuditLogs { get; set; } = null!;
        public virtual DbSet<DocumentCategory> DocumentCategories { get; set; } = null!;
        public virtual DbSet<DocumentFile> DocumentFiles { get; set; } = null!;
        public virtual DbSet<DocumentMetadataDefinition> DocumentMetadataDefinitions { get; set; } = null!;
        public virtual DbSet<DocumentMetadataValue> DocumentMetadataValues { get; set; } = null!;
        public virtual DbSet<DocumentProcessingBatch> DocumentProcessingBatches { get; set; } = null!;
        public virtual DbSet<DocumentProcessingItem> DocumentProcessingItems { get; set; } = null!;
        public virtual DbSet<DocumentRecentPatient> DocumentRecentPatients { get; set; } = null!;
        public virtual DbSet<DocumentSticker> DocumentStickers { get; set; } = null!;
        public virtual DbSet<DocumentVersion> DocumentVersions { get; set; } = null!;
        public virtual DbSet<DynamicExecuteSchedule> DynamicExecuteSchedules { get; set; } = null!;
        public virtual DbSet<DynamicExecuteScheduleLog> DynamicExecuteScheduleLogs { get; set; } = null!;
        public virtual DbSet<EmailConfiguration> EmailConfigurations { get; set; } = null!;
        public virtual DbSet<EmailTemplateMaster> EmailTemplateMasters { get; set; } = null!;
        public virtual DbSet<EmployeeMaster> EmployeeMasters { get; set; } = null!;
        public virtual DbSet<EmployeeMasterDetail> EmployeeMasterDetails { get; set; } = null!;
        public virtual DbSet<EmployeeUnitMapping> EmployeeUnitMappings { get; set; } = null!;
        public virtual DbSet<FileMaster> FileMasters { get; set; } = null!;
        public virtual DbSet<GeTIpPrescriptionItemDet> GeTIpPrescriptionItemDets { get; set; } = null!;
        public virtual DbSet<GeTTPrescriptionItemDet> GeTTPrescriptionItemDets { get; set; } = null!;
        public virtual DbSet<GeniusBufferresult> GeniusBufferresults { get; set; } = null!;
        public virtual DbSet<GeniusControl> GeniusControls { get; set; } = null!;
        public virtual DbSet<GeniusControlparam> GeniusControlparams { get; set; } = null!;
        public virtual DbSet<GeniusControltype> GeniusControltypes { get; set; } = null!;
        public virtual DbSet<GeniusITable> GeniusITables { get; set; } = null!;
        public virtual DbSet<GeniusMachinemaster> GeniusMachinemasters { get; set; } = null!;
        public virtual DbSet<GeniusMachineparam> GeniusMachineparams { get; set; } = null!;
        public virtual DbSet<GeniusMacid> GeniusMacids { get; set; } = null!;
        public virtual DbSet<GeniusParam> GeniusParams { get; set; } = null!;
        public virtual DbSet<GeniusQcresult> GeniusQcresults { get; set; } = null!;
        public virtual DbSet<GeniusSampledatum> GeniusSampledata { get; set; } = null!;
        public virtual DbSet<GeniusUser> GeniusUsers { get; set; } = null!;
        public virtual DbSet<GetPrescriptionItemDet> GetPrescriptionItemDets { get; set; } = null!;
        public virtual DbSet<GetSalesDraftBillItemDet> GetSalesDraftBillItemDets { get; set; } = null!;
        public virtual DbSet<GroupMaster> GroupMasters { get; set; } = null!;
        public virtual DbSet<HelpdeskPatientComplaint> HelpdeskPatientComplaints { get; set; } = null!;
        public virtual DbSet<HimsLoginChallenge> HimsLoginChallenges { get; set; } = null!;
        public virtual DbSet<HimsLoginConfirmation> HimsLoginConfirmations { get; set; } = null!;
        public virtual DbSet<HimsMobileSession> HimsMobileSessions { get; set; } = null!;
        public virtual DbSet<HmsLog> HmsLogs { get; set; } = null!;
        public virtual DbSet<HospitalMaster> HospitalMasters { get; set; } = null!;
        public virtual DbSet<IndentDetial> IndentDetials { get; set; } = null!;
        public virtual DbSet<InitiateDischarge> InitiateDischarges { get; set; } = null!;
        public virtual DbSet<IpadmBedtransferSmsquery> IpadmBedtransferSmsqueries { get; set; } = null!;
        public virtual DbSet<IpadmRefDoctorSmsquery> IpadmRefDoctorSmsqueries { get; set; } = null!;
        public virtual DbSet<IpadmRefInfo> IpadmRefInfos { get; set; } = null!;
        public virtual DbSet<IpadmSmsquery> IpadmSmsqueries { get; set; } = null!;
        public virtual DbSet<IpadvDet> IpadvDets { get; set; } = null!;
        public virtual DbSet<IpadvRefund> IpadvRefunds { get; set; } = null!;
        public virtual DbSet<IpbedTranferSmsqueryTempleteSm> IpbedTranferSmsqueryTempleteSms { get; set; } = null!;
        public virtual DbSet<IpbedTransferSm> IpbedTransferSms { get; set; } = null!;
        public virtual DbSet<IpcompanyPayment> IpcompanyPayments { get; set; } = null!;
        public virtual DbSet<IpdDrugSchedule> IpdDrugSchedules { get; set; } = null!;
        public virtual DbSet<IpddiscRefDoctorSmsquery> IpddiscRefDoctorSmsqueries { get; set; } = null!;
        public virtual DbSet<IpddischargeSmsquery> IpddischargeSmsqueries { get; set; } = null!;
        public virtual DbSet<IpotbookingSmsquery> IpotbookingSmsqueries { get; set; } = null!;
        public virtual DbSet<IpsmsqueryTempleteSm> IpsmsqueryTempleteSms { get; set; } = null!;
        public virtual DbSet<LCurstkItemWiseBalQty> LCurstkItemWiseBalQties { get; set; } = null!;
        public virtual DbSet<LMaxSupplierNameForItem> LMaxSupplierNameForItems { get; set; } = null!;
        public virtual DbSet<LoadingLog> LoadingLogs { get; set; } = null!;
        public virtual DbSet<LocationMaster> LocationMasters { get; set; } = null!;
        public virtual DbSet<LoginManager> LoginManagers { get; set; } = null!;
        public virtual DbSet<LvwAddCharge> LvwAddCharges { get; set; } = null!;
        public virtual DbSet<LvwAdmPatListForSearch> LvwAdmPatListForSearches { get; set; } = null!;
        public virtual DbSet<LvwAdmPatListForSearchAll> LvwAdmPatListForSearchAlls { get; set; } = null!;
        public virtual DbSet<LvwAdmPatListForSearchRefPhaAdv> LvwAdmPatListForSearchRefPhaAdvs { get; set; } = null!;
        public virtual DbSet<LvwAdmissionList> LvwAdmissionLists { get; set; } = null!;
        public virtual DbSet<LvwAdmissionListWithRegNoForPhar> LvwAdmissionListWithRegNoForPhars { get; set; } = null!;
        public virtual DbSet<LvwBill> LvwBills { get; set; } = null!;
        public virtual DbSet<LvwBillDateWise> LvwBillDateWises { get; set; } = null!;
        public virtual DbSet<LvwBillDiffQuery> LvwBillDiffQueries { get; set; } = null!;
        public virtual DbSet<LvwBillIpd> LvwBillIpds { get; set; } = null!;
        public virtual DbSet<LvwBillPrint> LvwBillPrints { get; set; } = null!;
        public virtual DbSet<LvwBillWiseMediniceTol> LvwBillWiseMediniceTols { get; set; } = null!;
        public virtual DbSet<LvwBrowseBill> LvwBrowseBills { get; set; } = null!;
        public virtual DbSet<LvwBrowseBillsIpd> LvwBrowseBillsIpds { get; set; } = null!;
        public virtual DbSet<LvwBrowsePayment> LvwBrowsePayments { get; set; } = null!;
        public virtual DbSet<LvwBrowsePaymentsIpd> LvwBrowsePaymentsIpds { get; set; } = null!;
        public virtual DbSet<LvwCanteenRequstItemDet> LvwCanteenRequstItemDets { get; set; } = null!;
        public virtual DbSet<LvwChargesAmtAddDoctorWise> LvwChargesAmtAddDoctorWises { get; set; } = null!;
        public virtual DbSet<LvwChargesCompany> LvwChargesCompanies { get; set; } = null!;
        public virtual DbSet<LvwCompanyPatientApprovalInf0> LvwCompanyPatientApprovalInf0s { get; set; } = null!;
        public virtual DbSet<LvwCompanyPayment> LvwCompanyPayments { get; set; } = null!;
        public virtual DbSet<LvwConfigSetting> LvwConfigSettings { get; set; } = null!;
        public virtual DbSet<LvwCurrentAdmBed> LvwCurrentAdmBeds { get; set; } = null!;
        public virtual DbSet<LvwCurrentAdmBedNew> LvwCurrentAdmBedNews { get; set; } = null!;
        public virtual DbSet<LvwCurrentAdmissionList> LvwCurrentAdmissionLists { get; set; } = null!;
        public virtual DbSet<LvwCurrentAdmittedList> LvwCurrentAdmittedLists { get; set; } = null!;
        public virtual DbSet<LvwCurrentBalQtyCheck> LvwCurrentBalQtyChecks { get; set; } = null!;
        public virtual DbSet<LvwDischargedList> LvwDischargedLists { get; set; } = null!;
        public virtual DbSet<LvwDoctorMasterList> LvwDoctorMasterLists { get; set; } = null!;
        public virtual DbSet<LvwEndoscopyNote> LvwEndoscopyNotes { get; set; } = null!;
        public virtual DbSet<LvwGeneralOtdetail> LvwGeneralOtdetails { get; set; } = null!;
        public virtual DbSet<LvwGetIppatientCashAmt> LvwGetIppatientCashAmts { get; set; } = null!;
        public virtual DbSet<LvwGetIpphCashAmt> LvwGetIpphCashAmts { get; set; } = null!;
        public virtual DbSet<LvwIpconcession> LvwIpconcessions { get; set; } = null!;
        public virtual DbSet<LvwIpdrefundAgainstBillList> LvwIpdrefundAgainstBillLists { get; set; } = null!;
        public virtual DbSet<LvwIpmedicalRecordVisitde> LvwIpmedicalRecordVisitdes { get; set; } = null!;
        public virtual DbSet<LvwItemExpList> LvwItemExpLists { get; set; } = null!;
        public virtual DbSet<LvwItemWithoutBatchno> LvwItemWithoutBatchnos { get; set; } = null!;
        public virtual DbSet<LvwListofAdmforAdvanceRefund> LvwListofAdmforAdvanceRefunds { get; set; } = null!;
        public virtual DbSet<LvwMedicalCertificate> LvwMedicalCertificates { get; set; } = null!;
        public virtual DbSet<LvwObst> LvwObsts { get; set; } = null!;
        public virtual DbSet<LvwOpdrefundAgainstBillList> LvwOpdrefundAgainstBillLists { get; set; } = null!;
        public virtual DbSet<LvwOtbookedSmsforDrQuery> LvwOtbookedSmsforDrQueries { get; set; } = null!;
        public virtual DbSet<LvwOtcharge> LvwOtcharges { get; set; } = null!;
        public virtual DbSet<LvwOtdetail> LvwOtdetails { get; set; } = null!;
        public virtual DbSet<LvwOtdetailsDoctorWise> LvwOtdetailsDoctorWises { get; set; } = null!;
        public virtual DbSet<LvwOttableMasterList> LvwOttableMasterLists { get; set; } = null!;
        public virtual DbSet<LvwPath> LvwPaths { get; set; } = null!;
        public virtual DbSet<LvwPathParaFill> LvwPathParaFills { get; set; } = null!;
        public virtual DbSet<LvwPathSubTestFill> LvwPathSubTestFills { get; set; } = null!;
        public virtual DbSet<LvwPatientListAdmission> LvwPatientListAdmissions { get; set; } = null!;
        public virtual DbSet<LvwPayment> LvwPayments { get; set; } = null!;
        public virtual DbSet<LvwPaymentCharity> LvwPaymentCharities { get; set; } = null!;
        public virtual DbSet<LvwPaymentPharmacy> LvwPaymentPharmacies { get; set; } = null!;
        public virtual DbSet<LvwPaymentPharmacyRefund> LvwPaymentPharmacyRefunds { get; set; } = null!;
        public virtual DbSet<LvwPharmacyBill> LvwPharmacyBills { get; set; } = null!;
        public virtual DbSet<LvwPrePostOperativeNote> LvwPrePostOperativeNotes { get; set; } = null!;
        public virtual DbSet<LvwRefundOfBillIpdlist> LvwRefundOfBillIpdlists { get; set; } = null!;
        public virtual DbSet<LvwRefundOfBillOpdlist> LvwRefundOfBillOpdlists { get; set; } = null!;
        public virtual DbSet<LvwRegNoWithPrefix> LvwRegNoWithPrefixes { get; set; } = null!;
        public virtual DbSet<LvwRegistrationList> LvwRegistrationLists { get; set; } = null!;
        public virtual DbSet<LvwRetrieveDischargeSummary> LvwRetrieveDischargeSummaries { get; set; } = null!;
        public virtual DbSet<LvwRetrievePathologyResult> LvwRetrievePathologyResults { get; set; } = null!;
        public virtual DbSet<LvwRetrievePathologyResultIppatientUpdate> LvwRetrievePathologyResultIppatientUpdates { get; set; } = null!;
        public virtual DbSet<LvwRetrievePathologyResultMachineUpload> LvwRetrievePathologyResultMachineUploads { get; set; } = null!;
        public virtual DbSet<LvwRetrievePathologyResultUpdate> LvwRetrievePathologyResultUpdates { get; set; } = null!;
        public virtual DbSet<LvwRtrvPathologyResultIpwithAge> LvwRtrvPathologyResultIpwithAges { get; set; } = null!;
        public virtual DbSet<LvwRtrvPathologyResultIpwithAgeMachineUpload> LvwRtrvPathologyResultIpwithAgeMachineUploads { get; set; } = null!;
        public virtual DbSet<LvwRtrvPathologyResultOpwithAge> LvwRtrvPathologyResultOpwithAges { get; set; } = null!;
        public virtual DbSet<LvwRtrvPathologyResultOpwithAgeMachineUpload> LvwRtrvPathologyResultOpwithAgeMachineUploads { get; set; } = null!;
        public virtual DbSet<LvwSalesBatchNo> LvwSalesBatchNos { get; set; } = null!;
        public virtual DbSet<LvwSalesGstissue> LvwSalesGstissues { get; set; } = null!;
        public virtual DbSet<LvwServiceMasterList> LvwServiceMasterLists { get; set; } = null!;
        public virtual DbSet<LvwServicePriceList> LvwServicePriceLists { get; set; } = null!;
        public virtual DbSet<LvwSonography> LvwSonographies { get; set; } = null!;
        public virtual DbSet<LvwStaffRefSmsquery> LvwStaffRefSmsqueries { get; set; } = null!;
        public virtual DbSet<LvwSubTest> LvwSubTests { get; set; } = null!;
        public virtual DbSet<LvwVisitAppPatientForSmsquery> LvwVisitAppPatientForSmsqueries { get; set; } = null!;
        public virtual DbSet<LvwVisitDetailsForCasePaper> LvwVisitDetailsForCasePapers { get; set; } = null!;
        public virtual DbSet<LvwVisitDetailsList> LvwVisitDetailsLists { get; set; } = null!;
        public virtual DbSet<LvwVisitRefDocForSmsquery> LvwVisitRefDocForSmsqueries { get; set; } = null!;
        public virtual DbSet<LvwWardDetail> LvwWardDetails { get; set; } = null!;
        public virtual DbSet<MAdmissionType> MAdmissionTypes { get; set; } = null!;
        public virtual DbSet<MAllergyMaster> MAllergyMasters { get; set; } = null!;
        public virtual DbSet<MAnaesthesiaTypeMaster> MAnaesthesiaTypeMasters { get; set; } = null!;
        public virtual DbSet<MAppWhatsAppDly> MAppWhatsAppDlies { get; set; } = null!;
        public virtual DbSet<MAreaMaster> MAreaMasters { get; set; } = null!;
        public virtual DbSet<MAssignItemToDrug> MAssignItemToDrugs { get; set; } = null!;
        public virtual DbSet<MAssignItemToStore> MAssignItemToStores { get; set; } = null!;
        public virtual DbSet<MAssignSupplierToStore> MAssignSupplierToStores { get; set; } = null!;
        public virtual DbSet<MAutoServiceList> MAutoServiceLists { get; set; } = null!;
        public virtual DbSet<MBankMaster> MBankMasters { get; set; } = null!;
        public virtual DbSet<MCampMaster> MCampMasters { get; set; } = null!;
        public virtual DbSet<MCanItemMaster> MCanItemMasters { get; set; } = null!;
        public virtual DbSet<MCertificateMaster> MCertificateMasters { get; set; } = null!;
        public virtual DbSet<MCertificateTemplateMaster> MCertificateTemplateMasters { get; set; } = null!;
        public virtual DbSet<MCityMaster> MCityMasters { get; set; } = null!;
        public virtual DbSet<MClassMaster> MClassMasters { get; set; } = null!;
        public virtual DbSet<MCompanyEmployeInfo> MCompanyEmployeInfos { get; set; } = null!;
        public virtual DbSet<MCompanyExecutiveInfo> MCompanyExecutiveInfos { get; set; } = null!;
        public virtual DbSet<MCompanyServiceAssignMaster> MCompanyServiceAssignMasters { get; set; } = null!;
        public virtual DbSet<MCompanyWiseServiceDiscount> MCompanyWiseServiceDiscounts { get; set; } = null!;
        public virtual DbSet<MComplaintMaster> MComplaintMasters { get; set; } = null!;
        public virtual DbSet<MConcessionReasonMaster> MConcessionReasonMasters { get; set; } = null!;
        public virtual DbSet<MConsentMaster> MConsentMasters { get; set; } = null!;
        public virtual DbSet<MConstant> MConstants { get; set; } = null!;
        public virtual DbSet<MCountryMaster> MCountryMasters { get; set; } = null!;
        public virtual DbSet<MCouponTemplateDetail> MCouponTemplateDetails { get; set; } = null!;
        public virtual DbSet<MCreditReasonMaster> MCreditReasonMasters { get; set; } = null!;
        public virtual DbSet<MCurrencyMaster> MCurrencyMasters { get; set; } = null!;
        public virtual DbSet<MDepartmentMaster> MDepartmentMasters { get; set; } = null!;
        public virtual DbSet<MDiagnosisMaster> MDiagnosisMasters { get; set; } = null!;
        public virtual DbSet<MDietCategoryMaster> MDietCategoryMasters { get; set; } = null!;
        public virtual DbSet<MDietChartDetail> MDietChartDetails { get; set; } = null!;
        public virtual DbSet<MDietChartMaster> MDietChartMasters { get; set; } = null!;
        public virtual DbSet<MDietMenuDetailMaster> MDietMenuDetailMasters { get; set; } = null!;
        public virtual DbSet<MDietMenuMaster> MDietMenuMasters { get; set; } = null!;
        public virtual DbSet<MDietRestrictionMaster> MDietRestrictionMasters { get; set; } = null!;
        public virtual DbSet<MDietTypeMaster> MDietTypeMasters { get; set; } = null!;
        public virtual DbSet<MDoctorChargesDetail> MDoctorChargesDetails { get; set; } = null!;
        public virtual DbSet<MDoctorDepartmentDet> MDoctorDepartmentDets { get; set; } = null!;
        public virtual DbSet<MDoctorExecutiveLinkInfo> MDoctorExecutiveLinkInfos { get; set; } = null!;
        public virtual DbSet<MDoctorExperienceDetail> MDoctorExperienceDetails { get; set; } = null!;
        public virtual DbSet<MDoctorHouseManMaster> MDoctorHouseManMasters { get; set; } = null!;
        public virtual DbSet<MDoctorLeaveDetail> MDoctorLeaveDetails { get; set; } = null!;
        public virtual DbSet<MDoctorNotesTemplateMaster> MDoctorNotesTemplateMasters { get; set; } = null!;
        public virtual DbSet<MDoctorPerGroupWiseMaster> MDoctorPerGroupWiseMasters { get; set; } = null!;
        public virtual DbSet<MDoctorPerMaster> MDoctorPerMasters { get; set; } = null!;
        public virtual DbSet<MDoctorQualificationDetail> MDoctorQualificationDetails { get; set; } = null!;
        public virtual DbSet<MDoctorScheduleDetail> MDoctorScheduleDetails { get; set; } = null!;
        public virtual DbSet<MDoctorSignPageDetail> MDoctorSignPageDetails { get; set; } = null!;
        public virtual DbSet<MDoseMaster> MDoseMasters { get; set; } = null!;
        public virtual DbSet<MDriverMaster> MDriverMasters { get; set; } = null!;
        public virtual DbSet<MDrugMaster> MDrugMasters { get; set; } = null!;
        public virtual DbSet<MEmployeeDepartmentMaster> MEmployeeDepartmentMasters { get; set; } = null!;
        public virtual DbSet<MEmployeeDesignationMaster> MEmployeeDesignationMasters { get; set; } = null!;
        public virtual DbSet<MExaminationMaster> MExaminationMasters { get; set; } = null!;
        public virtual DbSet<MExpensesCategoryMaster> MExpensesCategoryMasters { get; set; } = null!;
        public virtual DbSet<MExpensesHeadMaster> MExpensesHeadMasters { get; set; } = null!;
        public virtual DbSet<MExternalDoctorMaster> MExternalDoctorMasters { get; set; } = null!;
        public virtual DbSet<MFeedbackQuestion> MFeedbackQuestions { get; set; } = null!;
        public virtual DbSet<MFeedingRouteMaster> MFeedingRouteMasters { get; set; } = null!;
        public virtual DbSet<MFoodCategoryMaster> MFoodCategoryMasters { get; set; } = null!;
        public virtual DbSet<MFoodItemMaster> MFoodItemMasters { get; set; } = null!;
        public virtual DbSet<MFoodPreferenceMaster> MFoodPreferenceMasters { get; set; } = null!;
        public virtual DbSet<MGenericMaster> MGenericMasters { get; set; } = null!;
        public virtual DbSet<MHsncodeMaster> MHsncodeMasters { get; set; } = null!;
        public virtual DbSet<MIcdDiagnosisMaster> MIcdDiagnosisMasters { get; set; } = null!;
        public virtual DbSet<MIcdcdeMainMaster> MIcdcdeMainMasters { get; set; } = null!;
        public virtual DbSet<MIcdcodingMaster> MIcdcodingMasters { get; set; } = null!;
        public virtual DbSet<MInstructionMaster> MInstructionMasters { get; set; } = null!;
        public virtual DbSet<MItemCategoryMaster> MItemCategoryMasters { get; set; } = null!;
        public virtual DbSet<MItemClassMaster> MItemClassMasters { get; set; } = null!;
        public virtual DbSet<MItemCompanyMaster> MItemCompanyMasters { get; set; } = null!;
        public virtual DbSet<MItemDrugTypeMaster> MItemDrugTypeMasters { get; set; } = null!;
        public virtual DbSet<MItemGenericNameMaster> MItemGenericNameMasters { get; set; } = null!;
        public virtual DbSet<MItemManufactureMaster> MItemManufactureMasters { get; set; } = null!;
        public virtual DbSet<MItemMaster> MItemMasters { get; set; } = null!;
        public virtual DbSet<MItemTypeMaster> MItemTypeMasters { get; set; } = null!;
        public virtual DbSet<MItemWiseSupplierRate> MItemWiseSupplierRates { get; set; } = null!;
        public virtual DbSet<MLgdGovernmentDatum> MLgdGovernmentData { get; set; } = null!;
        public virtual DbSet<MLoginAccessConfig> MLoginAccessConfigs { get; set; } = null!;
        public virtual DbSet<MLvwRetrievePathologyResultUpdateIpageWise> MLvwRetrievePathologyResultUpdateIpageWises { get; set; } = null!;
        public virtual DbSet<MLvwRetrievePathologyResultUpdateLabageWise> MLvwRetrievePathologyResultUpdateLabageWises { get; set; } = null!;
        public virtual DbSet<MLvwRetrievePathologyResultUpdateOpageWise> MLvwRetrievePathologyResultUpdateOpageWises { get; set; } = null!;
        public virtual DbSet<MLvwRtrvPathologyResultIpwithAge> MLvwRtrvPathologyResultIpwithAges { get; set; } = null!;
        public virtual DbSet<MLvwRtrvPathologyResultIpwithAgeMachineUpload> MLvwRtrvPathologyResultIpwithAgeMachineUploads { get; set; } = null!;
        public virtual DbSet<MLvwRtrvPathologyResultOpwithAge> MLvwRtrvPathologyResultOpwithAges { get; set; } = null!;
        public virtual DbSet<MLvwRtrvPathologyResultOpwithAgeMachineUpload> MLvwRtrvPathologyResultOpwithAgeMachineUploads { get; set; } = null!;
        public virtual DbSet<MManufactureMaster> MManufactureMasters { get; set; } = null!;
        public virtual DbSet<MMaritalStatusMaster> MMaritalStatusMasters { get; set; } = null!;
        public virtual DbSet<MMarketingHospitalMaster> MMarketingHospitalMasters { get; set; } = null!;
        public virtual DbSet<MMealTypeMaster> MMealTypeMasters { get; set; } = null!;
        public virtual DbSet<MMemberCategoryMaster> MMemberCategoryMasters { get; set; } = null!;
        public virtual DbSet<MMessageEvent> MMessageEvents { get; set; } = null!;
        public virtual DbSet<MMessageEventMapping> MMessageEventMappings { get; set; } = null!;
        public virtual DbSet<MMessageTemplate> MMessageTemplates { get; set; } = null!;
        public virtual DbSet<MModeOfDeliveryMaster> MModeOfDeliveryMasters { get; set; } = null!;
        public virtual DbSet<MModeOfDischarge> MModeOfDischarges { get; set; } = null!;
        public virtual DbSet<MModeOfPayment> MModeOfPayments { get; set; } = null!;
        public virtual DbSet<MNursingTemplateMaster> MNursingTemplateMasters { get; set; } = null!;
        public virtual DbSet<MOctroiMaster> MOctroiMasters { get; set; } = null!;
        public virtual DbSet<MOpcasepaperDignosisMaster> MOpcasepaperDignosisMasters { get; set; } = null!;
        public virtual DbSet<MOtBillTemplateDetail> MOtBillTemplateDetails { get; set; } = null!;
        public virtual DbSet<MOtBillTemplateHeader> MOtBillTemplateHeaders { get; set; } = null!;
        public virtual DbSet<MOtSiteDescriptionMaster> MOtSiteDescriptionMasters { get; set; } = null!;
        public virtual DbSet<MOtSpecialtyMaster> MOtSpecialtyMasters { get; set; } = null!;
        public virtual DbSet<MOtSubSpecialtyMaster> MOtSubSpecialtyMasters { get; set; } = null!;
        public virtual DbSet<MOtSurgeryCategoryMaster> MOtSurgeryCategoryMasters { get; set; } = null!;
        public virtual DbSet<MOtSurgeryMaster> MOtSurgeryMasters { get; set; } = null!;
        public virtual DbSet<MOtcomplicationsMaster> MOtcomplicationsMasters { get; set; } = null!;
        public virtual DbSet<MOthistopathologyMaster> MOthistopathologyMasters { get; set; } = null!;
        public virtual DbSet<MOtnotesTemplateMaster> MOtnotesTemplateMasters { get; set; } = null!;
        public virtual DbSet<MOttableMaster> MOttableMasters { get; set; } = null!;
        public virtual DbSet<MOttypeMaster> MOttypeMasters { get; set; } = null!;
        public virtual DbSet<MOutSourcelabMaster> MOutSourcelabMasters { get; set; } = null!;
        public virtual DbSet<MPackageDetail> MPackageDetails { get; set; } = null!;
        public virtual DbSet<MParameterDescriptiveMaster> MParameterDescriptiveMasters { get; set; } = null!;
        public virtual DbSet<MPastHistoryMaster> MPastHistoryMasters { get; set; } = null!;
        public virtual DbSet<MPathCategoryMaster> MPathCategoryMasters { get; set; } = null!;
        public virtual DbSet<MPathParaRangeMaster> MPathParaRangeMasters { get; set; } = null!;
        public virtual DbSet<MPathParaRangeWithAgeMaster> MPathParaRangeWithAgeMasters { get; set; } = null!;
        public virtual DbSet<MPathParameterMaster> MPathParameterMasters { get; set; } = null!;
        public virtual DbSet<MPathSpecimenCollectionMaster> MPathSpecimenCollectionMasters { get; set; } = null!;
        public virtual DbSet<MPathSpecimenConditionMaster> MPathSpecimenConditionMasters { get; set; } = null!;
        public virtual DbSet<MPathSpecimenContainerMaster> MPathSpecimenContainerMasters { get; set; } = null!;
        public virtual DbSet<MPathSpecimenMaster> MPathSpecimenMasters { get; set; } = null!;
        public virtual DbSet<MPathSpecimenPreservativeMaster> MPathSpecimenPreservativeMasters { get; set; } = null!;
        public virtual DbSet<MPathTemplateDetail> MPathTemplateDetails { get; set; } = null!;
        public virtual DbSet<MPathTemplateDetail1> MPathTemplateDetails1 { get; set; } = null!;
        public virtual DbSet<MPathTestDetailMaster> MPathTestDetailMasters { get; set; } = null!;
        public virtual DbSet<MPathTestFormula> MPathTestFormulas { get; set; } = null!;
        public virtual DbSet<MPathTestMaster> MPathTestMasters { get; set; } = null!;
        public virtual DbSet<MPathUnitMaster> MPathUnitMasters { get; set; } = null!;
        public virtual DbSet<MPhysioProcedure> MPhysioProcedures { get; set; } = null!;
        public virtual DbSet<MPhysioTherapy> MPhysioTherapies { get; set; } = null!;
        public virtual DbSet<MPresTemplateD> MPresTemplateDs { get; set; } = null!;
        public virtual DbSet<MPresTemplateH> MPresTemplateHs { get; set; } = null!;
        public virtual DbSet<MPrescriptionInstructionMaster> MPrescriptionInstructionMasters { get; set; } = null!;
        public virtual DbSet<MPrescriptionTemplateMaster> MPrescriptionTemplateMasters { get; set; } = null!;
        public virtual DbSet<MQuestionMaster> MQuestionMasters { get; set; } = null!;
        public virtual DbSet<MRadiologyCategoryMaster> MRadiologyCategoryMasters { get; set; } = null!;
        public virtual DbSet<MRadiologyTemplateDetail> MRadiologyTemplateDetails { get; set; } = null!;
        public virtual DbSet<MRadiologyTemplateMaster> MRadiologyTemplateMasters { get; set; } = null!;
        public virtual DbSet<MRadiologyTestMaster> MRadiologyTestMasters { get; set; } = null!;
        public virtual DbSet<MRefByPatientMaster> MRefByPatientMasters { get; set; } = null!;
        public virtual DbSet<MRefBySubCategoryMaster> MRefBySubCategoryMasters { get; set; } = null!;
        public virtual DbSet<MRelationshipMaster> MRelationshipMasters { get; set; } = null!;
        public virtual DbSet<MReligionMaster> MReligionMasters { get; set; } = null!;
        public virtual DbSet<MReportConfig> MReportConfigs { get; set; } = null!;
        public virtual DbSet<MReportConfigDetail> MReportConfigDetails { get; set; } = null!;
        public virtual DbSet<MReportConfiguration> MReportConfigurations { get; set; } = null!;
        public virtual DbSet<MReportSetupOperational> MReportSetupOperationals { get; set; } = null!;
        public virtual DbSet<MReportTemplateConfig> MReportTemplateConfigs { get; set; } = null!;
        public virtual DbSet<MSalesTypeMaster> MSalesTypeMasters { get; set; } = null!;
        public virtual DbSet<MSmsModuleWiseConfiguration> MSmsModuleWiseConfigurations { get; set; } = null!;
        public virtual DbSet<MSmsmappingTemplate> MSmsmappingTemplates { get; set; } = null!;
        public virtual DbSet<MStateMaster> MStateMasters { get; set; } = null!;
        public virtual DbSet<MStoreMaster> MStoreMasters { get; set; } = null!;
        public virtual DbSet<MSubGroupMaster> MSubGroupMasters { get; set; } = null!;
        public virtual DbSet<MSubQuestionMaster> MSubQuestionMasters { get; set; } = null!;
        public virtual DbSet<MSubQuestionValuesMaster> MSubQuestionValuesMasters { get; set; } = null!;
        public virtual DbSet<MSubTpacompanyMaster> MSubTpacompanyMasters { get; set; } = null!;
        public virtual DbSet<MSupplierMaster> MSupplierMasters { get; set; } = null!;
        public virtual DbSet<MSystemConfig> MSystemConfigs { get; set; } = null!;
        public virtual DbSet<MTalukaMaster> MTalukaMasters { get; set; } = null!;
        public virtual DbSet<MTaxNatureMaster> MTaxNatureMasters { get; set; } = null!;
        public virtual DbSet<MTemplateMaster> MTemplateMasters { get; set; } = null!;
        public virtual DbSet<MTermsOfPaymentMaster> MTermsOfPaymentMasters { get; set; } = null!;
        public virtual DbSet<MUnitWiseCashCounter> MUnitWiseCashCounters { get; set; } = null!;
        public virtual DbSet<MUnitofMeasurementMaster> MUnitofMeasurementMasters { get; set; } = null!;
        public virtual DbSet<MUploadCategoryMaster> MUploadCategoryMasters { get; set; } = null!;
        public virtual DbSet<MVehicleMaster> MVehicleMasters { get; set; } = null!;
        public virtual DbSet<MVillage> MVillages { get; set; } = null!;
        public virtual DbSet<MWorkFlowInfo> MWorkFlowInfos { get; set; } = null!;
        public virtual DbSet<Mdimenu> Mdimenus { get; set; } = null!;
        public virtual DbSet<MedicalRecordConfig> MedicalRecordConfigs { get; set; } = null!;
        public virtual DbSet<MenuMaster> MenuMasters { get; set; } = null!;
        public virtual DbSet<MessageConfiguration> MessageConfigurations { get; set; } = null!;
        public virtual DbSet<MessageTypeParameter> MessageTypeParameters { get; set; } = null!;
        public virtual DbSet<MisIpgroWiseTot> MisIpgroWiseTots { get; set; } = null!;
        public virtual DbSet<MisOpdocPatCnt> MisOpdocPatCnts { get; set; } = null!;
        public virtual DbSet<MisOpdocRevTot> MisOpdocRevTots { get; set; } = null!;
        public virtual DbSet<MisOpgroWiseTot> MisOpgroWiseTots { get; set; } = null!;
        public virtual DbSet<NeroOtdetail> NeroOtdetails { get; set; } = null!;
        public virtual DbSet<NewPriceList> NewPriceLists { get; set; } = null!;
        public virtual DbSet<NotificationMaster> NotificationMasters { get; set; } = null!;
        public virtual DbSet<Obst> Obsts { get; set; } = null!;
        public virtual DbSet<OpIpColCashRefund> OpIpColCashRefunds { get; set; } = null!;
        public virtual DbSet<OpIpCollection> OpIpCollections { get; set; } = null!;
        public virtual DbSet<OpIpCollectionRefund> OpIpCollectionRefunds { get; set; } = null!;
        public virtual DbSet<OpphAppSmsqueryTempleteSm> OpphAppSmsqueryTempleteSms { get; set; } = null!;
        public virtual DbSet<OpsmsqueryTempleteSm> OpsmsqueryTempleteSms { get; set; } = null!;
        public virtual DbSet<Otcharge> Otcharges { get; set; } = null!;
        public virtual DbSet<Otdetail> Otdetails { get; set; } = null!;
        public virtual DbSet<PartsOfSurgeryMaster> PartsOfSurgeryMasters { get; set; } = null!;
        public virtual DbSet<PatientTransport> PatientTransports { get; set; } = null!;
        public virtual DbSet<PatientTypeMaster> PatientTypeMasters { get; set; } = null!;
        public virtual DbSet<PatientUser> PatientUsers { get; set; } = null!;
        public virtual DbSet<Payment> Payments { get; set; } = null!;
        public virtual DbSet<PaymentPharmacy> PaymentPharmacies { get; set; } = null!;
        public virtual DbSet<PermissionMaster> PermissionMasters { get; set; } = null!;
        public virtual DbSet<PharTotalSalesV> PharTotalSalesVs { get; set; } = null!;
        public virtual DbSet<ProcedureMaster> ProcedureMasters { get; set; } = null!;
        public virtual DbSet<PsLvwRtrvPathologyResultIpwithAge> PsLvwRtrvPathologyResultIpwithAges { get; set; } = null!;
        public virtual DbSet<PsLvwRtrvPathologyResultLabwithAge> PsLvwRtrvPathologyResultLabwithAges { get; set; } = null!;
        public virtual DbSet<PsLvwRtrvPathologyResultOpwithAge> PsLvwRtrvPathologyResultOpwithAges { get; set; } = null!;
        public virtual DbSet<PsViewLvwRtrvPathologyResultIpwithAgeMachineUpload> PsViewLvwRtrvPathologyResultIpwithAgeMachineUploads { get; set; } = null!;
        public virtual DbSet<PsViewLvwRtrvPathologyResultOpwithAgeMachineUpload> PsViewLvwRtrvPathologyResultOpwithAgeMachineUploads { get; set; } = null!;
        public virtual DbSet<Refund> Refunds { get; set; } = null!;
        public virtual DbSet<Registration> Registrations { get; set; } = null!;
        public virtual DbSet<RegistrationSmsquery> RegistrationSmsqueries { get; set; } = null!;
        public virtual DbSet<ReportBatchLog> ReportBatchLogs { get; set; } = null!;
        public virtual DbSet<ReportConfig> ReportConfigs { get; set; } = null!;
        public virtual DbSet<ReportDatum> ReportData { get; set; } = null!;
        public virtual DbSet<ReportDemo> ReportDemos { get; set; } = null!;
        public virtual DbSet<ReportExecutionLog> ReportExecutionLogs { get; set; } = null!;
        public virtual DbSet<RoleMaster> RoleMasters { get; set; } = null!;
        public virtual DbSet<RoleTemplateDetail> RoleTemplateDetails { get; set; } = null!;
        public virtual DbSet<RoleTemplateMaster> RoleTemplateMasters { get; set; } = null!;
        public virtual DbSet<RoomMaster> RoomMasters { get; set; } = null!;
        public virtual DbSet<RtrvAdvDetForPay> RtrvAdvDetForPays { get; set; } = null!;
        public virtual DbSet<SalesGstdateWise> SalesGstdateWises { get; set; } = null!;
        public virtual DbSet<SalesGststoreWiseOpip> SalesGststoreWiseOpips { get; set; } = null!;
        public virtual DbSet<SalesPaymentDateWise> SalesPaymentDateWises { get; set; } = null!;
        public virtual DbSet<SalesRefundDateWise> SalesRefundDateWises { get; set; } = null!;
        public virtual DbSet<SalesReturnAmt> SalesReturnAmts { get; set; } = null!;
        public virtual DbSet<SalesReturnGstdateWise> SalesReturnGstdateWises { get; set; } = null!;
        public virtual DbSet<SalesReturnGststoreWise> SalesReturnGststoreWises { get; set; } = null!;
        public virtual DbSet<SalesReturnGststoreWiseOpip> SalesReturnGststoreWiseOpips { get; set; } = null!;
        public virtual DbSet<ScheduleLog> ScheduleLogs { get; set; } = null!;
        public virtual DbSet<ScheduleMaster> ScheduleMasters { get; set; } = null!;
        public virtual DbSet<SerPer> SerPers { get; set; } = null!;
        public virtual DbSet<ServiceDetail> ServiceDetails { get; set; } = null!;
        public virtual DbSet<ServiceMaster> ServiceMasters { get; set; } = null!;
        public virtual DbSet<ServiceWiseCompanyCode> ServiceWiseCompanyCodes { get; set; } = null!;
        public virtual DbSet<SmsoutGoing> SmsoutGoings { get; set; } = null!;
        public virtual DbSet<SmspdfConfig> SmspdfConfigs { get; set; } = null!;
        public virtual DbSet<Sonography> Sonographies { get; set; } = null!;
        public virtual DbSet<SsCommanModeMapping> SsCommanModeMappings { get; set; } = null!;
        public virtual DbSet<SsConfigInitiateDischarge> SsConfigInitiateDischarges { get; set; } = null!;
        public virtual DbSet<SsGstperConfig> SsGstperConfigs { get; set; } = null!;
        public virtual DbSet<SsMenuMaster> SsMenuMasters { get; set; } = null!;
        public virtual DbSet<SsMenuMasterDetail> SsMenuMasterDetails { get; set; } = null!;
        public virtual DbSet<SsMenuMasterDetailDetail> SsMenuMasterDetailDetails { get; set; } = null!;
        public virtual DbSet<SsMobileAppLogin> SsMobileAppLogins { get; set; } = null!;
        public virtual DbSet<SsRoleTemplateDetail> SsRoleTemplateDetails { get; set; } = null!;
        public virtual DbSet<SsRoleTemplateMaster> SsRoleTemplateMasters { get; set; } = null!;
        public virtual DbSet<SsSmsConfig> SsSmsConfigs { get; set; } = null!;
        public virtual DbSet<StockLog> StockLogs { get; set; } = null!;
        public virtual DbSet<TAbhaCallbackformation> TAbhaCallbackformations { get; set; } = null!;
        public virtual DbSet<TAbhaErrorLog> TAbhaErrorLogs { get; set; } = null!;
        public virtual DbSet<TAbhaFileUpload> TAbhaFileUploads { get; set; } = null!;
        public virtual DbSet<TAbhaLinkTokenCallback> TAbhaLinkTokenCallbacks { get; set; } = null!;
        public virtual DbSet<TAbhaOnDiscover> TAbhaOnDiscovers { get; set; } = null!;
        public virtual DbSet<TAbill> TAbills { get; set; } = null!;
        public virtual DbSet<TAbillDetail> TAbillDetails { get; set; } = null!;
        public virtual DbSet<TAddCharge> TAddCharges { get; set; } = null!;
        public virtual DbSet<TAdditionalDocPay> TAdditionalDocPays { get; set; } = null!;
        public virtual DbSet<TAdmRefInfo> TAdmRefInfos { get; set; } = null!;
        public virtual DbSet<TAdvDetail> TAdvDetails { get; set; } = null!;
        public virtual DbSet<TAdvHeader> TAdvHeaders { get; set; } = null!;
        public virtual DbSet<TApayment> TApayments { get; set; } = null!;
        public virtual DbSet<TApprovalHeader> TApprovalHeaders { get; set; } = null!;
        public virtual DbSet<TBatchAdjustment> TBatchAdjustments { get; set; } = null!;
        public virtual DbSet<TBedOccupancy> TBedOccupancies { get; set; } = null!;
        public virtual DbSet<TBedTransferDetail> TBedTransferDetails { get; set; } = null!;
        public virtual DbSet<TBillSync> TBillSyncs { get; set; } = null!;
        public virtual DbSet<TBillUpdateHistory> TBillUpdateHistories { get; set; } = null!;
        public virtual DbSet<TCanteenBillDetail> TCanteenBillDetails { get; set; } = null!;
        public virtual DbSet<TCanteenBillHeader> TCanteenBillHeaders { get; set; } = null!;
        public virtual DbSet<TCanteenRequestDetail> TCanteenRequestDetails { get; set; } = null!;
        public virtual DbSet<TCanteenRequestHeader> TCanteenRequestHeaders { get; set; } = null!;
        public virtual DbSet<TCardMemberDet> TCardMemberDets { get; set; } = null!;
        public virtual DbSet<TCardMemberDetGrp> TCardMemberDetGrps { get; set; } = null!;
        public virtual DbSet<TCardMemberHeader> TCardMemberHeaders { get; set; } = null!;
        public virtual DbSet<TCertificateInformation> TCertificateInformations { get; set; } = null!;
        public virtual DbSet<TChargesServiceDetDet> TChargesServiceDetDets { get; set; } = null!;
        public virtual DbSet<TChrgComp> TChrgComps { get; set; } = null!;
        public virtual DbSet<TCompBl> TCompBls { get; set; } = null!;
        public virtual DbSet<TCompBlDt> TCompBlDts { get; set; } = null!;
        public virtual DbSet<TCompanyApprovalDetail> TCompanyApprovalDetails { get; set; } = null!;
        public virtual DbSet<TCompanyDetail> TCompanyDetails { get; set; } = null!;
        public virtual DbSet<TCompanyHeader> TCompanyHeaders { get; set; } = null!;
        public virtual DbSet<TConsentInformation> TConsentInformations { get; set; } = null!;
        public virtual DbSet<TConsentMaster> TConsentMasters { get; set; } = null!;
        public virtual DbSet<TCurrentStk> TCurrentStks { get; set; } = null!;
        public virtual DbSet<TCurrentStkWithDaily> TCurrentStkWithDailies { get; set; } = null!;
        public virtual DbSet<TCurrentStock> TCurrentStocks { get; set; } = null!;
        public virtual DbSet<TCurrentStock2322> TCurrentStock2322s { get; set; } = null!;
        public virtual DbSet<TCurrentStockLog> TCurrentStockLogs { get; set; } = null!;
        public virtual DbSet<TCustomerInformation> TCustomerInformations { get; set; } = null!;
        public virtual DbSet<TCustomerInvoiceRaise> TCustomerInvoiceRaises { get; set; } = null!;
        public virtual DbSet<TCustomerPayment> TCustomerPayments { get; set; } = null!;
        public virtual DbSet<TDeathCertificate> TDeathCertificates { get; set; } = null!;
        public virtual DbSet<TDialysi> TDialyses { get; set; } = null!;
        public virtual DbSet<TDietAssessmentInfo> TDietAssessmentInfos { get; set; } = null!;
        public virtual DbSet<TDietPatReqDetail> TDietPatReqDetails { get; set; } = null!;
        public virtual DbSet<TDietPatientRequestHeader> TDietPatientRequestHeaders { get; set; } = null!;
        public virtual DbSet<TDietPlanSchedule> TDietPlanSchedules { get; set; } = null!;
        public virtual DbSet<TDietPlanScheduleDetail> TDietPlanScheduleDetails { get; set; } = null!;
        public virtual DbSet<TDiscApprovalDetail> TDiscApprovalDetails { get; set; } = null!;
        public virtual DbSet<TDiscCaseSheet> TDiscCaseSheets { get; set; } = null!;
        public virtual DbSet<TDiscountTransactionHistory> TDiscountTransactionHistories { get; set; } = null!;
        public virtual DbSet<TDlabRequest> TDlabRequests { get; set; } = null!;
        public virtual DbSet<TDoctorAppointmentSlot> TDoctorAppointmentSlots { get; set; } = null!;
        public virtual DbSet<TDoctorPatientHandover> TDoctorPatientHandovers { get; set; } = null!;
        public virtual DbSet<TDoctorPayoutProcessDetail> TDoctorPayoutProcessDetails { get; set; } = null!;
        public virtual DbSet<TDoctorPayoutProcessHeader> TDoctorPayoutProcessHeaders { get; set; } = null!;
        public virtual DbSet<TDoctorPhoneAppointmentSlot> TDoctorPhoneAppointmentSlots { get; set; } = null!;
        public virtual DbSet<TDoctorShareDetail> TDoctorShareDetails { get; set; } = null!;
        public virtual DbSet<TDoctorShareGenerationLog> TDoctorShareGenerationLogs { get; set; } = null!;
        public virtual DbSet<TDoctorShareHeader> TDoctorShareHeaders { get; set; } = null!;
        public virtual DbSet<TDoctorsNote> TDoctorsNotes { get; set; } = null!;
        public virtual DbSet<TDraddCharge> TDraddCharges { get; set; } = null!;
        public virtual DbSet<TDraftRefund> TDraftRefunds { get; set; } = null!;
        public virtual DbSet<TDraftRefundDetail> TDraftRefundDetails { get; set; } = null!;
        public virtual DbSet<TDrbill> TDrbills { get; set; } = null!;
        public virtual DbSet<TDrbillDet> TDrbillDets { get; set; } = null!;
        public virtual DbSet<TEmergencyAdm> TEmergencyAdms { get; set; } = null!;
        public virtual DbSet<TEmergencyMedicalHistory> TEmergencyMedicalHistories { get; set; } = null!;
        public virtual DbSet<TEndoscopyBooking> TEndoscopyBookings { get; set; } = null!;
        public virtual DbSet<TEndoscopyNote> TEndoscopyNotes { get; set; } = null!;
        public virtual DbSet<TEstimateDetail> TEstimateDetails { get; set; } = null!;
        public virtual DbSet<TEstimateHeader> TEstimateHeaders { get; set; } = null!;
        public virtual DbSet<TExpense> TExpenses { get; set; } = null!;
        public virtual DbSet<TFavouriteUserList> TFavouriteUserLists { get; set; } = null!;
        public virtual DbSet<TFileLocation> TFileLocations { get; set; } = null!;
        public virtual DbSet<TGeneralSurgeryOtnote> TGeneralSurgeryOtnotes { get; set; } = null!;
        public virtual DbSet<TGrndetail> TGrndetails { get; set; } = null!;
        public virtual DbSet<TGrnheader> TGrnheaders { get; set; } = null!;
        public virtual DbSet<TGrnreturnDetail> TGrnreturnDetails { get; set; } = null!;
        public virtual DbSet<TGrnreturnHeader> TGrnreturnHeaders { get; set; } = null!;
        public virtual DbSet<TGrnsupPayment> TGrnsupPayments { get; set; } = null!;
        public virtual DbSet<TGstadjustment> TGstadjustments { get; set; } = null!;
        public virtual DbSet<THlabRequest> THlabRequests { get; set; } = null!;
        public virtual DbSet<THomeCollectionPatientRegDetail> THomeCollectionPatientRegDetails { get; set; } = null!;
        public virtual DbSet<THomeCollectionPatientRegistartion> THomeCollectionPatientRegistartions { get; set; } = null!;
        public virtual DbSet<THomeCollectionRegistrationInfo> THomeCollectionRegistrationInfos { get; set; } = null!;
        public virtual DbSet<THomeCollectionServiceDetail> THomeCollectionServiceDetails { get; set; } = null!;
        public virtual DbSet<THomeCollectionTracking> THomeCollectionTrackings { get; set; } = null!;
        public virtual DbSet<THomeDeliveryOrder> THomeDeliveryOrders { get; set; } = null!;
        public virtual DbSet<TImmunizatoinInfo> TImmunizatoinInfos { get; set; } = null!;
        public virtual DbSet<TIndentDetail> TIndentDetails { get; set; } = null!;
        public virtual DbSet<TIndentHeader> TIndentHeaders { get; set; } = null!;
        public virtual DbSet<TIpAdmissionDiagnosisInformation> TIpAdmissionDiagnosisInformations { get; set; } = null!;
        public virtual DbSet<TIpEmrVital> TIpEmrVitals { get; set; } = null!;
        public virtual DbSet<TIpEmrdiagnosisInfo> TIpEmrdiagnosisInfos { get; set; } = null!;
        public virtual DbSet<TIpEmrdignosisHistory> TIpEmrdignosisHistories { get; set; } = null!;
        public virtual DbSet<TIpEmrfamilyMedicalHistory> TIpEmrfamilyMedicalHistories { get; set; } = null!;
        public virtual DbSet<TIpEmrhistory> TIpEmrhistories { get; set; } = null!;
        public virtual DbSet<TIpMrdDiagnosisInfoDetail> TIpMrdDiagnosisInfoDetails { get; set; } = null!;
        public virtual DbSet<TIpMrdDiagnosisInfoHeader> TIpMrdDiagnosisInfoHeaders { get; set; } = null!;
        public virtual DbSet<TIpPrescription> TIpPrescriptions { get; set; } = null!;
        public virtual DbSet<TIpPrescriptionDischarge> TIpPrescriptionDischarges { get; set; } = null!;
        public virtual DbSet<TIpmedicalRecord> TIpmedicalRecords { get; set; } = null!;
        public virtual DbSet<TIpprescriptionReturnD> TIpprescriptionReturnDs { get; set; } = null!;
        public virtual DbSet<TIpprescriptionReturnH> TIpprescriptionReturnHs { get; set; } = null!;
        public virtual DbSet<TIssueToDepartmentDetail> TIssueToDepartmentDetails { get; set; } = null!;
        public virtual DbSet<TIssueToDepartmentHeader> TIssueToDepartmentHeaders { get; set; } = null!;
        public virtual DbSet<TIssuetrackerInformation> TIssuetrackerInformations { get; set; } = null!;
        public virtual DbSet<TItemMovementReport> TItemMovementReports { get; set; } = null!;
        public virtual DbSet<TLabAppServiceDetail> TLabAppServiceDetails { get; set; } = null!;
        public virtual DbSet<TLabAppointment> TLabAppointments { get; set; } = null!;
        public virtual DbSet<TLabPatientAddress> TLabPatientAddresses { get; set; } = null!;
        public virtual DbSet<TLabPatientPersonInfo> TLabPatientPersonInfos { get; set; } = null!;
        public virtual DbSet<TLabPatientRegisteredMaster> TLabPatientRegisteredMasters { get; set; } = null!;
        public virtual DbSet<TLabPatientRegistration> TLabPatientRegistrations { get; set; } = null!;
        public virtual DbSet<TLabTestRequest> TLabTestRequests { get; set; } = null!;
        public virtual DbSet<TLabTransactionHistory> TLabTransactionHistories { get; set; } = null!;
        public virtual DbSet<TLoginAccessDetail> TLoginAccessDetails { get; set; } = null!;
        public virtual DbSet<TLoginCashCounterDetail> TLoginCashCounterDetails { get; set; } = null!;
        public virtual DbSet<TLoginStoreDetail> TLoginStoreDetails { get; set; } = null!;
        public virtual DbSet<TLoginUnitDetail> TLoginUnitDetails { get; set; } = null!;
        public virtual DbSet<TMailOutgoing> TMailOutgoings { get; set; } = null!;
        public virtual DbSet<TMarketingDailyVisitInformation> TMarketingDailyVisitInformations { get; set; } = null!;
        public virtual DbSet<TMaterialConsumptionDetail> TMaterialConsumptionDetails { get; set; } = null!;
        public virtual DbSet<TMaterialConsumptionHeader> TMaterialConsumptionHeaders { get; set; } = null!;
        public virtual DbSet<TMedicolegalCertificate> TMedicolegalCertificates { get; set; } = null!;
        public virtual DbSet<TMembershipChild> TMembershipChildren { get; set; } = null!;
        public virtual DbSet<TMembershipEmrgency> TMembershipEmrgencies { get; set; } = null!;
        public virtual DbSet<TMembershipRegistration> TMembershipRegistrations { get; set; } = null!;
        public virtual DbSet<TMembershipRelative> TMembershipRelatives { get; set; } = null!;
        public virtual DbSet<TMessageLog> TMessageLogs { get; set; } = null!;
        public virtual DbSet<TMisOccupancyReport> TMisOccupancyReports { get; set; } = null!;
        public virtual DbSet<TMlcinformation> TMlcinformations { get; set; } = null!;
        public virtual DbSet<TMpesaResponse> TMpesaResponses { get; set; } = null!;
        public virtual DbSet<TMrdfileReceived> TMrdfileReceiveds { get; set; } = null!;
        public virtual DbSet<TMrdoutInFile> TMrdoutInFiles { get; set; } = null!;
        public virtual DbSet<TMrdtemplate> TMrdtemplates { get; set; } = null!;
        public virtual DbSet<TMrpAdjustment> TMrpAdjustments { get; set; } = null!;
        public virtual DbSet<TMrpstockAdjestment> TMrpstockAdjestments { get; set; } = null!;
        public virtual DbSet<TNeroSurgeryOtnote> TNeroSurgeryOtnotes { get; set; } = null!;
        public virtual DbSet<TNurNote> TNurNotes { get; set; } = null!;
        public virtual DbSet<TNurPatientHandover> TNurPatientHandovers { get; set; } = null!;
        public virtual DbSet<TNursingCaseSheet> TNursingCaseSheets { get; set; } = null!;
        public virtual DbSet<TNursingChart> TNursingCharts { get; set; } = null!;
        public virtual DbSet<TNursingFluidChart> TNursingFluidCharts { get; set; } = null!;
        public virtual DbSet<TNursingMedicationChart> TNursingMedicationCharts { get; set; } = null!;
        public virtual DbSet<TNursingMedicationChart1> TNursingMedicationCharts1 { get; set; } = null!;
        public virtual DbSet<TNursingNote> TNursingNotes { get; set; } = null!;
        public virtual DbSet<TNursingOrygenVentilator> TNursingOrygenVentilators { get; set; } = null!;
        public virtual DbSet<TNursingPainAssessment> TNursingPainAssessments { get; set; } = null!;
        public virtual DbSet<TNursingPatientHandover> TNursingPatientHandovers { get; set; } = null!;
        public virtual DbSet<TNursingSugarLevel> TNursingSugarLevels { get; set; } = null!;
        public virtual DbSet<TNursingVital> TNursingVitals { get; set; } = null!;
        public virtual DbSet<TNursingWeight> TNursingWeights { get; set; } = null!;
        public virtual DbSet<TOpeningTransactionDetail> TOpeningTransactionDetails { get; set; } = null!;
        public virtual DbSet<TOpeningTransactionHeader> TOpeningTransactionHeaders { get; set; } = null!;
        public virtual DbSet<TOpinvAdviceList> TOpinvAdviceLists { get; set; } = null!;
        public virtual DbSet<TOpipWellnessRecord> TOpipWellnessRecords { get; set; } = null!;
        public virtual DbSet<TOpprescriptionTemplate> TOpprescriptionTemplates { get; set; } = null!;
        public virtual DbSet<TOprequestList> TOprequestLists { get; set; } = null!;
        public virtual DbSet<TOtAnaesthesiaClearance> TOtAnaesthesiaClearances { get; set; } = null!;
        public virtual DbSet<TOtAnesthesiaPreOpdiagnosis> TOtAnesthesiaPreOpdiagnoses { get; set; } = null!;
        public virtual DbSet<TOtAnesthesiaRecord> TOtAnesthesiaRecords { get; set; } = null!;
        public virtual DbSet<TOtBilling> TOtBillings { get; set; } = null!;
        public virtual DbSet<TOtBillingDetail> TOtBillingDetails { get; set; } = null!;
        public virtual DbSet<TOtBillingDoctorInfo> TOtBillingDoctorInfos { get; set; } = null!;
        public virtual DbSet<TOtCheckList> TOtCheckLists { get; set; } = null!;
        public virtual DbSet<TOtInOperationAttendingDetail> TOtInOperationAttendingDetails { get; set; } = null!;
        public virtual DbSet<TOtInOperationDiagnosis> TOtInOperationDiagnoses { get; set; } = null!;
        public virtual DbSet<TOtInOperationHeader> TOtInOperationHeaders { get; set; } = null!;
        public virtual DbSet<TOtInOperationPostOperDiagnosis> TOtInOperationPostOperDiagnoses { get; set; } = null!;
        public virtual DbSet<TOtInOperationSurgeryDetail> TOtInOperationSurgeryDetails { get; set; } = null!;
        public virtual DbSet<TOtOperativeNote> TOtOperativeNotes { get; set; } = null!;
        public virtual DbSet<TOtPostOpnote> TOtPostOpnotes { get; set; } = null!;
        public virtual DbSet<TOtPreOperationAttendingDetail> TOtPreOperationAttendingDetails { get; set; } = null!;
        public virtual DbSet<TOtPreOperationCathlabDiagnosis> TOtPreOperationCathlabDiagnoses { get; set; } = null!;
        public virtual DbSet<TOtPreOperationDiagnosis> TOtPreOperationDiagnoses { get; set; } = null!;
        public virtual DbSet<TOtPreOperationHeader> TOtPreOperationHeaders { get; set; } = null!;
        public virtual DbSet<TOtPreOperationSurgeryDetail> TOtPreOperationSurgeryDetails { get; set; } = null!;
        public virtual DbSet<TOtRequestAttendingDetail> TOtRequestAttendingDetails { get; set; } = null!;
        public virtual DbSet<TOtRequestDiagnosis> TOtRequestDiagnoses { get; set; } = null!;
        public virtual DbSet<TOtRequestHeader> TOtRequestHeaders { get; set; } = null!;
        public virtual DbSet<TOtRequestSurgeryDetail> TOtRequestSurgeryDetails { get; set; } = null!;
        public virtual DbSet<TOtReservation> TOtReservations { get; set; } = null!;
        public virtual DbSet<TOtReservationAttendingDetail> TOtReservationAttendingDetails { get; set; } = null!;
        public virtual DbSet<TOtReservationCheckInOut> TOtReservationCheckInOuts { get; set; } = null!;
        public virtual DbSet<TOtReservationDiagnosis> TOtReservationDiagnoses { get; set; } = null!;
        public virtual DbSet<TOtReservationHeader> TOtReservationHeaders { get; set; } = null!;
        public virtual DbSet<TOtReservationSurgeryDetail> TOtReservationSurgeryDetails { get; set; } = null!;
        public virtual DbSet<TOtcathLabBooking> TOtcathLabBookings { get; set; } = null!;
        public virtual DbSet<TPatIcdcdeD> TPatIcdcdeDs { get; set; } = null!;
        public virtual DbSet<TPatIcdcdeH> TPatIcdcdeHs { get; set; } = null!;
        public virtual DbSet<TPathDispatchReportHistory> TPathDispatchReportHistories { get; set; } = null!;
        public virtual DbSet<TPathDispatchReportHistoryDetail> TPathDispatchReportHistoryDetails { get; set; } = null!;
        public virtual DbSet<TPathologyReportDetail> TPathologyReportDetails { get; set; } = null!;
        public virtual DbSet<TPathologyReportDetailsArch> TPathologyReportDetailsArches { get; set; } = null!;
        public virtual DbSet<TPathologyReportHeader> TPathologyReportHeaders { get; set; } = null!;
        public virtual DbSet<TPathologyReportTemplateDetail> TPathologyReportTemplateDetails { get; set; } = null!;
        public virtual DbSet<TPatientAbhaInformation> TPatientAbhaInformations { get; set; } = null!;
        public virtual DbSet<TPatientDetail> TPatientDetails { get; set; } = null!;
        public virtual DbSet<TPatientFeedback> TPatientFeedbacks { get; set; } = null!;
        public virtual DbSet<TPatientPolicyInformation> TPatientPolicyInformations { get; set; } = null!;
        public virtual DbSet<TPatientWorkflowAction> TPatientWorkflowActions { get; set; } = null!;
        public virtual DbSet<TPayment> TPayments { get; set; } = null!;
        public virtual DbSet<TPaymentCanteen> TPaymentCanteens { get; set; } = null!;
        public virtual DbSet<TPaymentDoctor> TPaymentDoctors { get; set; } = null!;
        public virtual DbSet<TPaymentPharmacy> TPaymentPharmacies { get; set; } = null!;
        public virtual DbSet<TPaymentSync> TPaymentSyncs { get; set; } = null!;
        public virtual DbSet<TPcpndprocess> TPcpndprocesses { get; set; } = null!;
        public virtual DbSet<TPcpndprocessDetail> TPcpndprocessDetails { get; set; } = null!;
        public virtual DbSet<TPhColHadOvToAcc> TPhColHadOvToAccs { get; set; } = null!;
        public virtual DbSet<TPhRefund> TPhRefunds { get; set; } = null!;
        public virtual DbSet<TPhSm> TPhSms { get; set; } = null!;
        public virtual DbSet<TPhadvRefundDetail> TPhadvRefundDetails { get; set; } = null!;
        public virtual DbSet<TPhadvanceDetail> TPhadvanceDetails { get; set; } = null!;
        public virtual DbSet<TPhadvanceHeader> TPhadvanceHeaders { get; set; } = null!;
        public virtual DbSet<TPharPatientInformation> TPharPatientInformations { get; set; } = null!;
        public virtual DbSet<TPhoneAppointment> TPhoneAppointments { get; set; } = null!;
        public virtual DbSet<TPhysioAssessment> TPhysioAssessments { get; set; } = null!;
        public virtual DbSet<TPhysioRegistration> TPhysioRegistrations { get; set; } = null!;
        public virtual DbSet<TPhysioTreatmentPlan> TPhysioTreatmentPlans { get; set; } = null!;
        public virtual DbSet<TPhysioTreatmentPlanDetail> TPhysioTreatmentPlanDetails { get; set; } = null!;
        public virtual DbSet<TPhysioTreatmentSession> TPhysioTreatmentSessions { get; set; } = null!;
        public virtual DbSet<TPhysioTreatmentSessionDetail> TPhysioTreatmentSessionDetails { get; set; } = null!;
        public virtual DbSet<TPrdetail> TPrdetails { get; set; } = null!;
        public virtual DbSet<TPrePostOperativeNote> TPrePostOperativeNotes { get; set; } = null!;
        public virtual DbSet<TPrescription> TPrescriptions { get; set; } = null!;
        public virtual DbSet<TPrheader> TPrheaders { get; set; } = null!;
        public virtual DbSet<TProcessOtp> TProcessOtps { get; set; } = null!;
        public virtual DbSet<TPurchaseDetail> TPurchaseDetails { get; set; } = null!;
        public virtual DbSet<TPurchaseHeader> TPurchaseHeaders { get; set; } = null!;
        public virtual DbSet<TPurchaseRequisitionDetail> TPurchaseRequisitionDetails { get; set; } = null!;
        public virtual DbSet<TPurchaseRequisitionHeader> TPurchaseRequisitionHeaders { get; set; } = null!;
        public virtual DbSet<TRadiologyReportHeader> TRadiologyReportHeaders { get; set; } = null!;
        public virtual DbSet<TRefundDetail> TRefundDetails { get; set; } = null!;
        public virtual DbSet<TReportLog> TReportLogs { get; set; } = null!;
        public virtual DbSet<TReturnFromDepartmentDetail> TReturnFromDepartmentDetails { get; set; } = null!;
        public virtual DbSet<TReturnFromDepartmentHeader> TReturnFromDepartmentHeaders { get; set; } = null!;
        public virtual DbSet<TSalesDetail> TSalesDetails { get; set; } = null!;
        public virtual DbSet<TSalesDraftDet> TSalesDraftDets { get; set; } = null!;
        public virtual DbSet<TSalesDraftHeader> TSalesDraftHeaders { get; set; } = null!;
        public virtual DbSet<TSalesHeader> TSalesHeaders { get; set; } = null!;
        public virtual DbSet<TSalesInPatientReturnDetail> TSalesInPatientReturnDetails { get; set; } = null!;
        public virtual DbSet<TSalesInPatientReturnHeader> TSalesInPatientReturnHeaders { get; set; } = null!;
        public virtual DbSet<TSalesInpatientDetail> TSalesInpatientDetails { get; set; } = null!;
        public virtual DbSet<TSalesInpatientHeader> TSalesInpatientHeaders { get; set; } = null!;
        public virtual DbSet<TSalesReturnDetail> TSalesReturnDetails { get; set; } = null!;
        public virtual DbSet<TSalesReturnHeader> TSalesReturnHeaders { get; set; } = null!;
        public virtual DbSet<TSmsOutgoing> TSmsOutgoings { get; set; } = null!;
        public virtual DbSet<TStockAdjustment> TStockAdjustments { get; set; } = null!;
        public virtual DbSet<TStockLedger> TStockLedgers { get; set; } = null!;
        public virtual DbSet<TStockUpdate> TStockUpdates { get; set; } = null!;
        public virtual DbSet<TSupPayDet> TSupPayDets { get; set; } = null!;
        public virtual DbSet<TTokenNoDoctorWiseMannual> TTokenNoDoctorWiseMannuals { get; set; } = null!;
        public virtual DbSet<TTokenNumberGroupWise> TTokenNumberGroupWises { get; set; } = null!;
        public virtual DbSet<TTokenNumberWithDepartmentWise> TTokenNumberWithDepartmentWises { get; set; } = null!;
        public virtual DbSet<TTokenNumberWithDoctorWise> TTokenNumberWithDoctorWises { get; set; } = null!;
        public virtual DbSet<TVaccineInformation> TVaccineInformations { get; set; } = null!;
        public virtual DbSet<TWhatsAppSmsOutgoing> TWhatsAppSmsOutgoings { get; set; } = null!;
        public virtual DbSet<TWhatsAppSmsOutgoingOct2026> TWhatsAppSmsOutgoingOct2026s { get; set; } = null!;
        public virtual DbSet<TWorkOrderDetail> TWorkOrderDetails { get; set; } = null!;
        public virtual DbSet<TWorkOrderHeader> TWorkOrderHeaders { get; set; } = null!;
        public virtual DbSet<TabhaPatientEncounterCareContextDetail> TabhaPatientEncounterCareContextDetails { get; set; } = null!;
        public virtual DbSet<TableSubhash> TableSubhashes { get; set; } = null!;
        public virtual DbSet<TariffMaster> TariffMasters { get; set; } = null!;
        public virtual DbSet<TempPathReportId> TempPathReportIds { get; set; } = null!;
        public virtual DbSet<TempPkCurrStkIssueToDept> TempPkCurrStkIssueToDepts { get; set; } = null!;
        public virtual DbSet<TempPkCurrStkNewBatchNo> TempPkCurrStkNewBatchNos { get; set; } = null!;
        public virtual DbSet<TempPkCurrStkNewRecord> TempPkCurrStkNewRecords { get; set; } = null!;
        public virtual DbSet<TempPkCurrStkReceivedQty> TempPkCurrStkReceivedQties { get; set; } = null!;
        public virtual DbSet<TempPkCurrStkSale> TempPkCurrStkSales { get; set; } = null!;
        public virtual DbSet<TempPkCurrStkSales1> TempPkCurrStkSales1s { get; set; } = null!;
        public virtual DbSet<TempSalesId> TempSalesIds { get; set; } = null!;
        public virtual DbSet<TempStrId> TempStrIds { get; set; } = null!;
        public virtual DbSet<TempSulpId> TempSulpIds { get; set; } = null!;
        public virtual DbSet<TemppkCurrstkNegativeBalQty> TemppkCurrstkNegativeBalQties { get; set; } = null!;
        public virtual DbSet<TgHtlTmp> TgHtlTmps { get; set; } = null!;
        public virtual DbSet<Tpr> Tprs { get; set; } = null!;
        public virtual DbSet<UserChatMailSystem> UserChatMailSystems { get; set; } = null!;
        public virtual DbSet<UserMailSystemBlog> UserMailSystemBlogs { get; set; } = null!;
        public virtual DbSet<VAdmissionMsg> VAdmissionMsgs { get; set; } = null!;
        public virtual DbSet<VCheckingBalQty> VCheckingBalQties { get; set; } = null!;
        public virtual DbSet<VInpatientSalesAmount> VInpatientSalesAmounts { get; set; } = null!;
        public virtual DbSet<VInpatientSalesreturnAmount> VInpatientSalesreturnAmounts { get; set; } = null!;
        public virtual DbSet<VPaymentBillwisesumAmount> VPaymentBillwisesumAmounts { get; set; } = null!;
        public virtual DbSet<VTPayment> VTPayments { get; set; } = null!;
        public virtual DbSet<VTPaymentBillwisesumAmount> VTPaymentBillwisesumAmounts { get; set; } = null!;
        public virtual DbSet<VTPaymentDoctorAmount> VTPaymentDoctorAmounts { get; set; } = null!;
        public virtual DbSet<VVisitMsg> VVisitMsgs { get; set; } = null!;
        public virtual DbSet<View1> View1s { get; set; } = null!;
        public virtual DbSet<ViewDoctorshare> ViewDoctorshares { get; set; } = null!;
        public virtual DbSet<ViewTallyPharSalesReceiptNewOld> ViewTallyPharSalesReceiptNewOlds { get; set; } = null!;
        public virtual DbSet<VisitDetail> VisitDetails { get; set; } = null!;
        public virtual DbSet<VwDoctormaster> VwDoctormasters { get; set; } = null!;
        public virtual DbSet<VwInpatientSalesAmount> VwInpatientSalesAmounts { get; set; } = null!;
        public virtual DbSet<VwLabPatientRegistrationInfo> VwLabPatientRegistrationInfos { get; set; } = null!;
        public virtual DbSet<VwLabPatientRegistrationInfo1> VwLabPatientRegistrationInfos1 { get; set; } = null!;
        public virtual DbSet<VwLabPatientTLabPatientRegisteredmasterInfo> VwLabPatientTLabPatientRegisteredmasterInfos { get; set; } = null!;
        public virtual DbSet<VwPatientRegistrationInfo> VwPatientRegistrationInfos { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Data Source=192.168.2.200;Initial Catalog=SSWeb_AIRMID_API;Persist Security Info=True;User ID=DEV001;Password=DEV001;MultipleActiveResultSets=True;Max Pool Size=5000;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AddCharge>(entity =>
            {
                entity.HasKey(e => e.ChargesId);

                entity.HasIndex(e => new { e.OpdIpdType, e.OpdIpdId, e.IsGenerated, e.IsCancelled, e.IsPackage }, "OP_IPTY");

                entity.HasIndex(e => e.PackageMainChargeId, "_dta_index_AddCharges_11_1597248745__K29_1")
                    .HasFillFactor(80);

                entity.Property(e => e.CPrice)
                    .HasColumnType("money")
                    .HasColumnName("C_Price");

                entity.Property(e => e.CQty).HasColumnName("C_Qty");

                entity.Property(e => e.CTotalAmount)
                    .HasColumnType("money")
                    .HasColumnName("C_TotalAmount");

                entity.Property(e => e.ChPrice)
                    .HasColumnType("money")
                    .HasColumnName("Ch_Price");

                entity.Property(e => e.ChQty).HasColumnName("Ch_Qty");

                entity.Property(e => e.ChTotalAmount)
                    .HasColumnType("money")
                    .HasColumnName("Ch_TotalAmount");

                entity.Property(e => e.ChargesDate).HasColumnType("datetime");

                entity.Property(e => e.ChargesTime).HasColumnType("datetime");

                entity.Property(e => e.CompanyServiceName).HasMaxLength(255);

                entity.Property(e => e.ConcessionAmount).HasColumnType("money");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoctorName).HasMaxLength(500);

                entity.Property(e => e.HospitalAmt).HasColumnType("money");

                entity.Property(e => e.IsBillableCharity).HasColumnName("IsBillable_Charity");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsDoctorShareGenerated).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsInterimBillFlag).HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PackageMainChargeId).HasColumnName("PackageMainChargeID");

                entity.Property(e => e.Price).HasColumnType("money");

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.ServiceCode).HasMaxLength(50);

                entity.Property(e => e.ServiceName).HasMaxLength(255);

                entity.Property(e => e.TotalAmt).HasColumnType("money");

                entity.HasOne(d => d.BillNoNavigation)
                    .WithMany(p => p.AddCharges)
                    .HasForeignKey(d => d.BillNo)
                    .HasConstraintName("FK_AddCharges_Bill");
            });

            modelBuilder.Entity<Admission>(entity =>
            {
                entity.ToTable("Admission");

                entity.HasIndex(e => new { e.DocNameId, e.IsDischarged, e.IsCancelled }, "Admis_Cond");

                entity.HasIndex(e => new { e.RegId, e.AdmissionDate, e.AdmissionId }, "IX_Admissions_RegId_AdmissionDate");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AdmissionDate).HasColumnType("datetime");

                entity.Property(e => e.AdmissionTime).HasColumnType("datetime");

                entity.Property(e => e.ApprovedAmount).HasColumnType("money");

                entity.Property(e => e.AprovAmount).HasColumnType("money");

                entity.Property(e => e.CBillNo).HasColumnName("C_BillNo");

                entity.Property(e => e.CDisallowedAmt)
                    .HasColumnType("money")
                    .HasColumnName("C_DisallowedAmt");

                entity.Property(e => e.CFinalBillAmt)
                    .HasColumnType("money")
                    .HasColumnName("C_FinalBillAmt");

                entity.Property(e => e.COutsideInvestAmt)
                    .HasColumnType("money")
                    .HasColumnName("C_OutsideInvestAmt");

                entity.Property(e => e.ClaimNo).HasMaxLength(100);

                entity.Property(e => e.CompBillDate).HasColumnType("datetime");

                entity.Property(e => e.CompDisDate).HasColumnType("date");

                entity.Property(e => e.CompDiscount).HasColumnType("money");

                entity.Property(e => e.CompDod)
                    .HasColumnType("datetime")
                    .HasColumnName("CompDOD");

                entity.Property(e => e.CompRefNo).HasMaxLength(20);

                entity.Property(e => e.CompanyApprovedAmt).HasColumnType("money");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DischargeDate).HasColumnType("datetime");

                entity.Property(e => e.DischargeTime).HasColumnType("datetime");

                entity.Property(e => e.DocNameId).HasColumnName("DocNameID");

                entity.Property(e => e.EstimatedAmount).HasColumnType("money");

                entity.Property(e => e.GovtApprovedAmt).HasColumnType("money");

                entity.Property(e => e.GovtRefNo).HasMaxLength(20);

                entity.Property(e => e.HAdvAmt)
                    .HasColumnType("money")
                    .HasColumnName("H_AdvAmt");

                entity.Property(e => e.HBalAmt)
                    .HasColumnType("money")
                    .HasColumnName("H_BalAmt");

                entity.Property(e => e.HBillDate)
                    .HasColumnType("datetime")
                    .HasColumnName("H_BillDate");

                entity.Property(e => e.HBillId).HasColumnName("H_BillId");

                entity.Property(e => e.HBillNo)
                    .HasMaxLength(20)
                    .HasColumnName("H_BillNo");

                entity.Property(e => e.HChargeAmt)
                    .HasColumnType("money")
                    .HasColumnName("H_ChargeAmt");

                entity.Property(e => e.HDiscAmt1)
                    .HasColumnType("money")
                    .HasColumnName("H_DiscAmt");

                entity.Property(e => e.HNetAmt)
                    .HasColumnType("money")
                    .HasColumnName("H_NetAmt");

                entity.Property(e => e.HPaidAmt)
                    .HasColumnType("money")
                    .HasColumnName("H_PaidAmt");

                entity.Property(e => e.HTotalAmt)
                    .HasColumnType("money")
                    .HasColumnName("H_TotalAmt");

                entity.Property(e => e.HdiscAmt)
                    .HasColumnType("money")
                    .HasColumnName("HDiscAmt");

                entity.Property(e => e.HosApreAmt).HasColumnType("money");

                entity.Property(e => e.HospitalId).HasColumnName("HospitalID");

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.Ipnumber).HasColumnName("IPNumber");

                entity.Property(e => e.IsCancelComment).HasMaxLength(1000);

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsCancelledDateTime).HasColumnType("datetime");

                entity.Property(e => e.IsCovidUpdateDate).HasColumnType("datetime");

                entity.Property(e => e.IsMarkForDisNur).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsMarkForDisNurDateTime).HasColumnType("datetime");

                entity.Property(e => e.IsMlc).HasColumnName("IsMLC");

                entity.Property(e => e.IsOpToIpconv).HasColumnName("IsOpToIPConv");

                entity.Property(e => e.IsProcessing)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength();

                entity.Property(e => e.IsUpdatedBy).HasColumnName("isUpdatedBy");

                entity.Property(e => e.Ischarity).HasDefaultValueSql("((0))");

                entity.Property(e => e.MedicalApreAmt).HasColumnType("money");

                entity.Property(e => e.MobileNo)
                    .HasMaxLength(20)
                    .IsFixedLength();

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.MotherName).HasMaxLength(50);

                entity.Property(e => e.ParentOpipid).HasColumnName("ParentOPIPid");

                entity.Property(e => e.PathApreAmt).HasColumnType("money");

                entity.Property(e => e.PatientTypeId).HasColumnName("PatientTypeID");

                entity.Property(e => e.PharApreAmt).HasColumnType("money");

                entity.Property(e => e.PhoneNo)
                    .HasMaxLength(20)
                    .IsFixedLength();

                entity.Property(e => e.PolicyNo).HasMaxLength(100);

                entity.Property(e => e.RadiApreAmt).HasColumnType("money");

                entity.Property(e => e.RecoveredByPatient).HasColumnType("money");

                entity.Property(e => e.RefByName).HasDefaultValueSql("((0))");

                entity.Property(e => e.RefByTypeId).HasDefaultValueSql("((0))");

                entity.Property(e => e.RefDocNameId).HasColumnName("RefDocNameID");

                entity.Property(e => e.RefDoctorDept).HasMaxLength(200);

                entity.Property(e => e.RegId).HasColumnName("RegID");

                entity.Property(e => e.RelativeAddress).HasMaxLength(200);

                entity.Property(e => e.RelativeName).HasMaxLength(100);

                entity.Property(e => e.SubTpacomp).HasColumnName("SubTPAComp");
            });

            modelBuilder.Entity<AdmittedPatientBalanceAmount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("AdmittedPatientBalanceAmount");

                entity.Property(e => e.ChargesAmount).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");
            });

            modelBuilder.Entity<AdvRefundDetail>(entity =>
            {
                entity.HasKey(e => e.AdvRefId);

                entity.ToTable("AdvRefundDetail");

                entity.Property(e => e.RefundDate).HasColumnType("datetime");

                entity.Property(e => e.RefundTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<AdvanceDetail>(entity =>
            {
                entity.ToTable("AdvanceDetail");

                entity.Property(e => e.AdvanceDetailId).HasColumnName("AdvanceDetailID");

                entity.Property(e => e.AdvanceAmount).HasColumnType("money");

                entity.Property(e => e.AdvanceNo).HasMaxLength(50);

                entity.Property(e => e.BalanceAmount).HasColumnType("money");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.Reason).HasMaxLength(200);

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.TransactionId).HasColumnName("TransactionID");

                entity.Property(e => e.UsedAmount).HasColumnType("money");
            });

            modelBuilder.Entity<AdvanceHeader>(entity =>
            {
                entity.HasKey(e => e.AdvanceId)
                    .HasName("PK_Advance");

                entity.ToTable("AdvanceHeader");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");
            });

            modelBuilder.Entity<AllOutStanding>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("All_OutStanding");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Lbl)
                    .HasMaxLength(18)
                    .IsUnicode(false)
                    .HasColumnName("lbl");

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<AllOutStandingPatientWise>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("All_OutStanding_PatientWise");

                entity.Property(e => e.CompanyName).HasMaxLength(500);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.Lbl)
                    .HasMaxLength(18)
                    .IsUnicode(false)
                    .HasColumnName("lbl");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.PatientName).HasMaxLength(500);

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<AllOutStandingPatientWiseLedger>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("All_OutStanding_PatientWise_Ledger");

                entity.Property(e => e.CompanyName).HasMaxLength(500);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.Lbl)
                    .HasMaxLength(18)
                    .IsUnicode(false)
                    .HasColumnName("lbl");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.PatientName).HasMaxLength(500);

                entity.Property(e => e.Ptype)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("PType");

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<AppSetting>(entity =>
            {
                entity.HasKey(e => e.SettingKey);

                entity.ToTable("App_Settings");

                entity.Property(e => e.SettingKey).HasMaxLength(100);

                entity.Property(e => e.SettingValue).HasMaxLength(100);
            });

            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("AuditLog");

                entity.Property(e => e.ActionByName).HasMaxLength(250);

                entity.Property(e => e.CreatedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.EntityName).HasMaxLength(250);
            });

            modelBuilder.Entity<AuditLog1>(entity =>
            {
                entity.ToTable("AuditLogs");

                entity.Property(e => e.ActionByName).HasMaxLength(200);

                entity.Property(e => e.AdditionalInfo).HasMaxLength(500);

                entity.Property(e => e.EntityName).HasMaxLength(200);
            });

            modelBuilder.Entity<BarcodeConfigMaster>(entity =>
            {
                entity.ToTable("BarcodeConfigMaster");

                entity.Property(e => e.BarcodeData).HasMaxLength(500);

                entity.Property(e => e.Height).HasMaxLength(50);

                entity.Property(e => e.Margin).HasMaxLength(100);

                entity.Property(e => e.Padding).HasMaxLength(100);

                entity.Property(e => e.TemplateCode).HasMaxLength(50);

                entity.Property(e => e.Width).HasMaxLength(50);
            });

            modelBuilder.Entity<BarcodeConfigMasterHtmlCode>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("BarcodeConfigMaster_HtmlCode");

                entity.Property(e => e.BarcodeData).HasMaxLength(500);

                entity.Property(e => e.Height).HasMaxLength(50);

                entity.Property(e => e.Id).ValueGeneratedOnAdd();

                entity.Property(e => e.Margin).HasMaxLength(100);

                entity.Property(e => e.Padding).HasMaxLength(100);

                entity.Property(e => e.TemplateCode).HasMaxLength(50);

                entity.Property(e => e.Width).HasMaxLength(50);
            });

            modelBuilder.Entity<Bedmaster>(entity =>
            {
                entity.HasKey(e => e.BedId);

                entity.ToTable("Bedmaster");

                entity.Property(e => e.BedName).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<Bill>(entity =>
            {
                entity.HasKey(e => e.BillNo);

                entity.ToTable("Bill");

                entity.HasIndex(e => e.BillDate, "ind_BillNo")
                    .HasFillFactor(80);

                entity.HasIndex(e => e.OpdIpdId, "ind_OP_IP_ID")
                    .HasFillFactor(90);

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.ApprovalDatetime).HasColumnType("datetime");

                entity.Property(e => e.BalanceAmt).HasColumnType("money");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillMonth).HasMaxLength(10);

                entity.Property(e => e.BillPrefix).HasMaxLength(10);

                entity.Property(e => e.BillTime).HasColumnType("datetime");

                entity.Property(e => e.BillYear).HasMaxLength(10);

                entity.Property(e => e.CancelReason).HasMaxLength(500);

                entity.Property(e => e.ChConcessionAmt)
                    .HasColumnType("money")
                    .HasColumnName("Ch_ConcessionAmt");

                entity.Property(e => e.ChNetPayAmt)
                    .HasColumnType("money")
                    .HasColumnName("Ch_NetPayAmt");

                entity.Property(e => e.ChTotalAmt)
                    .HasColumnType("money")
                    .HasColumnName("Ch_TotalAmt");

                entity.Property(e => e.CompDiscAmt).HasColumnType("money");

                entity.Property(e => e.CompRefNo).HasMaxLength(20);

                entity.Property(e => e.CompanyAmt).HasColumnType("money");

                entity.Property(e => e.CompanyApprovedAmt).HasColumnType("money");

                entity.Property(e => e.CompanyName).HasMaxLength(500);

                entity.Property(e => e.CompanyRefNo).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscComments).HasMaxLength(500);

                entity.Property(e => e.DoctorName).HasMaxLength(255);

                entity.Property(e => e.GovtApprovedAmt).HasColumnType("money");

                entity.Property(e => e.GovtRefNo).HasMaxLength(20);

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.IsApproval).HasColumnName("isApproval");

                entity.Property(e => e.IsBillCheck).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsBillShrHold).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsCancelledDatetime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetPayableAmt).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PaidAmt).HasColumnType("money");

                entity.Property(e => e.PatientAmt).HasColumnType("money");

                entity.Property(e => e.PatientName).HasMaxLength(500);

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.PrintBillNo).HasMaxLength(100);

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.SalesAmount).HasColumnType("money");

                entity.Property(e => e.SpeTaxAmt)
                    .HasColumnType("money")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SpeTaxPer).HasDefaultValueSql("((0))");

                entity.Property(e => e.Sramount)
                    .HasColumnType("money")
                    .HasColumnName("SRAmount");

                entity.Property(e => e.TotalAdvanceAmount).HasColumnType("money");

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<BillDetail>(entity =>
            {
                entity.HasKey(e => e.BillDetailId)
                    .IsClustered(false);

                entity.HasIndex(e => new { e.BillNo, e.ChargesId }, "Ind_BillNo")
                    .HasFillFactor(80);

                entity.Property(e => e.ChargesId).HasColumnName("ChargesID");

                entity.HasOne(d => d.BillNoNavigation)
                    .WithMany(p => p.BillDetails)
                    .HasForeignKey(d => d.BillNo)
                    .HasConstraintName("FK_BillDetails_Bill");
            });

            modelBuilder.Entity<CasePaper>(entity =>
            {
                entity.ToTable("CasePaper");

                entity.Property(e => e.CasePaperId).HasColumnName("CasePaperID");

                entity.Property(e => e.Bmi)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BMI")
                    .IsFixedLength();

                entity.Property(e => e.Bp)
                    .HasMaxLength(50)
                    .HasColumnName("BP");

                entity.Property(e => e.Bsa)
                    .HasMaxLength(10)
                    .HasColumnName("BSA")
                    .IsFixedLength();

                entity.Property(e => e.Bsl)
                    .HasMaxLength(50)
                    .HasColumnName("BSL");

                entity.Property(e => e.Complaint).HasColumnType("text");

                entity.Property(e => e.Diagnosis).HasColumnType("text");

                entity.Property(e => e.Finding).HasColumnType("text");

                entity.Property(e => e.Hc)
                    .HasMaxLength(10)
                    .HasColumnName("HC")
                    .IsFixedLength();

                entity.Property(e => e.Height).HasMaxLength(50);

                entity.Property(e => e.Investigations).HasColumnType("text");

                entity.Property(e => e.PastHistory).HasColumnType("text");

                entity.Property(e => e.PersonalDetails).HasMaxLength(100);

                entity.Property(e => e.Pluse).HasMaxLength(50);

                entity.Property(e => e.PresentHistory).HasColumnType("text");

                entity.Property(e => e.Rr)
                    .HasMaxLength(10)
                    .HasColumnName("RR")
                    .IsFixedLength();

                entity.Property(e => e.SpO2).HasMaxLength(50);

                entity.Property(e => e.Temp)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.Weight).HasMaxLength(50);
            });

            modelBuilder.Entity<CashCounter>(entity =>
            {
                entity.ToTable("CashCounter");

                entity.Property(e => e.BillNo).HasMaxLength(100);

                entity.Property(e => e.CashCounterName).HasMaxLength(100);

                entity.Property(e => e.CashCounterType).HasMaxLength(20);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Prefix).HasMaxLength(50);
            });

            modelBuilder.Entity<ClassMaster>(entity =>
            {
                entity.HasKey(e => e.ClassId);

                entity.ToTable("ClassMaster");

                entity.Property(e => e.ClassName).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<ClinicalQuesDetail>(entity =>
            {
                entity.HasKey(e => e.ClinicalQuesDetId);

                entity.ToTable("ClinicalQuesDetail");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ResultEntry).HasMaxLength(500);

                entity.Property(e => e.SubQuesName).HasMaxLength(255);

                entity.HasOne(d => d.ClinicalQuesHeader)
                    .WithMany(p => p.ClinicalQuesDetails)
                    .HasForeignKey(d => d.ClinicalQuesHeaderId)
                    .HasConstraintName("FK_ClinicalQuesDetail_ClinicalQuesHeader");
            });

            modelBuilder.Entity<ClinicalQuesHeader>(entity =>
            {
                entity.ToTable("ClinicalQuesHeader");

                entity.Property(e => e.ClinicalQuesDate).HasColumnType("datetime");

                entity.Property(e => e.ClinicalQuesTime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.QuestionName).HasMaxLength(255);
            });

            modelBuilder.Entity<CompanyMaster>(entity =>
            {
                entity.HasKey(e => e.CompanyId);

                entity.ToTable("CompanyMaster");

                entity.Property(e => e.Address).HasMaxLength(500);

                entity.Property(e => e.CompanyName).HasMaxLength(500);

                entity.Property(e => e.CompanyShortName).HasMaxLength(50);

                entity.Property(e => e.ContactNumber).HasMaxLength(10);

                entity.Property(e => e.ContactPerson).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DayWiseCredit).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.EmailId).HasMaxLength(200);

                entity.Property(e => e.FaxNo).HasMaxLength(10);

                entity.Property(e => e.Gstin)
                    .HasMaxLength(50)
                    .HasColumnName("GSTIN");

                entity.Property(e => e.LoginWebsitePassword).HasMaxLength(50);

                entity.Property(e => e.LoginWebsiteUser).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PanNo).HasMaxLength(20);

                entity.Property(e => e.PhoneNo).HasMaxLength(10);

                entity.Property(e => e.PinNo).HasMaxLength(10);

                entity.Property(e => e.Tanno)
                    .HasMaxLength(50)
                    .HasColumnName("TANNo");

                entity.Property(e => e.Website).HasMaxLength(200);
            });

            modelBuilder.Entity<CompanyTypeMaster>(entity =>
            {
                entity.HasKey(e => e.CompanyTypeId);

                entity.ToTable("CompanyTypeMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TypeName).HasMaxLength(100);
            });

            modelBuilder.Entity<ConfigSetting>(entity =>
            {
                entity.HasKey(e => e.ConfigId)
                    .HasName("PK_ConfigSetting_1");

                entity.ToTable("ConfigSetting");

                entity.Property(e => e.AnesthetishId).HasDefaultValueSql("((0))");

                entity.Property(e => e.ChkPharmacyDue).HasColumnName("chkPharmacyDue");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FilePathLocation).HasMaxLength(100);

                entity.Property(e => e.GIppaperName)
                    .HasMaxLength(100)
                    .HasColumnName("G_IPPaperName");

                entity.Property(e => e.GIpprintName)
                    .HasMaxLength(100)
                    .HasColumnName("G_IPPrintName");

                entity.Property(e => e.GIsIppaperSetting).HasColumnName("G_IsIPPaperSetting");

                entity.Property(e => e.GIsOppaperSetting)
                    .HasMaxLength(100)
                    .HasColumnName("G_IsOPPaperSetting");

                entity.Property(e => e.GIsPharmacyPaperSetting).HasColumnName("G_IsPharmacyPaperSetting");

                entity.Property(e => e.GOppaperName)
                    .HasMaxLength(100)
                    .HasColumnName("G_OPPaperName");

                entity.Property(e => e.GOpprintName)
                    .HasMaxLength(100)
                    .HasColumnName("G_OPPrintName");

                entity.Property(e => e.GPharmacyPaperName)
                    .HasMaxLength(100)
                    .HasColumnName("G_PharmacyPaperName");

                entity.Property(e => e.GPharmacyPrintName)
                    .HasMaxLength(100)
                    .HasColumnName("G_PharmacyPrintName");

                entity.Property(e => e.GeneralSurgeonId).HasDefaultValueSql("((0))");

                entity.Property(e => e.GenerateOpbillInCashOption).HasColumnName("GenerateOPBillInCashOption");

                entity.Property(e => e.GrnpartyCounterId).HasColumnName("GRNPartyCounterId");

                entity.Property(e => e.IpdAdvanceCounterId).HasColumnName("IPD_Advance_CounterId");

                entity.Property(e => e.IpdBillingCounterId).HasColumnName("IPD_Billing_CounterId");

                entity.Property(e => e.IpdReceiptCounterId).HasColumnName("IPD_Receipt_CounterId");

                entity.Property(e => e.IpdRefundOfAdvanceCounterId).HasColumnName("IPD_Refund_of_Advance_CounterId");

                entity.Property(e => e.IpdRefundOfBillCounterId).HasColumnName("IPD_Refund_of_Bill_CounterId");

                entity.Property(e => e.IpdayCareNo).HasColumnName("IPDayCareNo");

                entity.Property(e => e.Ipdprefix)
                    .HasMaxLength(5)
                    .HasColumnName("IPDPrefix");

                entity.Property(e => e.Ipno)
                    .HasMaxLength(20)
                    .HasColumnName("IPNo");

                entity.Property(e => e.IpnoEmg).HasColumnName("IPNoEmg");

                entity.Property(e => e.Ipprefix)
                    .HasMaxLength(20)
                    .HasColumnName("IPPrefix");

                entity.Property(e => e.IsPathologistDr).HasDefaultValueSql("((0))");

                entity.Property(e => e.LabSampleNo)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NeroSurgeonId).HasDefaultValueSql("((0))");

                entity.Property(e => e.OpdAdvanceCounterId).HasColumnName("OPD_Advance_CounterId");

                entity.Property(e => e.OpdBillingCounterId).HasColumnName("OPD_Billing_CounterId");

                entity.Property(e => e.OpdReceiptCounterId).HasColumnName("OPD_Receipt_CounterId");

                entity.Property(e => e.OpdRefundAdvanceCounterId).HasColumnName("OPD_Refund_Advance_CounterId");

                entity.Property(e => e.OpdRefundBillCounterId).HasColumnName("OPD_Refund_Bill_CounterId");

                entity.Property(e => e.Opno)
                    .HasMaxLength(20)
                    .HasColumnName("OPNo");

                entity.Property(e => e.Opprefix)
                    .HasMaxLength(20)
                    .HasColumnName("OPPrefix");

                entity.Property(e => e.Otcharges).HasColumnName("OTCharges");

                entity.Property(e => e.PathDepartment).HasDefaultValueSql("((0))");

                entity.Property(e => e.PharIpadvCounterId).HasColumnName("PharIPAdvCounterId");

                entity.Property(e => e.PharmacyReceiptCounterId).HasColumnName("PharmacyReceipt_CounterId");

                entity.Property(e => e.PharmacySalesCounterId).HasColumnName("PharmacySales_CounterId");

                entity.Property(e => e.PharmacySalesReturnCounterId).HasColumnName("PharmacySalesReturn_CounterId");

                entity.Property(e => e.PopOpbillAfterVisit).HasColumnName("PopOPBillAfterVisit");

                entity.Property(e => e.PopPayAfterOpbill).HasColumnName("PopPayAfterOPBill");

                entity.Property(e => e.PrintIpdafterAdm).HasColumnName("PrintIPDAfterAdm");

                entity.Property(e => e.PrintOpdcaseAfterVisit).HasColumnName("PrintOPDCaseAfterVisit");

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.RegPrefix).HasMaxLength(20);
            });

            modelBuilder.Entity<DatabaseTableChangeLog>(entity =>
            {
                entity.ToTable("DatabaseTableChangeLog");

                entity.Property(e => e.ChangeDate).HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.EventDetails).HasColumnType("xml");

                entity.Property(e => e.EventType).HasMaxLength(100);

                entity.Property(e => e.HostName).HasMaxLength(256);

                entity.Property(e => e.LoginName).HasMaxLength(256);

                entity.Property(e => e.SchemaName).HasMaxLength(256);

                entity.Property(e => e.Sqlcommand).HasColumnName("SQLCommand");

                entity.Property(e => e.TableName).HasMaxLength(256);
            });

            modelBuilder.Entity<DbGenderMaster>(entity =>
            {
                entity.HasKey(e => e.GenderId)
                    .HasName("PK_GenderMaster");

                entity.ToTable("DB_GenderMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<DbPrefixMaster>(entity =>
            {
                entity.HasKey(e => e.PrefixId)
                    .HasName("PK_PrefixMaster");

                entity.ToTable("DB_PrefixMaster");

                entity.Property(e => e.PrefixId).HasColumnName("PrefixID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PrefixName).HasMaxLength(100);

                entity.Property(e => e.SexId).HasColumnName("SexID");
            });

            modelBuilder.Entity<DbPurposeMaster>(entity =>
            {
                entity.HasKey(e => e.PurposeId)
                    .HasName("PK_PurposeMaster");

                entity.ToTable("DB_PurposeMaster");

                entity.Property(e => e.PurposeName).HasMaxLength(100);
            });

            modelBuilder.Entity<Discharge>(entity =>
            {
                entity.ToTable("Discharge");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DischargeDate).HasColumnType("datetime");

                entity.Property(e => e.DischargeTime).HasColumnType("datetime");

                entity.Property(e => e.DischargedRmoid).HasColumnName("DischargedRMOID");

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledby).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsMrdreceived)
                    .HasColumnName("IsMRDReceived")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.MrdreceivedDate)
                    .HasColumnType("datetime")
                    .HasColumnName("MRDReceivedDate");

                entity.Property(e => e.MrdreceivedName)
                    .HasMaxLength(300)
                    .HasColumnName("MRDReceivedName");

                entity.Property(e => e.MrdreceivedTime)
                    .HasColumnType("datetime")
                    .HasColumnName("MRDReceivedTime");

                entity.Property(e => e.MrdreceivedUserId).HasColumnName("MRDReceivedUserID");

                entity.Property(e => e.UpdatedBy).HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<DischargeSummary>(entity =>
            {
                entity.ToTable("DischargeSummary");

                entity.Property(e => e.AddedByDate).HasColumnType("datetime");

                entity.Property(e => e.CarePlanTitle).HasMaxLength(100);

                entity.Property(e => e.ClaimNumber)
                    .HasMaxLength(50)
                    .IsFixedLength();

                entity.Property(e => e.ClinicalConditionOnAdmisssion).HasColumnType("text");

                entity.Property(e => e.ClinicalFinding).HasColumnType("text");

                entity.Property(e => e.ConditionAtTheTimeOfDischarge).HasColumnType("text");

                entity.Property(e => e.Diagnosis).HasColumnType("text");

                entity.Property(e => e.DischargeId).HasColumnName("DischargeID");

                entity.Property(e => e.DischargeSummaryDate).HasColumnType("datetime");

                entity.Property(e => e.DischargeSummaryTime).HasColumnType("datetime");

                entity.Property(e => e.DoctorAssistantName).HasMaxLength(100);

                entity.Property(e => e.FollowUpDescription).HasMaxLength(255);

                entity.Property(e => e.FollowUpReason).HasMaxLength(255);

                entity.Property(e => e.Followupdate).HasColumnType("datetime");

                entity.Property(e => e.History).HasColumnType("text");

                entity.Property(e => e.Icd10code)
                    .HasColumnType("text")
                    .HasColumnName("ICD10CODE");

                entity.Property(e => e.Investigation).HasColumnType("text");

                entity.Property(e => e.LifeStyle).HasColumnType("text");

                entity.Property(e => e.OpDate).HasColumnType("datetime");

                entity.Property(e => e.OpertiveNotes).HasColumnType("text");

                entity.Property(e => e.Optime)
                    .HasColumnType("datetime")
                    .HasColumnName("OPTime");

                entity.Property(e => e.OtherConDrOpinions).HasColumnType("text");

                entity.Property(e => e.PainManagementTechnique).HasColumnType("text");

                entity.Property(e => e.PreOthNumber)
                    .HasMaxLength(50)
                    .IsFixedLength();

                entity.Property(e => e.Radiology).HasColumnType("text");

                entity.Property(e => e.Remark).HasColumnType("text");

                entity.Property(e => e.SurgeryProcDone).HasColumnType("text");

                entity.Property(e => e.TreatmentAdvisedAfterDischarge).HasColumnType("text");

                entity.Property(e => e.TreatmentGiven).HasColumnType("text");

                entity.Property(e => e.UpdatedByDate).HasColumnType("datetime");

                entity.Property(e => e.WarningSymptoms).HasColumnType("text");
            });

            modelBuilder.Entity<DischargeTypeMaster>(entity =>
            {
                entity.HasKey(e => e.DischargeTypeId);

                entity.ToTable("DischargeTypeMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DischargeTypeName).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<DoctorMaster>(entity =>
            {
                entity.HasKey(e => e.DoctorId);

                entity.ToTable("DoctorMaster");

                entity.Property(e => e.AadharCardNo).HasMaxLength(20);

                entity.Property(e => e.Address).HasMaxLength(500);

                entity.Property(e => e.AgeDay)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.AgeMonth)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.AgeYear)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.City).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DateofBirth).HasColumnType("datetime");

                entity.Property(e => e.Education).HasMaxLength(200);

                entity.Property(e => e.Esino)
                    .HasMaxLength(50)
                    .HasColumnName("ESINO");

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.MahRegDate).HasColumnType("datetime");

                entity.Property(e => e.MahRegNo).HasMaxLength(50);

                entity.Property(e => e.MiddleName).HasMaxLength(50);

                entity.Property(e => e.Mobile).HasMaxLength(20);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PanCardNo).HasMaxLength(20);

                entity.Property(e => e.PassportNo).HasMaxLength(50);

                entity.Property(e => e.Phone).HasMaxLength(20);

                entity.Property(e => e.Pin).HasMaxLength(10);

                entity.Property(e => e.PrefixId).HasColumnName("PrefixID");

                entity.Property(e => e.RefDocHospitalName).HasMaxLength(50);

                entity.Property(e => e.RegDate).HasColumnType("datetime");

                entity.Property(e => e.RegNo).HasMaxLength(50);

                entity.Property(e => e.Signature).HasMaxLength(500);
            });

            modelBuilder.Entity<DoctorName>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("DoctorName");

                entity.Property(e => e.DepartmentName).HasMaxLength(50);

                entity.Property(e => e.Doctorname1)
                    .HasMaxLength(106)
                    .HasColumnName("Doctorname");
            });

            modelBuilder.Entity<DoctorShare>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("DoctorShare");

                entity.Property(e => e.Doctorshareid).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<DoctorTypeMaster>(entity =>
            {
                entity.ToTable("DoctorTypeMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoctorType).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<DocumentAiCandidate>(entity =>
            {
                entity.ToTable("DocumentAiCandidate");

                entity.HasIndex(e => new { e.JobId, e.Rank }, "UX_DocumentAiCandidate_Job_Rank")
                    .IsUnique();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.PatientName).HasMaxLength(250);

                entity.Property(e => e.RegistrationNo).HasMaxLength(120);

                entity.Property(e => e.Score).HasColumnType("decimal(7, 2)");

                entity.Property(e => e.Status)
                    .HasMaxLength(30)
                    .HasDefaultValueSql("('Suggested')");

                entity.HasOne(d => d.Job)
                    .WithMany(p => p.DocumentAiCandidates)
                    .HasForeignKey(d => d.JobId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DocumentAiCandidate_Job");
            });

            modelBuilder.Entity<DocumentAiChunk>(entity =>
            {
                entity.ToTable("DocumentAiChunk");

                entity.HasIndex(e => new { e.DocumentId, e.Id }, "IX_DocumentAiChunk_Document");

                entity.HasIndex(e => new { e.JobId, e.PageNumber, e.ChunkIndex }, "UX_DocumentAiChunk_Job_Page_Index")
                    .IsUnique();

                entity.Property(e => e.Citation).HasMaxLength(250);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EmbeddingModel).HasMaxLength(200);

                entity.HasOne(d => d.Job)
                    .WithMany(p => p.DocumentAiChunks)
                    .HasForeignKey(d => d.JobId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DocumentAiChunk_Job");
            });

            modelBuilder.Entity<DocumentAiJob>(entity =>
            {
                entity.ToTable("DocumentAiJob");

                entity.HasIndex(e => new { e.DocumentId, e.RequestedDate, e.Id }, "IX_DocumentAiJob_Document_Requested");

                entity.HasIndex(e => new { e.Status, e.QueueName, e.Priority, e.NextAttemptDate, e.LeaseExpiresDate, e.Id }, "IX_DocumentAiJob_Status_Lease");

                entity.HasIndex(e => new { e.DocumentId, e.JobType, e.IdempotencyKey }, "UX_DocumentAiJob_Idempotency")
                    .IsUnique()
                    .HasFilter("([IdempotencyKey] IS NOT NULL)");

                entity.HasIndex(e => e.ProcessingItemId, "UX_DocumentAiJob_ProcessingItem")
                    .IsUnique()
                    .HasFilter("([ProcessingItemId] IS NOT NULL)");

                entity.Property(e => e.AiProfile).HasMaxLength(100);

                entity.Property(e => e.CompletedDate).HasColumnType("datetime");

                entity.Property(e => e.ConfigurationVersion).HasMaxLength(100);

                entity.Property(e => e.EmbeddingModelName).HasMaxLength(200);

                entity.Property(e => e.HeartbeatDate).HasColumnType("datetime");

                entity.Property(e => e.IdempotencyKey).HasMaxLength(200);

                entity.Property(e => e.JobType).HasMaxLength(50);

                entity.Property(e => e.LanguagesJson).HasMaxLength(500);

                entity.Property(e => e.LastErrorCode).HasMaxLength(100);

                entity.Property(e => e.LastErrorMessage).HasMaxLength(2000);

                entity.Property(e => e.LeaseExpiresDate).HasColumnType("datetime");

                entity.Property(e => e.LeaseOwner).HasMaxLength(200);

                entity.Property(e => e.ModelName).HasMaxLength(200);

                entity.Property(e => e.NextAttemptDate).HasColumnType("datetime");

                entity.Property(e => e.Priority).HasDefaultValueSql("((100))");

                entity.Property(e => e.QueueName).HasMaxLength(50);

                entity.Property(e => e.RequestedByName).HasMaxLength(250);

                entity.Property(e => e.RequestedDate).HasColumnType("datetime");

                entity.Property(e => e.ReviewState).HasMaxLength(30);

                entity.Property(e => e.ReviewedByName).HasMaxLength(250);

                entity.Property(e => e.ReviewedDate).HasColumnType("datetime");

                entity.Property(e => e.RowVersion)
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Stage).HasMaxLength(60);

                entity.Property(e => e.StartedDate).HasColumnType("datetime");

                entity.Property(e => e.Status).HasMaxLength(30);

                entity.HasOne(d => d.Document)
                    .WithMany(p => p.DocumentAiJobs)
                    .HasForeignKey(d => d.DocumentId)
                    .HasConstraintName("FK_DocumentAiJob_DocumentFile");

                entity.HasOne(d => d.DocumentVersion)
                    .WithMany(p => p.DocumentAiJobs)
                    .HasForeignKey(d => d.DocumentVersionId)
                    .HasConstraintName("FK_DocumentAiJob_DocumentVersion");

                entity.HasOne(d => d.ProcessingItem)
                    .WithOne(p => p.DocumentAiJob)
                    .HasForeignKey<DocumentAiJob>(d => d.ProcessingItemId)
                    .HasConstraintName("FK_DocumentAiJob_ProcessingItem");
            });

            modelBuilder.Entity<DocumentAiPageResult>(entity =>
            {
                entity.ToTable("DocumentAiPageResult");

                entity.HasIndex(e => new { e.JobId, e.PageNumber }, "UX_DocumentAiPageResult_Job_Page")
                    .IsUnique();

                entity.Property(e => e.Confidence).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.ConfigurationVersion).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModelName).HasMaxLength(200);

                entity.HasOne(d => d.Job)
                    .WithMany(p => p.DocumentAiPageResults)
                    .HasForeignKey(d => d.JobId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DocumentAiPageResult_Job");
            });

            modelBuilder.Entity<DocumentAiWorkerHeartbeat>(entity =>
            {
                entity.HasKey(e => e.WorkerId);

                entity.ToTable("DocumentAiWorkerHeartbeat");

                entity.Property(e => e.WorkerId).HasMaxLength(200);

                entity.Property(e => e.ConfigurationVersion).HasMaxLength(100);

                entity.Property(e => e.HeartbeatDate).HasColumnType("datetime");

                entity.Property(e => e.Status).HasMaxLength(30);
            });

            modelBuilder.Entity<DocumentAuditLog>(entity =>
            {
                entity.ToTable("DocumentAuditLog");

                entity.HasIndex(e => new { e.DocumentId, e.ActionDate, e.Id }, "IX_DocumentAuditLog_Document_Date");

                entity.HasIndex(e => new { e.PatientId, e.AdmissionId, e.ActionDate, e.Id }, "IX_DocumentAuditLog_PatientVisit_Date");

                entity.Property(e => e.Action).HasMaxLength(30);

                entity.Property(e => e.ActionByName).HasMaxLength(250);

                entity.Property(e => e.ActionDate).HasPrecision(3);

                entity.Property(e => e.FileName).HasMaxLength(250);

                entity.Property(e => e.RegistrationNo).HasMaxLength(120);

                entity.Property(e => e.VisitNo).HasMaxLength(120);
            });

            modelBuilder.Entity<DocumentCategory>(entity =>
            {
                entity.HasIndex(e => new { e.ParentId, e.IsActive, e.IsDeleted, e.SortOrder, e.DocCategory }, "IX_DocumentCategories_Parent_Active_Deleted_Sort");

                entity.Property(e => e.Color).HasMaxLength(20);

                entity.Property(e => e.DocCategory).HasMaxLength(250);

                entity.Property(e => e.Icon).HasMaxLength(50);
            });

            modelBuilder.Entity<DocumentFile>(entity =>
            {
                entity.HasIndex(e => new { e.AdmissionId, e.DocCatId, e.DocRunningNo }, "IX_DocumentFiles_AdmissionId_DocCatId_DocRunningNo");

                entity.HasIndex(e => new { e.AdmissionId, e.DocCatId, e.IsDeleted, e.CreatedDate, e.Id }, "IX_DocumentFiles_Admission_Category_Deleted_Date");

                entity.HasIndex(e => new { e.DocCatId, e.IsDeleted, e.AdmissionId, e.CreatedDate, e.Id }, "IX_DocumentFiles_Category_Deleted_Admission_Date");

                entity.HasIndex(e => new { e.IsDeleted, e.CreatedDate, e.Id }, "IX_DocumentFiles_Deleted_Created");

                entity.HasIndex(e => e.SavedFileName, "IX_DocumentFiles_SavedFileName");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DocNo).HasMaxLength(250);

                entity.Property(e => e.DocumentType).HasMaxLength(100);

                entity.Property(e => e.FileExtension).HasMaxLength(20);

                entity.Property(e => e.FileKind).HasMaxLength(50);

                entity.Property(e => e.FileSize).HasMaxLength(50);

                entity.Property(e => e.FileTags).HasMaxLength(250);

                entity.Property(e => e.OrgFileName).HasMaxLength(250);

                entity.Property(e => e.OriginalFileName).HasMaxLength(250);

                entity.Property(e => e.PhysicalStoragePath).HasMaxLength(1000);

                entity.Property(e => e.RegistrationNo).HasMaxLength(120);

                entity.Property(e => e.SavedFileName).HasMaxLength(250);

                entity.Property(e => e.ScanUploadSource).HasMaxLength(50);

                entity.Property(e => e.UploadDateTime).HasColumnType("datetime");

                entity.Property(e => e.UploadedBy).HasMaxLength(150);

                entity.Property(e => e.VisitNo).HasMaxLength(120);

                entity.HasOne(d => d.Admission)
                    .WithMany(p => p.DocumentFiles)
                    .HasForeignKey(d => d.AdmissionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DocumentFiles_Admission");

                entity.HasOne(d => d.DocCat)
                    .WithMany(p => p.DocumentFiles)
                    .HasForeignKey(d => d.DocCatId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DocumentFiles_DocumentCategories");
            });

            modelBuilder.Entity<DocumentMetadataDefinition>(entity =>
            {
                entity.ToTable("DocumentMetadataDefinition");

                entity.HasIndex(e => new { e.HospitalId, e.UnitId, e.DocumentCategoryId, e.IsActive, e.DisplayOrder }, "IX_DocumentMetadataDefinition_Scope");

                entity.Property(e => e.CreatedByName).HasMaxLength(250);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DataType).HasMaxLength(30);

                entity.Property(e => e.EffectiveFrom).HasColumnType("datetime");

                entity.Property(e => e.EffectiveTo).HasColumnType("datetime");

                entity.Property(e => e.FieldKey).HasMaxLength(100);

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.Label).HasMaxLength(200);

                entity.Property(e => e.MaskPolicy).HasMaxLength(100);

                entity.Property(e => e.Scope).HasMaxLength(30);

                entity.Property(e => e.ValidationExpression).HasMaxLength(2000);
            });

            modelBuilder.Entity<DocumentMetadataValue>(entity =>
            {
                entity.ToTable("DocumentMetadataValue");

                entity.HasIndex(e => new { e.DefinitionId, e.DocumentVersionId }, "IX_DocumentMetadataValue_Definition");

                entity.HasIndex(e => new { e.DocumentVersionId, e.DefinitionId }, "UX_DocumentMetadataValue_Version_Definition")
                    .IsUnique();

                entity.Property(e => e.ApprovedDate).HasColumnType("datetime");

                entity.Property(e => e.Confidence).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ReviewedByName).HasMaxLength(250);

                entity.Property(e => e.Source).HasMaxLength(30);

                entity.HasOne(d => d.Definition)
                    .WithMany(p => p.DocumentMetadataValues)
                    .HasForeignKey(d => d.DefinitionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DocumentMetadataValue_Definition");

                entity.HasOne(d => d.DocumentVersion)
                    .WithMany(p => p.DocumentMetadataValues)
                    .HasForeignKey(d => d.DocumentVersionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DocumentMetadataValue_Version");
            });

            modelBuilder.Entity<DocumentProcessingBatch>(entity =>
            {
                entity.ToTable("DocumentProcessingBatch");

                entity.HasIndex(e => e.BatchNumber, "UX_DocumentProcessingBatch_BatchNumber")
                    .IsUnique();

                entity.Property(e => e.AiProfile).HasMaxLength(100);

                entity.Property(e => e.BatchNumber).HasMaxLength(50);

                entity.Property(e => e.CompletedAt).HasColumnType("datetime");

                entity.Property(e => e.CurrentFileName).HasMaxLength(250);

                entity.Property(e => e.CurrentStage).HasMaxLength(120);

                entity.Property(e => e.DuplicateAction).HasMaxLength(30);

                entity.Property(e => e.IdentificationMode)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("('StickerOnly')");

                entity.Property(e => e.LanguagesJson).HasMaxLength(500);

                entity.Property(e => e.ProcessingLevel)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("('Moderate')");

                entity.Property(e => e.Source).HasMaxLength(20);

                entity.Property(e => e.StartedAt).HasColumnType("datetime");

                entity.Property(e => e.Status).HasMaxLength(30);

                entity.Property(e => e.UploadDate).HasColumnType("datetime");

                entity.Property(e => e.UploadedByName).HasMaxLength(250);
            });

            modelBuilder.Entity<DocumentProcessingItem>(entity =>
            {
                entity.ToTable("DocumentProcessingItem");

                entity.HasIndex(e => new { e.BatchId, e.Status, e.Id }, "IX_DocumentProcessingItem_Batch_Status");

                entity.HasIndex(e => e.FileHash, "IX_DocumentProcessingItem_FileHash");

                entity.HasIndex(e => e.DocumentTrackingId, "IX_DocumentProcessingItem_Tracking");

                entity.Property(e => e.BarcodeValue).HasMaxLength(200);

                entity.Property(e => e.Category).HasMaxLength(250);

                entity.Property(e => e.Confidence).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.DetectionPreprocessingMethod).HasMaxLength(100);

                entity.Property(e => e.DocumentTrackingId).HasMaxLength(50);

                entity.Property(e => e.FileHash).HasMaxLength(64);

                entity.Property(e => e.FileName).HasMaxLength(250);

                entity.Property(e => e.Identification).HasMaxLength(20);

                entity.Property(e => e.PatientName).HasMaxLength(250);

                entity.Property(e => e.PhysicalStoragePath).HasMaxLength(1000);

                entity.Property(e => e.ProcessingLevel)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("('Moderate')");

                entity.Property(e => e.RegistrationNo).HasMaxLength(120);

                entity.Property(e => e.Status).HasMaxLength(30);

                entity.Property(e => e.SuggestedPatientName).HasMaxLength(250);

                entity.Property(e => e.SuggestedUhid).HasMaxLength(120);

                entity.Property(e => e.VisitNo).HasMaxLength(120);

                entity.HasOne(d => d.Batch)
                    .WithMany(p => p.DocumentProcessingItems)
                    .HasForeignKey(d => d.BatchId)
                    .HasConstraintName("FK_DocumentProcessingItem_Batch");
            });

            modelBuilder.Entity<DocumentRecentPatient>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.PatientId });

                entity.HasIndex(e => new { e.UserId, e.SelectedAt, e.PatientId }, "IX_DocumentRecentPatients_User_Recent");
            });

            modelBuilder.Entity<DocumentSticker>(entity =>
            {
                entity.ToTable("DocumentSticker");

                entity.HasIndex(e => new { e.PatientId, e.AdmissionId, e.CategoryId }, "IX_DocumentSticker_Patient_Visit_Category");

                entity.HasIndex(e => e.DocumentTrackingId, "UX_DocumentSticker_TrackingId")
                    .IsUnique();

                entity.Property(e => e.Category).HasMaxLength(250);

                entity.Property(e => e.DocumentTrackingId).HasMaxLength(50);

                entity.Property(e => e.GeneratedByName).HasMaxLength(250);

                entity.Property(e => e.GeneratedDate).HasColumnType("datetime");

                entity.Property(e => e.PatientName).HasMaxLength(250);

                entity.Property(e => e.RegistrationNo).HasMaxLength(120);

                entity.Property(e => e.Uhid).HasMaxLength(120);

                entity.Property(e => e.VisitNo).HasMaxLength(120);
            });

            modelBuilder.Entity<DocumentVersion>(entity =>
            {
                entity.ToTable("DocumentVersion");

                entity.HasIndex(e => new { e.DocumentId, e.CreatedDate, e.Id }, "IX_DocumentVersion_Document_Date");

                entity.HasIndex(e => new { e.DocumentId, e.VersionNumber }, "UX_DocumentVersion_Document_Number")
                    .IsUnique();

                entity.Property(e => e.ContentHash).HasMaxLength(64);

                entity.Property(e => e.CreatedByName).HasMaxLength(250);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FileLocator).HasMaxLength(1000);

                entity.Property(e => e.MimeType).HasMaxLength(150);

                entity.Property(e => e.Reason).HasMaxLength(500);

                entity.Property(e => e.Source).HasMaxLength(50);

                entity.HasOne(d => d.Document)
                    .WithMany(p => p.DocumentVersions)
                    .HasForeignKey(d => d.DocumentId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DocumentVersion_DocumentFile");

                entity.HasOne(d => d.ParentVersion)
                    .WithMany(p => p.InverseParentVersion)
                    .HasForeignKey(d => d.ParentVersionId)
                    .HasConstraintName("FK_DocumentVersion_Parent");

                entity.HasOne(d => d.ReplacesVersion)
                    .WithMany(p => p.InverseReplacesVersion)
                    .HasForeignKey(d => d.ReplacesVersionId)
                    .HasConstraintName("FK_DocumentVersion_Replaces");
            });

            modelBuilder.Entity<DynamicExecuteSchedule>(entity =>
            {
                entity.HasKey(e => e.ScheduleId)
                    .HasName("PK_DynamicEmailSchedule");

                entity.ToTable("DynamicExecuteSchedule");

                entity.Property(e => e.ExecuteTime).HasColumnType("datetime");

                entity.Property(e => e.IsDelete).HasDefaultValueSql("((0))");

                entity.Property(e => e.Query).HasMaxLength(4000);

                entity.Property(e => e.ScheduleExecuteType).HasMaxLength(50);

                entity.Property(e => e.WeekDayName).HasMaxLength(50);
            });

            modelBuilder.Entity<DynamicExecuteScheduleLog>(entity =>
            {
                entity.HasKey(e => e.SrNo);

                entity.ToTable("DynamicExecuteScheduleLog");

                entity.Property(e => e.ExecuteDateTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<EmailConfiguration>(entity =>
            {
                entity.ToTable("Email_Configuration");

                entity.Property(e => e.DisplayName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Display_Name");

                entity.Property(e => e.EmailAddress)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Email_Address");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.MailServerSmtp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MailServer_SMTP");

                entity.Property(e => e.Password).HasMaxLength(300);

                entity.Property(e => e.RequiredSquiredPasswordAuthentication)
                    .HasColumnName("Required_Squired_Password_Authentication")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ServerTimeout)
                    .HasColumnName("Server_Timeout")
                    .HasDefaultValueSql("((120))");

                entity.Property(e => e.SmtpPort)
                    .HasColumnName("SMTP_Port")
                    .HasDefaultValueSql("((25))");

                entity.Property(e => e.SmtpRequiredAuthentication)
                    .HasColumnName("SMTP_Required_Authentication")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SmtpSsl).HasColumnName("SMTP_SSL");

                entity.Property(e => e.UserName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("User_Name");
            });

            modelBuilder.Entity<EmailTemplateMaster>(entity =>
            {
                entity.ToTable("EmailTemplateMaster");

                entity.Property(e => e.Bcc).HasMaxLength(500);

                entity.Property(e => e.Cc).HasMaxLength(500);

                entity.Property(e => e.FromEmail).HasMaxLength(250);

                entity.Property(e => e.FromName).HasMaxLength(250);

                entity.Property(e => e.IsWa).HasColumnName("IsWA");

                entity.Property(e => e.MailSubject).HasMaxLength(250);

                entity.Property(e => e.SectionName).HasMaxLength(255);

                entity.Property(e => e.TemplateCode).HasMaxLength(50);

                entity.Property(e => e.ToMail).HasMaxLength(500);

                entity.Property(e => e.Wabody).HasColumnName("WABody");
            });

            modelBuilder.Entity<EmployeeMaster>(entity =>
            {
                entity.ToTable("EmployeeMaster");

                entity.Property(e => e.AcType)
                    .HasMaxLength(2)
                    .HasComment("0=Saving,1=Current");

                entity.Property(e => e.AcessCardNo).HasMaxLength(50);

                entity.Property(e => e.ApplicableFrom).HasColumnType("datetime");

                entity.Property(e => e.BankAcNo).HasMaxLength(15);

                entity.Property(e => e.BankBranchName).HasMaxLength(20);

                entity.Property(e => e.BirthDate).HasColumnType("datetime");

                entity.Property(e => e.Code).HasMaxLength(10);

                entity.Property(e => e.ConfirmationDate).HasColumnType("datetime");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DateOfJoining).HasColumnType("datetime");

                entity.Property(e => e.DateofAnniversary).HasColumnType("datetime");

                entity.Property(e => e.EmailId).HasMaxLength(20);

                entity.Property(e => e.EmpPhoto).HasColumnType("image");

                entity.Property(e => e.EmpPhotoPath).HasMaxLength(1000);

                entity.Property(e => e.EmpSign).HasColumnType("image");

                entity.Property(e => e.EmpSinPath).HasMaxLength(1000);

                entity.Property(e => e.Esino)
                    .HasMaxLength(10)
                    .HasColumnName("ESINo");

                entity.Property(e => e.FirstName).HasMaxLength(20);

                entity.Property(e => e.IsOtapplicable).HasColumnName("IsOTApplicable");

                entity.Property(e => e.Issupp)
                    .HasColumnName("issupp")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Laddress)
                    .HasMaxLength(200)
                    .HasColumnName("LAddress")
                    .HasComment("L=Local");

                entity.Property(e => e.LareaId).HasColumnName("LAreaId");

                entity.Property(e => e.LastName).HasMaxLength(20);

                entity.Property(e => e.LastWorkingDate).HasColumnType("datetime");

                entity.Property(e => e.LcityId).HasColumnName("LCityId");

                entity.Property(e => e.LcontactNo)
                    .HasMaxLength(15)
                    .HasColumnName("LContactNo");

                entity.Property(e => e.LcountryId).HasColumnName("LCountryId");

                entity.Property(e => e.LdistrictId).HasColumnName("LDistrictId");

                entity.Property(e => e.Lpin)
                    .HasMaxLength(10)
                    .HasColumnName("LPIN");

                entity.Property(e => e.LstateId).HasColumnName("LStateId");

                entity.Property(e => e.Micrno)
                    .HasMaxLength(15)
                    .HasColumnName("MICRNo");

                entity.Property(e => e.MiddleName).HasMaxLength(20);

                entity.Property(e => e.MobileNo).HasMaxLength(15);

                entity.Property(e => e.Paddress)
                    .HasMaxLength(200)
                    .HasColumnName("PAddress")
                    .HasComment("P=Permanent");

                entity.Property(e => e.Panno)
                    .HasMaxLength(15)
                    .HasColumnName("PANNo");

                entity.Property(e => e.PareaId).HasColumnName("PAreaId");

                entity.Property(e => e.PassportExpirydate).HasColumnType("datetime");

                entity.Property(e => e.PassportIssuePlace).HasMaxLength(50);

                entity.Property(e => e.PassportIssuedate).HasColumnType("datetime");

                entity.Property(e => e.Passpotno)
                    .HasMaxLength(10)
                    .HasColumnName("PASSPOTNo");

                entity.Property(e => e.PatientId).HasDefaultValueSql("((0))");

                entity.Property(e => e.PcityId).HasColumnName("PCityId");

                entity.Property(e => e.PcontactNo)
                    .HasMaxLength(15)
                    .HasColumnName("PContactNo");

                entity.Property(e => e.PcountryId).HasColumnName("PCountryId");

                entity.Property(e => e.PdistrictId).HasColumnName("PDistrictId");

                entity.Property(e => e.Pfno)
                    .HasMaxLength(15)
                    .HasColumnName("PFNo");

                entity.Property(e => e.PlaceOfBirth).HasMaxLength(50);

                entity.Property(e => e.Ppin)
                    .HasMaxLength(10)
                    .HasColumnName("PPIN")
                    .HasComment("");

                entity.Property(e => e.PstateId).HasColumnName("PStateId");

                entity.Property(e => e.ReportingTo).HasColumnName("ReportingTO");

                entity.Property(e => e.ResignReason).HasMaxLength(150);

                entity.Property(e => e.ResignationDt).HasColumnType("datetime");

                entity.Property(e => e.TelNo).HasMaxLength(15);

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.WardId).HasColumnName("WardID");
            });

            modelBuilder.Entity<EmployeeMasterDetail>(entity =>
            {
                entity.HasKey(e => e.EmployeeMasterDetId);

                entity.ToTable("EmployeeMasterDetail");

                entity.Property(e => e.AcType).HasMaxLength(2);

                entity.Property(e => e.ApplicableFrom).HasColumnType("datetime");

                entity.Property(e => e.BankAcNo).HasMaxLength(15);

                entity.Property(e => e.BankBranchName).HasMaxLength(20);

                entity.Property(e => e.BirthDate).HasColumnType("datetime");

                entity.Property(e => e.Code).HasMaxLength(10);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DateOfJoining).HasColumnType("datetime");

                entity.Property(e => e.DateofAnniversary).HasColumnType("datetime");

                entity.Property(e => e.EmailId).HasMaxLength(20);

                entity.Property(e => e.EmpPhoto).HasColumnType("image");

                entity.Property(e => e.EmpPhotoPath).HasMaxLength(1000);

                entity.Property(e => e.EmpSign).HasColumnType("image");

                entity.Property(e => e.EmpSinPath).HasMaxLength(1000);

                entity.Property(e => e.Esino)
                    .HasMaxLength(10)
                    .HasColumnName("ESINo");

                entity.Property(e => e.FirstName).HasMaxLength(20);

                entity.Property(e => e.Laddress)
                    .HasMaxLength(200)
                    .HasColumnName("LAddress");

                entity.Property(e => e.LareaId).HasColumnName("LAreaId");

                entity.Property(e => e.LastName).HasMaxLength(20);

                entity.Property(e => e.LcityId).HasColumnName("LCityId");

                entity.Property(e => e.LcontactNo)
                    .HasMaxLength(15)
                    .HasColumnName("LContactNo");

                entity.Property(e => e.LcountryId).HasColumnName("LCountryId");

                entity.Property(e => e.LdistrictId).HasColumnName("LDistrictId");

                entity.Property(e => e.Lpin)
                    .HasMaxLength(10)
                    .HasColumnName("LPIN");

                entity.Property(e => e.LstateId).HasColumnName("LStateId");

                entity.Property(e => e.Micrno)
                    .HasMaxLength(15)
                    .HasColumnName("MICRNo");

                entity.Property(e => e.MiddleName).HasMaxLength(20);

                entity.Property(e => e.MobileNo).HasMaxLength(15);

                entity.Property(e => e.Paddress)
                    .HasMaxLength(200)
                    .HasColumnName("PAddress");

                entity.Property(e => e.Panno)
                    .HasMaxLength(15)
                    .HasColumnName("PANNo");

                entity.Property(e => e.PareaId).HasColumnName("PAreaId");

                entity.Property(e => e.Passpotno)
                    .HasMaxLength(10)
                    .HasColumnName("PASSPOTNo");

                entity.Property(e => e.PcityId).HasColumnName("PCityId");

                entity.Property(e => e.PcontactNo)
                    .HasMaxLength(15)
                    .HasColumnName("PContactNo");

                entity.Property(e => e.PcountryId).HasColumnName("PCountryId");

                entity.Property(e => e.PdistrictId).HasColumnName("PDistrictId");

                entity.Property(e => e.Pfno)
                    .HasMaxLength(15)
                    .HasColumnName("PFNo");

                entity.Property(e => e.Ppin)
                    .HasMaxLength(10)
                    .HasColumnName("PPIN");

                entity.Property(e => e.PstateId).HasColumnName("PStateId");

                entity.Property(e => e.ResignationDt).HasColumnType("datetime");

                entity.Property(e => e.TelNo).HasMaxLength(15);

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.WardId).HasColumnName("WardID");
            });

            modelBuilder.Entity<EmployeeUnitMapping>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("EmployeeUnitMapping");
            });

            modelBuilder.Entity<FileMaster>(entity =>
            {
                entity.ToTable("FileMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DocName).HasMaxLength(500);

                entity.Property(e => e.DocSavedName).HasMaxLength(500);
            });

            modelBuilder.Entity<GeTIpPrescriptionItemDet>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("GeT_IP_PrescriptionItemDet");

                entity.Property(e => e.IpmedId).HasColumnName("IPMedID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.ItemName).HasMaxLength(200);

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");
            });

            modelBuilder.Entity<GeTTPrescriptionItemDet>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("GeT_t_PrescriptionItemDet");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.ItemName).HasMaxLength(200);

                entity.Property(e => e.OpdIpdIp).HasColumnName("OPD_IPD_IP");
            });

            modelBuilder.Entity<GeniusBufferresult>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("GENIUS_BUFFERRESULT");

                entity.Property(e => e.Dttime)
                    .HasColumnType("datetime")
                    .HasColumnName("DTTIME");

                entity.Property(e => e.Labno)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("LABNO");

                entity.Property(e => e.Machineid)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("MACHINEID");

                entity.Property(e => e.Machineparamid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MACHINEPARAMID");

                entity.Property(e => e.Qcflag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("QCFLAG");

                entity.Property(e => e.Result)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("RESULT");

                entity.Property(e => e.Rundate)
                    .HasColumnType("datetime")
                    .HasColumnName("RUNDATE");
            });

            modelBuilder.Entity<GeniusControl>(entity =>
            {
                entity.HasKey(e => new { e.Controlid, e.Machineid })
                    .HasName("PK_GENIUS_CONTROLS_CM");

                entity.ToTable("GENIUS_CONTROLS");

                entity.Property(e => e.Controlid)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("CONTROLID");

                entity.Property(e => e.Machineid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MACHINEID");

                entity.Property(e => e.Comments)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("COMMENTS");

                entity.Property(e => e.Controlalias)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTROLALIAS");

                entity.Property(e => e.Controlbc)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTROLBC");

                entity.Property(e => e.Controlname)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTROLNAME");

                entity.Property(e => e.Controltype)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CONTROLTYPE");

                entity.Property(e => e.Enddate)
                    .HasColumnType("datetime")
                    .HasColumnName("ENDDATE");

                entity.Property(e => e.Lotno)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("LOTNO");

                entity.Property(e => e.Mfgname)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("MFGNAME");

                entity.Property(e => e.Sampletypeid)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SAMPLETYPEID");

                entity.Property(e => e.Seqno)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("SEQNO");

                entity.Property(e => e.Startdate)
                    .HasColumnType("datetime")
                    .HasColumnName("STARTDATE");

                entity.Property(e => e.Valid)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VALID");
            });

            modelBuilder.Entity<GeniusControlparam>(entity =>
            {
                entity.HasKey(e => new { e.Controlid, e.Controlparamid, e.Machineid })
                    .HasName("PK_GENIUS_CONTROLPARAM_CCM");

                entity.ToTable("GENIUS_CONTROLPARAM");

                entity.Property(e => e.Controlid)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("CONTROLID");

                entity.Property(e => e.Controlparamid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CONTROLPARAMID");

                entity.Property(e => e.Machineid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MACHINEID");

                entity.Property(e => e.Calccv).HasColumnName("CALCCV");

                entity.Property(e => e.Calcmean).HasColumnName("CALCMEAN");

                entity.Property(e => e.Calcsd).HasColumnName("CALCSD");

                entity.Property(e => e.Controlparamname)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONTROLPARAMNAME");

                entity.Property(e => e.Cv).HasColumnName("CV");

                entity.Property(e => e.Highlimit).HasColumnName("HIGHLIMIT");

                entity.Property(e => e.Lotcv).HasColumnName("LOTCV");

                entity.Property(e => e.Lotmean).HasColumnName("LOTMEAN");

                entity.Property(e => e.Lotsd).HasColumnName("LOTSD");

                entity.Property(e => e.Lowlimit).HasColumnName("LOWLIMIT");

                entity.Property(e => e.Mean).HasColumnName("MEAN");

                entity.Property(e => e.Prece).HasColumnName("PRECE");

                entity.Property(e => e.Runcount)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("RUNCOUNT");

                entity.Property(e => e.Sampletypeid)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SAMPLETYPEID");

                entity.Property(e => e.Sd).HasColumnName("SD");

                entity.Property(e => e.Seq)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("SEQ");

                entity.Property(e => e.Unit)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("UNIT");

                entity.Property(e => e.Valid)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VALID");
            });

            modelBuilder.Entity<GeniusControltype>(entity =>
            {
                entity.HasKey(e => e.Controltype)
                    .HasName("PK_GENIUS_CONTROLTYPES_CT");

                entity.ToTable("GENIUS_CONTROLTYPES");

                entity.Property(e => e.Controltype)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CONTROLTYPE");

                entity.Property(e => e.Description)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("DESCRIPTION");

                entity.Property(e => e.Seq)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("SEQ");
            });

            modelBuilder.Entity<GeniusITable>(entity =>
            {
                entity.HasKey(e => new { e.RefVisitno, e.TestprofCode });

                entity.ToTable("GENIUS_I_TABLE");

                entity.Property(e => e.RefVisitno)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("REF_VISITNO");

                entity.Property(e => e.TestprofCode)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("TESTPROF_CODE");

                entity.Property(e => e.Adddate)
                    .HasColumnType("datetime")
                    .HasColumnName("ADDDATE");

                entity.Property(e => e.Addtime)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("ADDTIME");

                entity.Property(e => e.Admissionno)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ADMISSIONNO");

                entity.Property(e => e.Ageunit)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("AGEUNIT");

                entity.Property(e => e.BcPrinted)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BC_PRINTED");

                entity.Property(e => e.Datestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("DATESTAMP");

                entity.Property(e => e.DocName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("DOC_NAME");

                entity.Property(e => e.Gender)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("GENDER");

                entity.Property(e => e.Ipopflag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("IPOPFLAG");

                entity.Property(e => e.Labno)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("LABNO");

                entity.Property(e => e.Mresult)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MRESULT");

                entity.Property(e => e.Paramcode)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PARAMCODE");

                entity.Property(e => e.Paramname)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PARAMNAME");

                entity.Property(e => e.PatDob)
                    .HasColumnType("datetime")
                    .HasColumnName("PAT_DOB");

                entity.Property(e => e.Patage)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("PATAGE");

                entity.Property(e => e.Patfname)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PATFNAME");

                entity.Property(e => e.Patienttypeclass)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("PATIENTTYPECLASS");

                entity.Property(e => e.Patlname)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("PATLNAME");

                entity.Property(e => e.Patmname)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PATMNAME");

                entity.Property(e => e.Pinno)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("PINNO");

                entity.Property(e => e.Processed)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PROCESSED");

                entity.Property(e => e.Reqdatetime)
                    .HasColumnType("datetime")
                    .HasColumnName("REQDATETIME");

                entity.Property(e => e.Seqno)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("SEQNO");

                entity.Property(e => e.Title)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("TITLE");
            });

            modelBuilder.Entity<GeniusMachinemaster>(entity =>
            {
                entity.HasKey(e => e.Machineid)
                    .HasName("PK_GENIUS_MACHINEMASTER_M");

                entity.ToTable("GENIUS_MACHINEMASTER");

                entity.Property(e => e.Machineid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MACHINEID");

                entity.Property(e => e.Accessionno)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ACCESSIONNO");

                entity.Property(e => e.Category)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CATEGORY");

                entity.Property(e => e.Commmode)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("COMMMODE");

                entity.Property(e => e.Commport)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("COMMPORT");

                entity.Property(e => e.Compname)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("COMPNAME");

                entity.Property(e => e.Export)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("EXPORT");

                entity.Property(e => e.Graphpresent)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("GRAPHPRESENT");

                entity.Property(e => e.Graphstartchar)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("GRAPHSTARTCHAR");

                entity.Property(e => e.Issampleid)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ISSAMPLEID");

                entity.Property(e => e.Machinename)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MACHINENAME");

                entity.Property(e => e.Nooftests)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("NOOFTESTS");

                entity.Property(e => e.Settings)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("SETTINGS");

                entity.Property(e => e.Testid)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TESTID");
            });

            modelBuilder.Entity<GeniusMachineparam>(entity =>
            {
                entity.HasKey(e => new { e.Machineid, e.Machineparamid, e.Suffix, e.Paramcode })
                    .HasName("PK_GENIUS_MACHINEPARAM_MMSP");

                entity.ToTable("GENIUS_MACHINEPARAM");

                entity.Property(e => e.Machineid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MACHINEID");

                entity.Property(e => e.Machineparamid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MACHINEPARAMID");

                entity.Property(e => e.Suffix)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SUFFIX");

                entity.Property(e => e.Paramcode)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PARAMCODE");

                entity.Property(e => e.SampleType)
                    .HasMaxLength(3)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<GeniusMacid>(entity =>
            {
                entity.HasKey(e => new { e.Machineid, e.Machineparamid, e.Suffix })
                    .HasName("PK_GENIUS_MACID_MMS");

                entity.ToTable("GENIUS_MACID");

                entity.Property(e => e.Machineid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MACHINEID");

                entity.Property(e => e.Machineparamid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MACHINEPARAMID");

                entity.Property(e => e.Suffix)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SUFFIX");

                entity.Property(e => e.Assayno)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ASSAYNO");

                entity.Property(e => e.Conversion).HasColumnName("CONVERSION");

                entity.Property(e => e.Description)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DESCRIPTION");

                entity.Property(e => e.Program)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM");

                entity.Property(e => e.Rounding)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("ROUNDING");

                entity.Property(e => e.SampleType)
                    .HasMaxLength(3)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<GeniusParam>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("GENIUS_PARAM");

                entity.Property(e => e.Paramcode)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("PARAMCODE");

                entity.Property(e => e.Paramname)
                    .HasMaxLength(100)
                    .HasColumnName("PARAMNAME");
            });

            modelBuilder.Entity<GeniusQcresult>(entity =>
            {
                entity.HasKey(e => new { e.Controlid, e.Controlparamid, e.Machineid, e.Rundate, e.Runtime })
                    .HasName("PK_GENIUS_QCRESULT_CCMRR");

                entity.ToTable("GENIUS_QCRESULT");

                entity.Property(e => e.Controlid)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("CONTROLID");

                entity.Property(e => e.Controlparamid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CONTROLPARAMID");

                entity.Property(e => e.Machineid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MACHINEID");

                entity.Property(e => e.Rundate)
                    .HasColumnType("datetime")
                    .HasColumnName("RUNDATE");

                entity.Property(e => e.Runtime)
                    .HasColumnType("datetime")
                    .HasColumnName("RUNTIME");

                entity.Property(e => e.Accept)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ACCEPT");

                entity.Property(e => e.Comments)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("COMMENTS");

                entity.Property(e => e.Controlname)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTROLNAME");

                entity.Property(e => e.Controltype)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CONTROLTYPE");

                entity.Property(e => e.Enteredby)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ENTEREDBY");

                entity.Property(e => e.Entrydttime)
                    .HasColumnType("datetime")
                    .HasColumnName("ENTRYDTTIME");

                entity.Property(e => e.Lotno)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("LOTNO");

                entity.Property(e => e.Rackpos)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("RACKPOS");

                entity.Property(e => e.Rejectcomment)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("REJECTCOMMENT");

                entity.Property(e => e.Result).HasColumnName("RESULT");

                entity.Property(e => e.Resultflag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RESULTFLAG");

                entity.Property(e => e.Resulttext)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("RESULTTEXT");

                entity.Property(e => e.Ruleflag)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("RULEFLAG");

                entity.Property(e => e.Runno)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("RUNNO");

                entity.Property(e => e.Sampletypeid)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SAMPLETYPEID");

                entity.Property(e => e.Valid)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VALID");

                entity.Property(e => e.Verified)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VERIFIED");

                entity.Property(e => e.Verifiedby)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("VERIFIEDBY");

                entity.Property(e => e.Verifieddttime)
                    .HasColumnType("datetime")
                    .HasColumnName("VERIFIEDDTTIME");
            });

            modelBuilder.Entity<GeniusSampledatum>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("GENIUS_SAMPLEDATA");

                entity.Property(e => e.Description)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DESCRIPTION");

                entity.Property(e => e.Finalflag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FINALFLAG");

                entity.Property(e => e.Machineid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MACHINEID");

                entity.Property(e => e.Result)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("RESULT");

                entity.Property(e => e.Rundate)
                    .HasColumnType("datetime")
                    .HasColumnName("RUNDATE");

                entity.Property(e => e.Sampleid)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("SAMPLEID");

                entity.Property(e => e.Sdate)
                    .HasColumnType("datetime")
                    .HasColumnName("SDATE");

                entity.Property(e => e.Srno)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SRNO");

                entity.Property(e => e.Suffix)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SUFFIX");

                entity.Property(e => e.Testid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TESTID");

                entity.Property(e => e.Tmpvalue)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TMPVALUE");

                entity.Property(e => e.Transferflag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSFERFLAG");
            });

            modelBuilder.Entity<GeniusUser>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("GENIUS_USER");

                entity.Property(e => e.Password)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PASSWORD");

                entity.Property(e => e.Username)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("USERNAME");
            });

            modelBuilder.Entity<GetPrescriptionItemDet>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("Get_PrescriptionItemDet");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.ItemName).HasMaxLength(200);

                entity.Property(e => e.OpdIpdIp).HasColumnName("OPD_IPD_IP");
            });

            modelBuilder.Entity<GetSalesDraftBillItemDet>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("Get_SalesDraftBillItemDet");

                entity.Property(e => e.DsalesId).HasColumnName("DSalesId");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.ItemName).HasMaxLength(200);
            });

            modelBuilder.Entity<GroupMaster>(entity =>
            {
                entity.HasKey(e => e.GroupId);

                entity.ToTable("GroupMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.GroupName).HasMaxLength(100);

                entity.Property(e => e.IsConsolidatedDr)
                    .HasColumnName("IsConsolidatedDR")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<HelpdeskPatientComplaint>(entity =>
            {
                entity.HasKey(e => e.ComplaintId)
                    .HasName("PK__Helpdesk__489708C1E5CC440D");

                entity.ToTable("HelpdeskPatient_Complaints");

                entity.Property(e => e.ComplaintId).HasColumnName("complaintId");

                entity.Property(e => e.Address)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("address");

                entity.Property(e => e.Complaint).HasColumnName("complaint");

                entity.Property(e => e.ComplaintDate).HasColumnType("datetime");

                entity.Property(e => e.ComplaintTime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DepartmentId).HasColumnName("departmentId");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("emailId");

                entity.Property(e => e.MobileNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("mobileNo");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpdipdNo).HasColumnName("opdipdNo");

                entity.Property(e => e.PatientName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("patientName");

                entity.Property(e => e.RegId)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("regId");
            });

            modelBuilder.Entity<HimsLoginChallenge>(entity =>
            {
                entity.HasKey(e => e.ChallengeId);

                entity.ToTable("HimsLoginChallenge");

                entity.HasIndex(e => e.ExpiresAtUtc, "IX_HimsLoginChallenge_ExpiresAtUtc");

                entity.Property(e => e.ChallengeId)
                    .HasMaxLength(64)
                    .IsUnicode(false);

                entity.Property(e => e.CaptchaHash).HasMaxLength(32);

                entity.Property(e => e.ContextValue).HasMaxLength(500);

                entity.Property(e => e.Kid).HasMaxLength(100);

                entity.Property(e => e.Nonce)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<HimsLoginConfirmation>(entity =>
            {
                entity.HasKey(e => e.ConfirmationId);

                entity.ToTable("HimsLoginConfirmation");

                entity.HasIndex(e => e.ExpiresAtUtc, "IX_HimsLoginConfirmation_ExpiresAtUtc");

                entity.Property(e => e.ConfirmationId)
                    .HasMaxLength(64)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<HimsMobileSession>(entity =>
            {
                entity.HasKey(e => e.SessionId);

                entity.ToTable("HimsMobileSession");

                entity.HasIndex(e => new { e.UserId, e.ExpiresAtUtc }, "IX_HimsMobileSession_UserExpiry");

                entity.HasIndex(e => e.RefreshTokenHash, "UX_HimsMobileSession_RefreshTokenHash")
                    .IsUnique();

                entity.Property(e => e.SessionId)
                    .HasMaxLength(32)
                    .IsUnicode(false);

                entity.Property(e => e.DeviceId).HasMaxLength(128);

                entity.Property(e => e.RefreshTokenHash).HasMaxLength(32);
            });

            modelBuilder.Entity<HmsLog>(entity =>
            {
                entity.HasKey(e => e.LogNumber);

                entity.ToTable("HMS_Logs");

                entity.Property(e => e.Description).HasMaxLength(50);

                entity.Property(e => e.EndTime).HasColumnType("datetime");

                entity.Property(e => e.StartTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<HospitalMaster>(entity =>
            {
                entity.HasKey(e => e.HospitalId);

                entity.ToTable("HospitalMaster");

                entity.Property(e => e.City).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(500)
                    .HasColumnName("EmailID");

                entity.Property(e => e.HospitalAddress).HasMaxLength(500);

                entity.Property(e => e.HospitalHeaderLine).HasMaxLength(50);

                entity.Property(e => e.HospitalName).HasMaxLength(100);

                entity.Property(e => e.HospitalShortCode).HasMaxLength(10);

                entity.Property(e => e.HospitalShortName).HasMaxLength(100);

                entity.Property(e => e.IpdAdvanceCounterId).HasColumnName("IPD_Advance_CounterId");

                entity.Property(e => e.IpdAdvanceReceiptCounterId).HasColumnName("IPD_Advance_Receipt_CounterId");

                entity.Property(e => e.IpdBillingCounterId).HasColumnName("IPD_Billing_CounterId");

                entity.Property(e => e.IpdReceiptCounterId).HasColumnName("IPD_Receipt_CounterId");

                entity.Property(e => e.IpdRefundOfAdvanceCounterId).HasColumnName("IPD_Refund_of_Advance_CounterId");

                entity.Property(e => e.IpdRefundOfAdvanceReceiptCounterId).HasColumnName("IPD_Refund_of_Advance_Receipt_CounterId");

                entity.Property(e => e.IpdRefundOfBillCounterId).HasColumnName("IPD_Refund_of_Bill_CounterId");

                entity.Property(e => e.IpdRefundOfBillReceiptCounterId).HasColumnName("IPD_Refund_of_Bill_Receipt_CounterId");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpdAdvanceCounterId).HasColumnName("OPD_Advance_CounterId");

                entity.Property(e => e.OpdAdvanceReceiptCounterId).HasColumnName("OPD_Advance_Receipt_CounterId");

                entity.Property(e => e.OpdBillingCounterId).HasColumnName("OPD_Billing_CounterId");

                entity.Property(e => e.OpdReceiptCounterId).HasColumnName("OPD_Receipt_CounterId");

                entity.Property(e => e.OpdRefundAdvanceCounterId).HasColumnName("OPD_Refund_Advance_CounterId");

                entity.Property(e => e.OpdRefundBillCounterId).HasColumnName("OPD_Refund_Bill_CounterId");

                entity.Property(e => e.OpdRefundBillReceiptCounterId).HasColumnName("OPD_Refund_Bill_Receipt_CounterId");

                entity.Property(e => e.OpdRefundOfAdvanceReceiptCounterId).HasColumnName("OPD_Refund_of_Advance_Receipt_CounterId");

                entity.Property(e => e.Phone).HasMaxLength(50);

                entity.Property(e => e.Pin).HasMaxLength(10);

                entity.Property(e => e.WebSiteInfo).HasMaxLength(500);
            });

            modelBuilder.Entity<IndentDetial>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IndentDetials");

                entity.Property(e => e.ItemName).HasMaxLength(200);
            });

            modelBuilder.Entity<InitiateDischarge>(entity =>
            {
                entity.HasKey(e => e.InitateDiscId);

                entity.ToTable("initiateDischarge");

                entity.Property(e => e.AdmId).HasColumnName("AdmID");

                entity.Property(e => e.ApprovedDatetime).HasColumnType("datetime");

                entity.Property(e => e.Comments).HasMaxLength(500);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");

                entity.Property(e => e.DepartmentName).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<IpadmBedtransferSmsquery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IPAdm_Bedtransfer_SMSQuery");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.Mobile).HasMaxLength(20);

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(699)
                    .HasColumnName("SMSString");
            });

            modelBuilder.Entity<IpadmRefDoctorSmsquery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IPAdmRefDoctorSMSQuery");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.Mobile).HasMaxLength(20);

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(533)
                    .HasColumnName("SMSString");
            });

            modelBuilder.Entity<IpadmRefInfo>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IPAdmRefInfo");

                entity.Property(e => e.AdmVisitId).HasColumnName("AdmVisitID");

                entity.Property(e => e.Mobile).HasMaxLength(20);

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(678)
                    .HasColumnName("SMSString");
            });

            modelBuilder.Entity<IpadmSmsquery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IPAdmSMSQuery");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.Mobile).HasMaxLength(20);

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(695)
                    .HasColumnName("SMSString");
            });

            modelBuilder.Entity<IpadvDet>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IPAdvDet");

                entity.Property(e => e.AdvAmt).HasColumnType("money");

                entity.Property(e => e.AdvBalAmt).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");
            });

            modelBuilder.Entity<IpadvRefund>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IPAdvRefund");

                entity.Property(e => e.BankName).HasMaxLength(100);

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequeDate).HasColumnType("datetime");

                entity.Property(e => e.ChequeNo).HasMaxLength(50);

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.NeftbankMaster)
                    .HasMaxLength(50)
                    .HasColumnName("NEFTBankMaster");

                entity.Property(e => e.Neftdate)
                    .HasColumnType("datetime")
                    .HasColumnName("NEFTDate");

                entity.Property(e => e.Neftno)
                    .HasMaxLength(20)
                    .HasColumnName("NEFTNo");

                entity.Property(e => e.NeftpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("NEFTPayAmount");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.RefundAmount).HasColumnType("money");
            });

            modelBuilder.Entity<IpbedTranferSmsqueryTempleteSm>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IPBedTranferSMSQueryTemplete_SMS");

                entity.Property(e => e.DoctorMobileNo).HasMaxLength(20);

                entity.Property(e => e.DoctorName).HasMaxLength(152);

                entity.Property(e => e.FromDate).HasColumnType("datetime");

                entity.Property(e => e.FromTime).HasColumnType("datetime");

                entity.Property(e => e.FromWardBedNo).HasMaxLength(201);

                entity.Property(e => e.FromWardId).HasColumnName("FromWardID");

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.ToWardBedNo).HasMaxLength(201);

                entity.Property(e => e.ToWardId).HasColumnName("ToWardID");

                entity.Property(e => e.TodaysDate).HasMaxLength(10);

                entity.Property(e => e.TranDatetime)
                    .HasMaxLength(24)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<IpbedTransferSm>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IPBedTransferSMS");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.Mobile).HasMaxLength(20);

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(683)
                    .HasColumnName("SMSString");
            });

            modelBuilder.Entity<IpcompanyPayment>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IPCompanyPayment");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.BankName).HasMaxLength(100);

                entity.Property(e => e.CardBankName).HasMaxLength(100);

                entity.Property(e => e.CardDate).HasColumnType("datetime");

                entity.Property(e => e.CardNo).HasMaxLength(50);

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequeDate).HasColumnType("datetime");

                entity.Property(e => e.ChequeNo).HasMaxLength(50);

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.NeftbankMaster)
                    .HasMaxLength(50)
                    .HasColumnName("NEFTBankMaster");

                entity.Property(e => e.Neftdate)
                    .HasColumnType("datetime")
                    .HasColumnName("NEFTDate");

                entity.Property(e => e.Neftno)
                    .HasMaxLength(20)
                    .HasColumnName("NEFTNo");

                entity.Property(e => e.NeftpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("NEFTPayAmount");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PayAmount).HasColumnType("money");

                entity.Property(e => e.SettlementDate).HasColumnType("datetime");

                entity.Property(e => e.SettlementTime).HasColumnType("datetime");

                entity.Property(e => e.Tdsamount)
                    .HasColumnType("money")
                    .HasColumnName("TDSAmount");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.WrfAmount).HasColumnType("money");
            });

            modelBuilder.Entity<IpdDrugSchedule>(entity =>
            {
                entity.ToTable("IpdDrugSchedule");

                entity.Property(e => e.Comment).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoseTime).HasColumnType("datetime");

                entity.HasOne(d => d.MedChart)
                    .WithMany(p => p.IpdDrugSchedules)
                    .HasForeignKey(d => d.MedChartId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_IpdDrugSchedule_Admission");
            });

            modelBuilder.Entity<IpddiscRefDoctorSmsquery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IPDDiscRefDoctorSMSQuery");

                entity.Property(e => e.Mobile).HasMaxLength(20);

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(683)
                    .HasColumnName("SMSString");
            });

            modelBuilder.Entity<IpddischargeSmsquery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IPDDischargeSMSQuery");

                entity.Property(e => e.Mobile).HasMaxLength(20);

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(683)
                    .HasColumnName("SMSString");
            });

            modelBuilder.Entity<IpotbookingSmsquery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IPOTBookingSMSQuery");

                entity.Property(e => e.Mobile).HasMaxLength(20);

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(506)
                    .HasColumnName("SMSString");
            });

            modelBuilder.Entity<IpsmsqueryTempleteSm>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("IPSMSQueryTemplete_SMS");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AgeYear).HasMaxLength(10);

                entity.Property(e => e.BedName).HasMaxLength(100);

                entity.Property(e => e.Doadatetime)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("DOADatetime");

                entity.Property(e => e.DoctorMobileNo).HasMaxLength(20);

                entity.Property(e => e.DoctorName).HasMaxLength(105);

                entity.Property(e => e.Doddatetime)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("DODDatetime");

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.RefDoctorMobileNo).HasMaxLength(20);

                entity.Property(e => e.RefDoctorName).HasMaxLength(105);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.TodaysDate).HasMaxLength(10);

                entity.Property(e => e.WardName).HasMaxLength(100);
            });

            modelBuilder.Entity<LCurstkItemWiseBalQty>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("l_Curstk_ItemWise_BalQty");
            });

            modelBuilder.Entity<LMaxSupplierNameForItem>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("l_Max_SupplierNameForItem");

                entity.Property(e => e.ItemName).HasMaxLength(200);

                entity.Property(e => e.Mrp)
                    .HasColumnType("money")
                    .HasColumnName("MRP");

                entity.Property(e => e.Rate).HasColumnType("money");

                entity.Property(e => e.SupplierName).HasMaxLength(100);
            });

            modelBuilder.Entity<LoadingLog>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("loading_log");

                entity.Property(e => e.LedgerDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<LocationMaster>(entity =>
            {
                entity.HasKey(e => e.LocationId);

                entity.ToTable("LocationMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.LocationName).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<LoginManager>(entity =>
            {
                entity.HasKey(e => e.UserId);

                entity.ToTable("LoginManager");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoctorId).HasColumnName("DoctorID");

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.IsDiscApply).HasColumnName("isDiscApply");

                entity.Property(e => e.IsGrnverify)
                    .HasColumnName("IsGRNVerify")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IsPhlebotomist).HasColumnName("isPhlebotomist");

                entity.Property(e => e.IsPoinchargeVerify).HasColumnName("IsPOInchargeVerify");

                entity.Property(e => e.IsPoverify)
                    .HasColumnName("IsPOVerify")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IsRefDocEditOpt).HasDefaultValueSql("((0))");

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.LoginStatus).HasDefaultValueSql("((0))");

                entity.Property(e => e.MailDomain).HasMaxLength(50);

                entity.Property(e => e.MailId).HasMaxLength(50);

                entity.Property(e => e.MobileNo)
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.MobileToken).HasMaxLength(250);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Password).HasMaxLength(100);

                entity.Property(e => e.PharIpopt).HasColumnName("PharIPOpt");

                entity.Property(e => e.PharOpopt).HasColumnName("PharOPOpt");

                entity.Property(e => e.UserName).HasMaxLength(100);

                entity.Property(e => e.UserToken).HasMaxLength(250);
            });

            modelBuilder.Entity<LvwAddCharge>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwAddCharges");

                entity.Property(e => e.CPrice)
                    .HasColumnType("money")
                    .HasColumnName("C_Price");

                entity.Property(e => e.CQty).HasColumnName("C_qty");

                entity.Property(e => e.CTotalAmount)
                    .HasColumnType("money")
                    .HasColumnName("C_TotalAmount");

                entity.Property(e => e.Cdate)
                    .HasColumnType("datetime")
                    .HasColumnName("CDate");

                entity.Property(e => e.ChargesAddedName).HasMaxLength(100);

                entity.Property(e => e.ChargesCancelledByName).HasMaxLength(100);

                entity.Property(e => e.ChargesDate)
                    .HasMaxLength(11)
                    .IsUnicode(false);

                entity.Property(e => e.ClassName).HasMaxLength(100);

                entity.Property(e => e.CompanyServiceName).HasMaxLength(500);

                entity.Property(e => e.ConcessionAmount).HasColumnType("money");

                entity.Property(e => e.DoctorName).HasMaxLength(156);

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ServiceName).HasMaxLength(200);
            });

            modelBuilder.Entity<LvwAdmPatListForSearch>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwAdmPatListForSearch");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AdmittedDr).HasMaxLength(101);

                entity.Property(e => e.BedName).HasMaxLength(100);

                entity.Property(e => e.Doa)
                    .HasMaxLength(21)
                    .HasColumnName("DOA");

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.PatientName).HasMaxLength(302);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.RoomName).HasMaxLength(100);
            });

            modelBuilder.Entity<LvwAdmPatListForSearchAll>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwAdmPatListForSearch_All");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AdmittedDr).HasMaxLength(101);

                entity.Property(e => e.BedName).HasMaxLength(100);

                entity.Property(e => e.Doa)
                    .HasMaxLength(21)
                    .HasColumnName("DOA");

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.PatientName).HasMaxLength(302);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.RoomName).HasMaxLength(100);
            });

            modelBuilder.Entity<LvwAdmPatListForSearchRefPhaAdv>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwAdmPatListForSearch_RefPhaAdv");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AdmittedDr).HasMaxLength(101);

                entity.Property(e => e.BedName).HasMaxLength(100);

                entity.Property(e => e.Doa)
                    .HasMaxLength(21)
                    .HasColumnName("DOA");

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.PatientName).HasMaxLength(302);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.RoomName).HasMaxLength(100);
            });

            modelBuilder.Entity<LvwAdmissionList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwAdmissionList");

                entity.Property(e => e.AdmDateTime)
                    .HasMaxLength(22)
                    .IsUnicode(false);

                entity.Property(e => e.AdmissionDate).HasColumnType("datetime");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AdmissionTime).HasColumnType("datetime");

                entity.Property(e => e.AgeDay)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.AgeMonth)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.AgeYear)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.BedName).HasMaxLength(100);

                entity.Property(e => e.ClassName).HasMaxLength(100);

                entity.Property(e => e.DischargeDate).HasColumnType("datetime");

                entity.Property(e => e.DischargeTime).HasColumnType("datetime");

                entity.Property(e => e.Doa)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("DOA");

                entity.Property(e => e.DocNameId).HasColumnName("DocNameID");

                entity.Property(e => e.Doctorname).HasMaxLength(156);

                entity.Property(e => e.Dot)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("DOT");

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.HospitalId).HasColumnName("HospitalID");

                entity.Property(e => e.HospitalName).HasMaxLength(100);

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.PatientType).HasMaxLength(100);

                entity.Property(e => e.PatientTypeId).HasColumnName("PatientTypeID");

                entity.Property(e => e.PrefixName).HasMaxLength(100);

                entity.Property(e => e.RefDocName).HasMaxLength(152);

                entity.Property(e => e.RegId).HasColumnName("RegID");

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.RoomName).HasMaxLength(100);

                entity.Property(e => e.TariffName).HasMaxLength(100);
            });

            modelBuilder.Entity<LvwAdmissionListWithRegNoForPhar>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwAdmissionListWithRegNoForPhar");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AdmittedDr).HasMaxLength(101);

                entity.Property(e => e.BedName).HasMaxLength(100);

                entity.Property(e => e.Doa)
                    .HasMaxLength(21)
                    .HasColumnName("DOA");

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.PatientName).HasMaxLength(302);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.RoomName).HasMaxLength(100);
            });

            modelBuilder.Entity<LvwBill>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwBill");

                entity.Property(e => e.AdvUsdPay).HasColumnType("money");

                entity.Property(e => e.BalanceAmt).HasColumnType("money");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.CardPay).HasColumnType("money");

                entity.Property(e => e.CashPay).HasColumnType("money");

                entity.Property(e => e.ChequePay).HasColumnType("money");

                entity.Property(e => e.NeftPay).HasColumnType("money");

                entity.Property(e => e.NetPayableAmt).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PayTmpay)
                    .HasColumnType("money")
                    .HasColumnName("PayTMPay");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.RegId).HasColumnName("RegID");

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<LvwBillDateWise>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwBillDateWise");

                entity.Property(e => e.BalanceAmt).HasColumnType("money");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<LvwBillDiffQuery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("LvwBillDiffQuery");

                entity.Property(e => e.BillAmount).HasColumnType("money");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.NetChargesAmt).HasColumnType("money");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");
            });

            modelBuilder.Entity<LvwBillIpd>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwBillIPD");

                entity.Property(e => e.AdvUsdPay).HasColumnType("money");

                entity.Property(e => e.BalanceAmt).HasColumnType("money");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillTime).HasColumnType("datetime");

                entity.Property(e => e.CardPay).HasColumnType("money");

                entity.Property(e => e.CashPay).HasColumnType("money");

                entity.Property(e => e.ChequePay).HasColumnType("money");

                entity.Property(e => e.NeftPay).HasColumnType("money");

                entity.Property(e => e.NetPayableAmt).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PayTmpay)
                    .HasColumnType("money")
                    .HasColumnName("PayTMPay");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.RegId).HasColumnName("RegID");

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<LvwBillPrint>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwBillPrint");

                entity.Property(e => e.Address).HasMaxLength(200);

                entity.Property(e => e.BalAmt).HasColumnType("money");

                entity.Property(e => e.BillAmt).HasColumnType("money");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.ChargesDate).HasColumnType("datetime");

                entity.Property(e => e.ChargesId).HasColumnName("ChargesID");

                entity.Property(e => e.City).HasMaxLength(100);

                entity.Property(e => e.DocName)
                    .HasMaxLength(152)
                    .HasColumnName("DocNAme");

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PhoneNo).HasMaxLength(20);

                entity.Property(e => e.PinNo).HasMaxLength(10);

                entity.Property(e => e.ServiceName).HasMaxLength(200);
            });

            modelBuilder.Entity<LvwBillWiseMediniceTol>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwBillWiseMediniceTol");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");
            });

            modelBuilder.Entity<LvwBrowseBill>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwBrowseBills");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.NetPayableAmt).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.RegId).HasColumnName("RegID");

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<LvwBrowseBillsIpd>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwBrowseBillsIPD");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.NetPayableAmt).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.RegId).HasColumnName("RegID");

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<LvwBrowsePayment>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwBrowsePayments");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.BalanceAmt).HasColumnType("money");

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);

                entity.Property(e => e.Remark).HasMaxLength(500);

                entity.Property(e => e.TotalAmt).HasColumnType("money");

                entity.Property(e => e.UserName).HasMaxLength(201);
            });

            modelBuilder.Entity<LvwBrowsePaymentsIpd>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwBrowsePaymentsIPD");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.AgeDay)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.AgeMonth)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.AgeYear)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.BalanceAmt).HasColumnType("money");

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.City).HasMaxLength(50);

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.HospitalAddress).HasMaxLength(500);

                entity.Property(e => e.HospitalName).HasMaxLength(100);

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.NetPayableAmt).HasColumnType("money");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PatientName).HasMaxLength(406);

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.Phone).HasMaxLength(50);

                entity.Property(e => e.Pin).HasMaxLength(10);

                entity.Property(e => e.PrefixName).HasMaxLength(100);

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.Remark).HasMaxLength(500);

                entity.Property(e => e.TotalAmt).HasColumnType("money");

                entity.Property(e => e.UserName).HasMaxLength(201);
            });

            modelBuilder.Entity<LvwCanteenRequstItemDet>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwCanteenRequstItemDet");

                entity.Property(e => e.ItemName).HasMaxLength(200);

                entity.Property(e => e.Price)
                    .HasColumnType("money")
                    .HasColumnName("price");
            });

            modelBuilder.Entity<LvwChargesAmtAddDoctorWise>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwChargesAmtAddDoctorWise");

                entity.Property(e => e.DischargeDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<LvwChargesCompany>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwChargesCompany");

                entity.Property(e => e.Cdate)
                    .HasColumnType("datetime")
                    .HasColumnName("CDate");

                entity.Property(e => e.ChargesAddedName).HasMaxLength(100);

                entity.Property(e => e.ChargesCancelledByName).HasMaxLength(100);

                entity.Property(e => e.ChargesDate)
                    .HasMaxLength(11)
                    .IsUnicode(false);

                entity.Property(e => e.ClassName).HasMaxLength(100);

                entity.Property(e => e.ConcessionAmount).HasColumnType("money");

                entity.Property(e => e.DoctorName).HasMaxLength(156);

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ServiceName).HasMaxLength(200);
            });

            modelBuilder.Entity<LvwCompanyPatientApprovalInf0>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwCompanyPatientApprovalInf0");

                entity.Property(e => e.AdmissionDate).HasColumnType("datetime");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AdvBalAmt).HasColumnType("money");

                entity.Property(e => e.ApprovedAmount).HasColumnType("money");

                entity.Property(e => e.COutsideInvestAmt)
                    .HasColumnType("money")
                    .HasColumnName("C_OutsideInvestAmt");

                entity.Property(e => e.ClaimNo).HasMaxLength(100);

                entity.Property(e => e.CompDiscount).HasColumnType("money");

                entity.Property(e => e.DisallowedAmt).HasColumnType("money");

                entity.Property(e => e.DischargeDate).HasColumnType("datetime");

                entity.Property(e => e.EstimatedAmount).HasColumnType("money");

                entity.Property(e => e.FinalBillAmt).HasColumnType("money");

                entity.Property(e => e.HdiscAmt)
                    .HasColumnType("money")
                    .HasColumnName("HDiscAmt");

                entity.Property(e => e.HosApreAmt).HasColumnType("money");

                entity.Property(e => e.MedicalApreAmt).HasColumnType("money");

                entity.Property(e => e.PathApreAmt).HasColumnType("money");

                entity.Property(e => e.PharApreAmt).HasColumnType("money");

                entity.Property(e => e.PolicyNo).HasMaxLength(100);

                entity.Property(e => e.RadiApreAmt).HasColumnType("money");

                entity.Property(e => e.RecoveredByPatient).HasColumnType("money");

                entity.Property(e => e.RefundAmount).HasColumnType("money");
            });

            modelBuilder.Entity<LvwCompanyPayment>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwCompanyPayment");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.NeftpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("NEFTPayAmount");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PayAmount).HasColumnType("money");

                entity.Property(e => e.PayTmamount)
                    .HasColumnType("money")
                    .HasColumnName("PayTMAmount");

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);

                entity.Property(e => e.SettlementDate).HasColumnType("datetime");

                entity.Property(e => e.SettlementTime).HasColumnType("datetime");

                entity.Property(e => e.Tdsamount)
                    .HasColumnType("money")
                    .HasColumnName("TDSAmount");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.WrfAmount).HasColumnType("money");
            });

            modelBuilder.Entity<LvwConfigSetting>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwConfigSetting");

                entity.Property(e => e.ChkPharmacyDue).HasColumnName("chkPharmacyDue");

                entity.Property(e => e.FilePathLocation).HasMaxLength(100);

                entity.Property(e => e.GIppaperName)
                    .HasMaxLength(100)
                    .HasColumnName("G_IPPaperName");

                entity.Property(e => e.GIpprintName)
                    .HasMaxLength(100)
                    .HasColumnName("G_IPPrintName");

                entity.Property(e => e.GIsIppaperSetting).HasColumnName("G_IsIPPaperSetting");

                entity.Property(e => e.GIsOppaperSetting)
                    .HasMaxLength(100)
                    .HasColumnName("G_IsOPPaperSetting");

                entity.Property(e => e.GIsPharmacyPaperSetting).HasColumnName("G_IsPharmacyPaperSetting");

                entity.Property(e => e.GOppaperName)
                    .HasMaxLength(100)
                    .HasColumnName("G_OPPaperName");

                entity.Property(e => e.GOpprintName)
                    .HasMaxLength(100)
                    .HasColumnName("G_OPPrintName");

                entity.Property(e => e.GPharmacyPaperName)
                    .HasMaxLength(100)
                    .HasColumnName("G_PharmacyPaperName");

                entity.Property(e => e.GPharmacyPrintName)
                    .HasMaxLength(100)
                    .HasColumnName("G_PharmacyPrintName");

                entity.Property(e => e.GenerateOpbillInCashOption).HasColumnName("GenerateOPBillInCashOption");

                entity.Property(e => e.IpadvanceCounter)
                    .HasMaxLength(100)
                    .HasColumnName("IPAdvanceCounter");

                entity.Property(e => e.IpbillCounter)
                    .HasMaxLength(100)
                    .HasColumnName("IPBillCounter");

                entity.Property(e => e.IpdAdvanceCounterId).HasColumnName("IPD_Advance_CounterId");

                entity.Property(e => e.IpdBillingCounterId).HasColumnName("IPD_Billing_CounterId");

                entity.Property(e => e.IpdReceiptCounterId).HasColumnName("IPD_Receipt_CounterId");

                entity.Property(e => e.IpdRefundOfAdvanceCounterId).HasColumnName("IPD_Refund_of_Advance_CounterId");

                entity.Property(e => e.IpdRefundOfBillCounterId).HasColumnName("IPD_Refund_of_Bill_CounterId");

                entity.Property(e => e.Ipdprefix)
                    .HasMaxLength(5)
                    .HasColumnName("IPDPrefix");

                entity.Property(e => e.Ipno)
                    .HasMaxLength(20)
                    .HasColumnName("IPNo");

                entity.Property(e => e.Ipprefix)
                    .HasMaxLength(20)
                    .HasColumnName("IPPrefix");

                entity.Property(e => e.IpreceiptCounter)
                    .HasMaxLength(100)
                    .HasColumnName("IPReceiptCounter");

                entity.Property(e => e.IprefofAdvCounter)
                    .HasMaxLength(100)
                    .HasColumnName("IPRefofAdvCounter");

                entity.Property(e => e.IprefundBillCounter)
                    .HasMaxLength(100)
                    .HasColumnName("IPRefundBillCounter");

                entity.Property(e => e.OpbillCounter)
                    .HasMaxLength(100)
                    .HasColumnName("OPBillCounter");

                entity.Property(e => e.OpdAdvanceCounterId).HasColumnName("OPD_Advance_CounterId");

                entity.Property(e => e.OpdBillingCounterId).HasColumnName("OPD_Billing_CounterId");

                entity.Property(e => e.OpdReceiptCounterId).HasColumnName("OPD_Receipt_CounterId");

                entity.Property(e => e.OpdRefundAdvanceCounterId).HasColumnName("OPD_Refund_Advance_CounterId");

                entity.Property(e => e.OpdRefundBillCounterId).HasColumnName("OPD_Refund_Bill_CounterId");

                entity.Property(e => e.Opno)
                    .HasMaxLength(20)
                    .HasColumnName("OPNo");

                entity.Property(e => e.Opprefix)
                    .HasMaxLength(20)
                    .HasColumnName("OPPrefix");

                entity.Property(e => e.OpreceiptCounter)
                    .HasMaxLength(100)
                    .HasColumnName("OPReceiptCounter");

                entity.Property(e => e.OprefundOfBillCounter)
                    .HasMaxLength(100)
                    .HasColumnName("OPRefundOfBillCounter");

                entity.Property(e => e.Otcharges).HasColumnName("OTCharges");

                entity.Property(e => e.PharmacyReceiptCounterId).HasColumnName("PharmacyReceipt_CounterId");

                entity.Property(e => e.PharmacySalesCounterId).HasColumnName("PharmacySales_CounterId");

                entity.Property(e => e.PharmacySalesReturnCounterId).HasColumnName("PharmacySalesReturn_CounterId");

                entity.Property(e => e.PopOpbillAfterVisit).HasColumnName("PopOPBillAfterVisit");

                entity.Property(e => e.PopPayAfterOpbill).HasColumnName("PopPayAfterOPBill");

                entity.Property(e => e.PrintIpdafterAdm).HasColumnName("PrintIPDAfterAdm");

                entity.Property(e => e.PrintOpdcaseAfterVisit).HasColumnName("PrintOPDCaseAfterVisit");

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.RegPrefix).HasMaxLength(20);
            });

            modelBuilder.Entity<LvwCurrentAdmBed>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwCurrentAdmBed");

                entity.Property(e => e.AdmissionDate).HasColumnType("datetime");

                entity.Property(e => e.AgeYear).HasMaxLength(10);

                entity.Property(e => e.DocNameId).HasColumnName("DocNameID");

                entity.Property(e => e.DoctorName).HasMaxLength(105);

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.PatientName).HasMaxLength(404);

                entity.Property(e => e.RegNo).HasMaxLength(20);
            });

            modelBuilder.Entity<LvwCurrentAdmBedNew>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwCurrentAdmBedNew");

                entity.Property(e => e.AdmissionDate).HasColumnType("datetime");

                entity.Property(e => e.AgeYear).HasMaxLength(10);

                entity.Property(e => e.DocNameId).HasColumnName("DocNameID");

                entity.Property(e => e.DoctorName).HasMaxLength(105);

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.RegNo).HasMaxLength(20);
            });

            modelBuilder.Entity<LvwCurrentAdmissionList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("LvwCurrentAdmissionList");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.PatientName).HasMaxLength(406);

                entity.Property(e => e.RegNo).HasMaxLength(20);
            });

            modelBuilder.Entity<LvwCurrentAdmittedList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwCurrentAdmittedList");

                entity.Property(e => e.AdmissionDate).HasColumnType("datetime");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AdmissionTime).HasColumnType("datetime");

                entity.Property(e => e.BedName).HasMaxLength(100);

                entity.Property(e => e.DischargeDate).HasColumnType("datetime");

                entity.Property(e => e.DischargeTime).HasColumnType("datetime");

                entity.Property(e => e.Doa)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("DOA");

                entity.Property(e => e.DocNameId).HasColumnName("DocNameID");

                entity.Property(e => e.Doctorname).HasMaxLength(152);

                entity.Property(e => e.Dot)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("DOT");

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.HospitalId).HasColumnName("HospitalID");

                entity.Property(e => e.HospitalName).HasMaxLength(100);

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.PatientType).HasMaxLength(100);

                entity.Property(e => e.PatientTypeId).HasColumnName("PatientTypeID");

                entity.Property(e => e.PrefixName).HasMaxLength(100);

                entity.Property(e => e.RefDocName).HasMaxLength(152);

                entity.Property(e => e.RegId).HasColumnName("RegID");

                entity.Property(e => e.RoomName).HasMaxLength(100);
            });

            modelBuilder.Entity<LvwCurrentBalQtyCheck>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwCurrentBalQtyCheck");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.LandedRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRateWf)
                    .HasColumnType("money")
                    .HasColumnName("PurUnitRateWF");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");
            });

            modelBuilder.Entity<LvwDischargedList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwDischargedList");

                entity.Property(e => e.AdmissionDate).HasColumnType("datetime");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AdmissionTime).HasColumnType("datetime");

                entity.Property(e => e.BedName).HasMaxLength(100);

                entity.Property(e => e.Doa)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("DOA");

                entity.Property(e => e.DocNameId).HasColumnName("DocNameID");

                entity.Property(e => e.Doctorname).HasMaxLength(152);

                entity.Property(e => e.Dot)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("DOT");

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.HospitalId).HasColumnName("HospitalID");

                entity.Property(e => e.HospitalName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.PatientType).HasMaxLength(100);

                entity.Property(e => e.PatientTypeId).HasColumnName("PatientTypeID");

                entity.Property(e => e.PrefixName).HasMaxLength(100);

                entity.Property(e => e.RefDocName).HasMaxLength(152);

                entity.Property(e => e.RegId).HasColumnName("RegID");

                entity.Property(e => e.RoomName).HasMaxLength(100);
            });

            modelBuilder.Entity<LvwDoctorMasterList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwDoctorMasterList");

                entity.Property(e => e.Address).HasMaxLength(500);

                entity.Property(e => e.City).HasMaxLength(50);

                entity.Property(e => e.DateofBirth).HasColumnType("datetime");

                entity.Property(e => e.DepartmentName).HasMaxLength(50);

                entity.Property(e => e.DoctorType).HasMaxLength(100);

                entity.Property(e => e.Education).HasMaxLength(200);

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.MiddleName).HasMaxLength(50);

                entity.Property(e => e.Mobile).HasMaxLength(20);

                entity.Property(e => e.Phone).HasMaxLength(20);

                entity.Property(e => e.Pin).HasMaxLength(10);

                entity.Property(e => e.PrefixId).HasColumnName("PrefixID");

                entity.Property(e => e.PrefixName).HasMaxLength(100);
            });

            modelBuilder.Entity<LvwEndoscopyNote>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwEndoscopyNotes");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AnesthetishId).HasColumnName("AnesthetishID");

                entity.Property(e => e.AnesthetishId1).HasColumnName("AnesthetishID1");

                entity.Property(e => e.AnesthetishType)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Assistant).HasMaxLength(500);

                entity.Property(e => e.ClosureTechnique).HasColumnType("text");

                entity.Property(e => e.DetSpecimenForLab).HasColumnType("text");

                entity.Property(e => e.ExtraProPerformed).HasColumnType("text");

                entity.Property(e => e.FromTime).HasColumnType("datetime");

                entity.Property(e => e.Incision).HasMaxLength(1000);

                entity.Property(e => e.OperativeDiagnosis).HasColumnType("text");

                entity.Property(e => e.OperativeFindings).HasColumnType("text");

                entity.Property(e => e.OperativeProcedure).HasColumnType("text");

                entity.Property(e => e.Otdate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTDate");

                entity.Property(e => e.Otid)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("OTId");

                entity.Property(e => e.Ottime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTTime");

                entity.Property(e => e.PostOpertiveInstru).HasColumnType("text");

                entity.Property(e => e.SurgeonId).HasColumnName("SurgeonID");

                entity.Property(e => e.SurgeryName)
                    .HasMaxLength(300)
                    .HasColumnName("surgeryName");

                entity.Property(e => e.ToTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<LvwGeneralOtdetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwGeneralOTDetail");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AnesthetishId).HasColumnName("AnesthetishID");

                entity.Property(e => e.AnesthetishId1).HasColumnName("AnesthetishID1");

                entity.Property(e => e.AnesthetishType)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Assistant).HasMaxLength(500);

                entity.Property(e => e.ClosureTechnique).HasColumnType("text");

                entity.Property(e => e.DetSpecimenForLab).HasColumnType("text");

                entity.Property(e => e.ExtraProPerformed).HasColumnType("text");

                entity.Property(e => e.FromTime).HasColumnType("datetime");

                entity.Property(e => e.Incision).HasMaxLength(1000);

                entity.Property(e => e.OperativeDiagnosis).HasColumnType("text");

                entity.Property(e => e.OperativeFindings).HasColumnType("text");

                entity.Property(e => e.OperativeProcedure).HasColumnType("text");

                entity.Property(e => e.Otdate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTDate");

                entity.Property(e => e.OtgenSurId)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("OTGenSurId");

                entity.Property(e => e.Ottime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTTime");

                entity.Property(e => e.PostOpertiveInstru).HasColumnType("text");

                entity.Property(e => e.SurgeonId).HasColumnName("SurgeonID");

                entity.Property(e => e.SurgeryName)
                    .HasMaxLength(300)
                    .HasColumnName("surgeryName");

                entity.Property(e => e.ToTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<LvwGetIppatientCashAmt>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwGetIPPatientCashAmt");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.CashPay).HasColumnType("money");
            });

            modelBuilder.Entity<LvwGetIpphCashAmt>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwGetIPPhCashAmt");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.CashPay).HasColumnType("money");
            });

            modelBuilder.Entity<LvwIpconcession>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwIPConcession");

                entity.Property(e => e.BillNetPayableAmount).HasColumnType("money");

                entity.Property(e => e.BillTotalAmount).HasColumnType("money");

                entity.Property(e => e.ChargesDate)
                    .HasMaxLength(11)
                    .IsUnicode(false);

                entity.Property(e => e.ConcessionAmount).HasColumnType("money");

                entity.Property(e => e.DoctorName).HasMaxLength(152);

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.ServiceName).HasMaxLength(200);
            });

            modelBuilder.Entity<LvwIpdrefundAgainstBillList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwIPDRefundAgainstBillList");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentRemark).HasMaxLength(500);

                entity.Property(e => e.PaymentTime).HasColumnType("datetime");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.RefunDate)
                    .HasMaxLength(11)
                    .IsUnicode(false);

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.RefundDate).HasColumnType("datetime");

                entity.Property(e => e.RefundNo).HasMaxLength(20);

                entity.Property(e => e.RefundTime).HasColumnType("datetime");

                entity.Property(e => e.Remark).HasMaxLength(200);
            });

            modelBuilder.Entity<LvwIpmedicalRecordVisitde>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwIPMedicalRecordVisitde");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.Pdate)
                    .HasMaxLength(10)
                    .HasColumnName("PDate");

                entity.Property(e => e.Ptime)
                    .HasMaxLength(10)
                    .HasColumnName("PTime");
            });

            modelBuilder.Entity<LvwItemExpList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwItemExpList");

                entity.Property(e => e.ItemName).HasMaxLength(284);
            });

            modelBuilder.Entity<LvwItemWithoutBatchno>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwItemWithoutBatchno");

                entity.Property(e => e.LandedRate).HasColumnType("money");

                entity.Property(e => e.PurchaseRate).HasColumnType("money");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatPercentage).HasColumnType("money");
            });

            modelBuilder.Entity<LvwListofAdmforAdvanceRefund>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwListofAdmforAdvanceRefund");

                entity.Property(e => e.AdmissionDate).HasColumnType("datetime");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.DoctorName).HasMaxLength(101);

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");
            });

            modelBuilder.Entity<LvwMedicalCertificate>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("LvwMedicalCertificate");

                entity.Property(e => e.AccidentDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Accident_Date");

                entity.Property(e => e.AccidentTime)
                    .HasColumnType("datetime")
                    .HasColumnName("Accident_Time");

                entity.Property(e => e.AgeofInjuries).HasMaxLength(1000);

                entity.Property(e => e.AuthorityName).HasMaxLength(100);

                entity.Property(e => e.BuckleNo).HasMaxLength(50);

                entity.Property(e => e.CauseofInjuries).HasMaxLength(1000);

                entity.Property(e => e.CertificateNo).HasMaxLength(50);

                entity.Property(e => e.DetailsInjuries)
                    .HasColumnType("text")
                    .HasColumnName("Details_Injuries");

                entity.Property(e => e.Mlcdate)
                    .HasColumnType("datetime")
                    .HasColumnName("MLCDate");

                entity.Property(e => e.Mlcid).HasColumnName("MLCId");

                entity.Property(e => e.Mlcno)
                    .HasMaxLength(50)
                    .HasColumnName("MLCNo");

                entity.Property(e => e.Mlctime)
                    .HasColumnType("datetime")
                    .HasColumnName("MLCTime");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_Id");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.PoliceStation).HasMaxLength(100);

                entity.Property(e => e.ReportingDate).HasColumnType("datetime");

                entity.Property(e => e.ReportingTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<LvwObst>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwObst");

                entity.Property(e => e.AbdCircms).HasMaxLength(50);

                entity.Property(e => e.AbdCriWks).HasMaxLength(50);

                entity.Property(e => e.Anomalies).HasMaxLength(200);

                entity.Property(e => e.ApproxEddbyUsg)
                    .HasMaxLength(50)
                    .HasColumnName("ApproxEDDByUSG");

                entity.Property(e => e.ApproxWeight).HasMaxLength(50);

                entity.Property(e => e.Bpdcms)
                    .HasMaxLength(50)
                    .HasColumnName("BPDcms");

                entity.Property(e => e.Bpdwks)
                    .HasMaxLength(50)
                    .HasColumnName("BPDWks");

                entity.Property(e => e.CardiacActivity).HasMaxLength(50);

                entity.Property(e => e.CervicalLength).HasMaxLength(50);

                entity.Property(e => e.Clrwks)
                    .HasMaxLength(50)
                    .HasColumnName("CLRWks");

                entity.Property(e => e.Comments).HasMaxLength(200);

                entity.Property(e => e.Crlcms)
                    .HasMaxLength(50)
                    .HasColumnName("CRLcms");

                entity.Property(e => e.EddbyLmp)
                    .HasMaxLength(50)
                    .HasColumnName("EDDbyLMP");

                entity.Property(e => e.FemurWks).HasMaxLength(50);

                entity.Property(e => e.Femurcms).HasMaxLength(50);

                entity.Property(e => e.FetalMovements).HasMaxLength(50);

                entity.Property(e => e.Fhs)
                    .HasMaxLength(50)
                    .HasColumnName("FHS");

                entity.Property(e => e.Grade).HasMaxLength(50);

                entity.Property(e => e.HeadCriWks).HasMaxLength(50);

                entity.Property(e => e.HeadCricms).HasMaxLength(50);

                entity.Property(e => e.InternalOs)
                    .HasMaxLength(50)
                    .HasColumnName("InternalOS");

                entity.Property(e => e.Liquor).HasMaxLength(50);

                entity.Property(e => e.Lmp)
                    .HasMaxLength(50)
                    .HasColumnName("LMP");

                entity.Property(e => e.Msdcms)
                    .HasMaxLength(50)
                    .HasColumnName("MSDcms");

                entity.Property(e => e.Msdwks)
                    .HasMaxLength(50)
                    .HasColumnName("MSDWks");

                entity.Property(e => e.ObstId).HasColumnName("ObstID");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.Placenta).HasMaxLength(50);

                entity.Property(e => e.PresentationLie).HasMaxLength(50);

                entity.Property(e => e.SingleTwinPregnancyDays).HasMaxLength(50);

                entity.Property(e => e.SingleTwinPregnancyWks).HasMaxLength(50);

                entity.Property(e => e.TheFetalMaturity).HasMaxLength(50);

                entity.Property(e => e.TranDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<LvwOpdrefundAgainstBillList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwOPDRefundAgainstBillList");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentRemark).HasMaxLength(500);

                entity.Property(e => e.PaymentTime).HasColumnType("datetime");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.RefunDate)
                    .HasMaxLength(11)
                    .IsUnicode(false);

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.RefundDate).HasColumnType("datetime");

                entity.Property(e => e.RefundNo).HasMaxLength(20);

                entity.Property(e => e.RefundTime).HasColumnType("datetime");

                entity.Property(e => e.Remark).HasMaxLength(200);
            });

            modelBuilder.Entity<LvwOtbookedSmsforDrQuery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwOTBookedSMSForDrQuery");

                entity.Property(e => e.DrMobileNo).HasMaxLength(20);

                entity.Property(e => e.OtbookingId).HasColumnName("OTBookingID");

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(730)
                    .HasColumnName("SMSString");
            });

            modelBuilder.Entity<LvwOtcharge>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwOTCharges");

                entity.Property(e => e.ChargesDate).HasColumnType("datetime");

                entity.Property(e => e.ChargesId).HasColumnName("ChargesID");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.OtchargesId).HasColumnName("OTChargesId");

                entity.Property(e => e.ServiceName).HasMaxLength(200);
            });

            modelBuilder.Entity<LvwOtdetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwOTDetails");

                entity.Property(e => e.AnaDoctor).HasMaxLength(152);

                entity.Property(e => e.BirthRegNo).HasMaxLength(50);

                entity.Property(e => e.BirthTime).HasColumnType("datetime");

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.OpDate).HasColumnType("datetime");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OperationNotes).HasMaxLength(500);

                entity.Property(e => e.Optime)
                    .HasColumnType("datetime")
                    .HasColumnName("OPTime");

                entity.Property(e => e.OtdetailId).HasColumnName("OTDetailID");

                entity.Property(e => e.OtheaderNo).HasColumnName("OTHeaderNo");

                entity.Property(e => e.PaediatricionDocName).HasMaxLength(152);

                entity.Property(e => e.ProcedureName).HasMaxLength(500);

                entity.Property(e => e.SurgeonDoc).HasMaxLength(152);

                entity.Property(e => e.TheaterName).HasMaxLength(50);

                entity.Property(e => e.TranDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<LvwOtdetailsDoctorWise>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("LvwOTdetailsDoctorWise");

                entity.Property(e => e.AdmissionDate).HasColumnType("datetime");

                entity.Property(e => e.DoctorName).HasMaxLength(152);

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.OpDate).HasColumnType("datetime");

                entity.Property(e => e.Optime)
                    .HasColumnType("datetime")
                    .HasColumnName("OPTime");

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.ProcedureName).HasMaxLength(500);
            });

            modelBuilder.Entity<LvwOttableMasterList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwOTTableMasterList");

                entity.Property(e => e.LocationName).HasMaxLength(100);

                entity.Property(e => e.OttableId).HasColumnName("OTTableId");

                entity.Property(e => e.OttableName)
                    .HasMaxLength(100)
                    .HasColumnName("OTTableName");
            });

            modelBuilder.Entity<LvwPath>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwPath");

                entity.Property(e => e.ConsultantDoctorName).HasMaxLength(107);

                entity.Property(e => e.Opdno)
                    .HasMaxLength(50)
                    .HasColumnName("OPDNo");

                entity.Property(e => e.PathDate).HasColumnType("datetime");

                entity.Property(e => e.PathReportId).HasColumnName("PathReportID");

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.PatientName).HasMaxLength(404);

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.ServiceName).HasMaxLength(200);

                entity.Property(e => e.VisitDate).HasColumnType("datetime");

                entity.Property(e => e.VisitTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<LvwPathParaFill>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwPathParaFill");

                entity.Property(e => e.NormalRange).HasMaxLength(101);

                entity.Property(e => e.ParameterId).HasColumnName("ParameterID");

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<LvwPathSubTestFill>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwPathSubTestFill");

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.TestName).HasMaxLength(200);
            });

            modelBuilder.Entity<LvwPatientListAdmission>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwPatientListAdmission");

                entity.Property(e => e.Address).HasMaxLength(200);

                entity.Property(e => e.AdmissionDate).HasColumnType("datetime");

                entity.Property(e => e.AgeYear)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.DepartmentName).HasMaxLength(50);

                entity.Property(e => e.DischargeDate).HasColumnType("datetime");

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.NetPayableAmt).HasColumnType("money");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<LvwPayment>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwPayment");

                entity.Property(e => e.AdvanceUseAmount).HasColumnType("money");

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.NeftpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("NEFTPayAmount");

                entity.Property(e => e.PayTmpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("PayTMPayAmount");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<LvwPaymentCharity>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwPayment_Charity");

                entity.Property(e => e.AdvanceUseAmount).HasColumnType("money");

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.NeftpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("NEFTPayAmount");

                entity.Property(e => e.PayTmpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("PayTMPayAmount");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<LvwPaymentPharmacy>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwPaymentPharmacy");

                entity.Property(e => e.AdvanceUseAmount).HasColumnType("money");

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.NeftpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("NEFTPayAmount");

                entity.Property(e => e.PayTmamount)
                    .HasColumnType("money")
                    .HasColumnName("PayTMAMount");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<LvwPaymentPharmacyRefund>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwPaymentPharmacy_Refund");

                entity.Property(e => e.AdvanceUseAmount).HasColumnType("money");

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.NeftpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("NEFTPayAmount");

                entity.Property(e => e.PayTmamount)
                    .HasColumnType("money")
                    .HasColumnName("PayTMAMount");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<LvwPharmacyBill>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwPharmacyBills");

                entity.Property(e => e.BalanceAmount).HasColumnType("money");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PaidAmountPayment).HasColumnType("money");

                entity.Property(e => e.PatientName).HasMaxLength(201);

                entity.Property(e => e.RefundAmt).HasColumnType("money");

                entity.Property(e => e.SalesNo).HasMaxLength(50);

                entity.Property(e => e.TotalAmount).HasColumnType("money");
            });

            modelBuilder.Entity<LvwPrePostOperativeNote>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwPrePostOperativeNotes");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AnesthetishId).HasColumnName("AnesthetishID");

                entity.Property(e => e.AnesthetishId1).HasColumnName("AnesthetishID1");

                entity.Property(e => e.AnesthetishType)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Assistant).HasMaxLength(500);

                entity.Property(e => e.ClosureTechnique).HasColumnType("text");

                entity.Property(e => e.DetSpecimenForLab).HasColumnType("text");

                entity.Property(e => e.ExtraProPerformed).HasColumnType("text");

                entity.Property(e => e.FromTime).HasColumnType("datetime");

                entity.Property(e => e.Incision).HasMaxLength(1000);

                entity.Property(e => e.OperativeDiagnosis).HasColumnType("text");

                entity.Property(e => e.OperativeFindings).HasColumnType("text");

                entity.Property(e => e.OperativeProcedure).HasColumnType("text");

                entity.Property(e => e.Otdate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTDate");

                entity.Property(e => e.Otid)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("OTId");

                entity.Property(e => e.Ottime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTTime");

                entity.Property(e => e.PostOpertiveInstru).HasColumnType("text");

                entity.Property(e => e.SurgeonId).HasColumnName("SurgeonID");

                entity.Property(e => e.SurgeryName)
                    .HasMaxLength(300)
                    .HasColumnName("surgeryName");

                entity.Property(e => e.ToTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<LvwRefundOfBillIpdlist>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwRefundOfBillIPDList");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.BalanceAmt).HasColumnType("money");

                entity.Property(e => e.BilDate)
                    .HasMaxLength(11)
                    .IsUnicode(false);

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.NetPayableAmt).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<LvwRefundOfBillOpdlist>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwRefundOfBillOPDList");

                entity.Property(e => e.BalanceAmt).HasColumnType("money");

                entity.Property(e => e.BilDate)
                    .HasMaxLength(11)
                    .IsUnicode(false);

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.NetPayableAmt).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<LvwRegNoWithPrefix>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwRegNoWithPrefix");

                entity.Property(e => e.RegId).ValueGeneratedOnAdd();

                entity.Property(e => e.RegNoWithPre).HasMaxLength(30);
            });

            modelBuilder.Entity<LvwRegistrationList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwRegistrationList");

                entity.Property(e => e.Address).HasMaxLength(200);

                entity.Property(e => e.Age).HasMaxLength(10);

                entity.Property(e => e.City).HasMaxLength(100);

                entity.Property(e => e.DateofBirth).HasColumnType("datetime");

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.PatientName).HasMaxLength(404);

                entity.Property(e => e.PhoneNo).HasMaxLength(20);

                entity.Property(e => e.PinNo).HasMaxLength(10);

                entity.Property(e => e.PrefixId).HasColumnName("PrefixID");

                entity.Property(e => e.PrefixName).HasMaxLength(100);

                entity.Property(e => e.Rdate)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("RDate");

                entity.Property(e => e.RegDate).HasColumnType("datetime");

                entity.Property(e => e.RegTime).HasColumnType("datetime");

                entity.Property(e => e.RegTimeDate)
                    .HasMaxLength(10)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<LvwRetrieveDischargeSummary>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("LvwRetrieve_DischargeSummary");

                entity.Property(e => e.ClinicalFinding).HasColumnType("text");

                entity.Property(e => e.Diagnosis).HasColumnType("text");

                entity.Property(e => e.DischargeDate).HasColumnType("datetime");

                entity.Property(e => e.DischargeDoctorName1).HasMaxLength(101);

                entity.Property(e => e.DischargeDoctorName2).HasMaxLength(101);

                entity.Property(e => e.DischargeDoctorName2Education).HasMaxLength(200);

                entity.Property(e => e.DischargeDoctorName3).HasMaxLength(101);

                entity.Property(e => e.DischargeDoctorName3Education).HasMaxLength(200);

                entity.Property(e => e.DischargeSummaryTime).HasColumnType("datetime");

                entity.Property(e => e.DischargeTime).HasColumnType("datetime");

                entity.Property(e => e.DischargeTypeName).HasMaxLength(100);

                entity.Property(e => e.DoctorAssistantName).HasMaxLength(100);

                entity.Property(e => e.Dod)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("DOD");

                entity.Property(e => e.Dot)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("DOT");

                entity.Property(e => e.Education).HasMaxLength(200);

                entity.Property(e => e.Followupdate).HasColumnType("datetime");

                entity.Property(e => e.History).HasColumnType("text");

                entity.Property(e => e.Investigation).HasColumnType("text");

                entity.Property(e => e.OpDate).HasColumnType("datetime");

                entity.Property(e => e.OpertiveNotes).HasColumnType("text");

                entity.Property(e => e.Optime)
                    .HasColumnType("datetime")
                    .HasColumnName("OPTime");

                entity.Property(e => e.Remark).HasColumnType("text");

                entity.Property(e => e.TreatmentAdvisedAfterDischarge).HasColumnType("text");

                entity.Property(e => e.TreatmentGiven).HasColumnType("text");
            });

            modelBuilder.Entity<LvwRetrievePathologyResult>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvw_Retrieve_PathologyResult");

                entity.Property(e => e.DefaultValue).HasMaxLength(50);

                entity.Property(e => e.Maxvalue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalResult).HasMaxLength(152);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.PathReportId).HasColumnName("PathReportID");

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestId).HasColumnName("SubTestID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SuggestionNote).HasMaxLength(400);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<LvwRetrievePathologyResultIppatientUpdate>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvw_Retrieve_PathologyResultIPPatientUpdate");

                entity.Property(e => e.AdmissionDate).HasColumnType("datetime");

                entity.Property(e => e.AdmissionTime).HasColumnType("datetime");

                entity.Property(e => e.AgeYear)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.CategoryId).HasColumnName("CategoryID");

                entity.Property(e => e.CategoryName).HasMaxLength(50);

                entity.Property(e => e.CompanyName).HasMaxLength(500);

                entity.Property(e => e.ConsultantDocName).HasMaxLength(101);

                entity.Property(e => e.FootNote).HasMaxLength(400);

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.MachineName).HasMaxLength(200);

                entity.Property(e => e.NormalRange).HasMaxLength(50);

                entity.Property(e => e.ParameterId).HasColumnName("ParameterID");

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.PathResultDr1).HasMaxLength(101);

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.PisNumeric).HasColumnName("PIsNumeric");

                entity.Property(e => e.PrintParameterName).HasMaxLength(100);

                entity.Property(e => e.PrintTestName).HasMaxLength(200);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.ResultValue).HasMaxLength(500);

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SubTestNamePrint).HasMaxLength(200);

                entity.Property(e => e.SuggestionNote).HasMaxLength(500);

                entity.Property(e => e.TechniqueName).HasMaxLength(200);

                entity.Property(e => e.TestId).HasColumnName("TestID");

                entity.Property(e => e.TestName).HasMaxLength(200);
            });

            modelBuilder.Entity<LvwRetrievePathologyResultMachineUpload>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvw_Retrieve_PathologyResult_MachineUpload");

                entity.Property(e => e.DefaultValue).HasMaxLength(500);

                entity.Property(e => e.Description)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DESCRIPTION");

                entity.Property(e => e.Maxvalue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalResult).HasMaxLength(152);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParameterId).HasColumnName("ParameterID");

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.PathReportId).HasColumnName("PathReportID");

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.Result).HasMaxLength(500);

                entity.Property(e => e.Rundate)
                    .HasColumnType("datetime")
                    .HasColumnName("RUNDATE");

                entity.Property(e => e.Sampleid)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("SAMPLEID");

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestId).HasColumnName("SubTestID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SuggestionNote).HasMaxLength(400);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.TestRunDate).HasMaxLength(10);

                entity.Property(e => e.Tmpvalue)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TMPVALUE");

                entity.Property(e => e.Transferflag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSFERFLAG");

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<LvwRetrievePathologyResultUpdate>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvw_Retrieve_PathologyResultUpdate");

                entity.Property(e => e.AgeYear)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.CategoryId).HasColumnName("CategoryID");

                entity.Property(e => e.CategoryName).HasMaxLength(50);

                entity.Property(e => e.CompanyName).HasMaxLength(500);

                entity.Property(e => e.ConsultantDocName).HasMaxLength(101);

                entity.Property(e => e.FootNote).HasMaxLength(400);

                entity.Property(e => e.MachineName).HasMaxLength(200);

                entity.Property(e => e.NormalRange).HasMaxLength(50);

                entity.Property(e => e.Opdno)
                    .HasMaxLength(50)
                    .HasColumnName("OPDNo");

                entity.Property(e => e.ParameterId).HasColumnName("ParameterID");

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.PathResultDr1).HasMaxLength(101);

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.PisNumeric).HasColumnName("PIsNumeric");

                entity.Property(e => e.PrintParameterName).HasMaxLength(100);

                entity.Property(e => e.PrintTestName).HasMaxLength(200);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.ResultValue).HasMaxLength(500);

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SubTestNamePrint).HasMaxLength(200);

                entity.Property(e => e.SuggestionNote).HasMaxLength(400);

                entity.Property(e => e.TechniqueName).HasMaxLength(200);

                entity.Property(e => e.TestId).HasColumnName("TestID");

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.VisitDate).HasColumnType("datetime");

                entity.Property(e => e.VisitTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<LvwRtrvPathologyResultIpwithAge>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwRtrv_PathologyResultIPWithAge");

                entity.Property(e => e.AgeType).HasMaxLength(11);

                entity.Property(e => e.DefaultValue).HasMaxLength(500);

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalResult).HasMaxLength(155);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.PathReportId).HasColumnName("PathReportID");

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestId).HasColumnName("SubTestID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SuggestionNote).HasMaxLength(400);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<LvwRtrvPathologyResultIpwithAgeMachineUpload>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwRtrv_PathologyResultIPWithAge_MachineUpload");

                entity.Property(e => e.AgeType).HasMaxLength(10);

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalResult).HasMaxLength(155);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.PathReportId).HasColumnName("PathReportID");

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.RegNo)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Result)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Rundate)
                    .HasColumnType("datetime")
                    .HasColumnName("RUNDATE");

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestId).HasColumnName("SubTestID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SuggestionNote).HasMaxLength(400);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.Tmpvalue)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TMPVALUE");

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<LvwRtrvPathologyResultOpwithAge>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwRtrv_PathologyResultOPWithAge");

                entity.Property(e => e.AgeType).HasMaxLength(10);

                entity.Property(e => e.DefaultValue).HasMaxLength(500);

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalResult).HasMaxLength(155);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.PathReportId).HasColumnName("PathReportID");

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestId).HasColumnName("SubTestID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SuggestionNote).HasMaxLength(400);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<LvwRtrvPathologyResultOpwithAgeMachineUpload>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwRtrv_PathologyResultOPWithAge_MachineUpload");

                entity.Property(e => e.AgeType).HasMaxLength(10);

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalRange).HasMaxLength(155);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.RegNo)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ResultValue)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Rundate)
                    .HasColumnType("datetime")
                    .HasColumnName("RUNDATE");

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SuggestionNote).HasMaxLength(400);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.Tmpvalue)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TMPVALUE");

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<LvwSalesBatchNo>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwSalesBatchNo");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");
            });

            modelBuilder.Entity<LvwSalesGstissue>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwSalesGSTISSUE");

                entity.Property(e => e.Acgstamt).HasColumnName("ACGSTAmt");

                entity.Property(e => e.AcgstamtDiff).HasColumnName("ACGSTAmtDiff");

                entity.Property(e => e.Cgstamt)
                    .HasColumnType("money")
                    .HasColumnName("CGSTAmt");

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.GrossAmount).HasColumnType("money");

                entity.Property(e => e.Mrpamount)
                    .HasColumnType("money")
                    .HasColumnName("MRPAmount");

                entity.Property(e => e.SalesNo).HasMaxLength(50);

                entity.Property(e => e.Sgstamt)
                    .HasColumnType("money")
                    .HasColumnName("SGSTAmt");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");
            });

            modelBuilder.Entity<LvwServiceMasterList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwServiceMasterList");

                entity.Property(e => e.GroupName).HasMaxLength(100);

                entity.Property(e => e.ServiceName).HasMaxLength(200);

                entity.Property(e => e.ServiceShortDesc).HasMaxLength(200);

                entity.Property(e => e.TariffName).HasMaxLength(100);
            });

            modelBuilder.Entity<LvwServicePriceList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwServicePriceList");

                entity.Property(e => e.ClassName).HasMaxLength(100);

                entity.Property(e => e.ClassRate).HasColumnType("money");

                entity.Property(e => e.GroupName).HasMaxLength(100);

                entity.Property(e => e.ServiceName).HasMaxLength(200);
            });

            modelBuilder.Entity<LvwSonography>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwSonography");

                entity.Property(e => e.Comment).HasMaxLength(500);

                entity.Property(e => e.Liver).HasMaxLength(500);

                entity.Property(e => e.LtKideny).HasMaxLength(500);

                entity.Property(e => e.LtOvary).HasMaxLength(500);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.Pancrea).HasMaxLength(500);

                entity.Property(e => e.RtKidney).HasMaxLength(500);

                entity.Property(e => e.RtOvary).HasMaxLength(500);

                entity.Property(e => e.Spleen).HasMaxLength(500);

                entity.Property(e => e.TranDate).HasColumnType("datetime");

                entity.Property(e => e.Uterus).HasMaxLength(500);
            });

            modelBuilder.Entity<LvwStaffRefSmsquery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwStaffRefSMSQuery");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(646)
                    .HasColumnName("SMSString");
            });

            modelBuilder.Entity<LvwSubTest>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwSubTest");

                entity.Property(e => e.ParameterId).HasColumnName("ParameterID");

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.SubTestId).HasColumnName("SubTestID");

                entity.Property(e => e.TestName).HasMaxLength(200);
            });

            modelBuilder.Entity<LvwVisitAppPatientForSmsquery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwVisitAppPatientForSMSQuery");

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(575)
                    .HasColumnName("SMSString");
            });

            modelBuilder.Entity<LvwVisitDetailsForCasePaper>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwVisitDetailsForCasePaper");

                entity.Property(e => e.Address).HasMaxLength(200);

                entity.Property(e => e.Age).HasMaxLength(36);

                entity.Property(e => e.Bp)
                    .HasMaxLength(50)
                    .HasColumnName("BP");

                entity.Property(e => e.Bsa)
                    .HasMaxLength(10)
                    .HasColumnName("BSA")
                    .IsFixedLength();

                entity.Property(e => e.Bsl)
                    .HasMaxLength(50)
                    .HasColumnName("BSL");

                entity.Property(e => e.CasePaperId).HasColumnName("CasePaperID");

                entity.Property(e => e.Complaint).HasColumnType("text");

                entity.Property(e => e.DepartmentName).HasMaxLength(50);

                entity.Property(e => e.Diagnosis).HasColumnType("text");

                entity.Property(e => e.DocName).HasMaxLength(156);

                entity.Property(e => e.Education).HasMaxLength(200);

                entity.Property(e => e.Finding).HasColumnType("text");

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.Hc)
                    .HasMaxLength(10)
                    .HasColumnName("HC")
                    .IsFixedLength();

                entity.Property(e => e.Height).HasMaxLength(50);

                entity.Property(e => e.Investigations).HasColumnType("text");

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.MahRegNo).HasMaxLength(50);

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.Opdno)
                    .HasMaxLength(50)
                    .HasColumnName("OPDNo");

                entity.Property(e => e.PastHistory).HasColumnType("text");

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.PersonalDetails).HasMaxLength(100);

                entity.Property(e => e.Pluse).HasMaxLength(50);

                entity.Property(e => e.PresentHistory).HasColumnType("text");

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.Rr)
                    .HasMaxLength(10)
                    .HasColumnName("RR")
                    .IsFixedLength();

                entity.Property(e => e.SexId).HasColumnName("SexID");

                entity.Property(e => e.SpO2).HasMaxLength(50);

                entity.Property(e => e.Temp)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.VisitDate)
                    .HasMaxLength(11)
                    .IsUnicode(false);

                entity.Property(e => e.VisitTime).HasColumnType("datetime");

                entity.Property(e => e.Weight).HasMaxLength(50);
            });

            modelBuilder.Entity<LvwVisitDetailsList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwVisitDetailsList");

                entity.Property(e => e.Doctorname).HasMaxLength(152);

                entity.Property(e => e.DvisitDate)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("DVisitDate");

                entity.Property(e => e.HospitalName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.PatientName).HasMaxLength(302);

                entity.Property(e => e.PatientType).HasMaxLength(100);

                entity.Property(e => e.RefDocId).HasColumnName("RefDocID");

                entity.Property(e => e.RefDocName).HasMaxLength(152);

                entity.Property(e => e.VisitDate).HasColumnType("datetime");

                entity.Property(e => e.VisitTime)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.VistDateTime)
                    .HasMaxLength(22)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<LvwVisitRefDocForSmsquery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwVisitRefDocForSMSQuery");

                entity.Property(e => e.RefDocMobileNo).HasMaxLength(20);

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(601)
                    .HasColumnName("SMSString");
            });

            modelBuilder.Entity<LvwWardDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("lvwWardDetails");

                entity.Property(e => e.ClassId).HasColumnName("ClassID");

                entity.Property(e => e.ClassName).HasMaxLength(100);

                entity.Property(e => e.LocationName).HasMaxLength(100);

                entity.Property(e => e.RoomName).HasMaxLength(100);
            });

            modelBuilder.Entity<MAdmissionType>(entity =>
            {
                entity.HasKey(e => e.AdmissiontypeId);

                entity.ToTable("M_AdmissionType");

                entity.Property(e => e.AdmissiontypeName)
                    .HasMaxLength(100)
                    .HasColumnName("[AdmissiontypeName");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MAllergyMaster>(entity =>
            {
                entity.HasKey(e => e.AllergyId);

                entity.ToTable("M_AllergyMaster");

                entity.HasIndex(e => e.AllergyCode, "UQ_M_AllergyMaster_AllergyCode")
                    .IsUnique();

                entity.Property(e => e.Active)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.AllergyCode).HasMaxLength(50);

                entity.Property(e => e.AllergyName).HasMaxLength(255);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Reaction).HasMaxLength(255);
            });

            modelBuilder.Entity<MAnaesthesiaTypeMaster>(entity =>
            {
                entity.HasKey(e => e.AnestTypeId);

                entity.ToTable("M_AnaesthesiaTypeMaster");

                entity.Property(e => e.AnaesthesiaType).HasMaxLength(50);
            });

            modelBuilder.Entity<MAppWhatsAppDly>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("m_APP_WhatsApp_Dly");

                entity.Property(e => e.IpadvCollection)
                    .HasColumnType("money")
                    .HasColumnName("IPAdvCollection");

                entity.Property(e => e.IpadvRefund)
                    .HasColumnType("money")
                    .HasColumnName("IPAdvRefund");

                entity.Property(e => e.Ipcollection)
                    .HasColumnType("money")
                    .HasColumnName("IPCollection");

                entity.Property(e => e.Iprefund)
                    .HasColumnType("money")
                    .HasColumnName("IPRefund");

                entity.Property(e => e.Opcollection)
                    .HasColumnType("money")
                    .HasColumnName("OPCollection");

                entity.Property(e => e.Oprefund)
                    .HasColumnType("money")
                    .HasColumnName("OPRefund");

                entity.Property(e => e.PharAdvCollection).HasColumnType("money");

                entity.Property(e => e.PharAdvRefund).HasColumnType("money");

                entity.Property(e => e.PharCollection).HasColumnType("money");

                entity.Property(e => e.PharPhRefund).HasColumnType("money");

                entity.Property(e => e.VitCnt).HasColumnName("VitCNT");
            });

            modelBuilder.Entity<MAreaMaster>(entity =>
            {
                entity.HasKey(e => e.AreaId)
                    .HasName("PK_M_AreaMaster_1");

                entity.ToTable("M_AreaMaster");

                entity.Property(e => e.AreaName).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MAssignItemToDrug>(entity =>
            {
                entity.HasKey(e => e.AssignId);

                entity.ToTable("M_AssignItemToDrug");

                entity.HasOne(d => d.Drug)
                    .WithMany(p => p.MAssignItemToDrugs)
                    .HasForeignKey(d => d.DrugId)
                    .HasConstraintName("FK_M_AssignItemToDrug_M_ItemDrugTypeMaster");

                entity.HasOne(d => d.Item)
                    .WithMany(p => p.MAssignItemToDrugs)
                    .HasForeignKey(d => d.ItemId)
                    .HasConstraintName("FK_M_AssignItemToDrug_M_ItemMaster");
            });

            modelBuilder.Entity<MAssignItemToStore>(entity =>
            {
                entity.HasKey(e => e.AssignId);

                entity.ToTable("M_AssignItemToStore");

                entity.HasOne(d => d.Item)
                    .WithMany(p => p.MAssignItemToStores)
                    .HasForeignKey(d => d.ItemId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_AssignItemToStore_M_ItemMaster");

                entity.HasOne(d => d.Store)
                    .WithMany(p => p.MAssignItemToStores)
                    .HasForeignKey(d => d.StoreId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_AssignItemToStore_M_StoreMaster");
            });

            modelBuilder.Entity<MAssignSupplierToStore>(entity =>
            {
                entity.HasKey(e => e.AssignId);

                entity.ToTable("M_AssignSupplierToStore");

                entity.HasOne(d => d.Store)
                    .WithMany(p => p.MAssignSupplierToStores)
                    .HasForeignKey(d => d.StoreId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_AssignSupplierToStore_M_StoreMaster");

                entity.HasOne(d => d.Supplier)
                    .WithMany(p => p.MAssignSupplierToStores)
                    .HasForeignKey(d => d.SupplierId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_AssignSupplierToStore_M_SupplierMaster");
            });

            modelBuilder.Entity<MAutoServiceList>(entity =>
            {
                entity.HasKey(e => e.SysId);

                entity.ToTable("M_AutoServiceList");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MBankMaster>(entity =>
            {
                entity.HasKey(e => e.BankId);

                entity.ToTable("M_BankMaster");

                entity.Property(e => e.BankName)
                    .HasMaxLength(100)
                    .IsFixedLength();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MCampMaster>(entity =>
            {
                entity.HasKey(e => e.CampId);

                entity.ToTable("M_CampMaster");

                entity.Property(e => e.CampLocation).HasMaxLength(100);

                entity.Property(e => e.CampName).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MCanItemMaster>(entity =>
            {
                entity.HasKey(e => e.ItemId);

                entity.ToTable("M_CanItemMaster");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.Cgst).HasColumnName("CGST");

                entity.Property(e => e.ConversionFactor).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EmpPrice).HasColumnType("money");

                entity.Property(e => e.Igst).HasColumnName("IGST");

                entity.Property(e => e.ItemName).HasMaxLength(200);

                entity.Property(e => e.ItemShortName).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Price).HasColumnType("money");

                entity.Property(e => e.ProdLocation).HasMaxLength(100);

                entity.Property(e => e.PurchaseUomid).HasColumnName("PurchaseUOMId");

                entity.Property(e => e.Sgst).HasColumnName("SGST");
            });

            modelBuilder.Entity<MCertificateMaster>(entity =>
            {
                entity.HasKey(e => e.CertificateId);

                entity.ToTable("M_CertificateMaster");

                entity.Property(e => e.CertificateName).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MCertificateTemplateMaster>(entity =>
            {
                entity.HasKey(e => e.TemplateId);

                entity.ToTable("M_CertificateTemplateMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MCityMaster>(entity =>
            {
                entity.HasKey(e => e.CityId);

                entity.ToTable("M_CityMaster");

                entity.Property(e => e.CityName).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DistrictLgdcode)
                    .HasMaxLength(10)
                    .HasColumnName("DistrictLGDCode");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.StateCode).HasMaxLength(10);
            });

            modelBuilder.Entity<MClassMaster>(entity =>
            {
                entity.HasKey(e => e.ClassId);

                entity.ToTable("M_ClassMaster");

                entity.Property(e => e.ClassName).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TemplateDescName).HasColumnType("text");
            });

            modelBuilder.Entity<MCompanyEmployeInfo>(entity =>
            {
                entity.HasKey(e => e.ExecutiveId);

                entity.ToTable("M_CompanyEmployeInfo");

                entity.Property(e => e.Address).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DateOfJoin).HasColumnType("datetime");

                entity.Property(e => e.EmailId).HasMaxLength(255);

                entity.Property(e => e.ExperienceYear).HasMaxLength(30);

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.MiddleName).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Pfno).HasColumnName("PFNO");

                entity.Property(e => e.PreviousSalary).HasMaxLength(30);
            });

            modelBuilder.Entity<MCompanyExecutiveInfo>(entity =>
            {
                entity.ToTable("M_CompanyExecutiveInfo");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Company)
                    .WithMany(p => p.MCompanyExecutiveInfos)
                    .HasForeignKey(d => d.CompanyId)
                    .HasConstraintName("FK_M_CompanyExecutiveInfo_CompanyMaster");
            });

            modelBuilder.Entity<MCompanyServiceAssignMaster>(entity =>
            {
                entity.HasKey(e => e.CompanyAssignId);

                entity.ToTable("M_CompanyServiceAssignMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MCompanyWiseServiceDiscount>(entity =>
            {
                entity.HasKey(e => e.CompServiceDetailId);

                entity.ToTable("M_CompanyWiseServiceDiscount");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscountAmount).HasColumnType("money");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MComplaintMaster>(entity =>
            {
                entity.HasKey(e => e.ComplaintId);

                entity.ToTable("M_ComplaintMaster");

                entity.Property(e => e.ComplaintDescr).HasMaxLength(50);
            });

            modelBuilder.Entity<MConcessionReasonMaster>(entity =>
            {
                entity.HasKey(e => e.ConcessionId);

                entity.ToTable("M_ConcessionReasonMaster");

                entity.Property(e => e.ConcessionReason).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MConsentMaster>(entity =>
            {
                entity.HasKey(e => e.ConsentId);

                entity.ToTable("M_ConsentMaster");

                entity.Property(e => e.ConsentName).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MConstant>(entity =>
            {
                entity.HasKey(e => e.ConstantId);

                entity.ToTable("M_Constants");

                entity.Property(e => e.ConstantType).HasMaxLength(50);

                entity.Property(e => e.CreatedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.UpdatedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<MCountryMaster>(entity =>
            {
                entity.HasKey(e => e.CountryId);

                entity.ToTable("M_CountryMaster");

                entity.Property(e => e.CountryName).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MCouponTemplateDetail>(entity =>
            {
                entity.HasKey(e => e.CouponTemplateId);

                entity.ToTable("M_CouponTemplateDetails");

                entity.Property(e => e.CouponDescription).HasMaxLength(255);

                entity.Property(e => e.CouponName).HasMaxLength(255);

                entity.Property(e => e.CouponPrice).HasColumnType("money");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PackageType).HasMaxLength(100);

                entity.Property(e => e.Price).HasColumnType("money");
            });

            modelBuilder.Entity<MCreditReasonMaster>(entity =>
            {
                entity.HasKey(e => e.CreditId);

                entity.ToTable("M_CreditReasonMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreditReason).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MCurrencyMaster>(entity =>
            {
                entity.HasKey(e => e.CurrencyId);

                entity.ToTable("M_CurrencyMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CurrencyName).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MDepartmentMaster>(entity =>
            {
                entity.HasKey(e => e.DepartmentId);

                entity.ToTable("M_DepartmentMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DepartmentName).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MDiagnosisMaster>(entity =>
            {
                entity.HasKey(e => e.DiagnosisId);

                entity.ToTable("M_DiagnosisMaster");

                entity.Property(e => e.DiagnosisDescr).HasMaxLength(50);
            });

            modelBuilder.Entity<MDietCategoryMaster>(entity =>
            {
                entity.HasKey(e => e.DietCategoryId);

                entity.ToTable("M_DietCategoryMaster");

                entity.HasIndex(e => e.CategoryCode, "UQ_M_DietCategoryMaster_CategoryCode")
                    .IsUnique();

                entity.Property(e => e.CategoryCode).HasMaxLength(100);

                entity.Property(e => e.CategoryName).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Description).HasMaxLength(500);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MDietChartDetail>(entity =>
            {
                entity.HasKey(e => e.DietChartDetId);

                entity.ToTable("M_DietChartDetails");

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");
            });

            modelBuilder.Entity<MDietChartMaster>(entity =>
            {
                entity.HasKey(e => e.DietChartId);

                entity.ToTable("M_DietChartMaster");

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.DietChartDescription).HasMaxLength(250);

                entity.Property(e => e.DietChartName).HasMaxLength(250);

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");
            });

            modelBuilder.Entity<MDietMenuDetailMaster>(entity =>
            {
                entity.HasKey(e => e.MenuDetId);

                entity.ToTable("M_DietMenuDetailMaster");

                entity.Property(e => e.Active)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.DietMenu)
                    .WithMany(p => p.MDietMenuDetailMasters)
                    .HasForeignKey(d => d.DietMenuId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_DietMenuDetailMaster_M_DietMenuMaster");
            });

            modelBuilder.Entity<MDietMenuMaster>(entity =>
            {
                entity.HasKey(e => e.DietMenuId);

                entity.ToTable("M_DietMenuMaster");

                entity.HasIndex(e => e.DietMenuCode, "UQ_M_DietMenuMaster_DietMenuCode")
                    .IsUnique();

                entity.Property(e => e.Active)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.Calories).HasMaxLength(50);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DietMenuCode).HasMaxLength(50);

                entity.Property(e => e.DietMenuName).HasMaxLength(255);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Protein).HasMaxLength(50);

                entity.Property(e => e.Texture).HasMaxLength(50);
            });

            modelBuilder.Entity<MDietRestrictionMaster>(entity =>
            {
                entity.HasKey(e => e.RestrictionId);

                entity.ToTable("M_DietRestrictionMaster");

                entity.Property(e => e.Active)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Description).HasMaxLength(500);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.RestrictionCode).HasMaxLength(50);

                entity.Property(e => e.RestrictionName).HasMaxLength(50);
            });

            modelBuilder.Entity<MDietTypeMaster>(entity =>
            {
                entity.HasKey(e => e.DietTypeId);

                entity.ToTable("M_DietTypeMaster");

                entity.Property(e => e.DietTypeId).HasColumnName("DietTypeID");

                entity.Property(e => e.Active)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Description).HasMaxLength(500);

                entity.Property(e => e.DietCode).HasMaxLength(50);

                entity.Property(e => e.DietName).HasMaxLength(255);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(500);

                entity.Property(e => e.ShortName).HasMaxLength(100);
            });

            modelBuilder.Entity<MDoctorChargesDetail>(entity =>
            {
                entity.HasKey(e => e.DocChargeId);

                entity.ToTable("M_DoctorChargesDetails");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Price).HasColumnType("money");

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.MDoctorChargesDetails)
                    .HasForeignKey(d => d.DoctorId)
                    .HasConstraintName("FK_M_DoctorChargesDetails_DoctorMaster");
            });

            modelBuilder.Entity<MDoctorDepartmentDet>(entity =>
            {
                entity.HasKey(e => e.DocDeptId);

                entity.ToTable("M_DoctorDepartmentDet");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MDoctorDepartmentDets)
                    .HasForeignKey(d => d.DepartmentId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_DoctorDepartmentDet_M_DepartmentMaster");

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.MDoctorDepartmentDets)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_DoctorDepartmentDet_DoctorMaster");
            });

            modelBuilder.Entity<MDoctorExecutiveLinkInfo>(entity =>
            {
                entity.ToTable("M_DoctorExecutiveLinkInfo");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MDoctorExperienceDetail>(entity =>
            {
                entity.HasKey(e => e.DocExpId);

                entity.ToTable("M_DoctorExperienceDetails");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Designation).HasMaxLength(100);

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.HospitalName).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.StartDate).HasColumnType("datetime");

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.MDoctorExperienceDetails)
                    .HasForeignKey(d => d.DoctorId)
                    .HasConstraintName("FK_M_DoctorExperienceDetails_DoctorMaster");
            });

            modelBuilder.Entity<MDoctorHouseManMaster>(entity =>
            {
                entity.HasKey(e => e.DocHousmanId)
                    .HasName("PK_DoctorHouseManMaster");

                entity.ToTable("M_DoctorHouseManMaster");

                entity.Property(e => e.Address).HasMaxLength(500);

                entity.Property(e => e.City).HasMaxLength(50);

                entity.Property(e => e.DateofBirth).HasColumnType("datetime");

                entity.Property(e => e.Education).HasMaxLength(200);

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.MiddleName).HasMaxLength(50);

                entity.Property(e => e.Mobile).HasMaxLength(20);

                entity.Property(e => e.Phone).HasMaxLength(20);

                entity.Property(e => e.Pin).HasMaxLength(10);

                entity.Property(e => e.PrefixId).HasColumnName("PrefixID");
            });

            modelBuilder.Entity<MDoctorLeaveDetail>(entity =>
            {
                entity.HasKey(e => e.DocLeaveId);

                entity.ToTable("M_DoctorLeaveDetails");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Reason)
                    .HasMaxLength(250)
                    .HasColumnName("reason");

                entity.Property(e => e.StartDate).HasColumnType("datetime");

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.MDoctorLeaveDetails)
                    .HasForeignKey(d => d.DoctorId)
                    .HasConstraintName("FK_M_DoctorLeaveDetails_DoctorMaster");
            });

            modelBuilder.Entity<MDoctorNotesTemplateMaster>(entity =>
            {
                entity.HasKey(e => e.DocNoteTempId);

                entity.ToTable("M_DoctorNotesTemplateMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DocsTempName).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MDoctorPerGroupWiseMaster>(entity =>
            {
                entity.HasKey(e => e.DocShareId)
                    .HasName("PK_M_DoctorPerGroup");

                entity.ToTable("M_DoctorPerGroupWiseMaster");

                entity.Property(e => e.ServicePercentage).HasColumnType("numeric(18, 0)");
            });

            modelBuilder.Entity<MDoctorPerMaster>(entity =>
            {
                entity.HasKey(e => e.DoctorShareId);

                entity.ToTable("M_DoctorPerMaster");

                entity.Property(e => e.DocShrTypeS)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.OpIpType).HasColumnName("Op_IP_Type");

                entity.Property(e => e.ServiceAmount).HasColumnType("money");

                entity.Property(e => e.ServicePercentage).HasColumnType("numeric(18, 0)");
            });

            modelBuilder.Entity<MDoctorQualificationDetail>(entity =>
            {
                entity.HasKey(e => e.DocQualfiId);

                entity.ToTable("M_DoctorQualificationDetails");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PassingYear).HasMaxLength(10);

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.MDoctorQualificationDetails)
                    .HasForeignKey(d => d.DoctorId)
                    .HasConstraintName("FK_M_DoctorQualificationDetails_DoctorMaster");
            });

            modelBuilder.Entity<MDoctorScheduleDetail>(entity =>
            {
                entity.HasKey(e => e.DocSchedId);

                entity.ToTable("M_DoctorScheduleDetails");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EndTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ScheduleDays).HasMaxLength(50);

                entity.Property(e => e.StartTime).HasColumnType("datetime");

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.MDoctorScheduleDetails)
                    .HasForeignKey(d => d.DoctorId)
                    .HasConstraintName("FK_M_DoctorScheduleDetails_DoctorMaster");
            });

            modelBuilder.Entity<MDoctorSignPageDetail>(entity =>
            {
                entity.HasKey(e => e.DocSignId);

                entity.ToTable("M_DoctorSignPageDetails");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.MDoctorSignPageDetails)
                    .HasForeignKey(d => d.DoctorId)
                    .HasConstraintName("FK_M_DoctorSignPageDetails_DoctorMaster");
            });

            modelBuilder.Entity<MDoseMaster>(entity =>
            {
                entity.HasKey(e => e.DoseId);

                entity.ToTable("M_DoseMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoseName).HasMaxLength(200);

                entity.Property(e => e.DoseNameInEnglish).HasMaxLength(500);

                entity.Property(e => e.DoseNameInMarathi).HasMaxLength(500);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MDriverMaster>(entity =>
            {
                entity.HasKey(e => e.DriverId)
                    .HasName("PK__M_Driver__F1B1CD047A9E3423");

                entity.ToTable("M_DriverMaster");

                entity.Property(e => e.Address)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.CityName).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DateOfBirth).HasColumnType("date");

                entity.Property(e => e.DriverName)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.JoinDate).HasColumnType("date");

                entity.Property(e => e.LicenceNo)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.MobileNo)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MDrugMaster>(entity =>
            {
                entity.HasKey(e => e.DrugId);

                entity.ToTable("M_DrugMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DrugName).HasMaxLength(200);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MEmployeeDepartmentMaster>(entity =>
            {
                entity.HasKey(e => e.EmpDepartmentId);

                entity.ToTable("M_EmployeeDepartmentMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EmpDepartmentName).HasMaxLength(255);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MEmployeeDesignationMaster>(entity =>
            {
                entity.HasKey(e => e.EmpDesignationId);

                entity.ToTable("M_EmployeeDesignationMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EmpDesignationName).HasMaxLength(255);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MExaminationMaster>(entity =>
            {
                entity.HasKey(e => e.ExaminationId);

                entity.ToTable("M_ExaminationMaster");

                entity.Property(e => e.ExaminationDescr).HasMaxLength(50);
            });

            modelBuilder.Entity<MExpensesCategoryMaster>(entity =>
            {
                entity.HasKey(e => e.ExpCatId);

                entity.ToTable("M_ExpensesCategoryMaster");

                entity.Property(e => e.CategoryName)
                    .HasMaxLength(100)
                    .IsFixedLength();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MExpensesHeadMaster>(entity =>
            {
                entity.HasKey(e => e.ExpHedId);

                entity.ToTable("M_ExpensesHeadMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.HeadName)
                    .HasMaxLength(100)
                    .IsFixedLength();

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MExternalDoctorMaster>(entity =>
            {
                entity.HasKey(e => e.ExtDoctorId);

                entity.ToTable("M_ExternalDoctorMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoctorName).HasMaxLength(200);

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MFeedbackQuestion>(entity =>
            {
                entity.HasKey(e => e.FeedbackId);

                entity.ToTable("M_FeedbackQuestion");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FeedbackQuestion).HasMaxLength(500);

                entity.Property(e => e.FeedbackQuestionMarathi).HasMaxLength(500);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MFeedingRouteMaster>(entity =>
            {
                entity.HasKey(e => e.FeedingRouteId);

                entity.ToTable("M_FeedingRouteMaster");

                entity.HasIndex(e => e.FeedingRouteCode, "UQ_M_FeedingRouteMaster_FeedingRouteCode")
                    .IsUnique();

                entity.Property(e => e.Active)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Description).HasMaxLength(500);

                entity.Property(e => e.FeedingRouteCode).HasMaxLength(50);

                entity.Property(e => e.FeedingRouteName).HasMaxLength(255);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MFoodCategoryMaster>(entity =>
            {
                entity.HasKey(e => e.FoodCategoryId);

                entity.ToTable("M_FoodCategoryMaster");

                entity.HasIndex(e => e.FoodCategoryCode, "UQ_M_FoodCategoryMaster_Code")
                    .IsUnique();

                entity.Property(e => e.Active)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FoodCategoryCode).HasMaxLength(50);

                entity.Property(e => e.FoodCategoryName).HasMaxLength(255);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MFoodItemMaster>(entity =>
            {
                entity.HasKey(e => e.FoodItemId);

                entity.ToTable("M_FoodItemMaster");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FoodCode).HasMaxLength(50);

                entity.Property(e => e.FoodName).HasMaxLength(225);

                entity.Property(e => e.LocalName).HasMaxLength(225);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MFoodPreferenceMaster>(entity =>
            {
                entity.HasKey(e => e.FoodPreferenceId);

                entity.ToTable("M_FoodPreferenceMaster");

                entity.HasIndex(e => e.FoodPreferenceCode, "UQ_M_FoodPreferenceMaster_Code")
                    .IsUnique();

                entity.Property(e => e.Active)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FoodPreferenceCode).HasMaxLength(50);

                entity.Property(e => e.FoodPreferenceName).HasMaxLength(255);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MGenericMaster>(entity =>
            {
                entity.HasKey(e => e.GenericId);

                entity.ToTable("M_GenericMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.GenericName).HasMaxLength(500);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MHsncodeMaster>(entity =>
            {
                entity.HasKey(e => e.HsncodeId)
                    .HasName("PK__M_HSNCod__10A18E4749EDF712");

                entity.ToTable("M_HSNCode_Master");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.EffectiveFrom)
                    .HasColumnType("datetime")
                    .HasColumnName("effective_from");

                entity.Property(e => e.EffectiveTo)
                    .HasColumnType("datetime")
                    .HasColumnName("effective_to");

                entity.Property(e => e.GstRate)
                    .HasColumnName("gst_rate")
                    .HasDefaultValueSql("((0.00))");

                entity.Property(e => e.HsncodeName)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.UnitOfMeasure)
                    .HasMaxLength(50)
                    .HasColumnName("unit_of_measure");
            });

            modelBuilder.Entity<MIcdDiagnosisMaster>(entity =>
            {
                entity.HasKey(e => e.Icdid)
                    .HasName("PK__M_ICD_Di__8A2BBBA406B3D64D");

                entity.ToTable("M_ICD_Diagnosis_Master");

                entity.Property(e => e.Icdid).HasColumnName("ICDId");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Icdcode)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ICDCode");

                entity.Property(e => e.Icdversion)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ICDVersion");

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ShortName).HasMaxLength(500);
            });

            modelBuilder.Entity<MIcdcdeMainMaster>(entity =>
            {
                entity.HasKey(e => e.IcdcdeMid);

                entity.ToTable("M_ICDCdeMainMaster");

                entity.Property(e => e.IcdcdeMid).HasColumnName("ICDCdeMId");

                entity.Property(e => e.IcdcodeName)
                    .HasMaxLength(1000)
                    .HasColumnName("ICDCodeName");
            });

            modelBuilder.Entity<MIcdcodingMaster>(entity =>
            {
                entity.HasKey(e => e.IcdcodingId);

                entity.ToTable("M_ICDCodingMaster");

                entity.Property(e => e.IcdcodingId).HasColumnName("ICDCodingId");

                entity.Property(e => e.Icdcode)
                    .HasMaxLength(100)
                    .HasColumnName("ICDCode");

                entity.Property(e => e.IcdcodeName)
                    .HasMaxLength(1000)
                    .HasColumnName("ICDCodeName");

                entity.Property(e => e.MainIcdcdeId).HasColumnName("MainICDCdeId");
            });

            modelBuilder.Entity<MInstructionMaster>(entity =>
            {
                entity.HasKey(e => e.InstructionId);

                entity.ToTable("M_InstructionMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.InstructionDescription).HasMaxLength(200);

                entity.Property(e => e.InstructioninMarathi).HasMaxLength(200);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MItemCategoryMaster>(entity =>
            {
                entity.HasKey(e => e.ItemCategoryId);

                entity.ToTable("M_ItemCategoryMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ItemCategoryName).HasMaxLength(50);

                entity.Property(e => e.ItemTypeId).HasColumnName("ItemTypeID");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MItemClassMaster>(entity =>
            {
                entity.HasKey(e => e.ItemClassId);

                entity.ToTable("M_ItemClassMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ItemClassName).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MItemCompanyMaster>(entity =>
            {
                entity.HasKey(e => e.CompanyId);

                entity.ToTable("M_ItemCompanyMaster");

                entity.Property(e => e.CompShortName).HasMaxLength(100);

                entity.Property(e => e.CompanyName).HasMaxLength(500);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MItemDrugTypeMaster>(entity =>
            {
                entity.HasKey(e => e.ItemDrugTypeId);

                entity.ToTable("M_ItemDrugTypeMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DrugTypeName).HasMaxLength(200);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MItemGenericNameMaster>(entity =>
            {
                entity.HasKey(e => e.ItemGenericNameId);

                entity.ToTable("M_ItemGenericNameMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ItemGenericName).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MItemManufactureMaster>(entity =>
            {
                entity.HasKey(e => e.ItemManufactureId);

                entity.ToTable("M_ItemManufactureMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ManufactureCode).HasMaxLength(50);

                entity.Property(e => e.ManufactureName).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MItemMaster>(entity =>
            {
                entity.HasKey(e => e.ItemId);

                entity.ToTable("M_ItemMaster");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.Cgst).HasColumnName("CGST");

                entity.Property(e => e.Content).IsUnicode(false);

                entity.Property(e => e.ConversionFactor).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoseName).HasMaxLength(10);

                entity.Property(e => e.DrugDescription).HasMaxLength(255);

                entity.Property(e => e.DrugTypeName).HasMaxLength(100);

                entity.Property(e => e.Hsncode)
                    .HasMaxLength(20)
                    .HasColumnName("HSNcode");

                entity.Property(e => e.Igst).HasColumnName("IGST");

                entity.Property(e => e.Instruction).HasMaxLength(100);

                entity.Property(e => e.IsH1drug).HasColumnName("IsH1Drug");

                entity.Property(e => e.IsLasa).HasColumnName("IsLASA");

                entity.Property(e => e.ItemName).HasMaxLength(200);

                entity.Property(e => e.ItemShortName).HasMaxLength(100);

                entity.Property(e => e.ItemTime).HasColumnType("datetime");

                entity.Property(e => e.ItemTypeId).HasColumnName("ItemTypeID");

                entity.Property(e => e.LocalLanguageName).HasMaxLength(255);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ProdLocation).HasMaxLength(100);

                entity.Property(e => e.PurchaseUomid).HasColumnName("PurchaseUOMId");

                entity.Property(e => e.Sgst).HasColumnName("SGST");

                entity.Property(e => e.StockUomid).HasColumnName("StockUOMId");
            });

            modelBuilder.Entity<MItemTypeMaster>(entity =>
            {
                entity.HasKey(e => e.ItemTypeId);

                entity.ToTable("M_ItemTypeMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ItemTypeName).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MItemWiseSupplierRate>(entity =>
            {
                entity.HasKey(e => e.DefId);

                entity.ToTable("M_ItemWiseSupplierRate");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SupplierRate).HasColumnType("money");
            });

            modelBuilder.Entity<MLgdGovernmentDatum>(entity =>
            {
                entity.HasKey(e => e.Lgdid);

                entity.ToTable("M_LGD_GovernmentData");

                entity.Property(e => e.Lgdid).HasColumnName("LGDId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DistrictLgdcode).HasColumnName("DistrictLGDCode");

                entity.Property(e => e.DistrictName).HasMaxLength(250);

                entity.Property(e => e.DistrictNameLocal).HasMaxLength(250);

                entity.Property(e => e.Hierarchy).HasMaxLength(250);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ShortNameOfDistrict).HasMaxLength(250);

                entity.Property(e => e.StateName).HasMaxLength(250);
            });

            modelBuilder.Entity<MLoginAccessConfig>(entity =>
            {
                entity.HasKey(e => e.LoginConfigId);

                entity.ToTable("M_LoginAccessConfig");

                entity.Property(e => e.AccessValueId).HasMaxLength(50);
            });

            modelBuilder.Entity<MLvwRetrievePathologyResultUpdateIpageWise>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("m_lvw_Retrieve_PathologyResultUpdate_IPAgeWise");

                entity.Property(e => e.AdmissionDate).HasColumnType("datetime");

                entity.Property(e => e.AdmissionTime).HasColumnType("datetime");

                entity.Property(e => e.AgeYear).HasMaxLength(10);

                entity.Property(e => e.CategoryName).HasMaxLength(50);

                entity.Property(e => e.CompanyName).HasMaxLength(500);

                entity.Property(e => e.ConsultantDocName).HasMaxLength(101);

                entity.Property(e => e.FootNote).HasMaxLength(400);

                entity.Property(e => e.Formula).HasMaxLength(100);

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.MachineName).HasMaxLength(200);

                entity.Property(e => e.NormalRange).HasMaxLength(50);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.ParameterShortName).HasMaxLength(100);

                entity.Property(e => e.PathResultDrName).HasMaxLength(101);

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.PisNumeric).HasColumnName("PIsNumeric");

                entity.Property(e => e.PrintParameterName).HasMaxLength(100);

                entity.Property(e => e.PrintTestName).HasMaxLength(200);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.ResultValue).HasMaxLength(500);

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SubTestNamePrint).HasMaxLength(200);

                entity.Property(e => e.TechniqueName).HasMaxLength(200);

                entity.Property(e => e.TestName).HasMaxLength(200);
            });

            modelBuilder.Entity<MLvwRetrievePathologyResultUpdateLabageWise>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("m_lvw_Retrieve_PathologyResultUpdate_LABAgeWise");

                entity.Property(e => e.AgeYear).HasMaxLength(5);

                entity.Property(e => e.CategoryName).HasMaxLength(50);

                entity.Property(e => e.ConsultantDocName).HasMaxLength(101);

                entity.Property(e => e.Formula).HasMaxLength(100);

                entity.Property(e => e.MachineName).HasMaxLength(2000);

                entity.Property(e => e.NormalRange).HasMaxLength(50);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.Opdno)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("OPDNo");

                entity.Property(e => e.ParaBoldFlag).HasMaxLength(1);

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.ParameterShortName).HasMaxLength(100);

                entity.Property(e => e.PathResultDrName).HasMaxLength(101);

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.PisNumeric).HasColumnName("PIsNumeric");

                entity.Property(e => e.PrintParameterName).HasMaxLength(100);

                entity.Property(e => e.PrintTestName).HasMaxLength(200);

                entity.Property(e => e.RegNo)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ResultValue).HasMaxLength(500);

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SubTestNamePrint).HasMaxLength(200);

                entity.Property(e => e.TechniqueName).HasMaxLength(2000);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.VisitDate).HasColumnType("datetime");

                entity.Property(e => e.VisitTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<MLvwRetrievePathologyResultUpdateOpageWise>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("m_lvw_Retrieve_PathologyResultUpdate_OPAgeWise");

                entity.Property(e => e.AgeYear).HasMaxLength(10);

                entity.Property(e => e.CategoryName).HasMaxLength(50);

                entity.Property(e => e.CompanyName).HasMaxLength(500);

                entity.Property(e => e.ConsultantDocName).HasMaxLength(101);

                entity.Property(e => e.FootNote).HasMaxLength(400);

                entity.Property(e => e.Formula).HasMaxLength(100);

                entity.Property(e => e.MachineName).HasMaxLength(200);

                entity.Property(e => e.NormalRange).HasMaxLength(50);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.Opdno)
                    .HasMaxLength(50)
                    .HasColumnName("OPDNo");

                entity.Property(e => e.ParaBoldFlag).HasMaxLength(1);

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.ParameterShortName).HasMaxLength(100);

                entity.Property(e => e.PathResultDrName).HasMaxLength(101);

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.PisNumeric).HasColumnName("PIsNumeric");

                entity.Property(e => e.PrintParameterName).HasMaxLength(100);

                entity.Property(e => e.PrintTestName).HasMaxLength(200);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.ResultValue).HasMaxLength(500);

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SubTestNamePrint).HasMaxLength(200);

                entity.Property(e => e.TechniqueName).HasMaxLength(200);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.VisitDate).HasColumnType("datetime");

                entity.Property(e => e.VisitTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<MLvwRtrvPathologyResultIpwithAge>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("m_lvwRtrv_PathologyResultIPWithAge");

                entity.Property(e => e.AgeType).HasMaxLength(10);

                entity.Property(e => e.Formula).HasMaxLength(100);

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalRange).HasMaxLength(155);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParaBoldFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.ParameterShortName).HasMaxLength(100);

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.ResultValue).HasMaxLength(500);

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestId).HasColumnName("SubTestID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SuggestionNote).HasMaxLength(400);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<MLvwRtrvPathologyResultIpwithAgeMachineUpload>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("m_lvwRtrv_PathologyResultIPWithAge_MachineUpload");

                entity.Property(e => e.AgeType).HasMaxLength(10);

                entity.Property(e => e.Formula).HasMaxLength(100);

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalRange).HasMaxLength(155);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParaBoldFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.RegNo)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ResultValue)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Rundate)
                    .HasColumnType("datetime")
                    .HasColumnName("RUNDATE");

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestId).HasColumnName("SubTestID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SuggestionNote).HasMaxLength(400);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.Tmpvalue)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TMPVALUE");

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<MLvwRtrvPathologyResultOpwithAge>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("m_lvwRtrv_PathologyResultOPWithAge");

                entity.Property(e => e.AgeType).HasMaxLength(10);

                entity.Property(e => e.Formula).HasMaxLength(100);

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalRange).HasMaxLength(155);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParaBoldFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.ParameterShortName).HasMaxLength(100);

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.ResultValue).HasMaxLength(500);

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestId).HasColumnName("SubTestID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SuggestionNote).HasMaxLength(400);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<MLvwRtrvPathologyResultOpwithAgeMachineUpload>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("m_lvwRtrv_PathologyResultOPWithAge_MachineUpload");

                entity.Property(e => e.AgeType).HasMaxLength(10);

                entity.Property(e => e.Formula).HasMaxLength(100);

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalRange).HasMaxLength(155);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParaBoldFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.RegNo)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ResultValue)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Rundate)
                    .HasColumnType("datetime")
                    .HasColumnName("RUNDATE");

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SuggestionNote).HasMaxLength(400);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.Tmpvalue)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TMPVALUE");

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<MManufactureMaster>(entity =>
            {
                entity.HasKey(e => e.ManufId);

                entity.ToTable("M_ManufactureMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ManufName).HasMaxLength(225);

                entity.Property(e => e.ManufShortName)
                    .HasMaxLength(50)
                    .IsFixedLength();

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MMaritalStatusMaster>(entity =>
            {
                entity.HasKey(e => e.MaritalStatusId);

                entity.ToTable("M_MaritalStatusMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.MaritalStatusName).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MMarketingHospitalMaster>(entity =>
            {
                entity.HasKey(e => e.HospitalId);

                entity.ToTable("M_Marketing_HospitalMaster");

                entity.Property(e => e.BedCategoryName).HasMaxLength(50);

                entity.Property(e => e.ContactMobileNo).HasMaxLength(10);

                entity.Property(e => e.ContactPerson).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoctorMobileNo).HasMaxLength(10);

                entity.Property(e => e.DoctorName).HasMaxLength(50);

                entity.Property(e => e.HospitalAddress).HasMaxLength(255);

                entity.Property(e => e.HospitalName).HasMaxLength(255);

                entity.Property(e => e.Location).HasMaxLength(255);

                entity.Property(e => e.Longitude).HasColumnName("longitude");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MMealTypeMaster>(entity =>
            {
                entity.HasKey(e => e.MealId);

                entity.ToTable("M_MealTypeMaster");

                entity.HasIndex(e => e.MealTypeCode, "UQ_M_MealTypeMaster_MealTypeCode")
                    .IsUnique();

                entity.Property(e => e.Active)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DefaultTime).HasColumnType("datetime");

                entity.Property(e => e.DispatchTime).HasColumnType("datetime");

                entity.Property(e => e.MealName).HasMaxLength(255);

                entity.Property(e => e.MealTypeCode).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OrderCutoffTime).HasColumnType("datetime");

                entity.Property(e => e.PreparationStartTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<MMemberCategoryMaster>(entity =>
            {
                entity.HasKey(e => e.MemberCategoryId);

                entity.ToTable("M_MemberCategoryMaster");

                entity.Property(e => e.MemberCategoryName).HasMaxLength(100);
            });

            modelBuilder.Entity<MMessageEvent>(entity =>
            {
                entity.HasKey(e => e.EventId)
                    .HasName("PK__M_Messag__7944C8105E8D7E62");

                entity.ToTable("M_MessageEvent");

                entity.HasIndex(e => e.EventCode, "UQ__M_Messag__640F671601B377B6")
                    .IsUnique();

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.EventCode)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.EventName)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<MMessageEventMapping>(entity =>
            {
                entity.HasKey(e => e.MappingId)
                    .HasName("PK__M_Messag__8B57819D895E8D52");

                entity.ToTable("M_MessageEventMapping");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.MessageType)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<MMessageTemplate>(entity =>
            {
                entity.HasKey(e => e.MsgId);

                entity.ToTable("M_MessageTemplate");

                entity.Property(e => e.Dbname)
                    .HasMaxLength(100)
                    .HasColumnName("DBName");

                entity.Property(e => e.Msg)
                    .HasMaxLength(500)
                    .HasColumnName("msg");

                entity.Property(e => e.MsgCategory).HasMaxLength(50);

                entity.Property(e => e.TemplateId).HasMaxLength(200);
            });

            modelBuilder.Entity<MModeOfDeliveryMaster>(entity =>
            {
                entity.ToTable("M_ModeOfDeliveryMaster");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ModeOfDelivery).HasMaxLength(500);
            });

            modelBuilder.Entity<MModeOfDischarge>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("m_modeOfDischarge");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModeOfDischargeId).ValueGeneratedOnAdd();

                entity.Property(e => e.ModeOfDischargeName).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MModeOfPayment>(entity =>
            {
                entity.ToTable("M_ModeOfPayment");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModeOfPayment).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MNursingTemplateMaster>(entity =>
            {
                entity.HasKey(e => e.NursingId);

                entity.ToTable("M_NursingTemplateMaster");

                entity.Property(e => e.Category).HasMaxLength(200);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NursTempName).HasMaxLength(100);
            });

            modelBuilder.Entity<MOctroiMaster>(entity =>
            {
                entity.ToTable("M_OctroiMaster");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Octroi).HasMaxLength(500);
            });

            modelBuilder.Entity<MOpcasepaperDignosisMaster>(entity =>
            {
                entity.ToTable("M_OPCasepaperDignosisMaster");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.DescriptionName).HasMaxLength(500);

                entity.Property(e => e.DescriptionType).HasMaxLength(50);

                entity.Property(e => e.DiagnosisName).HasMaxLength(500);

                entity.Property(e => e.Icdcode)
                    .HasMaxLength(50)
                    .HasColumnName("ICDCode");
            });

            modelBuilder.Entity<MOtBillTemplateDetail>(entity =>
            {
                entity.HasKey(e => e.OtbtempDetId)
                    .HasName("PK_OT_BillTemplate_details");

                entity.ToTable("M_OT_BillTemplate_details");

                entity.Property(e => e.OtbtempDetId).HasColumnName("OTBTempDetId");

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDateTime).HasColumnType("datetime");

                entity.Property(e => e.OtbtempId).HasColumnName("OTBTempId");

                entity.HasOne(d => d.Otbtemp)
                    .WithMany(p => p.MOtBillTemplateDetails)
                    .HasForeignKey(d => d.OtbtempId)
                    .HasConstraintName("FK_M_OT_BillTemplate_details_M_OT_BillTemplate_Header");
            });

            modelBuilder.Entity<MOtBillTemplateHeader>(entity =>
            {
                entity.HasKey(e => e.OtbtempId)
                    .HasName("PK_OT_BillTemplate_Header");

                entity.ToTable("M_OT_BillTemplate_Header");

                entity.Property(e => e.OtbtempId).HasColumnName("OTBTempId");

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDateTime).HasColumnType("datetime");

                entity.Property(e => e.OtBillTemplateName).HasMaxLength(200);
            });

            modelBuilder.Entity<MOtSiteDescriptionMaster>(entity =>
            {
                entity.HasKey(e => e.SiteDescId)
                    .HasName("PK_M_SiteDescriptionMaster");

                entity.ToTable("M_OT_SiteDescriptionMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDateTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SiteDescriptionName).HasMaxLength(50);

                entity.Property(e => e.SurgeryCategoryId).HasColumnName("SurgeryCategoryID");
            });

            modelBuilder.Entity<MOtSpecialtyMaster>(entity =>
            {
                entity.HasKey(e => e.SpecialtyId);

                entity.ToTable("M_OT_SpecialtyMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SpecialtyName).HasMaxLength(255);
            });

            modelBuilder.Entity<MOtSubSpecialtyMaster>(entity =>
            {
                entity.HasKey(e => e.SubSpecialtyId);

                entity.ToTable("M_OT_SubSpecialtyMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SpecialtyId).HasColumnName("SpecialtyID");

                entity.Property(e => e.SubSpecialtyName).HasMaxLength(50);
            });

            modelBuilder.Entity<MOtSurgeryCategoryMaster>(entity =>
            {
                entity.HasKey(e => e.SurgeryCategoryId)
                    .HasName("PK_M_OTCategoryMaster");

                entity.ToTable("M_OT_SurgeryCategoryMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SurgeryCategoryName).HasMaxLength(50);
            });

            modelBuilder.Entity<MOtSurgeryMaster>(entity =>
            {
                entity.HasKey(e => e.SurgeryId)
                    .HasName("PK_M_SurgeryMaster");

                entity.ToTable("M_OT_SurgeryMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.GradeLevel).HasColumnName("Grade_Level");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OttemplateId).HasColumnName("OTTemplateID");

                entity.Property(e => e.PreferredOtroom).HasColumnName("PreferredOTRoom");

                entity.Property(e => e.ShortName).HasMaxLength(255);

                entity.Property(e => e.SurgeryAmount).HasColumnType("money");

                entity.Property(e => e.SurgeryCode).HasMaxLength(10);

                entity.Property(e => e.SurgeryName).HasMaxLength(255);
            });

            modelBuilder.Entity<MOtcomplicationsMaster>(entity =>
            {
                entity.HasKey(e => e.ComplicationId);

                entity.ToTable("M_OTComplicationsMaster");

                entity.Property(e => e.ComplicationDescr).HasMaxLength(50);
            });

            modelBuilder.Entity<MOthistopathologyMaster>(entity =>
            {
                entity.HasKey(e => e.HistopathologyId);

                entity.ToTable("M_OTHistopathologyMaster");

                entity.Property(e => e.HistopathologyDescr).HasMaxLength(50);
            });

            modelBuilder.Entity<MOtnotesTemplateMaster>(entity =>
            {
                entity.HasKey(e => e.OtnoteTempId)
                    .HasName("PK_M_OTNotesTemplate");

                entity.ToTable("M_OTNotesTemplateMaster");

                entity.Property(e => e.OtnoteTempId).HasColumnName("OTNoteTempId");

                entity.Property(e => e.AnesthetishId).HasColumnName("AnesthetishID");

                entity.Property(e => e.AnesthetishId1).HasColumnName("AnesthetishID1");

                entity.Property(e => e.AnesthetishId2).HasColumnName("AnesthetishID2");

                entity.Property(e => e.AnesthetishType)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Assistant).HasMaxLength(500);

                entity.Property(e => e.BloodLoss).HasMaxLength(200);

                entity.Property(e => e.BostOporders)
                    .HasMaxLength(2000)
                    .HasColumnName("BostOPOrders");

                entity.Property(e => e.ClosureTechnique).HasColumnType("text");

                entity.Property(e => e.ComplicationMode).HasMaxLength(10);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DetSpecimenForLab).HasColumnType("text");

                entity.Property(e => e.ExtraProPerformed).HasColumnType("text");

                entity.Property(e => e.FromTime).HasColumnType("datetime");

                entity.Property(e => e.Histopathology).HasMaxLength(2000);

                entity.Property(e => e.Incision).HasMaxLength(1000);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OperativeDiagnosis).HasColumnType("text");

                entity.Property(e => e.OperativeFindings).HasColumnType("text");

                entity.Property(e => e.OperativeProcedure).HasColumnType("text");

                entity.Property(e => e.Otdate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTDate");

                entity.Property(e => e.OtreservationId).HasColumnName("OTReservationId");

                entity.Property(e => e.OttemplateName)
                    .HasMaxLength(300)
                    .HasColumnName("OTTemplateName");

                entity.Property(e => e.Ottime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTTime");

                entity.Property(e => e.PostOpertiveInstru).HasColumnType("text");

                entity.Property(e => e.SiteDescId).HasColumnName("SiteDescID");

                entity.Property(e => e.SorubNurse).HasMaxLength(200);

                entity.Property(e => e.SurgeonId).HasColumnName("SurgeonID");

                entity.Property(e => e.SurgeryId).HasColumnName("SurgeryID");

                entity.Property(e => e.SurgeryName).HasMaxLength(300);

                entity.Property(e => e.SurgeryType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.ToTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<MOttableMaster>(entity =>
            {
                entity.HasKey(e => e.OttableId);

                entity.ToTable("M_OTTableMaster");

                entity.Property(e => e.OttableId).HasColumnName("OTTableId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OttableName)
                    .HasMaxLength(100)
                    .HasColumnName("OTTableName");
            });

            modelBuilder.Entity<MOttypeMaster>(entity =>
            {
                entity.HasKey(e => e.OttypeId);

                entity.ToTable("M_OTTypeMaster");

                entity.Property(e => e.OttypeId).HasColumnName("OTTypeId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TypeName).HasMaxLength(50);
            });

            modelBuilder.Entity<MOutSourcelabMaster>(entity =>
            {
                entity.HasKey(e => e.OutSourceId)
                    .HasName("PK__M_OutSou__D18764CB1BDEA6B8");

                entity.ToTable("M_OutSourcelabMaster");

                entity.Property(e => e.Address).HasMaxLength(100);

                entity.Property(e => e.ContactPersonName).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OutSourceLabName).HasMaxLength(100);
            });

            modelBuilder.Entity<MPackageDetail>(entity =>
            {
                entity.HasKey(e => e.PackageId);

                entity.ToTable("M_PackageDetails");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PackageType).HasMaxLength(200);

                entity.Property(e => e.Price).HasColumnType("money");
            });

            modelBuilder.Entity<MParameterDescriptiveMaster>(entity =>
            {
                entity.HasKey(e => e.DescriptiveId);

                entity.ToTable("M_ParameterDescriptiveMaster");

                entity.Property(e => e.DescriptiveId).HasColumnName("DescriptiveID");

                entity.Property(e => e.DefaultValue).HasMaxLength(500);

                entity.Property(e => e.ParameterValues).HasMaxLength(500);

                entity.HasOne(d => d.Parameter)
                    .WithMany(p => p.MParameterDescriptiveMasters)
                    .HasForeignKey(d => d.ParameterId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_ParameterDescriptiveMaster_M_PathParameterMaster");
            });

            modelBuilder.Entity<MPastHistoryMaster>(entity =>
            {
                entity.HasKey(e => e.PastHistoryId);

                entity.ToTable("M_PastHistoryMaster");

                entity.Property(e => e.PastHistoryDescr).HasMaxLength(50);
            });

            modelBuilder.Entity<MPathCategoryMaster>(entity =>
            {
                entity.HasKey(e => e.CategoryId);

                entity.ToTable("M_PathCategoryMaster");

                entity.Property(e => e.CategoryName).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MPathParaRangeMaster>(entity =>
            {
                entity.HasKey(e => e.PathparaRangeId);

                entity.ToTable("M_PathParaRangeMaster");

                entity.Property(e => e.Maxvalue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);
            });

            modelBuilder.Entity<MPathParaRangeWithAgeMaster>(entity =>
            {
                entity.HasKey(e => e.PathparaRangeId);

                entity.ToTable("M_PathParaRangeWithAgeMaster");

                entity.Property(e => e.AgeType)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.HasOne(d => d.Para)
                    .WithMany(p => p.MPathParaRangeWithAgeMasters)
                    .HasForeignKey(d => d.ParaId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_PathParaRangeWithAgeMaster_M_PathParameterMaster");
            });

            modelBuilder.Entity<MPathParameterMaster>(entity =>
            {
                entity.HasKey(e => e.ParameterId);

                entity.ToTable("M_PathParameterMaster");

                entity.Property(e => e.ParameterId).HasColumnName("ParameterID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Formula).HasMaxLength(100);

                entity.Property(e => e.IsBoldFlag).HasMaxLength(1);

                entity.Property(e => e.IsPrintDisSummary).HasDefaultValueSql("((0))");

                entity.Property(e => e.MethodName).HasMaxLength(200);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ParaBoldFlag).HasMaxLength(1);

                entity.Property(e => e.ParaMultipleRange).HasMaxLength(1000);

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.ParameterShortName).HasMaxLength(100);

                entity.Property(e => e.PrintParameterName).HasMaxLength(100);
            });

            modelBuilder.Entity<MPathSpecimenCollectionMaster>(entity =>
            {
                entity.HasKey(e => e.SpecimenCollectionId);

                entity.ToTable("M_PathSpecimenCollectionMaster");

                entity.Property(e => e.CollectionMethod)
                    .HasMaxLength(225)
                    .HasColumnName("Collection Method");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MPathSpecimenConditionMaster>(entity =>
            {
                entity.HasKey(e => e.SpecimenConditionId);

                entity.ToTable("M_PathSpecimenConditionMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SpecimenCondition)
                    .HasMaxLength(225)
                    .HasColumnName("Specimen Condition");
            });

            modelBuilder.Entity<MPathSpecimenContainerMaster>(entity =>
            {
                entity.HasKey(e => e.SpecimenContainerId);

                entity.ToTable("M_PathSpecimenContainerMaster");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(225)
                    .HasColumnName("Container Type");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MPathSpecimenMaster>(entity =>
            {
                entity.HasKey(e => e.SpecimenId);

                entity.ToTable("M_PathSpecimenMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SpecimenName).HasMaxLength(225);
            });

            modelBuilder.Entity<MPathSpecimenPreservativeMaster>(entity =>
            {
                entity.HasKey(e => e.SpecimenPreservativeId);

                entity.ToTable("M_PathSpecimenPreservativeMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PreservativeUsed).HasMaxLength(225);
            });

            modelBuilder.Entity<MPathTemplateDetail>(entity =>
            {
                entity.HasKey(e => e.PtemplateId);

                entity.ToTable("M_Path_TemplateDetails");

                entity.Property(e => e.PtemplateId).HasColumnName("PTemplateId");

                entity.HasOne(d => d.Test)
                    .WithMany(p => p.MPathTemplateDetails)
                    .HasForeignKey(d => d.TestId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_Path_TemplateDetails_M_PathTestMaster");
            });

            modelBuilder.Entity<MPathTemplateDetail1>(entity =>
            {
                entity.HasKey(e => e.PtemplateId)
                    .HasName("PK_M_Path_TemplateDetails1");

                entity.ToTable("M_PathTemplateDetails");

                entity.Property(e => e.PtemplateId).HasColumnName("PTemplateId");

                entity.HasOne(d => d.Test)
                    .WithMany(p => p.MPathTemplateDetail1s)
                    .HasForeignKey(d => d.TestId)
                    .HasConstraintName("FK_M_PathTemplateDetails_M_PathTestMaster");
            });

            modelBuilder.Entity<MPathTestDetailMaster>(entity =>
            {
                entity.HasKey(e => e.TestDetId);

                entity.ToTable("M_PathTestDetailMaster");

                entity.Property(e => e.SubTestId).HasColumnName("SubTestID");

                entity.HasOne(d => d.Parameter)
                    .WithMany(p => p.MPathTestDetailMasters)
                    .HasForeignKey(d => d.ParameterId)
                    .HasConstraintName("FK_M_PathTestDetailMaster_M_PathParameterMaster");

                entity.HasOne(d => d.Test)
                    .WithMany(p => p.MPathTestDetailMasters)
                    .HasForeignKey(d => d.TestId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_PathTestDetailMaster_M_PathTestMaster");
            });

            modelBuilder.Entity<MPathTestFormula>(entity =>
            {
                entity.HasKey(e => e.FormulaId);

                entity.ToTable("M_PathTestFormula");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Formula).HasMaxLength(300);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ParameterName).HasMaxLength(200);
            });

            modelBuilder.Entity<MPathTestMaster>(entity =>
            {
                entity.HasKey(e => e.TestId);

                entity.ToTable("M_PathTestMaster");

                entity.Property(e => e.BarcodeLabel).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.MachineName).HasMaxLength(2000);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PrintTestName).HasMaxLength(200);

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.Tatday).HasColumnName("TATDay");

                entity.Property(e => e.Tathour).HasColumnName("TATHour");

                entity.Property(e => e.Tatmin).HasColumnName("TATMin");

                entity.Property(e => e.TechniqueName).HasMaxLength(2000);

                entity.Property(e => e.TestDate).HasColumnType("datetime");

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.TestTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<MPathUnitMaster>(entity =>
            {
                entity.HasKey(e => e.UnitId);

                entity.ToTable("M_PathUnitMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<MPhysioProcedure>(entity =>
            {
                entity.HasKey(e => e.ProcedureId);

                entity.ToTable("M_PhysioProcedure");

                entity.HasIndex(e => e.ProcedureCode, "UQ_M_PhysioProcedure_ProcedureCode")
                    .IsUnique();

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.DefaultDuration).HasDefaultValueSql("((30))");

                entity.Property(e => e.Description)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ProcedureCode)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ProcedureName)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.HasOne(d => d.Therapy)
                    .WithMany(p => p.MPhysioProcedures)
                    .HasForeignKey(d => d.TherapyId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_PhysioProcedure_Therapy");
            });

            modelBuilder.Entity<MPhysioTherapy>(entity =>
            {
                entity.HasKey(e => e.TherapyId);

                entity.ToTable("M_PhysioTherapy");

                entity.HasIndex(e => e.TherapyCode, "UQ_M_PhysioTherapy_TherapyCode")
                    .IsUnique();

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.TherapyCode)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.TherapyDescription)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.TherapyName)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<MPresTemplateD>(entity =>
            {
                entity.HasKey(e => e.PresDetId);

                entity.ToTable("M_PresTemplateD");

                entity.Property(e => e.ClassId).HasColumnName("ClassID");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Instruction).HasMaxLength(200);

                entity.Property(e => e.Remark).HasMaxLength(200);

                entity.HasOne(d => d.Pres)
                    .WithMany(p => p.MPresTemplateDs)
                    .HasForeignKey(d => d.PresId)
                    .HasConstraintName("FK_M_PresTemplateD_M_PresTemplateH");
            });

            modelBuilder.Entity<MPresTemplateH>(entity =>
            {
                entity.HasKey(e => e.PresId)
                    .HasName("PK_M_PresTemplateH_1");

                entity.ToTable("M_PresTemplateH");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.PresTemplateName).HasMaxLength(200);

                entity.Property(e => e.TemplateCategory).HasMaxLength(100);
            });

            modelBuilder.Entity<MPrescriptionInstructionMaster>(entity =>
            {
                entity.HasKey(e => e.InstructionId)
                    .HasName("PK_M_PresInstructionMaster");

                entity.ToTable("M_PrescriptionInstructionMaster");

                entity.Property(e => e.InstructionHindi).HasMaxLength(200);

                entity.Property(e => e.InstructionName).HasMaxLength(500);
            });

            modelBuilder.Entity<MPrescriptionTemplateMaster>(entity =>
            {
                entity.HasKey(e => e.TemplateId)
                    .HasName("PK_M_Presc_TemplateMaster");

                entity.ToTable("M_Prescription_TemplateMaster");

                entity.Property(e => e.TemplateDesc).HasColumnType("text");

                entity.Property(e => e.TemplateName).HasMaxLength(100);
            });

            modelBuilder.Entity<MQuestionMaster>(entity =>
            {
                entity.HasKey(e => e.QuestionId);

                entity.ToTable("M_QuestionMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.QuestionName).HasMaxLength(50);

                entity.Property(e => e.ShortCutValues).HasMaxLength(50);
            });

            modelBuilder.Entity<MRadiologyCategoryMaster>(entity =>
            {
                entity.HasKey(e => e.CategoryId);

                entity.ToTable("M_Radiology_CategoryMaster");

                entity.Property(e => e.CategoryName).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MRadiologyTemplateDetail>(entity =>
            {
                entity.HasKey(e => e.PtemplateId);

                entity.ToTable("M_RadiologyTemplateDetails");

                entity.Property(e => e.PtemplateId).HasColumnName("PTemplateId");

                entity.HasOne(d => d.Template)
                    .WithMany(p => p.MRadiologyTemplateDetails)
                    .HasForeignKey(d => d.TemplateId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_RadiologyTemplateDetails_M_Radiology_TemplateMaster");

                entity.HasOne(d => d.Test)
                    .WithMany(p => p.MRadiologyTemplateDetails)
                    .HasForeignKey(d => d.TestId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_M_RadiologyTemplateDetails_M_RadiologyTestMaster");
            });

            modelBuilder.Entity<MRadiologyTemplateMaster>(entity =>
            {
                entity.HasKey(e => e.TemplateId);

                entity.ToTable("M_Radiology_TemplateMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TemplateDesc).HasColumnType("text");

                entity.Property(e => e.TemplateDescInHtml).HasColumnName("TemplateDescInHTML");

                entity.Property(e => e.TemplateName).HasMaxLength(100);
            });

            modelBuilder.Entity<MRadiologyTestMaster>(entity =>
            {
                entity.HasKey(e => e.TestId);

                entity.ToTable("M_RadiologyTestMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PrintTestName).HasMaxLength(200);

                entity.Property(e => e.TestName).HasMaxLength(200);
            });

            modelBuilder.Entity<MRefByPatientMaster>(entity =>
            {
                entity.HasKey(e => e.RefById);

                entity.ToTable("M_RefByPatientMaster");

                entity.Property(e => e.RefByName).HasMaxLength(100);
            });

            modelBuilder.Entity<MRefBySubCategoryMaster>(entity =>
            {
                entity.HasKey(e => e.RefBySubId);

                entity.ToTable("M_RefBySubCategoryMaster");

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.RefBySubName).HasMaxLength(100);
            });

            modelBuilder.Entity<MRelationshipMaster>(entity =>
            {
                entity.HasKey(e => e.RelationshipId);

                entity.ToTable("M_RelationshipMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.RelationshipName).HasMaxLength(100);
            });

            modelBuilder.Entity<MReligionMaster>(entity =>
            {
                entity.HasKey(e => e.ReligionId);

                entity.ToTable("M_ReligionMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ReligionName).HasMaxLength(100);
            });

            modelBuilder.Entity<MReportConfig>(entity =>
            {
                entity.HasKey(e => e.ReportId);

                entity.ToTable("M_ReportConfig");

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.ReportSpname).HasColumnName("ReportSPName");

                entity.Property(e => e.SummaryLabel).HasColumnName("summaryLabel");

                entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
            });

            modelBuilder.Entity<MReportConfigDetail>(entity =>
            {
                entity.HasKey(e => e.ReportColId);

                entity.ToTable("M_ReportConfigDetails");

                entity.Property(e => e.ProcedureName).HasMaxLength(200);

                entity.Property(e => e.ReportColumn).HasMaxLength(100);

                entity.Property(e => e.ReportColumnAligment).HasMaxLength(50);

                entity.Property(e => e.ReportColumnWidth).HasMaxLength(50);

                entity.Property(e => e.ReportGroupByLabel).HasMaxLength(100);

                entity.Property(e => e.ReportHeader).HasMaxLength(100);

                entity.Property(e => e.ReportTotalField).HasMaxLength(100);

                entity.Property(e => e.SummaryLabel).HasMaxLength(50);

                entity.HasOne(d => d.Report)
                    .WithMany(p => p.MReportConfigDetails)
                    .HasForeignKey(d => d.ReportId)
                    .HasConstraintName("FK_M_ReportConfigDetails_M_ReportConfig");
            });

            modelBuilder.Entity<MReportConfiguration>(entity =>
            {
                entity.HasKey(e => e.ReportId);

                entity.ToTable("M_ReportConfiguration");

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.ReportName).HasMaxLength(200);

                entity.Property(e => e.ReportSection).HasMaxLength(100);

                entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
            });

            modelBuilder.Entity<MReportSetupOperational>(entity =>
            {
                entity.HasKey(e => e.ReportId);

                entity.ToTable("M_ReportSetupOperational");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FolderName).HasMaxLength(255);

                entity.Property(e => e.IsA5orA4page).HasColumnName("IsA5orA4Page");

                entity.Property(e => e.IsDbfunction).HasColumnName("IsDBFunction");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ProcedureName).HasMaxLength(255);

                entity.Property(e => e.ReportFileName).HasMaxLength(255);

                entity.Property(e => e.ReportHeaderHtmlName).HasMaxLength(255);

                entity.Property(e => e.ReportHtmlName).HasMaxLength(255);

                entity.Property(e => e.ReportMode).HasMaxLength(255);
            });

            modelBuilder.Entity<MReportTemplateConfig>(entity =>
            {
                entity.HasKey(e => e.TemplateId);

                entity.ToTable("M_ReportTemplateConfig");

                entity.Property(e => e.CategoryName).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TemplateName).HasMaxLength(255);
            });

            modelBuilder.Entity<MSalesTypeMaster>(entity =>
            {
                entity.HasKey(e => e.SalesTypeId);

                entity.ToTable("M_SalesTypeMaster");

                entity.Property(e => e.SalesHeadName).HasMaxLength(50);
            });

            modelBuilder.Entity<MSmsModuleWiseConfiguration>(entity =>
            {
                entity.HasKey(e => e.SmsConfigId)
                    .HasName("PK__SmsModul__B9F52CE5A2C2EBE1");

                entity.ToTable("M_SMS_ModuleWiseConfiguration");

                entity.HasIndex(e => e.MenuId, "UQ_SmsModuleConfig_Menu")
                    .IsUnique();

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ModuleName)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.Menu)
                    .WithOne(p => p.MSmsModuleWiseConfiguration)
                    .HasForeignKey<MSmsModuleWiseConfiguration>(d => d.MenuId)
                    .HasConstraintName("FK__SmsModule__MenuI__1D553BA6");
            });

            modelBuilder.Entity<MSmsmappingTemplate>(entity =>
            {
                entity.HasKey(e => e.TMappingId)
                    .HasName("PK_T_SMSMappingTemplate");

                entity.ToTable("M_SMSMappingTemplate");

                entity.Property(e => e.TMappingId).HasColumnName("T_MappingId");

                entity.Property(e => e.UserDefName).HasMaxLength(100);
            });

            modelBuilder.Entity<MStateMaster>(entity =>
            {
                entity.HasKey(e => e.StateId);

                entity.ToTable("M_StateMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.StateCode).HasMaxLength(10);

                entity.Property(e => e.StateName).HasMaxLength(100);
            });

            modelBuilder.Entity<MStoreMaster>(entity =>
            {
                entity.HasKey(e => e.StoreId);

                entity.ToTable("M_StoreMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DlNo)
                    .HasMaxLength(100)
                    .HasColumnName("DL_NO");

                entity.Property(e => e.GrnNo)
                    .HasMaxLength(50)
                    .IsFixedLength();

                entity.Property(e => e.GrnPrefix)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.GrnreturnNo)
                    .HasMaxLength(50)
                    .IsFixedLength();

                entity.Property(e => e.GrnreturnNoPrefix)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.Gstin)
                    .HasMaxLength(100)
                    .HasColumnName("GSTIN");

                entity.Property(e => e.HospitalEmailId).HasMaxLength(500);

                entity.Property(e => e.HospitalMobileNo).HasMaxLength(20);

                entity.Property(e => e.IndentNo)
                    .HasMaxLength(50)
                    .IsFixedLength();

                entity.Property(e => e.IndentPrefix)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.IsSmsmsg).HasColumnName("IsSMSMsg");

                entity.Property(e => e.IssueToDeptNo)
                    .HasMaxLength(50)
                    .IsFixedLength();

                entity.Property(e => e.IssueToDeptPrefix)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PharSalCountId).HasColumnName("PharSalCountID");

                entity.Property(e => e.PharSalRecCountId).HasColumnName("PharSalRecCountID");

                entity.Property(e => e.PharSalReturnCountId).HasColumnName("PharSalReturnCountID");

                entity.Property(e => e.PrintStoreName).HasMaxLength(200);

                entity.Property(e => e.PrintStoreUnitName).HasMaxLength(100);

                entity.Property(e => e.PurchaseNo)
                    .HasMaxLength(50)
                    .IsFixedLength();

                entity.Property(e => e.PurchasePrefix)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.ReturnFromDeptNo)
                    .HasMaxLength(50)
                    .IsFixedLength();

                entity.Property(e => e.ReturnFromDeptNoPrefix)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.SmstemplateId)
                    .HasMaxLength(100)
                    .HasColumnName("SMSTemplateId");

                entity.Property(e => e.StoreAddress)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.StoreName).HasMaxLength(100);

                entity.Property(e => e.StoreShortName).HasMaxLength(50);

                entity.Property(e => e.TermsAndCondition)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.WhatsAppTemplateId).HasMaxLength(100);

                entity.Property(e => e.WorkOrderNo)
                    .HasMaxLength(50)
                    .IsFixedLength();

                entity.Property(e => e.WorkOrderPrefix)
                    .HasMaxLength(10)
                    .IsFixedLength();
            });

            modelBuilder.Entity<MSubGroupMaster>(entity =>
            {
                entity.HasKey(e => e.SubGroupId);

                entity.ToTable("M_SubGroupMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SubGroupName).HasMaxLength(100);
            });

            modelBuilder.Entity<MSubQuestionMaster>(entity =>
            {
                entity.HasKey(e => e.SubQuestionId);

                entity.ToTable("M_SubQuestionMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SubQuestionName).HasMaxLength(50);
            });

            modelBuilder.Entity<MSubQuestionValuesMaster>(entity =>
            {
                entity.HasKey(e => e.SubQuestionValId);

                entity.ToTable("M_SubQuestionValuesMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ShortcutValues).HasMaxLength(50);

                entity.Property(e => e.SubQuestionValName).HasMaxLength(50);

                entity.HasOne(d => d.SubQuestion)
                    .WithMany(p => p.MSubQuestionValuesMasters)
                    .HasForeignKey(d => d.SubQuestionId)
                    .HasConstraintName("FK_M_SubQuestionValuesMaster_M_SubQuestionMaster");
            });

            modelBuilder.Entity<MSubTpacompanyMaster>(entity =>
            {
                entity.HasKey(e => e.SubCompanyId)
                    .HasName("PK_SubTPACompanyMaster");

                entity.ToTable("M_SubTPACompanyMaster");

                entity.Property(e => e.Address).HasMaxLength(500);

                entity.Property(e => e.CompanyName).HasMaxLength(255);

                entity.Property(e => e.CompanyShortName).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FaxNo)
                    .HasMaxLength(20)
                    .IsFixedLength();

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PhoneNo)
                    .HasMaxLength(20)
                    .IsFixedLength();
            });

            modelBuilder.Entity<MSupplierMaster>(entity =>
            {
                entity.HasKey(e => e.SupplierId);

                entity.ToTable("M_SupplierMaster");

                entity.Property(e => e.Bankname).HasMaxLength(100);

                entity.Property(e => e.Branch).HasMaxLength(100);

                entity.Property(e => e.ContactPerson).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreditPeriod)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.DlNo).HasMaxLength(100);

                entity.Property(e => e.Email)
                    .HasMaxLength(255)
                    .IsFixedLength();

                entity.Property(e => e.ExpDate).HasColumnType("datetime");

                entity.Property(e => e.Fax).HasMaxLength(20);

                entity.Property(e => e.Gstno)
                    .HasMaxLength(20)
                    .HasColumnName("GSTNo");

                entity.Property(e => e.Ifsccode).HasMaxLength(20);

                entity.Property(e => e.LicNo).HasMaxLength(50);

                entity.Property(e => e.Mobile).HasMaxLength(20);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpeningBalance).HasColumnType("money");

                entity.Property(e => e.PanNo).HasMaxLength(20);

                entity.Property(e => e.Phone).HasMaxLength(20);

                entity.Property(e => e.PinCode).HasMaxLength(20);

                entity.Property(e => e.SupplierName).HasMaxLength(100);

                entity.Property(e => e.SupplierTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<MSystemConfig>(entity =>
            {
                entity.HasKey(e => e.SystemConfigId);

                entity.ToTable("M_SystemConfig");

                entity.Property(e => e.SystemInputValue).HasMaxLength(500);

                entity.Property(e => e.SystemName).HasMaxLength(50);
            });

            modelBuilder.Entity<MTalukaMaster>(entity =>
            {
                entity.HasKey(e => e.TalukaId);

                entity.ToTable("M_TalukaMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TalukaName).HasMaxLength(100);
            });

            modelBuilder.Entity<MTaxNatureMaster>(entity =>
            {
                entity.ToTable("M_TaxNatureMaster");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TaxNature).HasMaxLength(500);
            });

            modelBuilder.Entity<MTemplateMaster>(entity =>
            {
                entity.HasKey(e => e.TemplateId);

                entity.ToTable("M_TemplateMaster");

                entity.Property(e => e.Category)
                    .HasMaxLength(50)
                    .HasColumnName("category");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TemplateDesc).HasColumnType("text");

                entity.Property(e => e.TemplateDescInHtml).HasColumnName("TemplateDescInHTML");

                entity.Property(e => e.TemplateName).HasMaxLength(100);
            });

            modelBuilder.Entity<MTermsOfPaymentMaster>(entity =>
            {
                entity.ToTable("M_TermsOfPaymentMaster");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TermsOfPayment).HasMaxLength(500);
            });

            modelBuilder.Entity<MUnitWiseCashCounter>(entity =>
            {
                entity.ToTable("M_UnitWiseCashCounter");

                entity.Property(e => e.CashCounterCode).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MUnitofMeasurementMaster>(entity =>
            {
                entity.HasKey(e => e.UnitofMeasurementId);

                entity.ToTable("M_UnitofMeasurementMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.UnitofMeasurementName).HasMaxLength(50);
            });

            modelBuilder.Entity<MUploadCategoryMaster>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("M_UploadCategoryMaster");

                entity.Property(e => e.CategoryName).HasMaxLength(100);

                entity.Property(e => e.UploadCategoryId).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<MVehicleMaster>(entity =>
            {
                entity.HasKey(e => e.VehicleId)
                    .HasName("PK__M_Vehicl__476B54920D94FC30");

                entity.ToTable("M_VehicleMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.ManuDate).HasColumnType("date");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Note)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.VehicleModel)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.VehicleName)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.VehicleNo)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.VehicleType)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<MVillage>(entity =>
            {
                entity.HasKey(e => e.VillageId)
                    .HasName("PK_M_Village_1");

                entity.ToTable("M_Village");

                entity.Property(e => e.AddedByName).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TalukaName).HasMaxLength(100);

                entity.Property(e => e.VillageName).HasMaxLength(100);
            });

            modelBuilder.Entity<MWorkFlowInfo>(entity =>
            {
                entity.HasKey(e => e.WorkflowId)
                    .HasName("PK_M_OTWorkFlow");

                entity.ToTable("M_WorkFlowInfo");

                entity.Property(e => e.Wfmode)
                    .HasMaxLength(50)
                    .HasColumnName("WFMode");

                entity.Property(e => e.Wfurl)
                    .HasMaxLength(200)
                    .HasColumnName("WFUrl");

                entity.Property(e => e.WorkFlowName).HasMaxLength(100);
            });

            modelBuilder.Entity<Mdimenu>(entity =>
            {
                entity.HasKey(e => e.MenuId)
                    .HasName("PK_MDIMenu_1");

                entity.ToTable("MDIMenu");

                entity.Property(e => e.MenuKey).HasMaxLength(100);

                entity.Property(e => e.MenuName).HasMaxLength(100);
            });

            modelBuilder.Entity<MedicalRecordConfig>(entity =>
            {
                entity.ToTable("MedicalRecordConfig");

                entity.Property(e => e.Code).HasMaxLength(20);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<MenuMaster>(entity =>
            {
                entity.ToTable("MenuMaster");

                entity.Property(e => e.Icon).HasMaxLength(250);

                entity.Property(e => e.LinkAction).HasMaxLength(250);

                entity.Property(e => e.LinkName).HasMaxLength(250);

                entity.Property(e => e.PermissionCode).HasMaxLength(50);
            });

            modelBuilder.Entity<MessageConfiguration>(entity =>
            {
                entity.HasKey(e => e.MessageConfigId)
                    .HasName("PK_MessageConfiguration1");

                entity.ToTable("MessageConfiguration");

                entity.Property(e => e.BaseUrl)
                    .HasColumnType("ntext")
                    .HasColumnName("BaseURL");

                entity.Property(e => e.CreatedBy).HasMaxLength(50);

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.MessageType).HasMaxLength(50);

                entity.Property(e => e.OriginalUrl)
                    .HasColumnType("ntext")
                    .HasColumnName("OriginalURL");

                entity.Property(e => e.ParameterUrl)
                    .HasColumnType("ntext")
                    .HasColumnName("ParameterURL");

                entity.Property(e => e.UpdatedBy).HasMaxLength(50);

                entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

                entity.Property(e => e.VendorName).HasMaxLength(500);
            });

            modelBuilder.Entity<MessageTypeParameter>(entity =>
            {
                entity.Property(e => e.CreatedBy).HasMaxLength(50);

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.IdColumn).HasMaxLength(50);

                entity.Property(e => e.IsEmail).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsSms).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsWhatsApp).HasDefaultValueSql("((0))");

                entity.Property(e => e.MessageType).HasMaxLength(100);

                entity.Property(e => e.MessageUrl).HasColumnName("MessageURL");

                entity.Property(e => e.ModuleName)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.TemplateName).HasMaxLength(150);

                entity.Property(e => e.UpdatedBy).HasMaxLength(50);

                entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

                entity.Property(e => e.ViewName).HasColumnType("ntext");
            });

            modelBuilder.Entity<MisIpgroWiseTot>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("MIS_IPGroWiseTot");

                entity.Property(e => e.ChargeNetAmt).HasColumnType("money");

                entity.Property(e => e.ChargesConAmt).HasColumnType("money");

                entity.Property(e => e.DocNameId).HasColumnName("DocNameID");

                entity.Property(e => e.DoctorName).HasMaxLength(101);

                entity.Property(e => e.GroupNameS).HasMaxLength(100);

                entity.Property(e => e.Label)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("LABEL");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ServiceCnt).HasColumnName("ServiceCNT");
            });

            modelBuilder.Entity<MisOpdocPatCnt>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("MIS_OPDocPatCNT");

                entity.Property(e => e.DoctorName).HasMaxLength(101);

                entity.Property(e => e.Label)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("LABEL");
            });

            modelBuilder.Entity<MisOpdocRevTot>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("MIS_OPDocRevTot");

                entity.Property(e => e.DoctorName).HasMaxLength(101);

                entity.Property(e => e.Label)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("LABEL");

                entity.Property(e => e.NetBillAmount).HasColumnType("money");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.TotalBillAmount).HasColumnType("money");
            });

            modelBuilder.Entity<MisOpgroWiseTot>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("MIS_OPGroWiseTot");

                entity.Property(e => e.ChargeNetAmt).HasColumnType("money");

                entity.Property(e => e.ChargesConAmt).HasColumnType("money");

                entity.Property(e => e.DoctorName).HasMaxLength(101);

                entity.Property(e => e.GroupNameS).HasMaxLength(100);

                entity.Property(e => e.Label)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("LABEL");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ServiceCnt).HasColumnName("ServiceCNT");
            });

            modelBuilder.Entity<NeroOtdetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("NeroOTDetail");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AdviceonDischarge).HasColumnType("text");

                entity.Property(e => e.AnesthetishId).HasColumnName("AnesthetishID");

                entity.Property(e => e.AnesthetishId1).HasColumnName("AnesthetishID1");

                entity.Property(e => e.AnesthetishType)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.BloodLoss).HasMaxLength(500);

                entity.Property(e => e.Findings).HasColumnType("text");

                entity.Property(e => e.Otdate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTDate");

                entity.Property(e => e.OtneroId)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("OTNeroId");

                entity.Property(e => e.Ottime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTTime");

                entity.Property(e => e.Position).HasMaxLength(500);

                entity.Property(e => e.SurgeonId).HasColumnName("SurgeonID");

                entity.Property(e => e.Surgery).HasColumnType("text");

                entity.Property(e => e.SurgeryName).HasMaxLength(300);
            });

            modelBuilder.Entity<NewPriceList>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("NewPriceList");

                entity.Property(e => e.ClassName).HasMaxLength(50);

                entity.Property(e => e.ClassRate).HasColumnType("money");

                entity.Property(e => e.GroupName).HasMaxLength(100);

                entity.Property(e => e.NewPrice)
                    .HasColumnType("money")
                    .HasColumnName("New_Price");

                entity.Property(e => e.ServiceName).HasMaxLength(500);
            });

            modelBuilder.Entity<NotificationMaster>(entity =>
            {
                entity.ToTable("NotificationMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ReadDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<Obst>(entity =>
            {
                entity.ToTable("Obst");

                entity.Property(e => e.ObstId).HasColumnName("ObstID");

                entity.Property(e => e.AbdCircms).HasMaxLength(50);

                entity.Property(e => e.AbdCriWks).HasMaxLength(50);

                entity.Property(e => e.Anomalies).HasMaxLength(200);

                entity.Property(e => e.ApproxEddbyUsg)
                    .HasMaxLength(50)
                    .HasColumnName("ApproxEDDByUSG");

                entity.Property(e => e.ApproxWeight).HasMaxLength(50);

                entity.Property(e => e.Bpdcms)
                    .HasMaxLength(50)
                    .HasColumnName("BPDcms");

                entity.Property(e => e.Bpdwks)
                    .HasMaxLength(50)
                    .HasColumnName("BPDWks");

                entity.Property(e => e.CardiacActivity).HasMaxLength(50);

                entity.Property(e => e.CervicalLength).HasMaxLength(50);

                entity.Property(e => e.Clrwks)
                    .HasMaxLength(50)
                    .HasColumnName("CLRWks");

                entity.Property(e => e.Comments).HasMaxLength(200);

                entity.Property(e => e.Crlcms)
                    .HasMaxLength(50)
                    .HasColumnName("CRLcms");

                entity.Property(e => e.EddbyLmp)
                    .HasMaxLength(50)
                    .HasColumnName("EDDbyLMP");

                entity.Property(e => e.FemurWks).HasMaxLength(50);

                entity.Property(e => e.Femurcms).HasMaxLength(50);

                entity.Property(e => e.FetalMovements).HasMaxLength(50);

                entity.Property(e => e.Fhs)
                    .HasMaxLength(50)
                    .HasColumnName("FHS");

                entity.Property(e => e.Grade).HasMaxLength(50);

                entity.Property(e => e.HeadCriWks).HasMaxLength(50);

                entity.Property(e => e.HeadCricms).HasMaxLength(50);

                entity.Property(e => e.InternalOs)
                    .HasMaxLength(50)
                    .HasColumnName("InternalOS");

                entity.Property(e => e.Liquor).HasMaxLength(50);

                entity.Property(e => e.Lmp)
                    .HasMaxLength(50)
                    .HasColumnName("LMP");

                entity.Property(e => e.Msdcms)
                    .HasMaxLength(50)
                    .HasColumnName("MSDcms");

                entity.Property(e => e.Msdwks)
                    .HasMaxLength(50)
                    .HasColumnName("MSDWks");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.Placenta).HasMaxLength(50);

                entity.Property(e => e.PresentationLie).HasMaxLength(50);

                entity.Property(e => e.SingleTwinPregnancyDays).HasMaxLength(50);

                entity.Property(e => e.SingleTwinPregnancyWks).HasMaxLength(50);

                entity.Property(e => e.TheFetalMaturity).HasMaxLength(50);

                entity.Property(e => e.TranDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<OpIpColCashRefund>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("OP_IP_ColCash_Refund");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.TodRefCollection).HasColumnType("money");
            });

            modelBuilder.Entity<OpIpCollection>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("OP_IP_Collection");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.TodaysCollection).HasColumnType("money");
            });

            modelBuilder.Entity<OpIpCollectionRefund>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("OP_IP_Collection_Refund");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.TodRefCollection).HasColumnType("money");
            });

            modelBuilder.Entity<OpphAppSmsqueryTempleteSm>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("OPPhAppSMSQueryTemplete_SMS");

                entity.Property(e => e.Address).HasMaxLength(100);

                entity.Property(e => e.AppDate).HasMaxLength(11);

                entity.Property(e => e.DepartmentName).HasMaxLength(50);

                entity.Property(e => e.DoctorMobileNo).HasMaxLength(20);

                entity.Property(e => e.DoctorName).HasMaxLength(152);

                entity.Property(e => e.MobileNo)
                    .HasMaxLength(15)
                    .IsFixedLength();

                entity.Property(e => e.PatientName).HasMaxLength(152);

                entity.Property(e => e.PhAppDate).HasMaxLength(10);

                entity.Property(e => e.PhAppTime)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.PhoneAppDate).HasColumnType("datetime");

                entity.Property(e => e.SeqNo).HasMaxLength(50);

                entity.Property(e => e.TodaysDate).HasMaxLength(10);
            });

            modelBuilder.Entity<OpsmsqueryTempleteSm>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("OPSMSQueryTemplete_SMS");

                entity.Property(e => e.AgeYear).HasMaxLength(10);

                entity.Property(e => e.DoctorMobileNo).HasMaxLength(20);

                entity.Property(e => e.DoctorName).HasMaxLength(105);

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.Opdno)
                    .HasMaxLength(50)
                    .HasColumnName("OPDNo");

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.PbillNo).HasColumnName("PBillNo");

                entity.Property(e => e.RefDoctorMobileNo).HasMaxLength(20);

                entity.Property(e => e.RefDoctorName).HasMaxLength(105);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.TodaysDate).HasMaxLength(10);
            });

            modelBuilder.Entity<Otcharge>(entity =>
            {
                entity.HasKey(e => e.OtchargesId);

                entity.ToTable("OTCharges");

                entity.Property(e => e.OtchargesId).HasColumnName("OTChargesId");

                entity.Property(e => e.ChargesDate).HasColumnType("datetime");

                entity.Property(e => e.ChargesId).HasColumnName("ChargesID");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");
            });

            modelBuilder.Entity<Otdetail>(entity =>
            {
                entity.ToTable("OTDetails");

                entity.Property(e => e.OtdetailId).HasColumnName("OTDetailID");

                entity.Property(e => e.BirthRegNo).HasMaxLength(50);

                entity.Property(e => e.BirthTime).HasColumnType("datetime");

                entity.Property(e => e.OpDate).HasColumnType("datetime");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OperationNotes).HasMaxLength(500);

                entity.Property(e => e.Optime)
                    .HasColumnType("datetime")
                    .HasColumnName("OPTime");

                entity.Property(e => e.OtheaderNo).HasColumnName("OTHeaderNo");

                entity.Property(e => e.TheaterName).HasMaxLength(50);

                entity.Property(e => e.TranDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<PartsOfSurgeryMaster>(entity =>
            {
                entity.HasKey(e => e.PartsOfSurgeryId);

                entity.ToTable("PartsOfSurgery_Master");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ImgOfSurgeryPart).HasMaxLength(500);

                entity.Property(e => e.NameOfSurgeryPart).HasMaxLength(500);
            });

            modelBuilder.Entity<PatientTransport>(entity =>
            {
                entity.HasKey(e => e.AmbulanceTransId)
                    .HasName("PK__PatientT__DF8F42E0F52F9768");

                entity.ToTable("PatientTransport");

                entity.Property(e => e.DriverContactNo).HasMaxLength(15);

                entity.Property(e => e.DriverName).HasMaxLength(100);

                entity.Property(e => e.DropoffAddress).HasMaxLength(250);

                entity.Property(e => e.Note)
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PatientAddress).HasMaxLength(250);

                entity.Property(e => e.PatientName).HasMaxLength(100);

                entity.Property(e => e.PickupAddress).HasMaxLength(250);

                entity.Property(e => e.PickupDate).HasColumnType("datetime");

                entity.Property(e => e.VehicleModel).HasMaxLength(100);

                entity.Property(e => e.VehicleNo).HasMaxLength(50);
            });

            modelBuilder.Entity<PatientTypeMaster>(entity =>
            {
                entity.HasKey(e => e.PatientTypeId);

                entity.ToTable("PatientTypeMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PatientType).HasMaxLength(100);
            });

            modelBuilder.Entity<PatientUser>(entity =>
            {
                entity.ToTable("Patient_Users");

                entity.HasIndex(e => e.MobileNo, "UX_Patient_Users_MobileNo")
                    .IsUnique();

                entity.Property(e => e.Address).HasMaxLength(250);

                entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");

                entity.Property(e => e.DateofBirth).HasColumnType("date");

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.MiddleName).HasMaxLength(50);

                entity.Property(e => e.MobileNo).HasMaxLength(15);

                entity.Property(e => e.UnitId).HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("Payment");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.BankName).HasMaxLength(100);

                entity.Property(e => e.CardBankName).HasMaxLength(100);

                entity.Property(e => e.CardDate).HasColumnType("datetime");

                entity.Property(e => e.CardNo).HasMaxLength(50);

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChAdvanceUsedAmount)
                    .HasColumnType("money")
                    .HasColumnName("Ch_AdvanceUsedAmount");

                entity.Property(e => e.ChCardPayAmount)
                    .HasColumnType("money")
                    .HasColumnName("Ch_CardPayAmount");

                entity.Property(e => e.ChCashPayAmount)
                    .HasColumnType("money")
                    .HasColumnName("Ch_CashPayAmount");

                entity.Property(e => e.ChChequePayAmount)
                    .HasColumnType("money")
                    .HasColumnName("Ch_ChequePayAmount");

                entity.Property(e => e.ChNeftpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("Ch_NEFTPayAmount");

                entity.Property(e => e.ChPayTmamount)
                    .HasColumnType("money")
                    .HasColumnName("Ch_PayTMAmount");

                entity.Property(e => e.ChequeDate).HasColumnType("datetime");

                entity.Property(e => e.ChequeNo).HasMaxLength(50);

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsSelfOrcompany).HasColumnName("IsSelfORCompany");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NeftbankMaster)
                    .HasMaxLength(50)
                    .HasColumnName("NEFTBankMaster");

                entity.Property(e => e.Neftdate)
                    .HasColumnType("datetime")
                    .HasColumnName("NEFTDate");

                entity.Property(e => e.Neftno)
                    .HasMaxLength(20)
                    .HasColumnName("NEFTNo");

                entity.Property(e => e.NeftpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("NEFTPayAmount");

                entity.Property(e => e.PayTmamount)
                    .HasColumnType("money")
                    .HasColumnName("PayTMAmount");

                entity.Property(e => e.PayTmdate)
                    .HasColumnType("datetime")
                    .HasColumnName("PayTMDate");

                entity.Property(e => e.PayTmtranNo)
                    .HasMaxLength(20)
                    .HasColumnName("PayTMTranNo");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentTime).HasColumnType("datetime");

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);

                entity.Property(e => e.Remark).HasMaxLength(500);

                entity.Property(e => e.Tdsamount).HasColumnName("TDSAmount");

                entity.Property(e => e.TranMode).HasMaxLength(30);

                entity.Property(e => e.Wfamount)
                    .HasColumnType("money")
                    .HasColumnName("WFAmount");
            });

            modelBuilder.Entity<PaymentPharmacy>(entity =>
            {
                entity.HasKey(e => e.PaymentId);

                entity.ToTable("PaymentPharmacy");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.BankName).HasMaxLength(100);

                entity.Property(e => e.CardBankName).HasMaxLength(100);

                entity.Property(e => e.CardDate).HasColumnType("datetime");

                entity.Property(e => e.CardNo).HasMaxLength(50);

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequeDate).HasColumnType("datetime");

                entity.Property(e => e.ChequeNo).HasMaxLength(50);

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsSelfOrcompany).HasColumnName("IsSelfORCompany");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NeftbankMaster)
                    .HasMaxLength(100)
                    .HasColumnName("NEFTBankMaster");

                entity.Property(e => e.Neftdate)
                    .HasColumnType("datetime")
                    .HasColumnName("NEFTDate");

                entity.Property(e => e.Neftno)
                    .HasMaxLength(20)
                    .HasColumnName("NEFTNo");

                entity.Property(e => e.NeftpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("NEFTPayAmount");

                entity.Property(e => e.Opdipdtype).HasColumnName("OPDIPDType");

                entity.Property(e => e.PayTmamount)
                    .HasColumnType("money")
                    .HasColumnName("PayTMAmount");

                entity.Property(e => e.PayTmdate)
                    .HasColumnType("datetime")
                    .HasColumnName("PayTMDate");

                entity.Property(e => e.PayTmtranNo)
                    .HasMaxLength(20)
                    .HasColumnName("PayTMTranNo");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentTime).HasColumnType("datetime");

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);

                entity.Property(e => e.Remark).HasMaxLength(500);

                entity.Property(e => e.Tdsamount)
                    .HasColumnType("money")
                    .HasColumnName("TDSAmount");

                entity.Property(e => e.TranMode).HasMaxLength(30);

                entity.Property(e => e.Wfamount)
                    .HasColumnType("money")
                    .HasColumnName("WFAmount");
            });

            modelBuilder.Entity<PermissionMaster>(entity =>
            {
                entity.ToTable("PermissionMaster");

                entity.HasOne(d => d.Menu)
                    .WithMany(p => p.PermissionMasters)
                    .HasForeignKey(d => d.MenuId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PermissionMaster_MenuMaster");
            });

            modelBuilder.Entity<PharTotalSalesV>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("PharTotalSales_v");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.TotalSales).HasColumnType("money");
            });

            modelBuilder.Entity<ProcedureMaster>(entity =>
            {
                entity.ToTable("ProcedureMaster");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ProcedureName).HasMaxLength(500);
            });

            modelBuilder.Entity<PsLvwRtrvPathologyResultIpwithAge>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ps_lvwRtrv_PathologyResultIPWithAge");

                entity.Property(e => e.AgeType).HasMaxLength(10);

                entity.Property(e => e.CategoryName).HasMaxLength(50);

                entity.Property(e => e.Formula).HasMaxLength(100);

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalRange).HasMaxLength(155);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParaBoldFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.ParameterShortName).HasMaxLength(100);

                entity.Property(e => e.PathReportId).HasColumnName("PathReportID");

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.PrintParameterName).HasMaxLength(100);

                entity.Property(e => e.ResultValue).HasMaxLength(500);

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<PsLvwRtrvPathologyResultLabwithAge>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ps_lvwRtrv_PathologyResultLABWithAge");

                entity.Property(e => e.AgeType).HasMaxLength(10);

                entity.Property(e => e.CategoryName).HasMaxLength(50);

                entity.Property(e => e.Formula).HasMaxLength(100);

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalRange).HasMaxLength(155);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParaBoldFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.ParameterShortName).HasMaxLength(100);

                entity.Property(e => e.PathReportId).HasColumnName("PathReportID");

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.PrintParameterName).HasMaxLength(100);

                entity.Property(e => e.ResultValue).HasMaxLength(500);

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestId).HasColumnName("SubTestID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.SuggestionNote).HasMaxLength(400);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<PsLvwRtrvPathologyResultOpwithAge>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ps_lvwRtrv_PathologyResultOPWithAge");

                entity.Property(e => e.AgeType).HasMaxLength(10);

                entity.Property(e => e.CategoryName).HasMaxLength(50);

                entity.Property(e => e.Formula).HasMaxLength(100);

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalRange).HasMaxLength(154);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParaBoldFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.ParameterShortName).HasMaxLength(100);

                entity.Property(e => e.PathReportId).HasColumnName("PathReportID");

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.PrintParameterName).HasMaxLength(100);

                entity.Property(e => e.ResultValue).HasMaxLength(500);

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<PsViewLvwRtrvPathologyResultIpwithAgeMachineUpload>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ps_View_lvwRtrv_PathologyResultIPWithAge_MachineUpload");

                entity.Property(e => e.AgeType).HasMaxLength(10);

                entity.Property(e => e.Formula).HasMaxLength(100);

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalRange).HasMaxLength(155);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParaBoldFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.ParameterShortName).HasMaxLength(100);

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.RegNo)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ResultValue)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Rundate)
                    .HasColumnType("datetime")
                    .HasColumnName("RUNDATE");

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestId).HasColumnName("SubTestID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.Tmpvalue)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TMPVALUE");

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<PsViewLvwRtrvPathologyResultOpwithAgeMachineUpload>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ps_View_lvwRtrv_PathologyResultOPWithAge_MachineUpload");

                entity.Property(e => e.AgeType).HasMaxLength(10);

                entity.Property(e => e.Formula).HasMaxLength(100);

                entity.Property(e => e.MaxValue).HasMaxLength(50);

                entity.Property(e => e.MinValue).HasMaxLength(50);

                entity.Property(e => e.NormalRange).HasMaxLength(155);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.ParaBoldFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ParameterName).HasMaxLength(100);

                entity.Property(e => e.ParameterShortName).HasMaxLength(100);

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.RegNo)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ResultValue)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Rundate)
                    .HasColumnType("datetime")
                    .HasColumnName("RUNDATE");

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SubTestName).HasMaxLength(200);

                entity.Property(e => e.TestName).HasMaxLength(200);

                entity.Property(e => e.Tmpvalue)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TMPVALUE");

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<Refund>(entity =>
            {
                entity.ToTable("Refund");

                entity.Property(e => e.ApprovalDatetime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsApproval).HasColumnName("isApproval");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.RefundDate).HasColumnType("datetime");

                entity.Property(e => e.RefundNo).HasMaxLength(20);

                entity.Property(e => e.RefundTime).HasColumnType("datetime");

                entity.Property(e => e.Remark).HasMaxLength(255);
            });

            modelBuilder.Entity<Registration>(entity =>
            {
                entity.HasKey(e => e.RegId);

                entity.ToTable("Registration");

                entity.HasIndex(e => e.MobileNo, "IX_Registrations_MobileNo");

                entity.HasIndex(e => e.RegNo, "IX_Registrations_RegNo");

                entity.Property(e => e.AadharCardNo).HasMaxLength(25);

                entity.Property(e => e.Address).HasMaxLength(200);

                entity.Property(e => e.Age).HasMaxLength(10);

                entity.Property(e => e.AgeDay).HasMaxLength(10);

                entity.Property(e => e.AgeMonth).HasMaxLength(10);

                entity.Property(e => e.AgeYear).HasMaxLength(10);

                entity.Property(e => e.AnnualIncome)
                    .HasColumnType("money")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.City).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DateofBirth).HasColumnType("datetime");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.EmgAadharCardNo).HasMaxLength(20);

                entity.Property(e => e.EmgContactPersonName).HasMaxLength(50);

                entity.Property(e => e.EmgDrivingLicenceNo).HasMaxLength(20);

                entity.Property(e => e.EmgLandlineNo).HasMaxLength(12);

                entity.Property(e => e.EmgMobileNo).HasMaxLength(12);

                entity.Property(e => e.EngAddress).HasMaxLength(100);

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.IsCharity).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsIndientOrWeaker).HasDefaultValueSql("((0))");

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MedTourismDateOfEntry).HasColumnType("datetime");

                entity.Property(e => e.MedTourismNationalityId)
                    .HasMaxLength(20)
                    .HasColumnName("MedTourismNationalityID");

                entity.Property(e => e.MedTourismOfficeWorkAddress).HasMaxLength(100);

                entity.Property(e => e.MedTourismPassportNo).HasMaxLength(20);

                entity.Property(e => e.MedTourismPortOfEntry).HasMaxLength(20);

                entity.Property(e => e.MedTourismResidentialAddress).HasMaxLength(100);

                entity.Property(e => e.MedTourismVisaIssueDate).HasColumnType("datetime");

                entity.Property(e => e.MedTourismVisaValidityDate).HasColumnType("datetime");

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PanCardNo).HasMaxLength(10);

                entity.Property(e => e.PhoneNo).HasMaxLength(20);

                entity.Property(e => e.Photo)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.RationCardNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.RegDate).HasColumnType("datetime");

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.RegPrefix).HasMaxLength(20);

                entity.Property(e => e.RegTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<RegistrationSmsquery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("RegistrationSMSQuery");

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(651)
                    .HasColumnName("SMSString");
            });

            modelBuilder.Entity<ReportBatchLog>(entity =>
            {
                entity.HasKey(e => e.BatchId)
                    .HasName("PK__ReportBa__5D55CE58D0FFE440");

                entity.ToTable("ReportBatchLog");

                entity.Property(e => e.BatchId).ValueGeneratedNever();

                entity.Property(e => e.EndTime).HasColumnType("datetime");

                entity.Property(e => e.ExecutedBy)
                    .HasMaxLength(128)
                    .HasDefaultValueSql("(suser_sname())");

                entity.Property(e => e.StartTime).HasColumnType("datetime");

                entity.Property(e => e.Status).HasMaxLength(20);
            });

            modelBuilder.Entity<ReportConfig>(entity =>
            {
                entity.HasKey(e => e.ReportId)
                    .HasName("PK__ReportCo__D5BD480551430DDE");

                entity.ToTable("ReportConfig");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.ReportName).HasMaxLength(100);

                entity.Property(e => e.ReportType).HasMaxLength(50);
            });

            modelBuilder.Entity<ReportDatum>(entity =>
            {
                entity.HasKey(e => e.ReportDataId)
                    .HasName("PK__ReportDa__8F548817C2C64344");

                entity.Property(e => e.Category).HasMaxLength(100);

                entity.Property(e => e.Dbyamount)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("DBYAmount")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.LoadDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Lysd)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("LYSD")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Lytd)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("LYTD")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Mtd)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("MTD")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Pmt)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("PMT")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ReportDate).HasColumnType("date");

                entity.Property(e => e.ReportName).HasMaxLength(100);

                entity.Property(e => e.TodayAmount)
                    .HasColumnType("decimal(18, 2)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.YesterdayAmount)
                    .HasColumnType("decimal(18, 2)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ytd)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("YTD")
                    .HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<ReportDemo>(entity =>
            {
                entity.HasKey(e => e.ReportId);

                entity.ToTable("ReportDemo");

                entity.Property(e => e.ReportId).ValueGeneratedNever();

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.ReportSpname).HasColumnName("ReportSPName");

                entity.Property(e => e.SummaryLabel).HasColumnName("summaryLabel");

                entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
            });

            modelBuilder.Entity<ReportExecutionLog>(entity =>
            {
                entity.HasKey(e => e.LogId)
                    .HasName("PK__ReportEx__5E5486483F23FF55");

                entity.ToTable("ReportExecutionLog");

                entity.Property(e => e.EndTime).HasColumnType("datetime");

                entity.Property(e => e.ExecutedBy)
                    .HasMaxLength(128)
                    .HasDefaultValueSql("(suser_sname())");

                entity.Property(e => e.ReportName).HasMaxLength(100);

                entity.Property(e => e.StartTime).HasColumnType("datetime");

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.HasOne(d => d.Batch)
                    .WithMany(p => p.ReportExecutionLogs)
                    .HasForeignKey(d => d.BatchId)
                    .HasConstraintName("FK_ReportExecutionLog_Batch");

                entity.HasOne(d => d.Report)
                    .WithMany(p => p.ReportExecutionLogs)
                    .HasForeignKey(d => d.ReportId)
                    .HasConstraintName("FK_ReportExecutionLog_Config");
            });

            modelBuilder.Entity<RoleMaster>(entity =>
            {
                entity.HasKey(e => e.RoleId);

                entity.ToTable("RoleMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.RoleName).HasMaxLength(250);
            });

            modelBuilder.Entity<RoleTemplateDetail>(entity =>
            {
                entity.HasKey(e => e.RoleDetailId);

                entity.ToTable("RoleTemplateDetail");

                entity.Property(e => e.MenuKey).HasMaxLength(100);
            });

            modelBuilder.Entity<RoleTemplateMaster>(entity =>
            {
                entity.HasKey(e => e.RoleId);

                entity.ToTable("RoleTemplateMaster");

                entity.Property(e => e.RoleName).HasMaxLength(100);
            });

            modelBuilder.Entity<RoomMaster>(entity =>
            {
                entity.HasKey(e => e.RoomId);

                entity.ToTable("RoomMaster");

                entity.Property(e => e.ClassId).HasColumnName("ClassID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.RoomName).HasMaxLength(100);
            });

            modelBuilder.Entity<RtrvAdvDetForPay>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("Rtrv_AdvDetForPay");

                entity.Property(e => e.AdvanceAmount).HasColumnType("money");

                entity.Property(e => e.AdvanceDetailId).HasColumnName("AdvanceDetailID");

                entity.Property(e => e.BalanceAmount).HasColumnType("money");

                entity.Property(e => e.CardBankName).HasMaxLength(100);

                entity.Property(e => e.CardDate).HasColumnType("datetime");

                entity.Property(e => e.CardNo).HasMaxLength(50);

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequeBankName).HasMaxLength(100);

                entity.Property(e => e.ChequeNo).HasMaxLength(50);

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.Date)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.NeftbankMaster)
                    .HasMaxLength(50)
                    .HasColumnName("NEFTBankMaster");

                entity.Property(e => e.Neftdate)
                    .HasColumnType("datetime")
                    .HasColumnName("NEFTDate");

                entity.Property(e => e.Neftno)
                    .HasMaxLength(20)
                    .HasColumnName("NEFTNo");

                entity.Property(e => e.NeftpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("NEFTPayAmount");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.PayTmamount)
                    .HasColumnType("money")
                    .HasColumnName("PayTMAmount");

                entity.Property(e => e.PayTmdate)
                    .HasColumnType("datetime")
                    .HasColumnName("PayTMDate");

                entity.Property(e => e.PayTmtranNo)
                    .HasMaxLength(20)
                    .HasColumnName("PayTMTranNo");

                entity.Property(e => e.PaymentId).HasColumnName("PaymentID");

                entity.Property(e => e.Reason).HasMaxLength(200);

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.UsedAmount).HasColumnType("money");
            });

            modelBuilder.Entity<SalesGstdateWise>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("SalesGSTDateWise");

                entity.Property(e => e.GrossAmount).HasColumnType("money");

                entity.Property(e => e.Mrpamount)
                    .HasColumnType("money")
                    .HasColumnName("MRPAmount");

                entity.Property(e => e.SalesDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Sales_Date");

                entity.Property(e => e.TotalGstamount)
                    .HasColumnType("money")
                    .HasColumnName("Total_GSTAmount");
            });

            modelBuilder.Entity<SalesGststoreWiseOpip>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("SalesGSTStoreWise_OPIP");

                entity.Property(e => e.Cgstamt)
                    .HasColumnType("money")
                    .HasColumnName("CGSTAmt");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.GrossAmount).HasColumnType("money");

                entity.Property(e => e.Gstper).HasColumnName("GSTPer");

                entity.Property(e => e.Lbl)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("lbl");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.Sgstamt)
                    .HasColumnType("money")
                    .HasColumnName("SGSTAmt");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.TaxableAmount).HasColumnType("money");
            });

            modelBuilder.Entity<SalesPaymentDateWise>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("SalesPaymentDateWise");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<SalesRefundDateWise>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("SalesRefundDateWise");

                entity.Property(e => e.CashPay).HasColumnType("money");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");
            });

            modelBuilder.Entity<SalesReturnAmt>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("SalesReturnAmt");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.Amount).HasColumnType("money");

                entity.Property(e => e.Credit)
                    .HasMaxLength(500)
                    .HasColumnName("CREDIT");

                entity.Property(e => e.Debit)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("DEBIT");

                entity.Property(e => e.Mdate)
                    .HasColumnType("datetime")
                    .HasColumnName("MDate");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");
            });

            modelBuilder.Entity<SalesReturnGstdateWise>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("SalesReturnGSTDateWise");

                entity.Property(e => e.GrossAmount).HasColumnType("money");

                entity.Property(e => e.Mrpamount)
                    .HasColumnType("money")
                    .HasColumnName("MRPAmount");

                entity.Property(e => e.SalesReturnDate)
                    .HasColumnType("datetime")
                    .HasColumnName("SalesReturn_Date");

                entity.Property(e => e.TotalGstamount)
                    .HasColumnType("money")
                    .HasColumnName("Total_GSTAmount");
            });

            modelBuilder.Entity<SalesReturnGststoreWise>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("SalesReturnGSTStoreWise");

                entity.Property(e => e.Cgstamt)
                    .HasColumnType("money")
                    .HasColumnName("CGSTAmt");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.GrossAmount).HasColumnType("money");

                entity.Property(e => e.Gstper).HasColumnName("GSTPer");

                entity.Property(e => e.Lbl)
                    .HasMaxLength(17)
                    .IsUnicode(false)
                    .HasColumnName("lbl");

                entity.Property(e => e.Sgstamt)
                    .HasColumnType("money")
                    .HasColumnName("SGSTAmt");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.TaxableAmount).HasColumnType("money");
            });

            modelBuilder.Entity<SalesReturnGststoreWiseOpip>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("SalesReturnGSTStoreWise_OPIP");

                entity.Property(e => e.Cgstamt)
                    .HasColumnType("money")
                    .HasColumnName("CGSTAmt");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.GrossAmount).HasColumnType("money");

                entity.Property(e => e.Gstper).HasColumnName("GSTPer");

                entity.Property(e => e.Lbl)
                    .HasMaxLength(17)
                    .IsUnicode(false)
                    .HasColumnName("lbl");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.Sgstamt)
                    .HasColumnType("money")
                    .HasColumnName("SGSTAmt");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.TaxableAmount).HasColumnType("money");
            });

            modelBuilder.Entity<ScheduleLog>(entity =>
            {
                entity.Property(e => e.ExecuteDay).HasColumnType("date");

                entity.Property(e => e.ExecuteOn).HasColumnType("datetime");

                entity.HasOne(d => d.Schedule)
                    .WithMany(p => p.ScheduleLogs)
                    .HasForeignKey(d => d.ScheduleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ScheduleLogs_ScheduleMaster");
            });

            modelBuilder.Entity<ScheduleMaster>(entity =>
            {
                entity.ToTable("ScheduleMaster");

                entity.Property(e => e.Days).HasMaxLength(250);

                entity.Property(e => e.EndDate).HasColumnType("date");

                entity.Property(e => e.ScheduleName).HasMaxLength(250);

                entity.Property(e => e.StartDate).HasColumnType("date");
            });

            modelBuilder.Entity<SerPer>(entity =>
            {
                entity.HasKey(e => e.SerId);

                entity.ToTable("SerPer");

                entity.Property(e => e.SerPer1).HasColumnName("SerPer");

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");
            });

            modelBuilder.Entity<ServiceDetail>(entity =>
            {
                entity.ToTable("ServiceDetail");

                entity.HasIndex(e => new { e.TariffId, e.ServiceId, e.ClassId }, "IX_ServiceDetail_Tariff");

                entity.Property(e => e.ClassRate).HasColumnType("money");

                entity.Property(e => e.Cprate)
                    .HasColumnType("money")
                    .HasColumnName("CPRate");

                entity.Property(e => e.DiscountAmount).HasColumnType("money");

                entity.Property(e => e.PatientRate).HasColumnType("money");

                entity.HasOne(d => d.Service)
                    .WithMany(p => p.ServiceDetails)
                    .HasForeignKey(d => d.ServiceId)
                    .HasConstraintName("FK_ServiceDetail_ServiceMaster");
            });

            modelBuilder.Entity<ServiceMaster>(entity =>
            {
                entity.HasKey(e => e.ServiceId);

                entity.ToTable("ServiceMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoctorId).HasDefaultValueSql("((0))");

                entity.Property(e => e.EffectiveDate).HasColumnType("datetime");

                entity.Property(e => e.EmgAmt)
                    .HasColumnType("money")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EmgEndTime).HasColumnType("datetime");

                entity.Property(e => e.EmgPer).HasDefaultValueSql("((0))");

                entity.Property(e => e.EmgStartTime).HasColumnType("datetime");

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.IsDocEditable).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsEmergency).HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PackageConsumableAmount).HasColumnType("money");

                entity.Property(e => e.PackageIcudays).HasColumnName("PackageICUDays");

                entity.Property(e => e.PackageMedicineAmount).HasColumnType("money");

                entity.Property(e => e.PackageType).HasMaxLength(100);

                entity.Property(e => e.ServiceCode).HasMaxLength(50);

                entity.Property(e => e.ServiceName).HasMaxLength(200);

                entity.Property(e => e.ServiceShortDesc).HasMaxLength(200);

                entity.Property(e => e.SubGroupId).HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<ServiceWiseCompanyCode>(entity =>
            {
                entity.HasKey(e => e.ServiceDetCompId);

                entity.ToTable("ServiceWiseCompanyCode");

                entity.Property(e => e.CompanyCode).HasMaxLength(50);

                entity.Property(e => e.CompanyServicePrint).HasMaxLength(500);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<SmsoutGoing>(entity =>
            {
                entity.ToTable("SMSOutGoing");

                entity.HasIndex(e => e.IsSent, "_dta_index_SMSOutGoing_11_1949249999__K4_1_2_3")
                    .HasFillFactor(90);

                entity.Property(e => e.SmsoutGoingId).HasColumnName("SMSOutGoingID");

                entity.Property(e => e.MobileNumber).HasMaxLength(50);

                entity.Property(e => e.Smsdate)
                    .HasColumnType("datetime")
                    .HasColumnName("SMSDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(700)
                    .HasColumnName("SMSString");

                entity.Property(e => e.Smsurl)
                    .HasMaxLength(1000)
                    .HasColumnName("smsurl");
            });

            modelBuilder.Entity<SmspdfConfig>(entity =>
            {
                entity.HasKey(e => e.Smsid);

                entity.ToTable("SMSPdfConfig");

                entity.Property(e => e.Smsid).HasColumnName("SMSId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FieldName).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PdfModeName).HasMaxLength(255);

                entity.Property(e => e.Section).HasMaxLength(100);

                entity.Property(e => e.TemplateName).HasMaxLength(100);

                entity.Property(e => e.Type).HasMaxLength(50);
            });

            modelBuilder.Entity<Sonography>(entity =>
            {
                entity.ToTable("Sonography");

                entity.Property(e => e.Comment).HasMaxLength(500);

                entity.Property(e => e.Liver).HasMaxLength(500);

                entity.Property(e => e.LtKideny).HasMaxLength(500);

                entity.Property(e => e.LtOvary).HasMaxLength(500);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.Pancrea).HasMaxLength(500);

                entity.Property(e => e.RtKidney).HasMaxLength(500);

                entity.Property(e => e.RtOvary).HasMaxLength(500);

                entity.Property(e => e.Spleen).HasMaxLength(500);

                entity.Property(e => e.TranDate).HasColumnType("datetime");

                entity.Property(e => e.Uterus).HasMaxLength(500);
            });

            modelBuilder.Entity<SsCommanModeMapping>(entity =>
            {
                entity.HasKey(e => e.SysgetTableId);

                entity.ToTable("SS_CommanModeMapping");

                entity.Property(e => e.SysModeName).HasMaxLength(255);

                entity.Property(e => e.SysModeType).HasMaxLength(255);

                entity.Property(e => e.SysProcedureName).HasMaxLength(255);
            });

            modelBuilder.Entity<SsConfigInitiateDischarge>(entity =>
            {
                entity.HasKey(e => e.SsInitateDiscId);

                entity.ToTable("SS_Config_initiateDischarge");

                entity.Property(e => e.SsInitateDiscId).HasColumnName("ssInitateDiscId");

                entity.Property(e => e.AddedByDatetime).HasColumnType("datetime");

                entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");

                entity.Property(e => e.DepartmentName).HasMaxLength(100);

                entity.Property(e => e.UpdatedByDatetime).HasColumnType("datetime");
            });

            modelBuilder.Entity<SsGstperConfig>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("SS_GSTPer_Config");

                entity.Property(e => e.Gstper).HasColumnName("GSTPer");
            });

            modelBuilder.Entity<SsMenuMaster>(entity =>
            {
                entity.ToTable("SS_Menu_master");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.MenuMasterAction)
                    .HasMaxLength(256)
                    .IsUnicode(false)
                    .HasColumnName("menu_master_action");

                entity.Property(e => e.MenuMasterBlock)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("menu_master_block");

                entity.Property(e => e.MenuMasterController)
                    .HasMaxLength(256)
                    .IsUnicode(false)
                    .HasColumnName("menu_master_controller");

                entity.Property(e => e.MenuMasterDisplaySrNo)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("menu_master_display_sr_no");

                entity.Property(e => e.MenuMasterIcon)
                    .HasMaxLength(256)
                    .IsUnicode(false)
                    .HasColumnName("menu_master_icon");

                entity.Property(e => e.MenuMasterId)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("menu_master_id");

                entity.Property(e => e.MenuMasterLinkName)
                    .HasMaxLength(256)
                    .IsUnicode(false)
                    .HasColumnName("menu_master_link_name");
            });

            modelBuilder.Entity<SsMenuMasterDetail>(entity =>
            {
                entity.HasKey(e => e.MenuSubId)
                    .HasName("PK_Menu_master_sub");

                entity.ToTable("SS_Menu_Master_detail");

                entity.Property(e => e.MenuSubId).HasColumnName("Menu_SubID");

                entity.Property(e => e.MenuMasterDetailAction)
                    .HasMaxLength(256)
                    .IsUnicode(false)
                    .HasColumnName("menu_master_detail_action");

                entity.Property(e => e.MenuMasterDetailBlock)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("menu_master_detail_block");

                entity.Property(e => e.MenuMasterDetailDisplaySrNo)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("menu_master_detail_display_sr_no");

                entity.Property(e => e.MenuMasterDetailIcon)
                    .HasMaxLength(100)
                    .HasColumnName("menu_master_detail_icon");

                entity.Property(e => e.MenuMasterDetailLinkName)
                    .HasMaxLength(256)
                    .IsUnicode(false)
                    .HasColumnName("menu_master_detail_link_name");

                entity.Property(e => e.MenuMasterDetailMasterId)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("menu_master_detail_master_id");

                entity.Property(e => e.MenuMasterDetailSrNo)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("menu_master_detail_sr_no");
            });

            modelBuilder.Entity<SsMenuMasterDetailDetail>(entity =>
            {
                entity.HasKey(e => e.MenuSubSubId)
                    .HasName("PK_Menu_master_Sub_Sub");

                entity.ToTable("SS_Menu_Master_detail_detail");

                entity.Property(e => e.MenuSubSubId).HasColumnName("Menu_Sub_SubID");

                entity.Property(e => e.MenuMasterDetailDetailAction)
                    .HasMaxLength(256)
                    .IsUnicode(false)
                    .HasColumnName("menu_master_detail_detail_action");

                entity.Property(e => e.MenuMasterDetailDetailBlock)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("menu_master_detail_detail_block");

                entity.Property(e => e.MenuMasterDetailDetailDisplaySrNo)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("menu_master_detail_detail_display_sr_no");

                entity.Property(e => e.MenuMasterDetailDetailIcon)
                    .HasMaxLength(100)
                    .HasColumnName("menu_master_detail_detail_icon");

                entity.Property(e => e.MenuMasterDetailDetailLinkName)
                    .HasMaxLength(256)
                    .IsUnicode(false)
                    .HasColumnName("menu_master_detail_detail_link_name");

                entity.Property(e => e.MenuMasterDetailDetailMasterId)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("menu_master_detail_detail_master_id");

                entity.Property(e => e.MenuMasterDetailDetailMasterSrNo)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("menu_master_detail_detail_master_sr_no");

                entity.Property(e => e.MenuMasterDetailDetailSrNo)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("menu_master_detail_detail_sr_no");
            });

            modelBuilder.Entity<SsMobileAppLogin>(entity =>
            {
                entity.HasKey(e => e.CustomerId);

                entity.ToTable("SS_MobileAppLogin");

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.CustomerAddress).HasMaxLength(500);

                entity.Property(e => e.CustomerMobileNo).HasMaxLength(20);

                entity.Property(e => e.CustomerName).HasMaxLength(100);

                entity.Property(e => e.CustomerPasscode).HasMaxLength(20);

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");
            });

            modelBuilder.Entity<SsRoleTemplateDetail>(entity =>
            {
                entity.HasKey(e => e.RoleDetId);

                entity.ToTable("SS_RoleTemplateDetail");

                entity.Property(e => e.AddedByDate).HasColumnType("datetime");

                entity.Property(e => e.MenuMasterAction)
                    .HasMaxLength(300)
                    .HasColumnName("menu_master_action");

                entity.Property(e => e.MenuMasterDetailAction)
                    .HasMaxLength(300)
                    .HasColumnName("menu_master_detail_action");

                entity.Property(e => e.MenuMasterDetailDetailAction)
                    .HasMaxLength(300)
                    .HasColumnName("menu_master_detail_detail_action");

                entity.Property(e => e.MenuMasterDetailDetailIcon)
                    .HasMaxLength(300)
                    .HasColumnName("menu_master_detail_detail_icon");

                entity.Property(e => e.MenuMasterDetailDetailLinkName)
                    .HasMaxLength(300)
                    .HasColumnName("menu_master_detail_detail_link_name");

                entity.Property(e => e.MenuMasterDetailIcon)
                    .HasMaxLength(300)
                    .HasColumnName("menu_master_detail_icon");

                entity.Property(e => e.MenuMasterDetailLinkName)
                    .HasMaxLength(300)
                    .HasColumnName("menu_master_detail_link_name");

                entity.Property(e => e.MenuMasterIcon)
                    .HasMaxLength(300)
                    .HasColumnName("menu_master_icon");

                entity.Property(e => e.MenuMasterId).HasColumnName("menu_master_id");

                entity.Property(e => e.MenuMasterLinkName)
                    .HasMaxLength(300)
                    .HasColumnName("menu_master_link_name");
            });

            modelBuilder.Entity<SsRoleTemplateMaster>(entity =>
            {
                entity.HasKey(e => e.RoleId);

                entity.ToTable("SS_RoleTemplateMaster");

                entity.Property(e => e.AddedByDate).HasColumnType("datetime");

                entity.Property(e => e.RoleName).HasMaxLength(100);

                entity.Property(e => e.UpdatedByDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<SsSmsConfig>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("SS_SMS_Config");

                entity.Property(e => e.Campaign)
                    .HasMaxLength(10)
                    .HasColumnName("campaign");

                entity.Property(e => e.ConType).HasMaxLength(20);

                entity.Property(e => e.Keys)
                    .HasMaxLength(30)
                    .HasColumnName("keys");

                entity.Property(e => e.Routeid).HasColumnName("routeid");

                entity.Property(e => e.SenderId).HasMaxLength(10);

                entity.Property(e => e.Spassword)
                    .HasMaxLength(100)
                    .HasColumnName("SPassword");

                entity.Property(e => e.StorageLocLink).HasMaxLength(500);

                entity.Property(e => e.Url)
                    .HasMaxLength(200)
                    .HasColumnName("url");

                entity.Property(e => e.UserName).HasMaxLength(100);
            });

            modelBuilder.Entity<StockLog>(entity =>
            {
                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.Remark).HasMaxLength(50);

                entity.HasOne(d => d.Stock)
                    .WithMany(p => p.StockLogs)
                    .HasForeignKey(d => d.StockId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StockLogs_T_CurrentStock");
            });

            modelBuilder.Entity<TAbhaCallbackformation>(entity =>
            {
                entity.HasKey(e => e.AbhaPatientInformationId)
                    .HasName("PK_T_AbhaPatientInformation");

                entity.ToTable("T_Abha_Callbackformation");

                entity.Property(e => e.AbhaNumber).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasMaxLength(50);

                entity.Property(e => e.Dob).HasMaxLength(50);

                entity.Property(e => e.Gender).HasMaxLength(20);

                entity.Property(e => e.MobileNumber).HasMaxLength(20);

                entity.Property(e => e.Name).HasMaxLength(255);

                entity.Property(e => e.PatientId).HasMaxLength(100);

                entity.Property(e => e.PatientName).HasMaxLength(255);

                entity.Property(e => e.SbxId).HasMaxLength(100);

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.TransactionId).HasMaxLength(100);
            });

            modelBuilder.Entity<TAbhaErrorLog>(entity =>
            {
                entity.ToTable("T_AbhaErrorLogs");

                entity.Property(e => e.ErrorId).HasMaxLength(250);

                entity.Property(e => e.FacilityId).HasMaxLength(50);

                entity.Property(e => e.ReceivedDate).HasColumnType("datetime");

                entity.Property(e => e.RequestId).HasMaxLength(250);

                entity.Property(e => e.TimeStamp).HasColumnType("datetime");
            });

            modelBuilder.Entity<TAbhaFileUpload>(entity =>
            {
                entity.HasKey(e => e.FileId);

                entity.ToTable("T_AbhaFileUploads");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opipno).HasColumnName("OPIPNo");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");
            });

            modelBuilder.Entity<TAbhaLinkTokenCallback>(entity =>
            {
                entity.HasKey(e => e.CallbackId)
                    .HasName("PK__T_AbhaLi__65181491D612B761");

                entity.ToTable("T_AbhaLinkTokenCallback");

                entity.Property(e => e.AbhaAddress).HasMaxLength(200);

                entity.Property(e => e.AbhaNumber).HasMaxLength(50);

                entity.Property(e => e.CallbackDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.ErrorCode).HasMaxLength(100);

                entity.Property(e => e.Name).HasMaxLength(200);

                entity.Property(e => e.OnCareRequestId)
                    .HasMaxLength(100)
                    .HasColumnName("onCareRequestId");

                entity.Property(e => e.RequestId).HasMaxLength(100);

                entity.Property(e => e.RequestOn).HasColumnType("datetime");

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.YearOfBirth).HasMaxLength(10);
            });

            modelBuilder.Entity<TAbhaOnDiscover>(entity =>
            {
                entity.ToTable("T_ABHA_OnDiscover");

                entity.Property(e => e.AbhaAddress).HasMaxLength(150);

                entity.Property(e => e.AbhaNumber).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Gender).HasMaxLength(10);

                entity.Property(e => e.Mobile).HasMaxLength(20);

                entity.Property(e => e.PatientId).HasMaxLength(100);

                entity.Property(e => e.PatientName).HasMaxLength(200);

                entity.Property(e => e.TransactionId).HasMaxLength(255);
            });

            modelBuilder.Entity<TAbill>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_ABill");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.BalanceAmt).HasColumnType("money");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillTime).HasColumnType("datetime");

                entity.Property(e => e.CompanyRefNo).HasMaxLength(50);

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.NetPayableAmt).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PaidAmt).HasColumnType("money");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.TotalAdvanceAmount).HasColumnType("money");

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<TAbillDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_ABillDetails");

                entity.Property(e => e.ChargesId).HasColumnName("ChargesID");
            });

            modelBuilder.Entity<TAddCharge>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_AddCharges");

                entity.Property(e => e.ChargesDate).HasColumnType("datetime");

                entity.Property(e => e.ChargesTime).HasColumnType("datetime");

                entity.Property(e => e.ConcessionAmount).HasColumnType("money");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsDoctorShareGenerated).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsInterimBillFlag).HasDefaultValueSql("((0))");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PackageMainChargeId).HasColumnName("PackageMainChargeID");

                entity.Property(e => e.TchId)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("TChId");
            });

            modelBuilder.Entity<TAdditionalDocPay>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_AdditionalDocPay");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.DocAmount).HasColumnType("money");

                entity.Property(e => e.PatientName).HasMaxLength(200);

                entity.Property(e => e.PbillNo).HasColumnName("PBillNo");

                entity.Property(e => e.Price).HasColumnType("money");

                entity.Property(e => e.ServiceName).HasMaxLength(200);

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.TranDate).HasColumnType("datetime");

                entity.Property(e => e.TranId).ValueGeneratedOnAdd();

                entity.Property(e => e.TranTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TAdmRefInfo>(entity =>
            {
                entity.HasKey(e => e.AdmVisitId);

                entity.ToTable("T_AdmRefInfo");

                entity.Property(e => e.AdmVisitId).HasColumnName("AdmVisitID");

                entity.Property(e => e.AdmId).HasColumnName("AdmID");

                entity.Property(e => e.RefVdate)
                    .HasColumnType("datetime")
                    .HasColumnName("RefVDate");

                entity.Property(e => e.RefVtime)
                    .HasColumnType("datetime")
                    .HasColumnName("RefVTime");
            });

            modelBuilder.Entity<TAdvDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_AdvDetail");

                entity.Property(e => e.TadvDaddedBy).HasColumnName("TAdvDAddedBy");

                entity.Property(e => e.TadvDadvanceAmount)
                    .HasColumnType("money")
                    .HasColumnName("TAdvDAdvanceAmount");

                entity.Property(e => e.TadvDadvanceDetailId).HasColumnName("TAdvDAdvanceDetailID");

                entity.Property(e => e.TadvDadvanceId).HasColumnName("TAdvDAdvanceId");

                entity.Property(e => e.TadvDadvanceNo)
                    .HasMaxLength(50)
                    .HasColumnName("TAdvDAdvanceNo");

                entity.Property(e => e.TadvDbalanceAmount)
                    .HasColumnType("money")
                    .HasColumnName("TAdvDBalanceAmount");

                entity.Property(e => e.TadvDdate)
                    .HasColumnType("datetime")
                    .HasColumnName("TAdvDDate");

                entity.Property(e => e.TadvDisCancelled).HasColumnName("TAdvDIsCancelled");

                entity.Property(e => e.TadvDisCancelledDate)
                    .HasColumnType("datetime")
                    .HasColumnName("TAdvDIsCancelledDate");

                entity.Property(e => e.TadvDisCancelledby).HasColumnName("TAdvDIsCancelledby");

                entity.Property(e => e.TadvDopdIpdId).HasColumnName("TAdvDOPD_IPD_Id");

                entity.Property(e => e.TadvDopdIpdType).HasColumnName("TAdvDOPD_IPD_Type");

                entity.Property(e => e.TadvDreason)
                    .HasMaxLength(200)
                    .HasColumnName("TAdvDReason");

                entity.Property(e => e.TadvDreasonOfAdvanceId).HasColumnName("TAdvDReasonOfAdvanceId");

                entity.Property(e => e.TadvDrefId).HasColumnName("TAdvDRefId");

                entity.Property(e => e.TadvDrefundAmount)
                    .HasColumnType("money")
                    .HasColumnName("TAdvDRefundAmount");

                entity.Property(e => e.TadvDtime)
                    .HasColumnType("datetime")
                    .HasColumnName("TAdvDTime");

                entity.Property(e => e.TadvDtransactionId).HasColumnName("TAdvDTransactionID");

                entity.Property(e => e.TadvDusedAmount)
                    .HasColumnType("money")
                    .HasColumnName("TAdvDUsedAmount");
            });

            modelBuilder.Entity<TAdvHeader>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_AdvHeader");

                entity.Property(e => e.TadvAddedBy).HasColumnName("TAdvAddedBy");

                entity.Property(e => e.TadvAdvanceAmount).HasColumnName("TAdvAdvanceAmount");

                entity.Property(e => e.TadvAdvanceId).HasColumnName("TAdvAdvanceId");

                entity.Property(e => e.TadvAdvanceUsedAmount).HasColumnName("TAdvAdvanceUsedAmount");

                entity.Property(e => e.TadvBalanceAmount).HasColumnName("TAdvBalanceAmount");

                entity.Property(e => e.TadvDate)
                    .HasColumnType("datetime")
                    .HasColumnName("TAdvDate");

                entity.Property(e => e.TadvIsCancelled).HasColumnName("TAdvIsCancelled");

                entity.Property(e => e.TadvIsCancelledBy).HasColumnName("TAdvIsCancelledBy");

                entity.Property(e => e.TadvIsCancelledDate)
                    .HasColumnType("datetime")
                    .HasColumnName("TAdvIsCancelledDate");

                entity.Property(e => e.TadvOpdIpdId).HasColumnName("TAdvOPD_IPD_Id");

                entity.Property(e => e.TadvOpdIpdType).HasColumnName("TAdvOPD_IPD_Type");

                entity.Property(e => e.TadvRefId).HasColumnName("TAdvRefId");
            });

            modelBuilder.Entity<TApayment>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_APayment");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.BankName).HasMaxLength(100);

                entity.Property(e => e.CardBankName).HasMaxLength(100);

                entity.Property(e => e.CardDate).HasColumnType("datetime");

                entity.Property(e => e.CardNo).HasMaxLength(50);

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequeDate).HasColumnType("datetime");

                entity.Property(e => e.ChequeNo).HasMaxLength(50);

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsSelfOrcompany).HasColumnName("IsSelfORCompany");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentTime).HasColumnType("datetime");

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);

                entity.Property(e => e.Remark).HasMaxLength(500);
            });

            modelBuilder.Entity<TApprovalHeader>(entity =>
            {
                entity.HasKey(e => e.ApprovalId);

                entity.ToTable("T_ApprovalHeader");

                entity.Property(e => e.ApprovalNo).HasMaxLength(20);

                entity.Property(e => e.ApprovedDateTime).HasColumnType("datetime");

                entity.Property(e => e.Comment).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.TransactionType).HasMaxLength(50);
            });

            modelBuilder.Entity<TBatchAdjustment>(entity =>
            {
                entity.HasKey(e => e.BatchAdjId);

                entity.ToTable("T_BatchAdjustment");

                entity.Property(e => e.AddedDateTime).HasColumnType("datetime");

                entity.Property(e => e.NewBatchNo).HasMaxLength(50);

                entity.Property(e => e.NewExpDate).HasColumnType("datetime");

                entity.Property(e => e.OldBatchNo).HasMaxLength(50);

                entity.Property(e => e.OldExpDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TBedOccupancy>(entity =>
            {
                entity.HasKey(e => e.BedOccId);

                entity.ToTable("T_BedOccupancy");

                entity.Property(e => e.BedOccupancyDate).HasColumnType("datetime");

                entity.Property(e => e.BedOccupancyTime).HasColumnType("datetime");

                entity.Property(e => e.WardId).HasColumnName("WardID");
            });

            modelBuilder.Entity<TBedTransferDetail>(entity =>
            {
                entity.HasKey(e => e.TransferId);

                entity.ToTable("T_BedTransferDetails");

                entity.Property(e => e.FromClassId).HasColumnName("FromClassID");

                entity.Property(e => e.FromDate).HasColumnType("datetime");

                entity.Property(e => e.FromTime).HasColumnType("datetime");

                entity.Property(e => e.FromWardId).HasColumnName("FromWardID");

                entity.Property(e => e.Remark).HasMaxLength(100);

                entity.Property(e => e.ToClassId).HasColumnName("ToClassID");

                entity.Property(e => e.ToDate).HasColumnType("datetime");

                entity.Property(e => e.ToTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TBillSync>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_BillSync");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.ApprovalDatetime).HasColumnType("datetime");

                entity.Property(e => e.BalanceAmt).HasColumnType("money");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillMonth).HasMaxLength(10);

                entity.Property(e => e.BillNo).ValueGeneratedOnAdd();

                entity.Property(e => e.BillPrefix).HasMaxLength(10);

                entity.Property(e => e.BillTime).HasColumnType("datetime");

                entity.Property(e => e.BillYear).HasMaxLength(10);

                entity.Property(e => e.ChConcessionAmt)
                    .HasColumnType("money")
                    .HasColumnName("Ch_ConcessionAmt");

                entity.Property(e => e.ChNetPayAmt)
                    .HasColumnType("money")
                    .HasColumnName("Ch_NetPayAmt");

                entity.Property(e => e.ChTotalAmt)
                    .HasColumnType("money")
                    .HasColumnName("Ch_TotalAmt");

                entity.Property(e => e.CompDiscAmt).HasColumnType("money");

                entity.Property(e => e.CompRefNo).HasMaxLength(20);

                entity.Property(e => e.CompanyAmt).HasColumnType("money");

                entity.Property(e => e.CompanyApprovedAmt).HasColumnType("money");

                entity.Property(e => e.CompanyName).HasMaxLength(500);

                entity.Property(e => e.CompanyRefNo).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscComments).HasMaxLength(500);

                entity.Property(e => e.DoctorName).HasMaxLength(255);

                entity.Property(e => e.GovtApprovedAmt).HasColumnType("money");

                entity.Property(e => e.GovtRefNo).HasMaxLength(20);

                entity.Property(e => e.Ipdno)
                    .HasMaxLength(50)
                    .HasColumnName("IPDNo");

                entity.Property(e => e.IsApproval).HasColumnName("isApproval");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetPayableAmt).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PaidAmt).HasColumnType("money");

                entity.Property(e => e.PatientAmt).HasColumnType("money");

                entity.Property(e => e.PatientName).HasMaxLength(500);

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.PrintBillNo).HasMaxLength(100);

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.SalesAmount).HasColumnType("money");

                entity.Property(e => e.SpeTaxAmt).HasColumnType("money");

                entity.Property(e => e.Sramount)
                    .HasColumnType("money")
                    .HasColumnName("SRAmount");

                entity.Property(e => e.TotalAdvanceAmount).HasColumnType("money");

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<TBillUpdateHistory>(entity =>
            {
                entity.HasKey(e => e.HistoryId);

                entity.ToTable("T_BillUpdateHistory");

                entity.Property(e => e.HistoryId).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TranType).HasMaxLength(20);
            });

            modelBuilder.Entity<TCanteenBillDetail>(entity =>
            {
                entity.HasKey(e => e.CdetId);

                entity.ToTable("T_CanteenBillDetails");

                entity.Property(e => e.CdetId).HasColumnName("CDetId");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.GrossAmount).HasColumnType("money");

                entity.Property(e => e.Gstamount)
                    .HasColumnType("money")
                    .HasColumnName("GSTAmount");

                entity.Property(e => e.Gstper).HasColumnName("GSTPer");

                entity.Property(e => e.ItemName).HasMaxLength(200);

                entity.Property(e => e.LandedPrice).HasColumnType("money");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.TotalLandedAmount).HasColumnType("money");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.HasOne(d => d.BillNoNavigation)
                    .WithMany(p => p.TCanteenBillDetails)
                    .HasForeignKey(d => d.BillNo)
                    .HasConstraintName("FK_T_CanteenBillDetails_T_CanteenBillHeader");
            });

            modelBuilder.Entity<TCanteenBillHeader>(entity =>
            {
                entity.HasKey(e => e.BillNo);

                entity.ToTable("T_CanteenBillHeader");

                entity.Property(e => e.BalanceAmount).HasColumnType("money");

                entity.Property(e => e.CashCounterId).HasColumnName("CashCounterID");

                entity.Property(e => e.ConcessionReasonId).HasColumnName("ConcessionReasonID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CustomerName).HasMaxLength(200);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.Gstamount)
                    .HasColumnType("money")
                    .HasColumnName("GSTAmount");

                entity.Property(e => e.Gstper).HasColumnName("GSTPer");

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<TCanteenRequestDetail>(entity =>
            {
                entity.HasKey(e => e.ReqDetId);

                entity.ToTable("T_CanteenRequestDetails");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.HasOne(d => d.Req)
                    .WithMany(p => p.TCanteenRequestDetails)
                    .HasForeignKey(d => d.ReqId)
                    .HasConstraintName("FK_T_CanteenRequestDetails_T_CanteenRequestHeader");
            });

            modelBuilder.Entity<TCanteenRequestHeader>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("T_CanteenRequestHeader");

                entity.Property(e => e.CashCounterId).HasColumnName("CashCounterID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.ReqNo).HasMaxLength(50);

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<TCardMemberDet>(entity =>
            {
                entity.HasKey(e => e.MemDetId);

                entity.ToTable("T_CardMemberDet");

                entity.Property(e => e.Ipper).HasColumnName("IPPer");

                entity.Property(e => e.Opper).HasColumnName("OPPer");

                entity.Property(e => e.RelationshipId).HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<TCardMemberDetGrp>(entity =>
            {
                entity.HasKey(e => e.MemDetId);

                entity.ToTable("T_CardMemberDetGrp");
            });

            modelBuilder.Entity<TCardMemberHeader>(entity =>
            {
                entity.HasKey(e => e.MemberId)
                    .HasName("PK_T_MemberReg");

                entity.ToTable("T_CardMemberHeader");

                entity.Property(e => e.Mdate)
                    .HasColumnType("datetime")
                    .HasColumnName("MDate");

                entity.Property(e => e.MemberCardNo).HasMaxLength(100);

                entity.Property(e => e.MemberCardValidateDate).HasColumnType("datetime");

                entity.Property(e => e.Mtime)
                    .HasColumnType("datetime")
                    .HasColumnName("MTime");
            });

            modelBuilder.Entity<TCertificateInformation>(entity =>
            {
                entity.HasKey(e => e.CertificateId);

                entity.ToTable("T_CertificateInformation");

                entity.Property(e => e.CertificateId).HasColumnName("CertificateID");

                entity.Property(e => e.CertificateDate).HasColumnType("datetime");

                entity.Property(e => e.CertificateText).HasColumnType("text");

                entity.Property(e => e.CertificateTime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.VisitId).HasColumnName("VisitID");
            });

            modelBuilder.Entity<TChargesServiceDetDet>(entity =>
            {
                entity.HasKey(e => e.ChargesDetId)
                    .HasName("PK_T_ChargesServiceDets");

                entity.ToTable("T_ChargesServiceDet_Dets");

                entity.Property(e => e.CoupanDiscAmt).HasColumnType("money");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPId");

                entity.Property(e => e.PatientCouponNo).HasMaxLength(50);

                entity.Property(e => e.Price).HasColumnType("money");

                entity.Property(e => e.ServiceCouponNo).HasMaxLength(50);

                entity.Property(e => e.ServiceName).HasMaxLength(255);

                entity.Property(e => e.StartDate).HasColumnType("datetime");

                entity.Property(e => e.Status).HasMaxLength(20);
            });

            modelBuilder.Entity<TChrgComp>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_ChrgComp");

                entity.Property(e => e.ChargesDate).HasColumnType("datetime");

                entity.Property(e => e.ChargesId).ValueGeneratedOnAdd();

                entity.Property(e => e.ChargesTime).HasColumnType("datetime");

                entity.Property(e => e.ConcessionAmount).HasColumnType("money");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PackageMainChargeId).HasColumnName("PackageMainChargeID");

                entity.Property(e => e.RefundAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TCompBl>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_CompBl");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.BalanceAmt).HasColumnType("money");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillTime).HasColumnType("datetime");

                entity.Property(e => e.CompanyRefNo).HasMaxLength(50);

                entity.Property(e => e.Drbno)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("DRBNo");

                entity.Property(e => e.NetPayableAmt).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PaidAmt).HasColumnType("money");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.TaxAmount).HasColumnType("money");

                entity.Property(e => e.TotalAdvanceAmount).HasColumnType("money");

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<TCompBlDt>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_CompBlDt");

                entity.Property(e => e.ChargesId).HasColumnName("ChargesID");

                entity.Property(e => e.DrbillDetId)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("DRBillDetId");

                entity.Property(e => e.Drno).HasColumnName("DRNo");
            });

            modelBuilder.Entity<TCompanyApprovalDetail>(entity =>
            {
                entity.ToTable("T_CompanyApprovalDetail");

                entity.Property(e => e.Alentry)
                    .HasMaxLength(255)
                    .HasColumnName("ALEntry");

                entity.Property(e => e.ApprovedAmount).HasColumnType("money");

                entity.Property(e => e.Comments).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DateApproved).HasColumnType("datetime");

                entity.Property(e => e.EstimateAmount).HasColumnType("money");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TCompanyDetail>(entity =>
            {
                entity.HasKey(e => e.CompanyDetId);

                entity.ToTable("T_CompanyDetail");

                entity.Property(e => e.BalanceAmount).HasColumnType("money");

                entity.Property(e => e.BillAmount).HasColumnType("money");

                entity.Property(e => e.NetPayAmount).HasColumnType("money");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.Tdsamount)
                    .HasColumnType("money")
                    .HasColumnName("TDSAmount");

                entity.Property(e => e.WrfAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TCompanyHeader>(entity =>
            {
                entity.HasKey(e => e.CompanyId);

                entity.ToTable("T_CompanyHeader");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PayAmount).HasColumnType("money");

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);

                entity.Property(e => e.SettlementDate).HasColumnType("datetime");

                entity.Property(e => e.SettlementTime).HasColumnType("datetime");

                entity.Property(e => e.Tdsamount)
                    .HasColumnType("money")
                    .HasColumnName("TDSAmount");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.WrfAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TConsentInformation>(entity =>
            {
                entity.HasKey(e => e.ConsentId);

                entity.ToTable("T_ConsentInformation");

                entity.Property(e => e.ConsentDate).HasColumnType("datetime");

                entity.Property(e => e.ConsentName).HasMaxLength(500);

                entity.Property(e => e.ConsentTime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDatetime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDateTime).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");
            });

            modelBuilder.Entity<TConsentMaster>(entity =>
            {
                entity.HasKey(e => e.ConsentId)
                    .HasName("PK_ConsentMaster");

                entity.ToTable("T_ConsentMaster");

                entity.Property(e => e.ConsentDate).HasColumnType("datetime");

                entity.Property(e => e.ConsentName).HasMaxLength(500);

                entity.Property(e => e.ConsentTime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.TransactionLabel).HasMaxLength(50);
            });

            modelBuilder.Entity<TCurrentStk>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_CurrentStk");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.IstkId).HasColumnName("IStkId");

                entity.Property(e => e.LandedRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRateWf)
                    .HasColumnType("money")
                    .HasColumnName("PurUnitRateWF");

                entity.Property(e => e.PurchaseRate).HasColumnType("money");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.StockId).ValueGeneratedOnAdd();

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatPercentage).HasColumnType("money");
            });

            modelBuilder.Entity<TCurrentStkWithDaily>(entity =>
            {
                entity.HasKey(e => e.StockId);

                entity.ToTable("T_CurrentStkWith_Daily");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.InsertDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Insert_Date");

                entity.Property(e => e.ItemName).HasMaxLength(100);

                entity.Property(e => e.LandedRate).HasColumnType("money");

                entity.Property(e => e.MItemMaster)
                    .HasMaxLength(100)
                    .HasColumnName("M_ItemMaster");

                entity.Property(e => e.PurUnitRateWf)
                    .HasMaxLength(50)
                    .HasColumnName("PurUnitRateWF");

                entity.Property(e => e.PurchaseRate).HasColumnType("money");

                entity.Property(e => e.StoreMaster).HasMaxLength(50);

                entity.Property(e => e.StoreName).HasMaxLength(100);

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatPercentage).HasColumnType("money");
            });

            modelBuilder.Entity<TCurrentStock>(entity =>
            {
                entity.HasKey(e => e.StockId)
                    .HasName("PK_T_CurrentStock_1");

                entity.ToTable("T_CurrentStock");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.IstkId).HasColumnName("IStkId");

                entity.Property(e => e.LandedRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRateWf)
                    .HasColumnType("money")
                    .HasColumnName("PurUnitRateWF");

                entity.Property(e => e.PurchaseRate).HasColumnType("money");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatPercentage).HasColumnType("money");
            });

            modelBuilder.Entity<TCurrentStock2322>(entity =>
            {
                entity.HasKey(e => e.StockId)
                    .HasName("PK_T_CurrentStock");

                entity.ToTable("T_CurrentStock_2322");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.IstkId).HasColumnName("IStkId");

                entity.Property(e => e.LandedRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRateWf)
                    .HasColumnType("money")
                    .HasColumnName("PurUnitRateWF");

                entity.Property(e => e.PurchaseRate).HasColumnType("money");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatPercentage).HasColumnType("money");
            });

            modelBuilder.Entity<TCurrentStockLog>(entity =>
            {
                entity.ToTable("T_CurrentStockLogs");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.IstkId).HasColumnName("IStkId");

                entity.Property(e => e.LandedRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRateWf)
                    .HasColumnType("money")
                    .HasColumnName("PurUnitRateWF");

                entity.Property(e => e.PurchaseRate).HasColumnType("money");

                entity.Property(e => e.Remark).HasMaxLength(100);

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.TranDate).HasColumnType("datetime");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatPercentage).HasColumnType("money");
            });

            modelBuilder.Entity<TCustomerInformation>(entity =>
            {
                entity.HasKey(e => e.CustomerId);

                entity.ToTable("T_CustomerInformation");

                entity.Property(e => e.Amcdate)
                    .HasColumnType("date")
                    .HasColumnName("AMCDate");

                entity.Property(e => e.ContactPersonMobileNo).HasMaxLength(15);

                entity.Property(e => e.ContactPersonName).HasMaxLength(50);

                entity.Property(e => e.CreatedDatetime).HasColumnType("datetime");

                entity.Property(e => e.CustomerAddress).HasMaxLength(200);

                entity.Property(e => e.CustomerMobileNo).HasMaxLength(15);

                entity.Property(e => e.CustomerName).HasMaxLength(150);

                entity.Property(e => e.CustomerPinCode).HasMaxLength(10);

                entity.Property(e => e.InstallationDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDateTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TCustomerInvoiceRaise>(entity =>
            {
                entity.HasKey(e => e.InvoiceRaiseId);

                entity.ToTable("T_CustomerInvoiceRaise");

                entity.Property(e => e.Amount).HasColumnType("money");

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.InvDate).HasColumnType("datetime");

                entity.Property(e => e.InvNumber).HasMaxLength(10);

                entity.Property(e => e.InvTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");
            });

            modelBuilder.Entity<TCustomerPayment>(entity =>
            {
                entity.HasKey(e => e.PaymentId);

                entity.ToTable("T_CustomerPayment");

                entity.Property(e => e.Amount).HasColumnType("money");

                entity.Property(e => e.Comments).HasMaxLength(200);

                entity.Property(e => e.CreatedByDateTime).HasColumnType("datetime");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TDeathCertificate>(entity =>
            {
                entity.HasKey(e => e.CertificateId);

                entity.ToTable("T_DeathCertificate");

                entity.Property(e => e.CauseofDeath).HasMaxLength(500);

                entity.Property(e => e.CertificateDate).HasColumnType("datetime");

                entity.Property(e => e.CertificateNo).HasMaxLength(50);

                entity.Property(e => e.CertificateTime).HasColumnType("datetime");

                entity.Property(e => e.DateofDeath).HasColumnType("datetime");

                entity.Property(e => e.Diagnsis).HasMaxLength(500);

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_Id");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.PlaceOfDeath).HasMaxLength(100);

                entity.Property(e => e.ResponsiblePersonName).HasMaxLength(200);

                entity.Property(e => e.Smcno)
                    .HasMaxLength(50)
                    .HasColumnName("SMCNo");

                entity.Property(e => e.TimeOfDeath).HasColumnType("datetime");
            });

            modelBuilder.Entity<TDialysi>(entity =>
            {
                entity.HasKey(e => e.DialysisId);

                entity.ToTable("T_Dialysis");

                entity.Property(e => e.BillNo).HasMaxLength(10);

                entity.Property(e => e.Comments).HasMaxLength(500);

                entity.Property(e => e.DialysisDate).HasColumnType("datetime");

                entity.Property(e => e.DialysisStartEnd).HasColumnType("datetime");

                entity.Property(e => e.DialysisStartTime).HasColumnType("datetime");

                entity.Property(e => e.DialysisTime).HasColumnType("datetime");

                entity.Property(e => e.FutureAptDate).HasColumnType("datetime");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.TechinicianName).HasMaxLength(100);
            });

            modelBuilder.Entity<TDietAssessmentInfo>(entity =>
            {
                entity.HasKey(e => e.DietAssessmentId);

                entity.ToTable("T_Diet_AssessmentInfo");

                entity.Property(e => e.Allergies).HasMaxLength(255);

                entity.Property(e => e.AssessmentDate).HasColumnType("datetime");

                entity.Property(e => e.AssessmentTime).HasColumnType("datetime");

                entity.Property(e => e.Bmi)
                    .HasMaxLength(20)
                    .HasColumnName("BMI");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DietitionNotes).HasMaxLength(255);

                entity.Property(e => e.Height).HasMaxLength(20);

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPId");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.SpecialInstructions).HasMaxLength(255);

                entity.Property(e => e.Weight).HasMaxLength(20);
            });

            modelBuilder.Entity<TDietPatReqDetail>(entity =>
            {
                entity.HasKey(e => e.DietReqDetId);

                entity.ToTable("T_DietPatReqDetails");

                entity.Property(e => e.CancelledReason).HasMaxLength(255);

                entity.Property(e => e.Comments).HasMaxLength(255);

                entity.Property(e => e.IsAcceptedDateTime).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsDelivedDateTime).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.OrderDate).HasColumnType("datetime");

                entity.Property(e => e.OrderTime).HasColumnType("datetime");

                entity.HasOne(d => d.DietReq)
                    .WithMany(p => p.TDietPatReqDetails)
                    .HasForeignKey(d => d.DietReqId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_DietPatReqDetails_T_DietPatientRequestHeader");
            });

            modelBuilder.Entity<TDietPatientRequestHeader>(entity =>
            {
                entity.HasKey(e => e.DietReqId);

                entity.ToTable("T_DietPatientRequestHeader");

                entity.Property(e => e.CancelledReason)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DietReqNo).HasMaxLength(50);

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<TDietPlanSchedule>(entity =>
            {
                entity.HasKey(e => e.DietPlanId);

                entity.ToTable("T_DietPlanSchedule");

                entity.Property(e => e.Comment).HasMaxLength(255);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Instruction).HasMaxLength(255);

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.PlanDate).HasColumnType("datetime");

                entity.Property(e => e.PlanEndDate).HasColumnType("datetime");

                entity.Property(e => e.PlanStartDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TDietPlanScheduleDetail>(entity =>
            {
                entity.HasKey(e => e.DietPlanDetId);

                entity.ToTable("T_DietPlanScheduleDetail");

                entity.Property(e => e.CancelledReason).HasMaxLength(255);

                entity.Property(e => e.Comment).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Instruction).HasMaxLength(255);

                entity.Property(e => e.IsAcceptedDateTime).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsDeliveredDateTime).HasColumnType("datetime");

                entity.Property(e => e.IsInProgressDateTime).HasColumnType("datetime");

                entity.Property(e => e.IsOrderDateTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.OrderNo).HasMaxLength(20);

                entity.Property(e => e.PlanDate).HasColumnType("datetime");

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.HasOne(d => d.DietPlan)
                    .WithMany(p => p.TDietPlanScheduleDetails)
                    .HasForeignKey(d => d.DietPlanId)
                    .HasConstraintName("FK_T_DietPlanScheduleDetail_T_DietPlanSchedule");
            });

            modelBuilder.Entity<TDiscApprovalDetail>(entity =>
            {
                entity.HasKey(e => e.DiscSeqId);

                entity.ToTable("T_DiscApprovalDetails");

                entity.Property(e => e.ApprovedAmount).HasColumnType("money");

                entity.Property(e => e.ApprovedDateTime).HasColumnType("datetime");

                entity.Property(e => e.Comments).HasMaxLength(255);

                entity.Property(e => e.DiscApprovalNo).HasMaxLength(50);

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.RequestAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TDiscCaseSheet>(entity =>
            {
                entity.HasKey(e => e.DiscCaseId);

                entity.ToTable("T_DiscCaseSheet");

                entity.Property(e => e.Cod1)
                    .HasMaxLength(500)
                    .HasColumnName("COD1");

                entity.Property(e => e.Cod2)
                    .HasMaxLength(500)
                    .HasColumnName("COD2");

                entity.Property(e => e.Cod3)
                    .HasMaxLength(500)
                    .HasColumnName("COD3");

                entity.Property(e => e.ExtCinj)
                    .HasMaxLength(500)
                    .HasColumnName("ExtCInj");

                entity.Property(e => e.ExtCinjIcdcode)
                    .HasMaxLength(500)
                    .HasColumnName("ExtCInjICDcode");

                entity.Property(e => e.FinalDiag1).HasMaxLength(500);

                entity.Property(e => e.FinalDiag2).HasMaxLength(500);

                entity.Property(e => e.FinalDiag3).HasMaxLength(500);

                entity.Property(e => e.Icdcode1)
                    .HasMaxLength(500)
                    .HasColumnName("ICDCode1");

                entity.Property(e => e.Icdcode2)
                    .HasMaxLength(500)
                    .HasColumnName("ICDCode2");

                entity.Property(e => e.Icdcode3)
                    .HasMaxLength(500)
                    .HasColumnName("ICDCode3");

                entity.Property(e => e.IsMlc).HasColumnName("IsMLC");

                entity.Property(e => e.Mlcno)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MLCNo")
                    .IsFixedLength();

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_Id");

                entity.Property(e => e.ProvisionalDiag1).HasMaxLength(500);

                entity.Property(e => e.ProvisionalDiag2).HasMaxLength(500);

                entity.Property(e => e.ProvisionalDiag3).HasMaxLength(500);
            });

            modelBuilder.Entity<TDiscountTransactionHistory>(entity =>
            {
                entity.HasKey(e => e.DiscTranId);

                entity.ToTable("T_DiscountTransactionHistory");

                entity.Property(e => e.CompDiscountAmt).HasColumnType("money");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscountAmt).HasColumnType("money");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TDlabRequest>(entity =>
            {
                entity.HasKey(e => e.ReqDetId)
                    .HasName("PK_T_DRequest");

                entity.ToTable("T_DLabRequest");

                entity.Property(e => e.AddedByDate).HasColumnType("datetime");

                entity.Property(e => e.AddedByTime).HasColumnType("datetime");

                entity.Property(e => e.Price).HasColumnType("money");

                entity.HasOne(d => d.Request)
                    .WithMany(p => p.TDlabRequests)
                    .HasForeignKey(d => d.RequestId)
                    .HasConstraintName("FK_T_DLabRequest_T_HLabRequest");
            });

            modelBuilder.Entity<TDoctorAppointmentSlot>(entity =>
            {
                entity.HasKey(e => e.SlotId)
                    .HasName("PK__T_Doctor__0A124AAFB5DEA4A0");

                entity.ToTable("T_DoctorAppointmentSlot");

                entity.Property(e => e.AppointmentDate).HasColumnType("date");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SessionType).HasMaxLength(20);

                entity.Property(e => e.SlotStatus).HasMaxLength(50);
            });

            modelBuilder.Entity<TDoctorPatientHandover>(entity =>
            {
                entity.HasKey(e => e.DocHandId);

                entity.ToTable("T_Doctor_PatientHandover");

                entity.Property(e => e.AdmId).HasColumnName("AdmID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PatHandA)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_A");

                entity.Property(e => e.PatHandB)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_B");

                entity.Property(e => e.PatHandI)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_I");

                entity.Property(e => e.PatHandR)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_R");

                entity.Property(e => e.PatHandS)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_S");

                entity.Property(e => e.ShiftInfo).HasMaxLength(50);

                entity.Property(e => e.Tdate)
                    .HasColumnType("datetime")
                    .HasColumnName("TDate");

                entity.Property(e => e.Ttime)
                    .HasColumnType("datetime")
                    .HasColumnName("TTime");
            });

            modelBuilder.Entity<TDoctorPayoutProcessDetail>(entity =>
            {
                entity.HasKey(e => e.DoctorPayoutDetId);

                entity.ToTable("T_DoctorPayoutProcessDetails");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TDoctorPayoutProcessHeader>(entity =>
            {
                entity.HasKey(e => e.DoctorPayoutId);

                entity.ToTable("T_DoctorPayoutProcessHeader");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoctorAmount).HasColumnType("money");

                entity.Property(e => e.DoctorPayoutNo).HasMaxLength(20);

                entity.Property(e => e.HospitalAmount).HasColumnType("money");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.ProcessDate).HasColumnType("datetime");

                entity.Property(e => e.ProcessEndDate).HasColumnType("datetime");

                entity.Property(e => e.ProcessStartDate).HasColumnType("datetime");

                entity.Property(e => e.Tdsamount)
                    .HasColumnType("money")
                    .HasColumnName("TDSAmount");
            });

            modelBuilder.Entity<TDoctorPhoneAppointmentSlot>(entity =>
            {
                entity.HasKey(e => e.PhoneAppSlotId)
                    .HasName("PK__T_DoctorPhoneAppointmentSlot");

                entity.ToTable("T_DoctorPhoneAppointmentSlot");

                entity.Property(e => e.AppointmentDate).HasColumnType("date");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.Mode).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SessionType).HasMaxLength(20);

                entity.Property(e => e.SlotStatus).HasMaxLength(50);
            });

            modelBuilder.Entity<TDoctorShareDetail>(entity =>
            {
                entity.HasKey(e => e.DocDetId);

                entity.ToTable("T_DoctorShareDetails");

                entity.Property(e => e.GroupId).HasColumnName("GroupID");
            });

            modelBuilder.Entity<TDoctorShareGenerationLog>(entity =>
            {
                entity.HasKey(e => e.DocShareId);

                entity.ToTable("T_DoctorShareGenerationLog");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.Description).HasMaxLength(500);

                entity.Property(e => e.DocGeneratedDate).HasColumnType("datetime");

                entity.Property(e => e.DocGeneratedTime).HasColumnType("datetime");

                entity.Property(e => e.DoctorId).HasColumnName("DoctorID");
            });

            modelBuilder.Entity<TDoctorShareHeader>(entity =>
            {
                entity.HasKey(e => e.DocShareId);

                entity.ToTable("T_DoctorShareHeader");

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.Gdate)
                    .HasColumnType("datetime")
                    .HasColumnName("GDate");

                entity.Property(e => e.GroupId).HasColumnName("GroupID");

                entity.Property(e => e.Gtime)
                    .HasColumnType("datetime")
                    .HasColumnName("GTime");

                entity.Property(e => e.NetPayableAmount).HasColumnType("money");

                entity.Property(e => e.OpIpType).HasColumnName("Op_Ip_Type");

                entity.Property(e => e.PerAmount).HasColumnType("money");

                entity.Property(e => e.StartDate).HasColumnType("datetime");

                entity.Property(e => e.Tdsamount)
                    .HasColumnType("money")
                    .HasColumnName("TDSAmount");

                entity.Property(e => e.Tdspercentage).HasColumnName("TDSPercentage");

                entity.Property(e => e.TotalAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TDoctorsNote>(entity =>
            {
                entity.HasKey(e => e.DoctNoteId);

                entity.ToTable("T_Doctors_Notes");

                entity.Property(e => e.AdmId).HasColumnName("AdmID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Tdate)
                    .HasColumnType("datetime")
                    .HasColumnName("TDate");

                entity.Property(e => e.Ttime)
                    .HasColumnType("datetime")
                    .HasColumnName("TTime");
            });

            modelBuilder.Entity<TDraddCharge>(entity =>
            {
                entity.HasKey(e => e.ChargesId);

                entity.ToTable("T_DRAddCharges");

                entity.Property(e => e.CPrice)
                    .HasColumnType("money")
                    .HasColumnName("C_Price");

                entity.Property(e => e.CQty).HasColumnName("C_Qty");

                entity.Property(e => e.CTotalAmount)
                    .HasColumnType("money")
                    .HasColumnName("C_TotalAmount");

                entity.Property(e => e.ChPrice)
                    .HasColumnType("money")
                    .HasColumnName("Ch_Price");

                entity.Property(e => e.ChQty).HasColumnName("Ch_Qty");

                entity.Property(e => e.ChTotalAmount)
                    .HasColumnType("money")
                    .HasColumnName("Ch_TotalAmount");

                entity.Property(e => e.ChargesDate).HasColumnType("datetime");

                entity.Property(e => e.ChargesTime).HasColumnType("datetime");

                entity.Property(e => e.CompanyServiceName).HasMaxLength(255);

                entity.Property(e => e.ConcessionAmount).HasColumnType("money");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoctorName).HasMaxLength(500);

                entity.Property(e => e.IsBillableCharity).HasColumnName("IsBillable_Charity");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsDoctorShareGenerated).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsInterimBillFlag).HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PackageMainChargeId).HasColumnName("PackageMainChargeID");

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.ServiceCode).HasMaxLength(50);

                entity.Property(e => e.ServiceName).HasMaxLength(255);
            });

            modelBuilder.Entity<TDraftRefund>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_DraftRefund");

                entity.Property(e => e.ApprovalDatetime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsApproval).HasColumnName("isApproval");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.RefundDate).HasColumnType("datetime");

                entity.Property(e => e.RefundId).ValueGeneratedOnAdd();

                entity.Property(e => e.RefundNo).HasMaxLength(20);

                entity.Property(e => e.RefundTime).HasColumnType("datetime");

                entity.Property(e => e.Remark).HasMaxLength(255);
            });

            modelBuilder.Entity<TDraftRefundDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_DraftRefundDetail");

                entity.Property(e => e.DoctorAmount).HasColumnType("money");

                entity.Property(e => e.HospitalAmount).HasColumnType("money");

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.RefundDetId).ValueGeneratedOnAdd();

                entity.Property(e => e.RefundId).HasColumnName("RefundID");

                entity.Property(e => e.Remark).HasMaxLength(50);

                entity.Property(e => e.ServiceAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TDrbill>(entity =>
            {
                entity.HasKey(e => e.Drbno);

                entity.ToTable("T_DRBill");

                entity.Property(e => e.Drbno).HasColumnName("DRBNo");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.BalanceAmt).HasColumnType("money");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillTime).HasColumnType("datetime");

                entity.Property(e => e.CompanyRefNo).HasMaxLength(50);

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.NetPayableAmt).HasColumnType("money");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PaidAmt).HasColumnType("money");

                entity.Property(e => e.PbillNo)
                    .HasMaxLength(50)
                    .HasColumnName("PBillNo");

                entity.Property(e => e.StageStatus).HasMaxLength(20);

                entity.Property(e => e.TaxAmount).HasColumnType("money");

                entity.Property(e => e.TotalAdvanceAmount).HasColumnType("money");

                entity.Property(e => e.TotalAmt).HasColumnType("money");
            });

            modelBuilder.Entity<TDrbillDet>(entity =>
            {
                entity.HasKey(e => e.DrbillDetId)
                    .IsClustered(false);

                entity.ToTable("T_DRBillDet");

                entity.Property(e => e.DrbillDetId).HasColumnName("DRBillDetId");

                entity.Property(e => e.ChargesId).HasColumnName("ChargesID");

                entity.Property(e => e.Drno).HasColumnName("DRNo");
            });

            modelBuilder.Entity<TEmergencyAdm>(entity =>
            {
                entity.HasKey(e => e.EmgId);

                entity.ToTable("T_EmergencyAdm");

                entity.Property(e => e.Address).HasMaxLength(100);

                entity.Property(e => e.Comment).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DateofBirth).HasColumnType("datetime");

                entity.Property(e => e.EmgDate).HasColumnType("datetime");

                entity.Property(e => e.EmgTime).HasColumnType("datetime");

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.GenderId).HasColumnName("GenderID");

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsMlc).HasColumnName("IsMLC");

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.MiddleName).HasMaxLength(50);

                entity.Property(e => e.MobileNo).HasMaxLength(10);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Reason).HasMaxLength(50);

                entity.Property(e => e.SeqNo).HasMaxLength(50);
            });

            modelBuilder.Entity<TEmergencyMedicalHistory>(entity =>
            {
                entity.HasKey(e => e.EmgHistoryId);

                entity.ToTable("T_EmergencyMedicalHistory");

                entity.Property(e => e.Advice).HasMaxLength(500);

                entity.Property(e => e.Bmi)
                    .HasMaxLength(20)
                    .HasColumnName("BMI");

                entity.Property(e => e.Bp)
                    .HasMaxLength(10)
                    .HasColumnName("BP");

                entity.Property(e => e.Bsl)
                    .HasMaxLength(20)
                    .HasColumnName("BSL");

                entity.Property(e => e.ChiefComplaint).HasMaxLength(500);

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.Diagnosis).HasMaxLength(500);

                entity.Property(e => e.Examination).HasMaxLength(500);

                entity.Property(e => e.Height).HasMaxLength(10);

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

                entity.Property(e => e.Pulse).HasMaxLength(10);

                entity.Property(e => e.Pweight)
                    .HasMaxLength(20)
                    .HasColumnName("PWeight");

                entity.Property(e => e.SpO2).HasMaxLength(20);

                entity.Property(e => e.Temp).HasMaxLength(10);
            });

            modelBuilder.Entity<TEndoscopyBooking>(entity =>
            {
                entity.HasKey(e => e.OtendoscopyBookingId);

                entity.ToTable("T_EndoscopyBooking");

                entity.Property(e => e.OtendoscopyBookingId).HasColumnName("OTEndoscopyBookingID");

                entity.Property(e => e.AnesthType)
                    .HasMaxLength(100)
                    .IsFixedLength();

                entity.Property(e => e.Instruction).HasMaxLength(1000);

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.Opdate)
                    .HasColumnType("datetime")
                    .HasColumnName("OPDate");

                entity.Property(e => e.Optime)
                    .HasColumnType("datetime")
                    .HasColumnName("OPTime");

                entity.Property(e => e.OttableId).HasColumnName("OTTableID");

                entity.Property(e => e.OttypeId).HasColumnName("OTTypeID");

                entity.Property(e => e.Surgeryname).HasMaxLength(100);

                entity.Property(e => e.TranDate).HasColumnType("datetime");

                entity.Property(e => e.TranTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TEndoscopyNote>(entity =>
            {
                entity.HasKey(e => e.Otid);

                entity.ToTable("T_EndoscopyNotes");

                entity.Property(e => e.Otid).HasColumnName("OTId");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AnesthetishId).HasColumnName("AnesthetishID");

                entity.Property(e => e.AnesthetishId1).HasColumnName("AnesthetishID1");

                entity.Property(e => e.AnesthetishId2).HasColumnName("AnesthetishID2");

                entity.Property(e => e.AnesthetishType)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Assistant).HasMaxLength(500);

                entity.Property(e => e.ClosureTechnique).HasColumnType("text");

                entity.Property(e => e.DetSpecimenForLab).HasColumnType("text");

                entity.Property(e => e.ExtraProPerformed).HasColumnType("text");

                entity.Property(e => e.FromTime).HasColumnType("datetime");

                entity.Property(e => e.Incision).HasMaxLength(1000);

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.OperativeDiagnosis).HasColumnType("text");

                entity.Property(e => e.OperativeFindings).HasColumnType("text");

                entity.Property(e => e.OperativeProcedure).HasColumnType("text");

                entity.Property(e => e.Otdate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTDate");

                entity.Property(e => e.Ottime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTTime");

                entity.Property(e => e.PostOpertiveInstru).HasColumnType("text");

                entity.Property(e => e.SurgeonId).HasColumnName("SurgeonID");

                entity.Property(e => e.SurgeryName).HasMaxLength(300);

                entity.Property(e => e.SurgeryType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.ToTime).HasColumnType("datetime");

                entity.Property(e => e.TranDate).HasColumnType("datetime");

                entity.Property(e => e.TranTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TEstimateDetail>(entity =>
            {
                entity.HasKey(e => e.EstimateDetId);

                entity.ToTable("T_EstimateDetails");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.Price).HasColumnType("money");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.HasOne(d => d.Estimate)
                    .WithMany(p => p.TEstimateDetails)
                    .HasForeignKey(d => d.EstimateId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_EstimateDetails_Header");
            });

            modelBuilder.Entity<TEstimateHeader>(entity =>
            {
                entity.HasKey(e => e.EstimateId);

                entity.ToTable("T_EstimateHeader");

                entity.Property(e => e.CancelledReason)
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Comments).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.EmailId).HasMaxLength(50);

                entity.Property(e => e.EstimateNo).HasMaxLength(20);

                entity.Property(e => e.IsCancelledDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.MobileNo).HasMaxLength(15);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.PatientName).HasMaxLength(255);

                entity.Property(e => e.TotalAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TExpense>(entity =>
            {
                entity.HasKey(e => e.ExpId);

                entity.ToTable("T_Expense");

                entity.Property(e => e.ExpId).HasColumnName("ExpID");

                entity.Property(e => e.ApprovalBy).HasDefaultValueSql("((0))");

                entity.Property(e => e.ApprovalDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ApprovalReason)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CancelledDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ExpAmount).HasColumnType("money");

                entity.Property(e => e.ExpDate).HasColumnType("datetime");

                entity.Property(e => e.ExpTime).HasColumnType("datetime");

                entity.Property(e => e.IsApproval).HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PersonName).HasMaxLength(255);

                entity.Property(e => e.SequenceNo).HasMaxLength(10);

                entity.Property(e => e.Utrno)
                    .HasMaxLength(10)
                    .HasColumnName("UTRNo");

                entity.Property(e => e.VoucharNo).HasMaxLength(50);
            });

            modelBuilder.Entity<TFavouriteUserList>(entity =>
            {
                entity.HasKey(e => e.FavouriteId);

                entity.ToTable("T_FavouriteUserList");
            });

            modelBuilder.Entity<TFileLocation>(entity =>
            {
                entity.ToTable("T_FileLocation");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.FileName).HasMaxLength(100);

                entity.Property(e => e.FilePath).HasMaxLength(500);

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");
            });

            modelBuilder.Entity<TGeneralSurgeryOtnote>(entity =>
            {
                entity.HasKey(e => e.OtgenSurId);

                entity.ToTable("T_GeneralSurgeryOTNotes");

                entity.Property(e => e.OtgenSurId).HasColumnName("OTGenSurId");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AnesthetishId).HasColumnName("AnesthetishID");

                entity.Property(e => e.AnesthetishId1).HasColumnName("AnesthetishID1");

                entity.Property(e => e.AnesthetishId2).HasColumnName("AnesthetishID2");

                entity.Property(e => e.AnesthetishType)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Assistant).HasMaxLength(500);

                entity.Property(e => e.ClosureTechnique).HasColumnType("text");

                entity.Property(e => e.DetSpecimenForLab).HasColumnType("text");

                entity.Property(e => e.ExtraProPerformed).HasColumnType("text");

                entity.Property(e => e.FromTime).HasColumnType("datetime");

                entity.Property(e => e.Incision).HasMaxLength(1000);

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.OperativeDiagnosis).HasColumnType("text");

                entity.Property(e => e.OperativeFindings).HasColumnType("text");

                entity.Property(e => e.OperativeProcedure).HasColumnType("text");

                entity.Property(e => e.Otdate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTDate");

                entity.Property(e => e.Ottime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTTime");

                entity.Property(e => e.PostOpertiveInstru).HasColumnType("text");

                entity.Property(e => e.SurgeonId).HasColumnName("SurgeonID");

                entity.Property(e => e.SurgeryName).HasMaxLength(300);

                entity.Property(e => e.SurgeryType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.ToTime).HasColumnType("datetime");

                entity.Property(e => e.TranDate).HasColumnType("datetime");

                entity.Property(e => e.TranTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TGrndetail>(entity =>
            {
                entity.HasKey(e => e.GrndetId);

                entity.ToTable("T_GRNDetails");

                entity.Property(e => e.GrndetId).HasColumnName("GRNDetID");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstamt)
                    .HasColumnType("money")
                    .HasColumnName("CGSTAmt");

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.DiscAmt2).HasColumnType("money");

                entity.Property(e => e.Grnid).HasColumnName("GRNId");

                entity.Property(e => e.GrossAmount).HasColumnType("money");

                entity.Property(e => e.HmrpStrip)
                    .HasColumnType("money")
                    .HasColumnName("HMrp_Strip");

                entity.Property(e => e.HmrpUnitPrice)
                    .HasColumnType("money")
                    .HasColumnName("HMrpUnitPrice");

                entity.Property(e => e.Igstamt)
                    .HasColumnType("money")
                    .HasColumnName("IGSTAmt");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.IsVerifiedDatetime).HasColumnType("datetime");

                entity.Property(e => e.LandedRate).HasColumnType("money");

                entity.Property(e => e.Mrp)
                    .HasColumnType("money")
                    .HasColumnName("MRP");

                entity.Property(e => e.MrpStrip)
                    .HasColumnType("money")
                    .HasColumnName("MRP_Strip");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.Pono).HasColumnName("PONo");

                entity.Property(e => e.PurUnitRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRateWf)
                    .HasColumnType("money")
                    .HasColumnName("PurUnitRateWF");

                entity.Property(e => e.Rate).HasColumnType("money");

                entity.Property(e => e.ReturnQty).HasDefaultValueSql("((0))");

                entity.Property(e => e.Sgstamt)
                    .HasColumnType("money")
                    .HasColumnName("SGSTAmt");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.StkId).HasColumnName("StkID");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.Uomid).HasColumnName("UOMId");

                entity.Property(e => e.VatAmount).HasColumnType("money");

                entity.HasOne(d => d.Grn)
                    .WithMany(p => p.TGrndetails)
                    .HasForeignKey(d => d.Grnid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_GRNDetails_T_GRNHeader");
            });

            modelBuilder.Entity<TGrnheader>(entity =>
            {
                entity.HasKey(e => e.Grnid);

                entity.ToTable("T_GRNHeader");

                entity.Property(e => e.Grnid).HasColumnName("GRNID");

                entity.Property(e => e.BalAmount).HasColumnType("money");

                entity.Property(e => e.BillDiscAmt).HasColumnType("money");

                entity.Property(e => e.CashCreditType).HasColumnName("Cash_CreditType");

                entity.Property(e => e.CreditNote)
                    .HasColumnType("money")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DebitNote)
                    .HasColumnType("money")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DeliveryNo).HasMaxLength(50);

                entity.Property(e => e.EwayBillDate).HasColumnType("datetime");

                entity.Property(e => e.EwayBillNo).HasMaxLength(50);

                entity.Property(e => e.GateEntryNo).HasMaxLength(50);

                entity.Property(e => e.GrnNumber).HasMaxLength(50);

                entity.Property(e => e.Grndate)
                    .HasColumnType("datetime")
                    .HasColumnName("GRNDate");

                entity.Property(e => e.Grntime)
                    .HasColumnType("datetime")
                    .HasColumnName("GRNTime");

                entity.Property(e => e.Grntype).HasColumnName("GRNType");

                entity.Property(e => e.InvDate).HasColumnType("datetime");

                entity.Property(e => e.InvoiceNo).HasMaxLength(50);

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsPaymentProcess).HasDefaultValueSql("((0))");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OtherCharge)
                    .HasColumnType("money")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentPrcDate).HasColumnType("datetime");

                entity.Property(e => e.Prefix).HasMaxLength(20);

                entity.Property(e => e.ProcessDes).HasMaxLength(500);

                entity.Property(e => e.ReceivedBy).HasMaxLength(100);

                entity.Property(e => e.Remark).HasMaxLength(200);

                entity.Property(e => e.RoundingAmt)
                    .HasColumnType("money")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TotCgstamt)
                    .HasColumnType("money")
                    .HasColumnName("TotCGSTAmt");

                entity.Property(e => e.TotIgstamt)
                    .HasColumnType("money")
                    .HasColumnName("TotIGSTAmt");

                entity.Property(e => e.TotSgstamt)
                    .HasColumnType("money")
                    .HasColumnName("TotSGSTAmt");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.TotalDiscAmount).HasColumnType("money");

                entity.Property(e => e.TotalVatamount)
                    .HasColumnType("money")
                    .HasColumnName("TotalVATAmount");

                entity.Property(e => e.TranProcessMode).HasMaxLength(50);
            });

            modelBuilder.Entity<TGrnreturnDetail>(entity =>
            {
                entity.HasKey(e => e.GrnreturnDetailId);

                entity.ToTable("T_GRNReturnDetail");

                entity.Property(e => e.GrnreturnDetailId).HasColumnName("GRNReturnDetailId");

                entity.Property(e => e.BatchExpiryDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(15);

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.DiscAmount).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Grnid).HasColumnName("GRNId");

                entity.Property(e => e.GrnreturnId).HasColumnName("GRNReturnId");

                entity.Property(e => e.Gstamount)
                    .HasColumnType("decimal(18, 4)")
                    .HasColumnName("GSTAmount");

                entity.Property(e => e.Gstpercentage).HasColumnName("GSTPercentage");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.LandedRate).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.LandedTotalAmount).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Mrp)
                    .HasColumnType("decimal(18, 4)")
                    .HasColumnName("MRP");

                entity.Property(e => e.MrptotalAmount)
                    .HasColumnType("decimal(18, 4)")
                    .HasColumnName("MRPTotalAmount");

                entity.Property(e => e.PurchaseTotalAmount).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Remarks).HasMaxLength(50);

                entity.Property(e => e.ReturnFreeQty).HasColumnType("decimal(18, 0)");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.UnitPurchaseRate).HasColumnType("decimal(18, 4)");

                entity.HasOne(d => d.Grnreturn)
                    .WithMany(p => p.TGrnreturnDetails)
                    .HasForeignKey(d => d.GrnreturnId)
                    .HasConstraintName("FK_T_GRNReturnDetail_T_GRNReturnHeader");
            });

            modelBuilder.Entity<TGrnreturnHeader>(entity =>
            {
                entity.HasKey(e => e.GrnreturnId);

                entity.ToTable("T_GRNReturnHeader");

                entity.Property(e => e.GrnreturnId).HasColumnName("GRNReturnId");

                entity.Property(e => e.CashCredit).HasColumnName("Cash_Credit");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.GrnReturnAmount).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.GrnType).HasMaxLength(100);

                entity.Property(e => e.Grnid).HasColumnName("GRNID");

                entity.Property(e => e.GrnreturnDate)
                    .HasColumnType("datetime")
                    .HasColumnName("GRNReturnDate");

                entity.Property(e => e.GrnreturnNo)
                    .HasMaxLength(20)
                    .HasColumnName("GRNReturnNo");

                entity.Property(e => e.GrnreturnTime)
                    .HasColumnType("datetime")
                    .HasColumnName("GRNReturnTime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Prefix).HasMaxLength(20);

                entity.Property(e => e.Remark).HasMaxLength(100);

                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.TotalDiscAmount).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.TotalOctroiAmount).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.TotalOtherTaxAmount).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.TotalVatAmount).HasColumnType("decimal(18, 4)");
            });

            modelBuilder.Entity<TGrnsupPayment>(entity =>
            {
                entity.HasKey(e => e.SupPayId)
                    .HasName("PK_T_RetailerGRNSupPayment");

                entity.ToTable("T_GRNSupPayment");

                entity.Property(e => e.CardBankName).HasMaxLength(100);

                entity.Property(e => e.CardNo).HasMaxLength(50);

                entity.Property(e => e.CardPayAmt).HasColumnType("money");

                entity.Property(e => e.CardPayDate).HasColumnType("datetime");

                entity.Property(e => e.CashPayAmt).HasColumnType("money");

                entity.Property(e => e.ChequeBankName).HasMaxLength(50);

                entity.Property(e => e.ChequeNo)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.ChequePayAmt).HasColumnType("money");

                entity.Property(e => e.ChequePayDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDatetime).HasColumnType("datetime");

                entity.Property(e => e.NeftbankMaster)
                    .HasMaxLength(100)
                    .HasColumnName("NEFTBankMaster");

                entity.Property(e => e.Neftdate)
                    .HasColumnType("datetime")
                    .HasColumnName("NEFTDate");

                entity.Property(e => e.Neftno)
                    .HasMaxLength(20)
                    .HasColumnName("NEFTNo");

                entity.Property(e => e.NeftpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("NEFTPayAmount");

                entity.Property(e => e.PartyReceiptNo)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PayTmamount)
                    .HasColumnType("money")
                    .HasColumnName("PayTMAmount");

                entity.Property(e => e.PayTmdate)
                    .HasColumnType("datetime")
                    .HasColumnName("PayTMDate");

                entity.Property(e => e.PayTmtranNo)
                    .HasMaxLength(20)
                    .HasColumnName("PayTMTranNo");

                entity.Property(e => e.Remarks).HasMaxLength(100);

                entity.Property(e => e.SupPayDate).HasColumnType("datetime");

                entity.Property(e => e.SupPayNo).HasMaxLength(50);

                entity.Property(e => e.SupPayTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TGstadjustment>(entity =>
            {
                entity.HasKey(e => e.GstadgId);

                entity.ToTable("T_GSTAdjustment");

                entity.Property(e => e.GstadgId).HasColumnName("GSTAdgId");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

                entity.Property(e => e.OldCgstper).HasColumnName("OldCGSTPer");

                entity.Property(e => e.OldIgstper).HasColumnName("OldIGSTPer");

                entity.Property(e => e.OldSgstper).HasColumnName("OldSGSTPer");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");
            });

            modelBuilder.Entity<THlabRequest>(entity =>
            {
                entity.HasKey(e => e.RequestId)
                    .HasName("PK_T_HRequest");

                entity.ToTable("T_HLabRequest");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledTime).HasColumnType("datetime");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.ReqDate).HasColumnType("datetime");

                entity.Property(e => e.ReqNo).HasMaxLength(50);

                entity.Property(e => e.ReqTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<THomeCollectionPatientRegDetail>(entity =>
            {
                entity.HasKey(e => e.PatientRegDetId)
                    .HasName("PK_T_HomeCollectPatientRegistartionDetails");

                entity.ToTable("T_HomeCollectionPatientRegDetails");

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.HasOne(d => d.PatientReg)
                    .WithMany(p => p.THomeCollectionPatientRegDetails)
                    .HasForeignKey(d => d.PatientRegId)
                    .HasConstraintName("FK_T_HomeCollectionPatientRegDetails_T_HomeCollectionPatientRegistartion");
            });

            modelBuilder.Entity<THomeCollectionPatientRegistartion>(entity =>
            {
                entity.HasKey(e => e.PatientRegId)
                    .HasName("PK_T_HomeCollectPatientRegistartion");

                entity.ToTable("T_HomeCollectionPatientRegistartion");

                entity.Property(e => e.Address).HasMaxLength(50);

                entity.Property(e => e.DateofBirth).HasColumnType("datetime");

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.MiddleName).HasMaxLength(50);

                entity.Property(e => e.MobileNo).HasMaxLength(50);
            });

            modelBuilder.Entity<THomeCollectionRegistrationInfo>(entity =>
            {
                entity.HasKey(e => e.HomeCollectionId);

                entity.ToTable("T_HomeCollectionRegistrationInfo");

                entity.Property(e => e.Address).HasMaxLength(255);

                entity.Property(e => e.CancelReason).HasMaxLength(255);

                entity.Property(e => e.CollectionDate).HasColumnType("datetime");

                entity.Property(e => e.CollectionTime).HasColumnType("datetime");

                entity.Property(e => e.CollectionTimeFrom).HasColumnType("datetime");

                entity.Property(e => e.CollectionTimeTo).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DateofBirth).HasColumnType("datetime");

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.HomeSeqNo).HasMaxLength(50);

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsMobile)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.Location).HasMaxLength(255);

                entity.Property(e => e.Longitude).HasColumnName("longitude");

                entity.Property(e => e.MiddleName).HasMaxLength(50);

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Remark).HasMaxLength(255);

                entity.Property(e => e.StatusLabel).HasMaxLength(200);
            });

            modelBuilder.Entity<THomeCollectionServiceDetail>(entity =>
            {
                entity.HasKey(e => e.HomeDetId);

                entity.ToTable("T_HomeCollectionServiceDetails");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.Price).HasColumnType("money");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.HasOne(d => d.HomeCollection)
                    .WithMany(p => p.THomeCollectionServiceDetails)
                    .HasForeignKey(d => d.HomeCollectionId)
                    .HasConstraintName("FK_T_HomeCollectionServiceDetails_T_HomeCollectionRegistrationInfo");
            });

            modelBuilder.Entity<THomeCollectionTracking>(entity =>
            {
                entity.HasKey(e => e.HctrackingId);

                entity.ToTable("T_HomeCollectionTracking");

                entity.Property(e => e.HctrackingId).HasColumnName("HCTrackingId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Hcid).HasColumnName("HCId");

                entity.Property(e => e.HctrackingNo)
                    .HasMaxLength(30)
                    .HasColumnName("HCTrackingNo");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.TranDatetime).HasColumnType("datetime");
            });

            modelBuilder.Entity<THomeDeliveryOrder>(entity =>
            {
                entity.HasKey(e => e.OrderId);

                entity.ToTable("T_HomeDeliveryOrder");

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.OrderDate).HasColumnType("datetime");

                entity.Property(e => e.OrderNo).HasMaxLength(50);

                entity.Property(e => e.OrderTime).HasColumnType("datetime");

                entity.Property(e => e.UploadDocument).HasMaxLength(500);
            });

            modelBuilder.Entity<TImmunizatoinInfo>(entity =>
            {
                entity.HasKey(e => e.ImmunizatoinId);

                entity.ToTable("T_ImmunizatoinInfo");

                entity.Property(e => e.Comment).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Description).HasMaxLength(255);

                entity.Property(e => e.ForecastStatus).HasMaxLength(50);

                entity.Property(e => e.LotExpDate).HasColumnType("datetime");

                entity.Property(e => e.LotNumber).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OccuranceDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.PrimarySource).HasMaxLength(255);

                entity.Property(e => e.RecommandationDate).HasColumnType("datetime");

                entity.Property(e => e.RecommendedDate).HasColumnType("datetime");

                entity.Property(e => e.Series).HasMaxLength(50);

                entity.Property(e => e.SeriesDoses).HasMaxLength(50);

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.SupportingImmunization).HasMaxLength(250);
            });

            modelBuilder.Entity<TIndentDetail>(entity =>
            {
                entity.HasKey(e => e.IndentDetailsId);

                entity.ToTable("T_IndentDetails");

                entity.Property(e => e.IsClosed)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.HasOne(d => d.Indent)
                    .WithMany(p => p.TIndentDetails)
                    .HasForeignKey(d => d.IndentId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_IndentDetails_T_IndentHeader");
            });

            modelBuilder.Entity<TIndentHeader>(entity =>
            {
                entity.HasKey(e => e.IndentId)
                    .HasName("PK_t_IndentHeader");

                entity.ToTable("T_IndentHeader");

                entity.Property(e => e.Comments).HasMaxLength(500);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IndentDate).HasColumnType("datetime");

                entity.Property(e => e.IndentNo).HasMaxLength(50);

                entity.Property(e => e.IndentTime).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDateTime).HasColumnType("datetime");

                entity.Property(e => e.IsInchargeVerify).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsInchargeVerifyDate).HasColumnType("datetime");

                entity.Property(e => e.IsInchargeVerifyId).HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<TIpAdmissionDiagnosisInformation>(entity =>
            {
                entity.HasKey(e => e.IpdiagnosisId);

                entity.ToTable("T_IP_AdmissionDiagnosisInformation");

                entity.Property(e => e.IpdiagnosisId).HasColumnName("IPDiagnosisId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FlagCode).HasMaxLength(20);

                entity.Property(e => e.Icdcode).HasColumnName("ICDCode");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TIpEmrVital>(entity =>
            {
                entity.HasKey(e => e.IpemrVitalId);

                entity.ToTable("T_IP_EMR_Vitals");

                entity.Property(e => e.IpemrVitalId).HasColumnName("IPEmrVitalId");

                entity.Property(e => e.Bmi)
                    .HasMaxLength(50)
                    .HasColumnName("BMI");

                entity.Property(e => e.Bp).HasMaxLength(50);

                entity.Property(e => e.Bsl)
                    .HasMaxLength(50)
                    .HasColumnName("BSL");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Height).HasMaxLength(50);

                entity.Property(e => e.IpemrId).HasColumnName("IPEmrId");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.Pulse).HasMaxLength(50);

                entity.Property(e => e.Spo2).HasMaxLength(50);

                entity.Property(e => e.Temp).HasMaxLength(50);

                entity.Property(e => e.Weight).HasMaxLength(50);

                entity.HasOne(d => d.Ipemr)
                    .WithMany(p => p.TIpEmrVitals)
                    .HasForeignKey(d => d.IpemrId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_IP_EMR_Vitals_T_IP_EMRHistory");
            });

            modelBuilder.Entity<TIpEmrdiagnosisInfo>(entity =>
            {
                entity.HasKey(e => e.IpemrdiagnId);

                entity.ToTable("T_IP_EMRDiagnosisInfo");

                entity.Property(e => e.IpemrdiagnId).HasColumnName("IPEMRDiagnId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FlagCode).HasMaxLength(20);

                entity.Property(e => e.Icdcode).HasColumnName("ICDCode");

                entity.Property(e => e.Ipemrid).HasColumnName("IPEMRId");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Ipemr)
                    .WithMany(p => p.TIpEmrdiagnosisInfos)
                    .HasForeignKey(d => d.Ipemrid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_IP_EMRDiagnosisInfo_T_IP_EMRHistory");
            });

            modelBuilder.Entity<TIpEmrdignosisHistory>(entity =>
            {
                entity.HasKey(e => e.EmrdignId);

                entity.ToTable("T_IP_EMRDignosisHistory");

                entity.Property(e => e.EmrdignId).HasColumnName("EMRDignId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DescriptionName).HasMaxLength(500);

                entity.Property(e => e.DescriptionType).HasMaxLength(50);

                entity.Property(e => e.DiagnosisName).HasMaxLength(500);

                entity.Property(e => e.Icdcode)
                    .HasMaxLength(50)
                    .HasColumnName("ICDCode");

                entity.Property(e => e.Ipemrid).HasColumnName("IPEMRId");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Ipemr)
                    .WithMany(p => p.TIpEmrdignosisHistories)
                    .HasForeignKey(d => d.Ipemrid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_IP_EMRDignosisHistory_T_IP_EMRHistory");
            });

            modelBuilder.Entity<TIpEmrfamilyMedicalHistory>(entity =>
            {
                entity.HasKey(e => e.FhistId);

                entity.ToTable("T_IP_EMRFamilyMedicalHistory");

                entity.Property(e => e.ClinicalHistory).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.MemberName).HasMaxLength(255);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Summary).HasMaxLength(255);
            });

            modelBuilder.Entity<TIpEmrhistory>(entity =>
            {
                entity.HasKey(e => e.IpdEmrId);

                entity.ToTable("T_IP_EMRHistory");

                entity.Property(e => e.AllergyRemark).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPTYPE");
            });

            modelBuilder.Entity<TIpMrdDiagnosisInfoDetail>(entity =>
            {
                entity.HasKey(e => e.IpdiagDetId);

                entity.ToTable("T_IP_MRD_DiagnosisInfo_Details");

                entity.Property(e => e.IpdiagDetId).HasColumnName("IPDiagDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FlagCode).HasMaxLength(20);

                entity.Property(e => e.Icdcode).HasColumnName("ICDCode");

                entity.Property(e => e.IpdiagId).HasColumnName("IPDiagId");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Ipdiag)
                    .WithMany(p => p.TIpMrdDiagnosisInfoDetails)
                    .HasForeignKey(d => d.IpdiagId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_IP_MRD_DiagnosisInfo_Details_T_IP_MRD_DiagnosisInfo_Header");
            });

            modelBuilder.Entity<TIpMrdDiagnosisInfoHeader>(entity =>
            {
                entity.HasKey(e => e.IpdiagId);

                entity.ToTable("T_IP_MRD_DiagnosisInfo_Header");

                entity.Property(e => e.IpdiagId).HasColumnName("IPDiagId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TIpPrescription>(entity =>
            {
                entity.HasKey(e => e.IppreId);

                entity.ToTable("T_IP_Prescription");

                entity.Property(e => e.IppreId).HasColumnName("IPPreId");

                entity.Property(e => e.ClassId).HasColumnName("ClassID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IpmedId).HasColumnName("IPMedID");

                entity.Property(e => e.IsClosed).HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.Pdate)
                    .HasColumnType("datetime")
                    .HasColumnName("PDate");

                entity.Property(e => e.Ptime)
                    .HasColumnType("datetime")
                    .HasColumnName("PTime");

                entity.Property(e => e.Remark).HasMaxLength(200);

                entity.Property(e => e.WardId).HasColumnName("WardID");

                entity.HasOne(d => d.Ipmed)
                    .WithMany(p => p.TIpPrescriptions)
                    .HasForeignKey(d => d.IpmedId)
                    .HasConstraintName("FK_T_IP_Prescription_T_IPMedicalRecord");
            });

            modelBuilder.Entity<TIpPrescriptionDischarge>(entity =>
            {
                entity.HasKey(e => e.PrecriptionId);

                entity.ToTable("T_IP_Prescription_Discharge");

                entity.Property(e => e.ClassId).HasColumnName("ClassID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Instruction).HasMaxLength(200);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.Ptime)
                    .HasColumnType("datetime")
                    .HasColumnName("PTime");

                entity.Property(e => e.Remark).HasMaxLength(200);
            });

            modelBuilder.Entity<TIpmedicalRecord>(entity =>
            {
                entity.HasKey(e => e.MedicalRecoredId);

                entity.ToTable("T_IPMedicalRecord");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PresNo).HasMaxLength(50);

                entity.Property(e => e.RoundVisitDate).HasColumnType("datetime");

                entity.Property(e => e.RoundVisitTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TIpprescriptionReturnD>(entity =>
            {
                entity.HasKey(e => e.PresDetailsId);

                entity.ToTable("T_IPPrescriptionReturnD");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(20);

                entity.Property(e => e.IsClosed).HasDefaultValueSql("((0))");

                entity.HasOne(d => d.PresRe)
                    .WithMany(p => p.TIpprescriptionReturnDs)
                    .HasForeignKey(d => d.PresReId)
                    .HasConstraintName("FK_T_IPPrescriptionReturnD_T_IPPrescriptionReturnH");
            });

            modelBuilder.Entity<TIpprescriptionReturnH>(entity =>
            {
                entity.HasKey(e => e.PresReId);

                entity.ToTable("T_IPPrescriptionReturnH");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_Id");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.PresDate).HasColumnType("datetime");

                entity.Property(e => e.PresNo).HasMaxLength(50);

                entity.Property(e => e.PresTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TIssueToDepartmentDetail>(entity =>
            {
                entity.HasKey(e => e.IssueDepId);

                entity.ToTable("T_IssueToDepartmentDetails");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.LandedTotalAmount).HasColumnType("money");

                entity.Property(e => e.MrptotalAmount)
                    .HasColumnType("money")
                    .HasColumnName("MRPTotalAmount");

                entity.Property(e => e.PerUnitLandedRate).HasColumnType("money");

                entity.Property(e => e.PurTotalAmount).HasColumnType("money");

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.UnitPurRate).HasColumnType("money");

                entity.Property(e => e.VatAmount).HasColumnType("money");

                entity.HasOne(d => d.Issue)
                    .WithMany(p => p.TIssueToDepartmentDetails)
                    .HasForeignKey(d => d.IssueId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_IssueToDepartmentDetails_T_IssueToDepartmentHeader");
            });

            modelBuilder.Entity<TIssueToDepartmentHeader>(entity =>
            {
                entity.HasKey(e => e.IssueId);

                entity.ToTable("T_IssueToDepartmentHeader");

                entity.Property(e => e.AcceptedDatetime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IssueDate).HasColumnType("datetime");

                entity.Property(e => e.IssueTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Receivedby).HasMaxLength(200);

                entity.Property(e => e.Remark).HasMaxLength(200);

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<TIssuetrackerInformation>(entity =>
            {
                entity.HasKey(e => e.IssueTrackerId);

                entity.ToTable("T_IssuetrackerInformation");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IssueDate).HasColumnType("datetime");

                entity.Property(e => e.IssueName).HasMaxLength(255);

                entity.Property(e => e.IssueTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ResolvedDate).HasColumnType("datetime");

                entity.Property(e => e.ResolvedTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TItemMovementReport>(entity =>
            {
                entity.HasKey(e => e.MovementId);

                entity.ToTable("T_ItemMovementReport");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(100);

                entity.Property(e => e.ConAmount).HasColumnType("money");

                entity.Property(e => e.DisAmount).HasColumnType("money");

                entity.Property(e => e.DocumentNo).HasMaxLength(100);

                entity.Property(e => e.MovementNo).HasMaxLength(100);

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_type");

                entity.Property(e => e.PerUnitLandedPrice).HasColumnType("money");

                entity.Property(e => e.PerUnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("PerUnitMRP");

                entity.Property(e => e.PerUnitPurRate).HasColumnType("money");

                entity.Property(e => e.TaxAmount).HasColumnType("money");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.TotalConAmount).HasColumnType("money");

                entity.Property(e => e.TotalDisAmount).HasColumnType("money");

                entity.Property(e => e.TotalLandedAmount).HasColumnType("money");

                entity.Property(e => e.TotalMrp)
                    .HasColumnType("money")
                    .HasColumnName("TotalMRP");

                entity.Property(e => e.TotalPurAmount).HasColumnType("money");

                entity.Property(e => e.TotalTaxAmount).HasColumnType("money");

                entity.Property(e => e.TotalVatAmount).HasColumnType("money");

                entity.Property(e => e.TransactionDate).HasColumnType("datetime");

                entity.Property(e => e.TransactionTime).HasColumnType("datetime");

                entity.Property(e => e.TransactionType).HasMaxLength(50);

                entity.Property(e => e.VatAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TLabAppServiceDetail>(entity =>
            {
                entity.HasKey(e => e.AppointmentDetId);

                entity.ToTable("T_LabAppServiceDetail");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.Price).HasColumnType("money");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.HasOne(d => d.LabApp)
                    .WithMany(p => p.TLabAppServiceDetails)
                    .HasForeignKey(d => d.LabAppId)
                    .HasConstraintName("FK_T_LabAppServiceDetail_T_LabAppointment");
            });

            modelBuilder.Entity<TLabAppointment>(entity =>
            {
                entity.HasKey(e => e.LabAppId);

                entity.ToTable("T_LabAppointment");

                entity.Property(e => e.Address).HasMaxLength(100);

                entity.Property(e => e.AppDate).HasColumnType("datetime");

                entity.Property(e => e.AppTime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DateofBirth).HasColumnType("datetime");

                entity.Property(e => e.EndTime).HasColumnType("datetime");

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.LabAppDate).HasColumnType("datetime");

                entity.Property(e => e.LabAppTime).HasColumnType("datetime");

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.MiddleName).HasMaxLength(50);

                entity.Property(e => e.MobileNo).HasMaxLength(12);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SeqNo).HasMaxLength(50);

                entity.Property(e => e.StartTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TLabPatientAddress>(entity =>
            {
                entity.HasKey(e => e.AddressId);

                entity.ToTable("T_LabPatientAddress");

                entity.Property(e => e.Address).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.MobileNumber).HasMaxLength(20);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TLabPatientPersonInfo>(entity =>
            {
                entity.HasKey(e => e.PatientInfoId);

                entity.ToTable("T_LabPatientPersonInfo");

                entity.Property(e => e.Comments).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EmailIdOrMobileNo).HasMaxLength(255);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TLabPatientRegisteredMaster>(entity =>
            {
                entity.HasKey(e => e.LabPatRegId);

                entity.ToTable("T_LabPatientRegisteredMaster");

                entity.Property(e => e.Address).HasMaxLength(255);

                entity.Property(e => e.AgeDay).HasMaxLength(5);

                entity.Property(e => e.AgeMonth).HasMaxLength(5);

                entity.Property(e => e.AgeYear).HasMaxLength(5);

                entity.Property(e => e.CoupanMember).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DateofBirth).HasColumnType("datetime");

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.LabRequestNo).HasMaxLength(50);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.MobileNo).HasMaxLength(11);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.RegDate).HasColumnType("datetime");

                entity.Property(e => e.RegTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TLabPatientRegistration>(entity =>
            {
                entity.HasKey(e => e.LabPatientId);

                entity.ToTable("T_LabPatientRegistration");

                entity.Property(e => e.Address).HasMaxLength(255);

                entity.Property(e => e.AgeDay).HasMaxLength(5);

                entity.Property(e => e.AgeMonth).HasMaxLength(5);

                entity.Property(e => e.AgeYear).HasMaxLength(5);

                entity.Property(e => e.Comments).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DateofBirth).HasColumnType("datetime");

                entity.Property(e => e.EmailId).HasMaxLength(255);

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.IsMobile).HasMaxLength(50);

                entity.Property(e => e.LabRequestNo).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.MobileNo).HasMaxLength(11);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ReferByName).HasMaxLength(255);

                entity.Property(e => e.RegDate).HasColumnType("datetime");

                entity.Property(e => e.RegTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TLabTestRequest>(entity =>
            {
                entity.HasKey(e => e.LabTestRequestId);

                entity.ToTable("T_LabTestRequest");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscountAmount).HasColumnType("money");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.Price).HasColumnType("money");

                entity.Property(e => e.TotalAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TLabTransactionHistory>(entity =>
            {
                entity.HasKey(e => e.TranHistoryId);

                entity.ToTable("T_LabTransactionHistory");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.HistoryNo).HasMaxLength(20);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TranLabel).HasMaxLength(50);
            });

            modelBuilder.Entity<TLoginAccessDetail>(entity =>
            {
                entity.HasKey(e => e.LoginAccessId);

                entity.ToTable("T_LoginAccessDetails");

                entity.Property(e => e.AccessInputValue).HasMaxLength(10);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Login)
                    .WithMany(p => p.TLoginAccessDetails)
                    .HasForeignKey(d => d.LoginId)
                    .HasConstraintName("FK_T_LoginAccessDetails_LoginManager");
            });

            modelBuilder.Entity<TLoginCashCounterDetail>(entity =>
            {
                entity.HasKey(e => e.LoginCashCounterDetId);

                entity.ToTable("T_LoginCashCounterDetails");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Login)
                    .WithMany(p => p.TLoginCashCounterDetails)
                    .HasForeignKey(d => d.LoginId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_LoginCashCounterDetails_LoginManager");
            });

            modelBuilder.Entity<TLoginStoreDetail>(entity =>
            {
                entity.HasKey(e => e.LoginStoreDetId);

                entity.ToTable("T_LoginStoreDetails");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Login)
                    .WithMany(p => p.TLoginStoreDetails)
                    .HasForeignKey(d => d.LoginId)
                    .HasConstraintName("FK_T_LoginStoreDetails_LoginManager");
            });

            modelBuilder.Entity<TLoginUnitDetail>(entity =>
            {
                entity.HasKey(e => e.LoginUnitDetId);

                entity.ToTable("T_LoginUnitDetails");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Login)
                    .WithMany(p => p.TLoginUnitDetails)
                    .HasForeignKey(d => d.LoginId)
                    .HasConstraintName("FK_T_LoginUnitDetails_LoginManager");
            });

            modelBuilder.Entity<TMailOutgoing>(entity =>
            {
                entity.ToTable("T_Mail_Outgoing");

                entity.Property(e => e.AttachmentLink).HasMaxLength(1000);

                entity.Property(e => e.AttachmentName).HasMaxLength(250);

                entity.Property(e => e.Bcc)
                    .HasMaxLength(250)
                    .HasColumnName("BCC");

                entity.Property(e => e.Cc)
                    .HasMaxLength(250)
                    .HasColumnName("CC");

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.EmailDate).HasColumnType("datetime");

                entity.Property(e => e.EmailType).HasMaxLength(250);

                entity.Property(e => e.FromEmail).HasMaxLength(250);

                entity.Property(e => e.FromName).HasMaxLength(250);

                entity.Property(e => e.LastResponse).HasMaxLength(200);

                entity.Property(e => e.LastSendingTry).HasColumnType("datetime");

                entity.Property(e => e.LastTry).HasColumnType("datetime");

                entity.Property(e => e.MailBody).HasMaxLength(4000);

                entity.Property(e => e.MailSubject).HasMaxLength(250);

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

                entity.Property(e => e.ToEmail).HasMaxLength(250);
            });

            modelBuilder.Entity<TMarketingDailyVisitInformation>(entity =>
            {
                entity.ToTable("T_Marketing_DailyVisitInformation");

                entity.Property(e => e.ClosedDate).HasColumnType("datetime");

                entity.Property(e => e.Comment).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EstimatedValue).HasColumnType("money");

                entity.Property(e => e.FollowTypeDate)
                    .HasColumnType("datetime")
                    .HasColumnName("followTypeDate");

                entity.Property(e => e.FollowupTypeName).HasMaxLength(255);

                entity.Property(e => e.Location).HasMaxLength(255);

                entity.Property(e => e.Longitude).HasColumnName("longitude");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.StatusName).HasMaxLength(50);

                entity.Property(e => e.VerifyVisit).HasColumnName("verifyVisit");

                entity.Property(e => e.VisitDate).HasColumnType("datetime");

                entity.Property(e => e.VisitTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TMaterialConsumptionDetail>(entity =>
            {
                entity.HasKey(e => e.MaterialConDetId);

                entity.ToTable("T_MaterialConsumptionDetails");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.LandedTotalAmount).HasColumnType("money");

                entity.Property(e => e.MrptotalAmount)
                    .HasColumnType("money")
                    .HasColumnName("MRPTotalAmount");

                entity.Property(e => e.PerUnitLandedRate).HasColumnType("money");

                entity.Property(e => e.PerUnitMrprate)
                    .HasColumnType("money")
                    .HasColumnName("PerUnitMRPRate");

                entity.Property(e => e.PerUnitPurchaseRate).HasColumnType("money");

                entity.Property(e => e.PurTotalAmount).HasColumnType("money");

                entity.Property(e => e.Remark).HasMaxLength(100);

                entity.Property(e => e.StartDate).HasColumnType("datetime");

                entity.HasOne(d => d.MaterialConsumption)
                    .WithMany(p => p.TMaterialConsumptionDetails)
                    .HasForeignKey(d => d.MaterialConsumptionId)
                    .HasConstraintName("FK_T_MaterialConsumptionDetails_T_MaterialConsumptionHeader");
            });

            modelBuilder.Entity<TMaterialConsumptionHeader>(entity =>
            {
                entity.HasKey(e => e.MaterialConsumptionId);

                entity.ToTable("T_MaterialConsumptionHeader");

                entity.Property(e => e.ConsumptionDate).HasColumnType("datetime");

                entity.Property(e => e.ConsumptionNo).HasMaxLength(50);

                entity.Property(e => e.ConsumptionTime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.LandedTotalAmount).HasColumnType("money");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.MrptotalAmount)
                    .HasColumnType("money")
                    .HasColumnName("MRPTotalAmount");

                entity.Property(e => e.PurTotalAmount).HasColumnType("money");

                entity.Property(e => e.Remark).HasMaxLength(100);
            });

            modelBuilder.Entity<TMedicolegalCertificate>(entity =>
            {
                entity.HasKey(e => e.DocId);

                entity.ToTable("T_MedicolegalCertificate");

                entity.Property(e => e.AccidentDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Accident_Date");

                entity.Property(e => e.AccidentTime)
                    .HasColumnType("datetime")
                    .HasColumnName("Accident_Time");

                entity.Property(e => e.AgeofInjuries).HasMaxLength(1000);

                entity.Property(e => e.CauseofInjuries).HasMaxLength(1000);

                entity.Property(e => e.CertificateNo).HasMaxLength(50);

                entity.Property(e => e.DetailsInjuries)
                    .HasColumnType("text")
                    .HasColumnName("Details_Injuries");

                entity.Property(e => e.Mlcdate)
                    .HasColumnType("datetime")
                    .HasColumnName("MLCDate");

                entity.Property(e => e.Mlctime)
                    .HasColumnType("datetime")
                    .HasColumnName("MLCTime");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_Id");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");
            });

            modelBuilder.Entity<TMembershipChild>(entity =>
            {
                entity.HasKey(e => e.ChildId)
                    .HasName("PK__T_Member__BEFA07167347EA53");

                entity.ToTable("T_MembershipChildren");

                entity.Property(e => e.ChildMobile).HasMaxLength(15);

                entity.Property(e => e.ChildName).HasMaxLength(150);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PrefixName).HasMaxLength(50);

                entity.HasOne(d => d.Membership)
                    .WithMany(p => p.TMembershipChildren)
                    .HasForeignKey(d => d.MembershipId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_MembershipChildren_T_MembershipRegistration");
            });

            modelBuilder.Entity<TMembershipEmrgency>(entity =>
            {
                entity.HasKey(e => e.EmrgencyId)
                    .HasName("PK__T_Member__C33ABAFB01A0FDDE");

                entity.ToTable("T_MembershipEmrgency");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EmrgencyAddress).HasMaxLength(255);

                entity.Property(e => e.EmrgencyMobile).HasMaxLength(15);

                entity.Property(e => e.EmrgencyName).HasMaxLength(150);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PrefixName).HasMaxLength(50);

                entity.HasOne(d => d.Membership)
                    .WithMany(p => p.TMembershipEmrgencies)
                    .HasForeignKey(d => d.MembershipId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_T_MembershipEmrgency_T_MembershipRegistration");
            });

            modelBuilder.Entity<TMembershipRegistration>(entity =>
            {
                entity.HasKey(e => e.MembershipId)
                    .HasName("PK__Membersh__92A78679C15A8C2D");

                entity.ToTable("T_MembershipRegistration");

                entity.Property(e => e.AyushmanSpouseDetails).HasMaxLength(200);

                entity.Property(e => e.CityName).HasMaxLength(150);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DeclarationDate).HasColumnType("datetime");

                entity.Property(e => e.FamilyDoctorContact).HasMaxLength(15);

                entity.Property(e => e.FamilyDoctorId).HasColumnName("familyDoctorId");

                entity.Property(e => e.FamilyDoctorName).HasMaxLength(150);

                entity.Property(e => e.FeeAmount).HasColumnType("decimal(10, 2)");

                entity.Property(e => e.FemaleMembershipNo).HasMaxLength(100);

                entity.Property(e => e.HConsultDoctorContact)
                    .HasMaxLength(15)
                    .HasColumnName("hConsultDoctorContact");

                entity.Property(e => e.HaayushmanId).HasMaxLength(20);

                entity.Property(e => e.HconsultDoctorId).HasColumnName("hconsultDoctorId");

                entity.Property(e => e.HdeathDate).HasColumnType("datetime");

                entity.Property(e => e.HgenderId).HasColumnName("HGenderId");

                entity.Property(e => e.HprefixId).HasColumnName("HPrefixId");

                entity.Property(e => e.HusbandAadhaar).HasMaxLength(12);

                entity.Property(e => e.HusbandBloodGroupId).HasMaxLength(50);

                entity.Property(e => e.HusbandDob)
                    .HasColumnType("datetime")
                    .HasColumnName("HusbandDOB");

                entity.Property(e => e.HusbandEducation).HasMaxLength(150);

                entity.Property(e => e.HusbandEmail).HasMaxLength(255);

                entity.Property(e => e.HusbandFirstName).HasMaxLength(50);

                entity.Property(e => e.HusbandFullBodyCheckupDate).HasColumnType("date");

                entity.Property(e => e.HusbandHobbies).HasMaxLength(500);

                entity.Property(e => e.HusbandLastName).HasMaxLength(50);

                entity.Property(e => e.HusbandMedications).HasMaxLength(500);

                entity.Property(e => e.HusbandMiddleName).HasMaxLength(50);

                entity.Property(e => e.HusbandMobile).HasMaxLength(15);

                entity.Property(e => e.HusbandMobileNo)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.HusbandPan)
                    .HasMaxLength(20)
                    .HasColumnName("HusbandPAN");

                entity.Property(e => e.HusbandPhoto).HasMaxLength(500);

                entity.Property(e => e.HusbandPreviousMemberId).HasMaxLength(50);

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.MediclaimEndDate).HasColumnType("datetime");

                entity.Property(e => e.MediclaimIssuanceAmt).HasColumnType("decimal(18, 0)");

                entity.Property(e => e.MediclaimPolicyNumber).HasMaxLength(50);

                entity.Property(e => e.MediclaimStartDate).HasColumnType("datetime");

                entity.Property(e => e.MembershipDate).HasColumnType("datetime");

                entity.Property(e => e.MembershipNo).HasMaxLength(50);

                entity.Property(e => e.MembershipTime).HasColumnType("datetime");

                entity.Property(e => e.MembershipvalidDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NativePlace).HasMaxLength(100);

                entity.Property(e => e.ReceiptDate).HasColumnType("datetime");

                entity.Property(e => e.ResidenceAddress).HasMaxLength(255);

                entity.Property(e => e.WConsultDoctorContact)
                    .HasMaxLength(15)
                    .HasColumnName("wConsultDoctorContact");

                entity.Property(e => e.WaayushmanId).HasMaxLength(20);

                entity.Property(e => e.WconsultDoctorId).HasColumnName("wconsultDoctorId");

                entity.Property(e => e.WdeathDate).HasColumnType("datetime");

                entity.Property(e => e.WfamilyDoctorContact)
                    .HasMaxLength(50)
                    .HasColumnName("wfamilyDoctorContact");

                entity.Property(e => e.WfamilyDoctorId).HasColumnName("wfamilyDoctorId");

                entity.Property(e => e.WfamilyDoctorName)
                    .HasMaxLength(200)
                    .HasColumnName("wfamilyDoctorName");

                entity.Property(e => e.WfeeAmount).HasColumnName("wfeeAmount");

                entity.Property(e => e.WfeeReceived).HasColumnName("wfeeReceived");

                entity.Property(e => e.WgenderId).HasColumnName("WGenderId");

                entity.Property(e => e.Whasmediclaim).HasColumnName("whasmediclaim");

                entity.Property(e => e.WifeAadhaar).HasMaxLength(12);

                entity.Property(e => e.WifeBloodGroupId).HasMaxLength(50);

                entity.Property(e => e.WifeDob)
                    .HasColumnType("datetime")
                    .HasColumnName("WifeDOB");

                entity.Property(e => e.WifeEducation).HasMaxLength(150);

                entity.Property(e => e.WifeEmail).HasMaxLength(255);

                entity.Property(e => e.WifeFirstName).HasMaxLength(50);

                entity.Property(e => e.WifeFullBodyCheckupDate).HasColumnType("date");

                entity.Property(e => e.WifeHobbies).HasMaxLength(500);

                entity.Property(e => e.WifeLastName).HasMaxLength(50);

                entity.Property(e => e.WifeMedications).HasMaxLength(500);

                entity.Property(e => e.WifeMiddleName).HasMaxLength(50);

                entity.Property(e => e.WifeMobile).HasMaxLength(15);

                entity.Property(e => e.WifeMobileNo)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.WifePan)
                    .HasMaxLength(20)
                    .HasColumnName("WifePAN");

                entity.Property(e => e.WifeParentalDetails).HasMaxLength(255);

                entity.Property(e => e.WifeParentsNativePlace).HasMaxLength(100);

                entity.Property(e => e.WifePhoto).HasMaxLength(500);

                entity.Property(e => e.WifePreviousMemberId).HasMaxLength(50);

                entity.Property(e => e.WmediclaimEndDate)
                    .HasColumnType("datetime")
                    .HasColumnName("wmediclaimEndDate");

                entity.Property(e => e.WmediclaimIssuanceAmt).HasColumnName("wmediclaimIssuanceAmt");

                entity.Property(e => e.WmediclaimStartDate)
                    .HasColumnType("datetime")
                    .HasColumnName("wmediclaimStartDate");

                entity.Property(e => e.Wmediclaimcompany).HasColumnName("wmediclaimcompany");

                entity.Property(e => e.Wmediclaimpolicynumber)
                    .HasMaxLength(100)
                    .HasColumnName("wmediclaimpolicynumber");

                entity.Property(e => e.WmembershipvalidDate)
                    .HasColumnType("datetime")
                    .HasColumnName("wmembershipvalidDate");

                entity.Property(e => e.WmonthlyIncomeRange).HasColumnName("wmonthlyIncomeRange");

                entity.Property(e => e.WprefixId).HasColumnName("WPrefixId");

                entity.Property(e => e.WreceiptDate)
                    .HasColumnType("datetime")
                    .HasColumnName("wreceiptDate");

                entity.Property(e => e.WresidenceAddress)
                    .HasMaxLength(500)
                    .HasColumnName("wresidenceAddress");

                entity.Property(e => e.Wresidencetype).HasColumnName("wresidencetype");
            });

            modelBuilder.Entity<TMembershipRelative>(entity =>
            {
                entity.HasKey(e => e.RelativeId)
                    .HasName("PK__T_Member__951FE7613E30FC79");

                entity.ToTable("T_MembershipRelative");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PrefixName).HasMaxLength(50);

                entity.Property(e => e.RelationName).HasMaxLength(50);

                entity.Property(e => e.RelativeAddress).HasMaxLength(255);

                entity.Property(e => e.RelativeMobile).HasMaxLength(15);

                entity.Property(e => e.RelativeName).HasMaxLength(255);

                entity.HasOne(d => d.Membership)
                    .WithMany(p => p.TMembershipRelatives)
                    .HasForeignKey(d => d.MembershipId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_MembershipRelative_T_MembershipRegistration");
            });

            modelBuilder.Entity<TMessageLog>(entity =>
            {
                entity.HasKey(e => e.MessageLogId)
                    .HasName("PK__T_Messag__96DF7C58EAA6AF9C");

                entity.ToTable("T_MessageLog");

                entity.Property(e => e.Channel).HasMaxLength(20);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsSent).HasDefaultValueSql("((0))");

                entity.Property(e => e.MessageType).HasMaxLength(200);

                entity.Property(e => e.Smsdate)
                    .HasColumnType("datetime")
                    .HasColumnName("SMSDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.SmsoutGoingId).HasColumnName("SMSOutGoingID");
            });

            modelBuilder.Entity<TMisOccupancyReport>(entity =>
            {
                entity.HasKey(e => e.OccupancyId);

                entity.ToTable("T_MIS_OccupancyReport");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OccupancyDate).HasColumnType("datetime");

                entity.Property(e => e.OccupancyTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TMlcinformation>(entity =>
            {
                entity.HasKey(e => e.Mlcid);

                entity.ToTable("T_MLCInformation");

                entity.Property(e => e.Mlcid).HasColumnName("MLCId");

                entity.Property(e => e.AuthorityName).HasMaxLength(100);

                entity.Property(e => e.BuckleNo).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DetailGiven).HasMaxLength(2000);

                entity.Property(e => e.Mlcno)
                    .HasMaxLength(50)
                    .HasColumnName("MLCNo");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PoliceStation).HasMaxLength(255);

                entity.Property(e => e.Remark).HasMaxLength(2000);

                entity.Property(e => e.ReportingDate).HasColumnType("datetime");

                entity.Property(e => e.ReportingTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TMpesaResponse>(entity =>
            {
                entity.ToTable("T_MpesaResponses");

                entity.Property(e => e.Amount).HasColumnType("money");

                entity.Property(e => e.CheckoutRequestId)
                    .HasMaxLength(255)
                    .HasColumnName("CheckoutRequestID");

                entity.Property(e => e.MerchantRequestId)
                    .HasMaxLength(255)
                    .HasColumnName("MerchantRequestID");

                entity.Property(e => e.MpesaReceiptNumber).HasMaxLength(255);

                entity.Property(e => e.Opdipdid).HasColumnName("OPDIPDID");

                entity.Property(e => e.PhoneNumber).HasMaxLength(20);

                entity.Property(e => e.ResponseOn).HasColumnType("datetime");

                entity.Property(e => e.ResultDesc).HasMaxLength(255);

                entity.Property(e => e.TransactionDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TMrdfileReceived>(entity =>
            {
                entity.HasKey(e => e.RmdrecordId);

                entity.ToTable("T_MRDFileReceived");

                entity.Property(e => e.RmdrecordId).HasColumnName("RMDRecordId");

                entity.Property(e => e.Comments).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Location).HasMaxLength(255);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Mrdno)
                    .HasMaxLength(100)
                    .HasColumnName("MRDNo");

                entity.Property(e => e.Opipid).HasColumnName("OPIPId");

                entity.Property(e => e.RecievedDate).HasColumnType("datetime");

                entity.Property(e => e.RecievedTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TMrdoutInFile>(entity =>
            {
                entity.HasKey(e => e.OutFileId);

                entity.ToTable("T_MRDOutInFile");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.InDate).HasColumnType("datetime");

                entity.Property(e => e.InNo).HasMaxLength(50);

                entity.Property(e => e.InReason).HasMaxLength(255);

                entity.Property(e => e.InTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPId");

                entity.Property(e => e.OutDate).HasColumnType("datetime");

                entity.Property(e => e.OutNo).HasMaxLength(50);

                entity.Property(e => e.OutReason).HasMaxLength(255);

                entity.Property(e => e.OutTime).HasColumnType("datetime");

                entity.Property(e => e.PersonName).HasMaxLength(255);

                entity.Property(e => e.ReturnPersonName).HasMaxLength(255);
            });

            modelBuilder.Entity<TMrdtemplate>(entity =>
            {
                entity.HasKey(e => e.TemplateId);

                entity.ToTable("T_MRDTemplate");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TemplateName).HasMaxLength(100);
            });

            modelBuilder.Entity<TMrpAdjustment>(entity =>
            {
                entity.HasKey(e => e.MrpAdjId);

                entity.ToTable("T_MrpAdjustment");

                entity.Property(e => e.AddedDateTime).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.LandedRate).HasColumnType("money");

                entity.Property(e => e.Mrp).HasColumnType("money");

                entity.Property(e => e.OldLandedRate).HasColumnType("money");

                entity.Property(e => e.OldMrp).HasColumnType("money");

                entity.Property(e => e.OldPurRate).HasColumnType("money");

                entity.Property(e => e.PurRate).HasColumnType("money");
            });

            modelBuilder.Entity<TMrpstockAdjestment>(entity =>
            {
                entity.HasKey(e => e.StockAdgId);

                entity.ToTable("T_MRPStockAdjestment");

                entity.Property(e => e.AdDdQty).HasColumnName("Ad_DD_Qty");

                entity.Property(e => e.AdDdType).HasColumnName("Ad_DD_Type");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Mrpadg)
                    .HasColumnType("money")
                    .HasColumnName("MRPAdg");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.Time).HasColumnType("datetime");
            });

            modelBuilder.Entity<TNeroSurgeryOtnote>(entity =>
            {
                entity.HasKey(e => e.OtneroId);

                entity.ToTable("T_NeroSurgeryOTNotes");

                entity.Property(e => e.OtneroId).HasColumnName("OTNeroId");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AdviceonDischarge).HasColumnType("text");

                entity.Property(e => e.AnesthetishId).HasColumnName("AnesthetishID");

                entity.Property(e => e.AnesthetishId1).HasColumnName("AnesthetishID1");

                entity.Property(e => e.AnesthetishId2).HasColumnName("AnesthetishID2");

                entity.Property(e => e.AnesthetishType)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.BloodLoss).HasMaxLength(500);

                entity.Property(e => e.Findings).HasColumnType("text");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.Otdate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTDate");

                entity.Property(e => e.Ottime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTTime");

                entity.Property(e => e.Position).HasMaxLength(500);

                entity.Property(e => e.SurgeonId).HasColumnName("SurgeonID");

                entity.Property(e => e.SurgeonId2).HasColumnName("SurgeonID2");

                entity.Property(e => e.Surgery).HasColumnType("text");

                entity.Property(e => e.SurgeryName).HasMaxLength(300);

                entity.Property(e => e.SurgeryType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.TranDate).HasColumnType("datetime");

                entity.Property(e => e.TranTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TNurNote>(entity =>
            {
                entity.HasKey(e => e.DocNoteId);

                entity.ToTable("T_Nur_Notes");

                entity.Property(e => e.AdmId).HasColumnName("AdmID");

                entity.Property(e => e.CreatedDatetime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDatetime).HasColumnType("datetime");

                entity.Property(e => e.Tdate)
                    .HasColumnType("datetime")
                    .HasColumnName("TDate");

                entity.Property(e => e.Ttime)
                    .HasColumnType("datetime")
                    .HasColumnName("TTime");
            });

            modelBuilder.Entity<TNurPatientHandover>(entity =>
            {
                entity.HasKey(e => e.PatHandId);

                entity.ToTable("T_Nur_PatientHandover");

                entity.Property(e => e.AdmId).HasColumnName("AdmID");

                entity.Property(e => e.Comments).HasMaxLength(500);

                entity.Property(e => e.PatHandA)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_A");

                entity.Property(e => e.PatHandB)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_B");

                entity.Property(e => e.PatHandI)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_I");

                entity.Property(e => e.PatHandR)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_R");

                entity.Property(e => e.PatHandS)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_S");

                entity.Property(e => e.ShiftInfo).HasMaxLength(50);

                entity.Property(e => e.Tdate)
                    .HasColumnType("datetime")
                    .HasColumnName("TDate");

                entity.Property(e => e.Ttime)
                    .HasColumnType("datetime")
                    .HasColumnName("TTime");
            });

            modelBuilder.Entity<TNursingCaseSheet>(entity =>
            {
                entity.HasKey(e => e.NursingCaseSheetId);

                entity.ToTable("T_NursingCaseSheet");

                entity.Property(e => e.ArrangeBlood)
                    .HasMaxLength(100)
                    .HasColumnName("Arrange Blood");

                entity.Property(e => e.ArrangeBlood1)
                    .HasMaxLength(100)
                    .HasColumnName("Arrange_Blood");

                entity.Property(e => e.Bp)
                    .HasMaxLength(50)
                    .HasColumnName("BP");

                entity.Property(e => e.Diagnosis).HasMaxLength(500);

                entity.Property(e => e.DrugsReceived)
                    .HasMaxLength(500)
                    .HasColumnName("Drugs_Received");

                entity.Property(e => e.Ecg)
                    .HasMaxLength(100)
                    .HasColumnName("ECG");

                entity.Property(e => e.FitnessOf)
                    .HasMaxLength(100)
                    .HasColumnName("Fitness of");

                entity.Property(e => e.FitnessOf1)
                    .HasMaxLength(100)
                    .HasColumnName("Fitness_of");

                entity.Property(e => e.Mdate)
                    .HasColumnType("datetime")
                    .HasColumnName("MDate");

                entity.Property(e => e.Mtime)
                    .HasColumnType("datetime")
                    .HasColumnName("MTime");

                entity.Property(e => e.NurseName).HasMaxLength(100);

                entity.Property(e => e.Operation).HasMaxLength(500);

                entity.Property(e => e.Pulse).HasMaxLength(50);

                entity.Property(e => e.ReferToDr)
                    .HasMaxLength(500)
                    .HasColumnName("Refer_to_Dr");
            });

            modelBuilder.Entity<TNursingChart>(entity =>
            {
                entity.HasKey(e => e.NursingChartId);

                entity.ToTable("T_NursingChart");

                entity.Property(e => e.Mdate)
                    .HasColumnType("datetime")
                    .HasColumnName("MDate");

                entity.Property(e => e.Mtime)
                    .HasColumnType("datetime")
                    .HasColumnName("MTime");

                entity.Property(e => e.NurseName).HasMaxLength(100);

                entity.Property(e => e.NursingBp)
                    .HasMaxLength(50)
                    .HasColumnName("Nursing_BP");

                entity.Property(e => e.NursingDo)
                    .HasMaxLength(100)
                    .HasColumnName("Nursing_DO");

                entity.Property(e => e.NursingIvo)
                    .HasMaxLength(100)
                    .HasColumnName("Nursing_IVO");

                entity.Property(e => e.NursingP)
                    .HasMaxLength(50)
                    .HasColumnName("Nursing_P");

                entity.Property(e => e.NursingR)
                    .HasMaxLength(50)
                    .HasColumnName("Nursing_R");

                entity.Property(e => e.NursingT)
                    .HasMaxLength(50)
                    .HasColumnName("Nursing_T");

                entity.Property(e => e.NursingTotalInput)
                    .HasMaxLength(100)
                    .HasColumnName("Nursing_TotalInput");

                entity.Property(e => e.NursingTotalOutput)
                    .HasMaxLength(100)
                    .HasColumnName("Nursing_TotalOutput");

                entity.Property(e => e.NursingUo)
                    .HasMaxLength(100)
                    .HasColumnName("Nursing_UO");
            });

            modelBuilder.Entity<TNursingFluidChart>(entity =>
            {
                entity.HasKey(e => e.FluidChartId);

                entity.ToTable("T_NursingFluidChart");

                entity.Property(e => e.FendTime)
                    .HasColumnType("datetime")
                    .HasColumnName("FEndTime");

                entity.Property(e => e.FstartTime)
                    .HasColumnType("datetime")
                    .HasColumnName("FStartTime");

                entity.Property(e => e.Mdate)
                    .HasColumnType("datetime")
                    .HasColumnName("MDate");

                entity.Property(e => e.Mtime)
                    .HasColumnType("datetime")
                    .HasColumnName("MTime");

                entity.Property(e => e.NurseName).HasMaxLength(50);
            });

            modelBuilder.Entity<TNursingMedicationChart>(entity =>
            {
                entity.HasKey(e => e.MedChartId);

                entity.ToTable("T_Nursing_MedicationChart");

                entity.Property(e => e.CreatedDatetime).HasColumnType("datetime");

                entity.Property(e => e.DoseId).HasColumnName("DoseID");

                entity.Property(e => e.DoseName).HasMaxLength(100);

                entity.Property(e => e.Freq).HasMaxLength(50);

                entity.Property(e => e.IsCancelledDateTime).HasColumnType("datetime");

                entity.Property(e => e.Mdate)
                    .HasColumnType("datetime")
                    .HasColumnName("MDate");

                entity.Property(e => e.ModifiedDateTime).HasColumnType("datetime");

                entity.Property(e => e.Mtime)
                    .HasColumnType("datetime")
                    .HasColumnName("MTime");

                entity.Property(e => e.NurseName).HasMaxLength(50);

                entity.Property(e => e.Route).HasMaxLength(50);
            });

            modelBuilder.Entity<TNursingMedicationChart1>(entity =>
            {
                entity.HasKey(e => e.MedChartId);

                entity.ToTable("T_NursingMedicationChart");

                entity.Property(e => e.DoseId).HasColumnName("DoseID");

                entity.Property(e => e.DoseName).HasMaxLength(100);

                entity.Property(e => e.Freq).HasMaxLength(50);

                entity.Property(e => e.Mdate)
                    .HasColumnType("datetime")
                    .HasColumnName("MDate");

                entity.Property(e => e.Mtime)
                    .HasColumnType("datetime")
                    .HasColumnName("MTime");

                entity.Property(e => e.NurseName).HasMaxLength(50);

                entity.Property(e => e.Route).HasMaxLength(50);
            });

            modelBuilder.Entity<TNursingNote>(entity =>
            {
                entity.HasKey(e => e.DocNoteId);

                entity.ToTable("T_Nursing_Notes");

                entity.Property(e => e.AdmId).HasColumnName("AdmID");

                entity.Property(e => e.CreatedDatetime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDateTime).HasColumnType("datetime");

                entity.Property(e => e.Tdate)
                    .HasColumnType("datetime")
                    .HasColumnName("TDate");

                entity.Property(e => e.Ttime)
                    .HasColumnType("datetime")
                    .HasColumnName("TTime");
            });

            modelBuilder.Entity<TNursingOrygenVentilator>(entity =>
            {
                entity.ToTable("T_NursingOrygenVentilator");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.EntryTime).HasColumnType("datetime");

                entity.Property(e => e.Epap)
                    .HasMaxLength(10)
                    .HasColumnName("EPAP");

                entity.Property(e => e.Fio2)
                    .HasMaxLength(10)
                    .HasColumnName("FIO2");

                entity.Property(e => e.FlowTrigger).HasMaxLength(10);

                entity.Property(e => e.Ie)
                    .HasMaxLength(10)
                    .HasColumnName("IE");

                entity.Property(e => e.Ipap)
                    .HasMaxLength(10)
                    .HasColumnName("IPAP");

                entity.Property(e => e.MinuteV).HasMaxLength(10);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Mvpercentage)
                    .HasMaxLength(10)
                    .HasColumnName("MVPercentage");

                entity.Property(e => e.OxygenRate).HasMaxLength(10);

                entity.Property(e => e.Pc)
                    .HasMaxLength(10)
                    .HasColumnName("PC");

                entity.Property(e => e.Peep).HasMaxLength(10);

                entity.Property(e => e.PrSup).HasMaxLength(10);

                entity.Property(e => e.RateTotal).HasMaxLength(10);

                entity.Property(e => e.Reason).HasMaxLength(50);

                entity.Property(e => e.SaturationWithO2).HasMaxLength(10);

                entity.Property(e => e.SetRange).HasMaxLength(10);

                entity.Property(e => e.TidolV).HasMaxLength(10);
            });

            modelBuilder.Entity<TNursingPainAssessment>(entity =>
            {
                entity.HasKey(e => e.PainAssessmentId);

                entity.ToTable("T_NursingPainAssessment");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PainAssessmentDate).HasColumnType("datetime");

                entity.Property(e => e.PainAssessmentTime).HasColumnType("datetime");

                entity.Property(e => e.Reason).HasMaxLength(50);
            });

            modelBuilder.Entity<TNursingPatientHandover>(entity =>
            {
                entity.HasKey(e => e.PatHandId);

                entity.ToTable("T_Nursing_PatientHandover");

                entity.Property(e => e.AdmId).HasColumnName("AdmID");

                entity.Property(e => e.Comments).HasMaxLength(500);

                entity.Property(e => e.CreatedDatetime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDateTime).HasColumnType("datetime");

                entity.Property(e => e.PatHandA)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_A");

                entity.Property(e => e.PatHandB)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_B");

                entity.Property(e => e.PatHandI)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_I");

                entity.Property(e => e.PatHandR)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_R");

                entity.Property(e => e.PatHandS)
                    .HasMaxLength(500)
                    .HasColumnName("PatHand_S");

                entity.Property(e => e.ShiftInfo).HasMaxLength(50);

                entity.Property(e => e.Tdate)
                    .HasColumnType("datetime")
                    .HasColumnName("TDate");

                entity.Property(e => e.Ttime)
                    .HasColumnType("datetime")
                    .HasColumnName("TTime");
            });

            modelBuilder.Entity<TNursingSugarLevel>(entity =>
            {
                entity.ToTable("T_NursingSugarLevel");

                entity.Property(e => e.Bodies).HasMaxLength(10);

                entity.Property(e => e.Bsl)
                    .HasMaxLength(10)
                    .HasColumnName("BSL");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.EntryTime).HasColumnType("datetime");

                entity.Property(e => e.Ettpressure)
                    .HasMaxLength(10)
                    .HasColumnName("ETTPressure");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Reason).HasMaxLength(50);

                entity.Property(e => e.ReportedToRmo)
                    .HasMaxLength(10)
                    .HasColumnName("ReportedToRMO");

                entity.Property(e => e.UrineKetone).HasMaxLength(10);

                entity.Property(e => e.UrineSugar).HasMaxLength(10);
            });

            modelBuilder.Entity<TNursingVital>(entity =>
            {
                entity.HasKey(e => e.VitalId);

                entity.ToTable("T_NursingVitals");

                entity.Property(e => e.AbdominalGrith).HasMaxLength(10);

                entity.Property(e => e.Apnea).HasMaxLength(10);

                entity.Property(e => e.ArterialBloodPressure).HasMaxLength(10);

                entity.Property(e => e.BloodPresure).HasMaxLength(10);

                entity.Property(e => e.Brady).HasMaxLength(10);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Cvp)
                    .HasMaxLength(10)
                    .HasColumnName("CVP");

                entity.Property(e => e.Desaturation).HasMaxLength(10);

                entity.Property(e => e.Fio2)
                    .HasMaxLength(10)
                    .HasColumnName("FIO2");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PapressureReading)
                    .HasMaxLength(10)
                    .HasColumnName("PAPressureReading");

                entity.Property(e => e.Peep).HasMaxLength(10);

                entity.Property(e => e.Pfration)
                    .HasMaxLength(10)
                    .HasColumnName("PFRation");

                entity.Property(e => e.Po2)
                    .HasMaxLength(10)
                    .HasColumnName("PO2");

                entity.Property(e => e.Pulse).HasMaxLength(10);

                entity.Property(e => e.Reason).HasMaxLength(50);

                entity.Property(e => e.Respiration).HasMaxLength(10);

                entity.Property(e => e.SaturationWithO2).HasMaxLength(10);

                entity.Property(e => e.SaturationWithoutO2).HasMaxLength(10);

                entity.Property(e => e.Temperature).HasMaxLength(10);

                entity.Property(e => e.VitalDate).HasColumnType("datetime");

                entity.Property(e => e.VitalTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TNursingWeight>(entity =>
            {
                entity.HasKey(e => e.PatWeightId);

                entity.ToTable("T_NursingWeight");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PatWeightDate).HasColumnType("datetime");

                entity.Property(e => e.PatWeightTime).HasColumnType("datetime");

                entity.Property(e => e.Reason).HasMaxLength(50);
            });

            modelBuilder.Entity<TOpeningTransactionDetail>(entity =>
            {
                entity.HasKey(e => e.OpeningId)
                    .HasName("PK_T_OpeningTransaction");

                entity.ToTable("T_OpeningTransactionDetails");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.Gstper).HasColumnName("GSTPer");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.OpeningDate).HasColumnType("datetime");

                entity.Property(e => e.OpeningTime).HasColumnType("datetime");

                entity.Property(e => e.PerUnitLandedRate).HasColumnType("money");

                entity.Property(e => e.PerUnitMrp).HasColumnType("money");

                entity.Property(e => e.PerUnitPurRate).HasColumnType("money");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");
            });

            modelBuilder.Entity<TOpeningTransactionHeader>(entity =>
            {
                entity.HasKey(e => e.OpeningHid)
                    .HasName("PK_T_OpeningTransaction_1");

                entity.ToTable("T_OpeningTransactionHeader");

                entity.Property(e => e.OpeningHid).HasColumnName("OpeningHId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpeningDate).HasColumnType("datetime");

                entity.Property(e => e.OpeningDocNo).HasMaxLength(50);

                entity.Property(e => e.OpeningTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TOpinvAdviceList>(entity =>
            {
                entity.HasKey(e => e.InvestigationAdvId);

                entity.ToTable("T_OPInvAdviceList");

                entity.Property(e => e.Comments).HasMaxLength(100);

                entity.Property(e => e.VisitId).HasColumnName("VisitID");
            });

            modelBuilder.Entity<TOpipWellnessRecord>(entity =>
            {
                entity.HasKey(e => e.WlsId);

                entity.ToTable("T_OPIP_WellnessRecords");

                entity.Property(e => e.AgeOfMenarche).HasMaxLength(50);

                entity.Property(e => e.AgeOfMenopause).HasMaxLength(50);

                entity.Property(e => e.BloodGlucose).HasColumnType("decimal(10, 2)");

                entity.Property(e => e.CaloriesBurned).HasColumnType("decimal(10, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DietType).HasMaxLength(250);

                entity.Property(e => e.FluidIntake).HasColumnType("decimal(10, 2)");

                entity.Property(e => e.GeneralWellbeing).HasMaxLength(250);

                entity.Property(e => e.LastMenstrualPeriod).HasColumnType("datetime");

                entity.Property(e => e.MentalStatus).HasMaxLength(250);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.SleepDuration).HasColumnType("decimal(10, 2)");
            });

            modelBuilder.Entity<TOpprescriptionTemplate>(entity =>
            {
                entity.HasKey(e => e.OpprescriptionTemplateId);

                entity.ToTable("T_OPPrescriptionTemplate");

                entity.Property(e => e.OpprescriptionTemplateId).HasColumnName("OPPrescriptionTemplateId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.PresShortName).HasMaxLength(200);
            });

            modelBuilder.Entity<TOprequestList>(entity =>
            {
                entity.HasKey(e => e.RequestTranId);

                entity.ToTable("T_OPRequestList");

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");
            });

            modelBuilder.Entity<TOtAnaesthesiaClearance>(entity =>
            {
                entity.HasKey(e => e.AnaesthesiaClearanceId);

                entity.ToTable("T_OT_AnaesthesiaClearance");

                entity.Property(e => e.Asagrade).HasColumnName("ASAGrade");

                entity.Property(e => e.ClearanceDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.MedicalHistory).HasMaxLength(255);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.Remarks).HasMaxLength(255);
            });

            modelBuilder.Entity<TOtAnesthesiaPreOpdiagnosis>(entity =>
            {
                entity.HasKey(e => e.OtanesthesiaPreOpdiagnosisId);

                entity.ToTable("T_OT_AnesthesiaPreOPDiagnosis");

                entity.Property(e => e.OtanesthesiaPreOpdiagnosisId).HasColumnName("OTAnesthesiaPreOPDiagnosisId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DescriptionName).HasMaxLength(500);

                entity.Property(e => e.DescriptionType).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Anesthesia)
                    .WithMany(p => p.TOtAnesthesiaPreOpdiagnoses)
                    .HasForeignKey(d => d.AnesthesiaId)
                    .HasConstraintName("FK_T_OT_AnesthesiaPreOPDiagnosis_T_OT_AnesthesiaRecord");
            });

            modelBuilder.Entity<TOtAnesthesiaRecord>(entity =>
            {
                entity.HasKey(e => e.AnesthesiaId);

                entity.ToTable("T_OT_AnesthesiaRecord");

                entity.Property(e => e.AnesthesiaDate).HasColumnType("datetime");

                entity.Property(e => e.AnesthesiaEndDate).HasColumnType("datetime");

                entity.Property(e => e.AnesthesiaEndTime).HasColumnType("datetime");

                entity.Property(e => e.AnesthesiaNo).HasMaxLength(50);

                entity.Property(e => e.AnesthesiaNotes).HasMaxLength(2000);

                entity.Property(e => e.AnesthesiaStartDate).HasColumnType("datetime");

                entity.Property(e => e.AnesthesiaStartTime).HasColumnType("datetime");

                entity.Property(e => e.AnesthesiaTime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.OtreservationId).HasColumnName("OTReservationId");

                entity.Property(e => e.RecoveryEndDate).HasColumnType("datetime");

                entity.Property(e => e.RecoveryEndTime).HasColumnType("datetime");

                entity.Property(e => e.RecoveryStartDate).HasColumnType("datetime");

                entity.Property(e => e.RecoveryStartTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TOtBilling>(entity =>
            {
                entity.HasKey(e => e.OtbillingId);

                entity.ToTable("T_OT_Billing");

                entity.Property(e => e.OtbillingId).HasColumnName("OTBillingId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.DiscPerc).HasColumnType("money");

                entity.Property(e => e.EmgAmount).HasColumnType("money");

                entity.Property(e => e.HighRiskAmount).HasColumnType("money");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.OtbillDate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTBillDate");

                entity.Property(e => e.OtbillTime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTBillTime");

                entity.Property(e => e.OtbookingId).HasColumnName("OTBookingId");

                entity.Property(e => e.SurgeryAmount).HasColumnType("money");

                entity.Property(e => e.SurgeryTotalAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TOtBillingDetail>(entity =>
            {
                entity.HasKey(e => e.OtbillingDetId);

                entity.ToTable("T_OT_BillingDetail");

                entity.Property(e => e.OtbillingDetId).HasColumnName("OTBillingDetId");

                entity.Property(e => e.Amount).HasColumnType("money");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.EmgAmount).HasColumnType("money");

                entity.Property(e => e.HighRiskAmount).HasColumnType("money");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OtbillingId).HasColumnName("OTBillingId");

                entity.Property(e => e.SurgeryAmount).HasColumnType("money");

                entity.HasOne(d => d.Otbilling)
                    .WithMany(p => p.TOtBillingDetails)
                    .HasForeignKey(d => d.OtbillingId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_OT_BillingDetail_T_OT_Billing");
            });

            modelBuilder.Entity<TOtBillingDoctorInfo>(entity =>
            {
                entity.HasKey(e => e.OtbillDetDetId);

                entity.ToTable("T_OT_BillingDoctorInfo");

                entity.Property(e => e.OtbillDetDetId).HasColumnName("OTBillDetDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoctorShareAmt).HasColumnType("money");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.OtbillingDetId).HasColumnName("OTBillingDetId");

                entity.Property(e => e.OtbillingId).HasColumnName("OTBillingId");
            });

            modelBuilder.Entity<TOtCheckList>(entity =>
            {
                entity.HasKey(e => e.OtcheckListId);

                entity.ToTable("T_OT_CheckList");

                entity.Property(e => e.OtcheckListId).HasColumnName("OTCheckListId");

                entity.Property(e => e.CheckListDescription).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.Remark).HasMaxLength(255);
            });

            modelBuilder.Entity<TOtInOperationAttendingDetail>(entity =>
            {
                entity.HasKey(e => e.OtinOperationAttendingDetId);

                entity.ToTable("T_OT_InOperationAttendingDetails");

                entity.Property(e => e.OtinOperationAttendingDetId).HasColumnName("OTInOperationAttendingDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtinOperationId).HasColumnName("OTInOperationId");

                entity.HasOne(d => d.OtinOperation)
                    .WithMany(p => p.TOtInOperationAttendingDetails)
                    .HasForeignKey(d => d.OtinOperationId)
                    .HasConstraintName("FK_T_OT_InOperationAttendingDetails_T_OT_InOperationHeader");
            });

            modelBuilder.Entity<TOtInOperationDiagnosis>(entity =>
            {
                entity.HasKey(e => e.OtinOperationDiagnosisDetId);

                entity.ToTable("T_OT_InOperationDiagnosis");

                entity.Property(e => e.OtinOperationDiagnosisDetId).HasColumnName("OTInOperationDiagnosisDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DescriptionName).HasMaxLength(500);

                entity.Property(e => e.DescriptionType).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtinOperationId).HasColumnName("OTInOperationId");

                entity.HasOne(d => d.OtinOperation)
                    .WithMany(p => p.TOtInOperationDiagnoses)
                    .HasForeignKey(d => d.OtinOperationId)
                    .HasConstraintName("FK_T_OT_InOperationDiagnosis_T_OT_InOperationHeader");
            });

            modelBuilder.Entity<TOtInOperationHeader>(entity =>
            {
                entity.HasKey(e => e.OtinOperationId)
                    .HasName("PK_T_OT");

                entity.ToTable("T_OT_InOperationHeader");

                entity.Property(e => e.OtinOperationId).HasColumnName("OTInOperationId");

                entity.Property(e => e.BloodLoss).HasMaxLength(50);

                entity.Property(e => e.ClosureNotes).HasMaxLength(2000);

                entity.Property(e => e.ConditionOfPatientNotes).HasMaxLength(2000);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FromTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OperativeFindingsNotes).HasMaxLength(2000);

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.OtinOperationDate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTInOperationDate");

                entity.Property(e => e.OtinOperationNo)
                    .HasMaxLength(50)
                    .HasColumnName("OTInOperationNo");

                entity.Property(e => e.OtinOperationTime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTInOperationTime");

                entity.Property(e => e.OtreservationId).HasColumnName("OTReservationId");

                entity.Property(e => e.Ottable).HasColumnName("OTTable");

                entity.Property(e => e.Pacrequired).HasColumnName("PACRequired");

                entity.Property(e => e.PostOperativeNotes).HasMaxLength(2000);

                entity.Property(e => e.StepsOfProc).HasMaxLength(255);

                entity.Property(e => e.SurgeryDate).HasColumnType("datetime");

                entity.Property(e => e.TheaterInDate).HasColumnType("datetime");

                entity.Property(e => e.TheaterInTime).HasColumnType("datetime");

                entity.Property(e => e.TheaterOutData).HasColumnType("datetime");

                entity.Property(e => e.TheaterOutTime).HasColumnType("datetime");

                entity.Property(e => e.ToTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TOtInOperationPostOperDiagnosis>(entity =>
            {
                entity.HasKey(e => e.OtinOperationPostOperDiagnosisDetId);

                entity.ToTable("T_OT_InOperationPostOperDiagnosis");

                entity.Property(e => e.OtinOperationPostOperDiagnosisDetId).HasColumnName("OTInOperationPostOperDiagnosisDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DescriptionName).HasMaxLength(500);

                entity.Property(e => e.DescriptionType).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtinOperationId).HasColumnName("OTInOperationId");

                entity.HasOne(d => d.OtinOperation)
                    .WithMany(p => p.TOtInOperationPostOperDiagnoses)
                    .HasForeignKey(d => d.OtinOperationId)
                    .HasConstraintName("FK_T_OT_InOperationPostOperDiagnosis_T_OT_InOperationHeader");
            });

            modelBuilder.Entity<TOtInOperationSurgeryDetail>(entity =>
            {
                entity.HasKey(e => e.OtinOperationSurgeryDetId);

                entity.ToTable("T_OT_InOperationSurgeryDetails");

                entity.Property(e => e.OtinOperationSurgeryDetId).HasColumnName("OTInOperationSurgeryDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsPrimary)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtinOperationId).HasColumnName("OTInOperationId");

                entity.Property(e => e.SurgeryEndTime).HasColumnType("datetime");

                entity.Property(e => e.SurgeryFromTime).HasColumnType("datetime");

                entity.Property(e => e.SurgeryPart).HasMaxLength(50);

                entity.HasOne(d => d.OtinOperation)
                    .WithMany(p => p.TOtInOperationSurgeryDetails)
                    .HasForeignKey(d => d.OtinOperationId)
                    .HasConstraintName("FK_T_OT_InOperationSurgeryDetails_T_OT_InOperationHeader");
            });

            modelBuilder.Entity<TOtOperativeNote>(entity =>
            {
                entity.HasKey(e => e.OperativeNotesId);

                entity.ToTable("T_OT_OperativeNotes");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDateTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.OtreservationId).HasColumnName("OTReservationId");
            });

            modelBuilder.Entity<TOtPostOpnote>(entity =>
            {
                entity.HasKey(e => e.OtpostNotesId);

                entity.ToTable("T_OT_POST_OPNotes");

                entity.Property(e => e.OtpostNotesId).HasColumnName("OTPostNotesId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.OtbookingId).HasColumnName("OTBookingId");

                entity.Property(e => e.Otprocedure).HasColumnName("OTProcedure");
            });

            modelBuilder.Entity<TOtPreOperationAttendingDetail>(entity =>
            {
                entity.HasKey(e => e.OtpreOperationAttendingDetId)
                    .HasName("PK_T_OT_PreOperation_AttendingDetails");

                entity.ToTable("T_OT_PreOperationAttendingDetails");

                entity.Property(e => e.OtpreOperationAttendingDetId).HasColumnName("OTPreOperationAttendingDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtpreOperationId).HasColumnName("OTPreOperationId");

                entity.HasOne(d => d.OtpreOperation)
                    .WithMany(p => p.TOtPreOperationAttendingDetails)
                    .HasForeignKey(d => d.OtpreOperationId)
                    .HasConstraintName("FK_T_OT_PreOperationAttendingDetails_T_OT_PreOperationHeader");
            });

            modelBuilder.Entity<TOtPreOperationCathlabDiagnosis>(entity =>
            {
                entity.HasKey(e => e.OtpreOperationCathLabDiagnosisDetId);

                entity.ToTable("T_OT_PreOperationCathlabDiagnosis");

                entity.Property(e => e.OtpreOperationCathLabDiagnosisDetId).HasColumnName("OTPreOperationCathLabDiagnosisDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DescriptionName).HasMaxLength(500);

                entity.Property(e => e.DescriptionType).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtpreOperationId).HasColumnName("OTPreOperationId");

                entity.HasOne(d => d.OtpreOperation)
                    .WithMany(p => p.TOtPreOperationCathlabDiagnoses)
                    .HasForeignKey(d => d.OtpreOperationId)
                    .HasConstraintName("FK_T_OT_PreOperationCathlabDiagnosis_T_OT_PreOperationHeader");
            });

            modelBuilder.Entity<TOtPreOperationDiagnosis>(entity =>
            {
                entity.HasKey(e => e.OtpreOperationDiagnosisDetId);

                entity.ToTable("T_OT_PreOperationDiagnosis");

                entity.Property(e => e.OtpreOperationDiagnosisDetId).HasColumnName("OTPreOperationDiagnosisDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DescriptionName).HasMaxLength(500);

                entity.Property(e => e.DescriptionType).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtpreOperationId).HasColumnName("OTPreOperationId");

                entity.HasOne(d => d.OtpreOperation)
                    .WithMany(p => p.TOtPreOperationDiagnoses)
                    .HasForeignKey(d => d.OtpreOperationId)
                    .HasConstraintName("FK_T_OT_PreOperationDiagnosis_T_OT_PreOperationHeader");
            });

            modelBuilder.Entity<TOtPreOperationHeader>(entity =>
            {
                entity.HasKey(e => e.OtpreOperationId);

                entity.ToTable("T_OT_PreOperationHeader");

                entity.Property(e => e.OtpreOperationId).HasColumnName("OTPreOperationId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FromTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.OtpreOperationDate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTPreOperationDate");

                entity.Property(e => e.OtpreOperationNo)
                    .HasMaxLength(50)
                    .HasColumnName("OTPreOperationNo");

                entity.Property(e => e.OtpreOperationTime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTPreOperationTime");

                entity.Property(e => e.OtreservationId).HasColumnName("OTReservationId");

                entity.Property(e => e.Ottable).HasColumnName("OTTable");

                entity.Property(e => e.Pacrequired).HasColumnName("PACRequired");

                entity.Property(e => e.SurgeryDate).HasColumnType("datetime");

                entity.Property(e => e.ToTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TOtPreOperationSurgeryDetail>(entity =>
            {
                entity.HasKey(e => e.OtpreOperationSurgeryDetId);

                entity.ToTable("T_OT_PreOperationSurgeryDetails");

                entity.Property(e => e.OtpreOperationSurgeryDetId).HasColumnName("OTPreOperationSurgeryDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsPrimary)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtpreOperationId).HasColumnName("OTPreOperationId");

                entity.Property(e => e.SurgeryEndTime).HasColumnType("datetime");

                entity.Property(e => e.SurgeryFromTime).HasColumnType("datetime");

                entity.Property(e => e.SurgeryPart).HasMaxLength(50);

                entity.HasOne(d => d.OtpreOperation)
                    .WithMany(p => p.TOtPreOperationSurgeryDetails)
                    .HasForeignKey(d => d.OtpreOperationId)
                    .HasConstraintName("FK_T_OT_PreOperationSurgeryDetails_T_OT_PreOperationHeader");
            });

            modelBuilder.Entity<TOtRequestAttendingDetail>(entity =>
            {
                entity.HasKey(e => e.OtrequestAttendingDetId)
                    .HasName("PK_T_OT_Request_AttendingDetails");

                entity.ToTable("T_OT_RequestAttendingDetails");

                entity.Property(e => e.OtrequestAttendingDetId).HasColumnName("OTRequestAttendingDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtrequestId).HasColumnName("OTRequestId");

                entity.HasOne(d => d.Otrequest)
                    .WithMany(p => p.TOtRequestAttendingDetails)
                    .HasForeignKey(d => d.OtrequestId)
                    .HasConstraintName("FK_T_OT_RequestAttendingDetails_T_OT_RequestHeader");
            });

            modelBuilder.Entity<TOtRequestDiagnosis>(entity =>
            {
                entity.HasKey(e => e.OtrequestDiagnosisDetId);

                entity.ToTable("T_OT_RequestDiagnosis");

                entity.Property(e => e.OtrequestDiagnosisDetId).HasColumnName("OTRequestDiagnosisDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DescriptionName).HasMaxLength(500);

                entity.Property(e => e.DescriptionType).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtrequestId).HasColumnName("OTRequestId");

                entity.HasOne(d => d.Otrequest)
                    .WithMany(p => p.TOtRequestDiagnoses)
                    .HasForeignKey(d => d.OtrequestId)
                    .HasConstraintName("FK_T_OT_RequestDiagnosis_T_OT_RequestHeader");
            });

            modelBuilder.Entity<TOtRequestHeader>(entity =>
            {
                entity.HasKey(e => e.OtrequestId)
                    .HasName("PK_T_OTBooking_Request_1");

                entity.ToTable("T_OT_RequestHeader");

                entity.Property(e => e.OtrequestId).HasColumnName("OTRequestId");

                entity.Property(e => e.BloodGroup).HasMaxLength(50);

                entity.Property(e => e.Comments).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Diagnosis).HasMaxLength(255);

                entity.Property(e => e.IsCancelledDateTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.OtrequestDate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTRequestDate");

                entity.Property(e => e.OtrequestNo)
                    .HasMaxLength(50)
                    .HasColumnName("OTRequestNo");

                entity.Property(e => e.OtrequestTime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTRequestTime");

                entity.Property(e => e.Ottable).HasColumnName("OTTable");

                entity.Property(e => e.Pacrequired).HasColumnName("PACRequired");

                entity.Property(e => e.Reason).HasMaxLength(500);

                entity.Property(e => e.SurgeryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TOtRequestSurgeryDetail>(entity =>
            {
                entity.HasKey(e => e.OtrequestSurgeryDetId);

                entity.ToTable("T_OT_RequestSurgeryDetails");

                entity.Property(e => e.OtrequestSurgeryDetId).HasColumnName("OTRequestSurgeryDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsPrimary).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtrequestId).HasColumnName("OTRequestId");

                entity.Property(e => e.SeqNo).HasMaxLength(50);

                entity.Property(e => e.SurgeryEndTime).HasColumnType("datetime");

                entity.Property(e => e.SurgeryFromTime).HasColumnType("datetime");

                entity.Property(e => e.SurgeryPart).HasMaxLength(50);

                entity.HasOne(d => d.Otrequest)
                    .WithMany(p => p.TOtRequestSurgeryDetails)
                    .HasForeignKey(d => d.OtrequestId)
                    .HasConstraintName("FK_T_OT_RequestSurgeryDetails_T_OT_RequestHeader");
            });

            modelBuilder.Entity<TOtReservation>(entity =>
            {
                entity.HasKey(e => e.OtreservationId);

                entity.ToTable("T_OT_Reservation");

                entity.Property(e => e.OtreservationId).HasColumnName("OTReservationId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Instruction).HasMaxLength(1000);

                entity.Property(e => e.IsCancelledDateTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.Opdate)
                    .HasColumnType("datetime")
                    .HasColumnName("OPDate");

                entity.Property(e => e.OpendTime)
                    .HasColumnType("datetime")
                    .HasColumnName("OPEndTime");

                entity.Property(e => e.OpstartTime)
                    .HasColumnType("datetime")
                    .HasColumnName("OPStartTime");

                entity.Property(e => e.OtrequestId).HasColumnName("OTRequestId");

                entity.Property(e => e.OttableId).HasColumnName("OTTableID");

                entity.Property(e => e.OttypeId).HasColumnName("OTTypeID");

                entity.Property(e => e.Reason).HasMaxLength(200);

                entity.Property(e => e.ReservationDate).HasColumnType("datetime");

                entity.Property(e => e.ReservationTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TOtReservationAttendingDetail>(entity =>
            {
                entity.HasKey(e => e.OtreservationAttendingDetId)
                    .HasName("PK_T_OT_Reservation_AttendingDetails");

                entity.ToTable("T_OT_ReservationAttendingDetails");

                entity.Property(e => e.OtreservationAttendingDetId).HasColumnName("OTReservationAttendingDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtreservationId).HasColumnName("OTReservationId");

                entity.HasOne(d => d.Otreservation)
                    .WithMany(p => p.TOtReservationAttendingDetails)
                    .HasForeignKey(d => d.OtreservationId)
                    .HasConstraintName("FK_T_OT_ReservationAttendingDetails_T_OT_ReservationHeader");
            });

            modelBuilder.Entity<TOtReservationCheckInOut>(entity =>
            {
                entity.HasKey(e => e.OtcheckInId)
                    .HasName("PK_T_OT_ReservationCheckIn");

                entity.ToTable("T_OT_ReservationCheckInOut");

                entity.Property(e => e.OtcheckInId).HasColumnName("OTCheckInId");

                entity.Property(e => e.CheckOutTime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EquipmentCarried).HasMaxLength(255);

                entity.Property(e => e.ModeOfTransfer)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.MovingType)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.OtcheckInDate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTCheckInDate");

                entity.Property(e => e.OtcheckInNo)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("OTCheckInNo");

                entity.Property(e => e.OtcheckInTime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTCheckInTime");

                entity.Property(e => e.OtreservationId).HasColumnName("OTReservationId");

                entity.Property(e => e.PurPoseOfMovement).HasMaxLength(255);

                entity.Property(e => e.Remark).HasMaxLength(255);
            });

            modelBuilder.Entity<TOtReservationDiagnosis>(entity =>
            {
                entity.HasKey(e => e.OtreservationDiagnosisDetId);

                entity.ToTable("T_OT_ReservationDiagnosis");

                entity.Property(e => e.OtreservationDiagnosisDetId).HasColumnName("OTReservationDiagnosisDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DescriptionName).HasMaxLength(500);

                entity.Property(e => e.DescriptionType).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtreservationId).HasColumnName("OTReservationId");

                entity.HasOne(d => d.Otreservation)
                    .WithMany(p => p.TOtReservationDiagnoses)
                    .HasForeignKey(d => d.OtreservationId)
                    .HasConstraintName("FK_T_OT_ReservationDiagnosis_T_OT_ReservationHeader");
            });

            modelBuilder.Entity<TOtReservationHeader>(entity =>
            {
                entity.HasKey(e => e.OtreservationId)
                    .HasName("PK_T_Reservation_1");

                entity.ToTable("T_OT_ReservationHeader");

                entity.Property(e => e.OtreservationId).HasColumnName("OTReservationId");

                entity.Property(e => e.BloodGroup).HasMaxLength(50);

                entity.Property(e => e.Comments).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Diagnosis).HasMaxLength(255);

                entity.Property(e => e.IsCancelledDateTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.OtrequestId).HasColumnName("OTRequestId");

                entity.Property(e => e.OtreservationDate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTReservationDate");

                entity.Property(e => e.OtreservationNo)
                    .HasMaxLength(50)
                    .HasColumnName("OTReservationNo");

                entity.Property(e => e.OtreservationTime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTReservationTime");

                entity.Property(e => e.Ottable).HasColumnName("OTTable");

                entity.Property(e => e.Pacrequired).HasColumnName("PACRequired");

                entity.Property(e => e.Reason).HasMaxLength(255);

                entity.Property(e => e.SurgeryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TOtReservationSurgeryDetail>(entity =>
            {
                entity.HasKey(e => e.OtreservationSurgeryDetId);

                entity.ToTable("T_OT_ReservationSurgeryDetails");

                entity.Property(e => e.OtreservationSurgeryDetId).HasColumnName("OTReservationSurgeryDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtreservationId).HasColumnName("OTReservationId");

                entity.Property(e => e.SurgeryEndTime).HasColumnType("datetime");

                entity.Property(e => e.SurgeryFromTime).HasColumnType("datetime");

                entity.Property(e => e.SurgeryPart).HasMaxLength(50);

                entity.HasOne(d => d.Otreservation)
                    .WithMany(p => p.TOtReservationSurgeryDetails)
                    .HasForeignKey(d => d.OtreservationId)
                    .HasConstraintName("FK_T_OT_ReservationSurgeryDetails_T_OT_ReservationHeader");
            });

            modelBuilder.Entity<TOtcathLabBooking>(entity =>
            {
                entity.HasKey(e => e.OtcathLabBokingId);

                entity.ToTable("T_OTCathLabBooking");

                entity.Property(e => e.OtcathLabBokingId).HasColumnName("OTCathLabBokingID");

                entity.Property(e => e.AnesthType)
                    .HasMaxLength(100)
                    .IsFixedLength();

                entity.Property(e => e.Instruction).HasMaxLength(1000);

                entity.Property(e => e.IsNormalOrFuture).HasColumnName("isNormalOrFuture");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.Opdate)
                    .HasColumnType("datetime")
                    .HasColumnName("OPDate");

                entity.Property(e => e.Optime)
                    .HasColumnType("datetime")
                    .HasColumnName("OPTime");

                entity.Property(e => e.OttableId).HasColumnName("OTTableID");

                entity.Property(e => e.OttypeId).HasColumnName("OTTypeID");

                entity.Property(e => e.PatientName).HasMaxLength(200);

                entity.Property(e => e.Surgeryname).HasMaxLength(100);

                entity.Property(e => e.TranDate).HasColumnType("datetime");

                entity.Property(e => e.TranTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPatIcdcdeD>(entity =>
            {
                entity.HasKey(e => e.Did);

                entity.ToTable("T_PatICDCdeD");

                entity.Property(e => e.Did).HasColumnName("DId");

                entity.Property(e => e.Hid).HasColumnName("HId");

                entity.Property(e => e.IcdCode).HasMaxLength(100);

                entity.Property(e => e.IcdCodeDesc).HasMaxLength(1000);

                entity.Property(e => e.IcdcdeMainName)
                    .HasMaxLength(100)
                    .HasColumnName("ICDCdeMainName");

                entity.Property(e => e.MainIcdcdeId).HasColumnName("MainICDCdeId");
            });

            modelBuilder.Entity<TPatIcdcdeH>(entity =>
            {
                entity.HasKey(e => e.Hid);

                entity.ToTable("T_PatICDCdeH");

                entity.Property(e => e.Hid).HasColumnName("HId");

                entity.Property(e => e.CauseofDeath1).HasMaxLength(200);

                entity.Property(e => e.CauseofDeath2).HasMaxLength(200);

                entity.Property(e => e.CauseofDeath3).HasMaxLength(200);

                entity.Property(e => e.FinalDiagnosis1).HasMaxLength(200);

                entity.Property(e => e.FinalDiagnosis2).HasMaxLength(200);

                entity.Property(e => e.FinalDiagnosis3).HasMaxLength(200);

                entity.Property(e => e.Icdcode1)
                    .HasMaxLength(200)
                    .HasColumnName("ICDCode1");

                entity.Property(e => e.Icdcode2)
                    .HasMaxLength(200)
                    .HasColumnName("ICDCode2");

                entity.Property(e => e.Icdcode3)
                    .HasMaxLength(200)
                    .HasColumnName("ICDCode3");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.ProvisionalDiagnosis1).HasMaxLength(200);

                entity.Property(e => e.ProvisionalDiagnosis2).HasMaxLength(200);

                entity.Property(e => e.ProvisionalDiagnosis3).HasMaxLength(200);

                entity.Property(e => e.ReqDate).HasColumnType("datetime");

                entity.Property(e => e.ReqTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPathDispatchReportHistory>(entity =>
            {
                entity.HasKey(e => e.DispatchId);

                entity.ToTable("T_PathDispatchReportHistory");

                entity.Property(e => e.Comments).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DispatchOn).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPathDispatchReportHistoryDetail>(entity =>
            {
                entity.HasKey(e => e.DispatchDetailId);

                entity.ToTable("T_PathDispatchReportHistoryDetail");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Dispatch)
                    .WithMany(p => p.TPathDispatchReportHistoryDetails)
                    .HasForeignKey(d => d.DispatchId)
                    .HasConstraintName("FK_T_PathDispatchReportHistoryDetail_T_PathDispatchReportHistory");
            });

            modelBuilder.Entity<TPathologyReportDetail>(entity =>
            {
                entity.HasKey(e => e.PathReportDetId)
                    .HasName("PK_T_PathologyReportDetails_H");

                entity.ToTable("T_PathologyReportDetails");

                entity.Property(e => e.CategoryId).HasColumnName("CategoryID");

                entity.Property(e => e.CategoryName).HasMaxLength(150);

                entity.Property(e => e.NormalRange).HasMaxLength(50);

                entity.Property(e => e.Opdipdid).HasColumnName("OPDIPDID");

                entity.Property(e => e.Opdipdtype).HasColumnName("OPDIPDType");

                entity.Property(e => e.Opipnumber)
                    .HasMaxLength(50)
                    .HasColumnName("OPIPNumber");

                entity.Property(e => e.ParaBoldFlag).HasMaxLength(1);

                entity.Property(e => e.ParameterName).HasMaxLength(150);

                entity.Property(e => e.PatientName).HasMaxLength(150);

                entity.Property(e => e.PisNumeric).HasColumnName("PIsNumeric");

                entity.Property(e => e.RegNo).HasMaxLength(50);

                entity.Property(e => e.ResultValue).HasMaxLength(500);

                entity.Property(e => e.SampleId)
                    .HasMaxLength(20)
                    .HasColumnName("SampleID");

                entity.Property(e => e.SampleNo).HasMaxLength(50);

                entity.Property(e => e.SubTestName).HasMaxLength(150);

                entity.Property(e => e.TestId).HasColumnName("TestID");

                entity.Property(e => e.TestName).HasMaxLength(150);

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<TPathologyReportDetailsArch>(entity =>
            {
                entity.HasKey(e => e.PathReportDetId)
                    .HasName("PK_T_PathologyReportDetails");

                entity.ToTable("T_PathologyReportDetails_ARCH");

                entity.HasIndex(e => e.PathReportId, "_dta_index_T_PathologyReportDetails_11_1254295528__K2")
                    .HasFillFactor(90);

                entity.Property(e => e.CategoryId).HasColumnName("CategoryID");

                entity.Property(e => e.CategoryName).HasMaxLength(150);

                entity.Property(e => e.NormalRange).HasMaxLength(50);

                entity.Property(e => e.ParameterName).HasMaxLength(150);

                entity.Property(e => e.PatientName).HasMaxLength(150);

                entity.Property(e => e.PisNumeric).HasColumnName("PIsNumeric");

                entity.Property(e => e.RegNo).HasMaxLength(50);

                entity.Property(e => e.ResultValue).HasMaxLength(500);

                entity.Property(e => e.SampleId)
                    .HasMaxLength(20)
                    .HasColumnName("SampleID");

                entity.Property(e => e.SubTestName).HasMaxLength(150);

                entity.Property(e => e.TestId).HasColumnName("TestID");

                entity.Property(e => e.TestName).HasMaxLength(150);

                entity.Property(e => e.UnitName).HasMaxLength(50);
            });

            modelBuilder.Entity<TPathologyReportHeader>(entity =>
            {
                entity.HasKey(e => e.PathReportId)
                    .HasName("PK_PathologyReportHeader");

                entity.ToTable("T_PathologyReportHeader");

                entity.HasIndex(e => new { e.OpdIpdId, e.PathDate }, "IX_PathRptHdr_OPDIPD_PathDate");

                entity.Property(e => e.PathReportId).HasColumnName("PathReportID");

                entity.Property(e => e.AdmVisitDoctorId).HasDefaultValueSql("((0))");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoctorName).HasMaxLength(255);

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsVerifySign).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsVerifyedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.Opipnumber)
                    .HasMaxLength(50)
                    .HasColumnName("OPIPNumber");

                entity.Property(e => e.OutSourceCreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.OutSourceLabName).HasMaxLength(255);

                entity.Property(e => e.OutSourceModifiedDateTime).HasColumnType("datetime");

                entity.Property(e => e.OutSourceReportCollectedDateTime).HasColumnType("datetime");

                entity.Property(e => e.OutSourceSampleSentDateTime).HasColumnType("datetime");

                entity.Property(e => e.PathDate).HasColumnType("datetime");

                entity.Property(e => e.PathTestId).HasColumnName("PathTestID");

                entity.Property(e => e.PathTime).HasColumnType("datetime");

                entity.Property(e => e.PatientName).HasMaxLength(255);

                entity.Property(e => e.RefDoctorId)
                    .HasColumnName("RefDoctorID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RegNo).HasMaxLength(50);

                entity.Property(e => e.ReportDate).HasColumnType("datetime");

                entity.Property(e => e.ReportTime).HasColumnType("datetime");

                entity.Property(e => e.SampleCollectionTime).HasColumnType("datetime");

                entity.Property(e => e.SampleNo).HasMaxLength(50);

                entity.Property(e => e.SampleReceivedCancelDate).HasColumnType("datetime");

                entity.Property(e => e.SampleReceviedDateTime).HasColumnType("datetime");

                entity.Property(e => e.TestCategoryName).HasMaxLength(100);

                entity.Property(e => e.TestServiceName).HasMaxLength(255);

                entity.Property(e => e.UnVerifyComment).HasMaxLength(255);

                entity.Property(e => e.UnVerifyDateTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPathologyReportTemplateDetail>(entity =>
            {
                entity.HasKey(e => e.PathReportTemplateDetId);

                entity.ToTable("T_PathologyReportTemplateDetails");

                entity.HasIndex(e => new { e.PathReportId, e.TestId }, "_dta_index_T_PathologyReportTemplateDetails_11_86291367__K2_K5_3")
                    .HasFillFactor(90);

                entity.Property(e => e.PathTemplateDetailsResult).HasColumnType("text");

                entity.Property(e => e.SuggestionNotes).HasMaxLength(500);

                entity.Property(e => e.TemplateResultInHtml).HasColumnName("TemplateResultInHTML");
            });

            modelBuilder.Entity<TPatientAbhaInformation>(entity =>
            {
                entity.HasKey(e => e.AbhaTranId);

                entity.ToTable("T_PatientAbhaInformation");

                entity.Property(e => e.AbhaAddress).HasMaxLength(255);

                entity.Property(e => e.AbhaFullName).HasMaxLength(255);

                entity.Property(e => e.AbhaNumber).HasMaxLength(20);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Gender).HasMaxLength(50);

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.VerifiedDateTime).HasColumnType("datetime");

                entity.Property(e => e.YearOfBirth).HasColumnType("datetime");

                entity.HasOne(d => d.Reg)
                    .WithMany(p => p.TPatientAbhaInformations)
                    .HasForeignKey(d => d.RegId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_PatientAbhaInformation_Registration");
            });

            modelBuilder.Entity<TPatientDetail>(entity =>
            {
                entity.HasKey(e => e.PatientId);

                entity.ToTable("T_PatientDetails");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("(N'Admin')");

                entity.Property(e => e.CreatedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.ModifiedBy)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("(N'Admin')");

                entity.Property(e => e.ModifiedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.PatientName).HasMaxLength(250);
            });

            modelBuilder.Entity<TPatientFeedback>(entity =>
            {
                entity.HasKey(e => e.PatientFeedbackId);

                entity.ToTable("T_PatientFeedback");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FeedbackComments).HasMaxLength(500);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");
            });

            modelBuilder.Entity<TPatientPolicyInformation>(entity =>
            {
                entity.HasKey(e => e.PatientPolicyId);

                entity.ToTable("T_PatientPolicyInformation");

                entity.Property(e => e.ApprovedAmount).HasColumnType("money");

                entity.Property(e => e.Comments).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.PolicyNo).HasMaxLength(50);

                entity.Property(e => e.PolicyValidateDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPatientWorkflowAction>(entity =>
            {
                entity.HasKey(e => e.PatientWorkflowActionId)
                    .HasName("PK__T_Patien__79619A13A0D42A10");

                entity.ToTable("T_PatientWorkflowAction");

                entity.Property(e => e.ActionStatus)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('Pending')");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(500);
            });

            modelBuilder.Entity<TPayment>(entity =>
            {
                entity.HasKey(e => e.PaymentId);

                entity.ToTable("T_Payment");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.BankName).HasMaxLength(100);

                entity.Property(e => e.Comments).HasMaxLength(500);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsSelfOrcompany).HasColumnName("IsSelfORCompany");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OnlineTranNo).HasMaxLength(55);

                entity.Property(e => e.OnlineTranResponse).HasMaxLength(255);

                entity.Property(e => e.Opdipdtype).HasColumnName("OPDIPDType");

                entity.Property(e => e.PayAmount).HasColumnType("money");

                entity.Property(e => e.PayMode).HasMaxLength(20);

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentTime).HasColumnType("datetime");

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);

                entity.Property(e => e.TranMode).HasMaxLength(55);

                entity.Property(e => e.TranNo).HasMaxLength(50);

                entity.Property(e => e.TransactionLabel).HasMaxLength(55);

                entity.Property(e => e.ValidationDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPaymentCanteen>(entity =>
            {
                entity.HasKey(e => e.PaymentId);

                entity.ToTable("T_PaymentCanteen");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.BankName).HasMaxLength(100);

                entity.Property(e => e.CardBankName).HasMaxLength(100);

                entity.Property(e => e.CardDate).HasColumnType("datetime");

                entity.Property(e => e.CardNo).HasMaxLength(50);

                entity.Property(e => e.CardPayAmount).HasColumnType("money");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.ChequeDate).HasColumnType("datetime");

                entity.Property(e => e.ChequeNo).HasMaxLength(50);

                entity.Property(e => e.ChequePayAmount).HasColumnType("money");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsSelfOrcompany).HasColumnName("IsSelfORCompany");

                entity.Property(e => e.NeftbankMaster)
                    .HasMaxLength(100)
                    .HasColumnName("NEFTBankMaster");

                entity.Property(e => e.Neftdate)
                    .HasColumnType("datetime")
                    .HasColumnName("NEFTDate");

                entity.Property(e => e.Neftno)
                    .HasMaxLength(20)
                    .HasColumnName("NEFTNo");

                entity.Property(e => e.NeftpayAmount)
                    .HasColumnType("money")
                    .HasColumnName("NEFTPayAmount");

                entity.Property(e => e.PayTmamount)
                    .HasColumnType("money")
                    .HasColumnName("PayTMAmount");

                entity.Property(e => e.PayTmdate)
                    .HasColumnType("datetime")
                    .HasColumnName("PayTMDate");

                entity.Property(e => e.PayTmtranNo)
                    .HasMaxLength(20)
                    .HasColumnName("PayTMTranNo");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentTime).HasColumnType("datetime");

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);

                entity.Property(e => e.Remark).HasMaxLength(500);
            });

            modelBuilder.Entity<TPaymentDoctor>(entity =>
            {
                entity.HasKey(e => e.PaymentId);

                entity.ToTable("T_PaymentDoctor");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.BankName).HasMaxLength(100);

                entity.Property(e => e.Comments).HasMaxLength(500);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsSelfOrcompany).HasColumnName("IsSelfORCompany");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OnlineTranNo).HasMaxLength(55);

                entity.Property(e => e.OnlineTranResponse).HasMaxLength(255);

                entity.Property(e => e.Opdipdtype).HasColumnName("OPDIPDType");

                entity.Property(e => e.PayAmount).HasColumnType("money");

                entity.Property(e => e.PayMode).HasMaxLength(20);

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentTime).HasColumnType("datetime");

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);

                entity.Property(e => e.TranMode).HasMaxLength(55);

                entity.Property(e => e.TranNo).HasMaxLength(50);

                entity.Property(e => e.TransactionLabel).HasMaxLength(55);

                entity.Property(e => e.ValidationDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPaymentPharmacy>(entity =>
            {
                entity.HasKey(e => e.PaymentId)
                    .HasName("PK_t_paymentPharmacy");

                entity.ToTable("T_PaymentPharmacy");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.BankName).HasMaxLength(100);

                entity.Property(e => e.Comments).HasMaxLength(500);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsSelfOrcompany).HasColumnName("IsSelfORCompany");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OnlineTranNo).HasMaxLength(55);

                entity.Property(e => e.OnlineTranResponse).HasMaxLength(255);

                entity.Property(e => e.Opdipdtype).HasColumnName("OPDIPDType");

                entity.Property(e => e.PayAmount).HasColumnType("money");

                entity.Property(e => e.PayMode).HasMaxLength(20);

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentTime).HasColumnType("datetime");

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);

                entity.Property(e => e.TranMode).HasMaxLength(55);

                entity.Property(e => e.TranNo).HasMaxLength(50);

                entity.Property(e => e.TransactionLabel).HasMaxLength(55);

                entity.Property(e => e.ValidationDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPaymentSync>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_PaymentSync");

                entity.Property(e => e.AdvanceUsedAmount).HasColumnType("money");

                entity.Property(e => e.BankName).HasMaxLength(100);

                entity.Property(e => e.Comments).HasMaxLength(500);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsSelfOrcompany).HasColumnName("IsSelfORCompany");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OnlineTranNo).HasMaxLength(55);

                entity.Property(e => e.OnlineTranResponse).HasMaxLength(255);

                entity.Property(e => e.Opdipdtype).HasColumnName("OPDIPDType");

                entity.Property(e => e.PayAmount).HasColumnType("money");

                entity.Property(e => e.PayMode).HasMaxLength(20);

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentId).ValueGeneratedOnAdd();

                entity.Property(e => e.PaymentTime).HasColumnType("datetime");

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);

                entity.Property(e => e.TranMode).HasMaxLength(55);

                entity.Property(e => e.TranNo).HasMaxLength(50);

                entity.Property(e => e.TransactionLabel).HasMaxLength(55);

                entity.Property(e => e.ValidationDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPcpndprocess>(entity =>
            {
                entity.HasKey(e => e.PcpndtprocessId);

                entity.ToTable("T_PCPNDProcess");

                entity.Property(e => e.PcpndtprocessId).HasColumnName("PCPNDTProcessId");

                entity.Property(e => e.Abhanumber)
                    .HasMaxLength(50)
                    .HasColumnName("ABHANumber");

                entity.Property(e => e.ConsentDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IndicationofMtp).HasColumnName("IndicationofMTP");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Mperiod).HasColumnName("MPeriod");

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");

                entity.Property(e => e.PatientAddress).HasMaxLength(500);

                entity.Property(e => e.PatientMobileNo).HasMaxLength(20);

                entity.Property(e => e.ProcedureDate).HasColumnType("datetime");

                entity.Property(e => e.ProcessDate).HasColumnType("datetime");

                entity.Property(e => e.RelativeName).HasMaxLength(255);

                entity.Property(e => e.ResultDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPcpndprocessDetail>(entity =>
            {
                entity.HasKey(e => e.PcpndprocessDetId);

                entity.ToTable("T_PCPNDProcessDetails");

                entity.Property(e => e.PcpndprocessDetId).HasColumnName("PCPNDProcessDetId");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PcpndtprocessId).HasColumnName("PCPNDTProcessId");

                entity.HasOne(d => d.Pcpndtprocess)
                    .WithMany(p => p.TPcpndprocessDetails)
                    .HasForeignKey(d => d.PcpndtprocessId)
                    .HasConstraintName("FK_T_PCPNDProcessDetails_T_PCPNDProcess");
            });

            modelBuilder.Entity<TPhColHadOvToAcc>(entity =>
            {
                entity.HasKey(e => e.TranId);

                entity.ToTable("T_PhCol_HadOv_ToAcc");

                entity.Property(e => e.Comments).HasMaxLength(200);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.PayDate).HasColumnType("datetime");

                entity.Property(e => e.PersonName).HasMaxLength(100);

                entity.Property(e => e.PhAmount)
                    .HasColumnType("money")
                    .HasColumnName("Ph_Amount");

                entity.Property(e => e.Time).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPhRefund>(entity =>
            {
                entity.HasKey(e => e.RefundId)
                    .HasName("PK_T_PhRefundOfBill");

                entity.ToTable("T_PhRefund");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.RefundDate).HasColumnType("datetime");

                entity.Property(e => e.RefundNo).HasMaxLength(20);

                entity.Property(e => e.RefundTime).HasColumnType("datetime");

                entity.Property(e => e.Remark).HasMaxLength(200);
            });

            modelBuilder.Entity<TPhSm>(entity =>
            {
                entity.HasKey(e => e.PhSmId);

                entity.ToTable("T_PhSM");

                entity.Property(e => e.CharityAmt).HasColumnType("money");

                entity.Property(e => e.IsAddedDate).HasColumnType("datetime");

                entity.Property(e => e.IsUpdatedDate).HasColumnType("datetime");

                entity.Property(e => e.MedColAmt).HasColumnType("money");

                entity.Property(e => e.MedNetSales).HasColumnType("money");

                entity.Property(e => e.PhColAmt).HasColumnType("money");

                entity.Property(e => e.PhNetSales).HasColumnType("money");

                entity.Property(e => e.PhSmDate).HasColumnType("datetime");

                entity.Property(e => e.PhSmTime).HasColumnType("datetime");

                entity.Property(e => e.RgAmt).HasColumnType("money");

                entity.Property(e => e.VajpayAmt).HasColumnType("money");
            });

            modelBuilder.Entity<TPhadvRefundDetail>(entity =>
            {
                entity.HasKey(e => e.AdvRefId);

                entity.ToTable("T_PHAdvRefundDetail");

                entity.Property(e => e.RefundDate).HasColumnType("datetime");

                entity.Property(e => e.RefundTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPhadvanceDetail>(entity =>
            {
                entity.HasKey(e => e.AdvanceDetailId);

                entity.ToTable("T_PHAdvanceDetail");

                entity.Property(e => e.AdvanceDetailId).HasColumnName("AdvanceDetailID");

                entity.Property(e => e.AdvanceAmount).HasColumnType("money");

                entity.Property(e => e.AdvanceNo).HasMaxLength(50);

                entity.Property(e => e.BalanceAmount).HasColumnType("money");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.Reason).HasMaxLength(200);

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.TransactionId).HasColumnName("TransactionID");

                entity.Property(e => e.UsedAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TPhadvanceHeader>(entity =>
            {
                entity.HasKey(e => e.AdvanceId);

                entity.ToTable("T_PHAdvanceHeader");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_Id");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");
            });

            modelBuilder.Entity<TPharPatientInformation>(entity =>
            {
                entity.HasKey(e => e.PatientId);

                entity.ToTable("T_PharPatientInformation");

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.DoctorName).HasMaxLength(500);

                entity.Property(e => e.PatientAddress).HasMaxLength(500);

                entity.Property(e => e.PatientName).HasMaxLength(500);

                entity.Property(e => e.UpdatedDatetime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPhoneAppointment>(entity =>
            {
                entity.HasKey(e => e.PhoneAppId);

                entity.ToTable("T_PhoneAppointment");

                entity.Property(e => e.Address).HasMaxLength(100);

                entity.Property(e => e.AppDate).HasColumnType("datetime");

                entity.Property(e => e.AppTime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EndTime).HasColumnType("datetime");

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.MiddleName).HasMaxLength(50);

                entity.Property(e => e.MobileNo)
                    .HasMaxLength(15)
                    .IsFixedLength();

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PhAppDate).HasColumnType("datetime");

                entity.Property(e => e.PhAppTime).HasColumnType("datetime");

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.SeqNo).HasMaxLength(50);

                entity.Property(e => e.StartTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPhysioAssessment>(entity =>
            {
                entity.HasKey(e => e.AssessmentId);

                entity.ToTable("T_PhysioAssessment");

                entity.HasIndex(e => e.AssessmentNo, "UQ_T_PhysioAssessment_AssessmentNo")
                    .IsUnique();

                entity.Property(e => e.AssessmentDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.AssessmentNo)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.AssessmentRemarks)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.AssessmentType)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ChiefComplaint)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.ClinicalFindings).IsUnicode(false);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.MedicalHistory)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PainDuration)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.PainLocation)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.RecommendedTreatment)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.HasOne(d => d.Physio)
                    .WithMany(p => p.TPhysioAssessments)
                    .HasForeignKey(d => d.PhysioId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_PhysioAssessment_PhysioRegistration");
            });

            modelBuilder.Entity<TPhysioRegistration>(entity =>
            {
                entity.HasKey(e => e.PhysioId)
                    .HasName("PK__T_Physio__092DFCAF35A44F31");

                entity.ToTable("T_PhysioRegistration");

                entity.HasIndex(e => e.PhysioNo, "UQ_T_PhysioRegistration_PhysioNo")
                    .IsUnique();

                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.PhysioNo)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.PhysioRegDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.PhysioRegTime)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.Priority)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('Normal')");

                entity.Property(e => e.RegistrationStatus)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('Active')");

                entity.Property(e => e.RegistrationType)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Remarks)
                    .HasMaxLength(500)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TPhysioTreatmentPlan>(entity =>
            {
                entity.HasKey(e => e.PlanId)
                    .HasName("PK__T_Physio__755C22B7188EC6AD");

                entity.ToTable("T_PhysioTreatmentPlan");

                entity.HasIndex(e => new { e.PhysioId, e.PlanStatus }, "IX_PhysioPlan_Physio_Status");

                entity.HasIndex(e => new { e.UnitId, e.PlanDate }, "IX_PhysioPlan_Unit_Date");

                entity.HasIndex(e => e.PlanNo, "UQ__T_Physio__755F8C063BC49EFE")
                    .IsUnique();

                entity.Property(e => e.BillingType)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('PerSession')");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.EndDate).HasColumnType("date");

                entity.Property(e => e.Frequency).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PlanDate)
                    .HasColumnType("date")
                    .HasDefaultValueSql("(CONVERT([date],getdate()))");

                entity.Property(e => e.PlanName).HasMaxLength(150);

                entity.Property(e => e.PlanNo)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.PlanStatus)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('Draft')");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.Property(e => e.StartDate).HasColumnType("date");

                entity.HasOne(d => d.Assessment)
                    .WithMany(p => p.TPhysioTreatmentPlans)
                    .HasForeignKey(d => d.AssessmentId)
                    .HasConstraintName("FK_PhysioPlan_Assessment");

                entity.HasOne(d => d.Physio)
                    .WithMany(p => p.TPhysioTreatmentPlans)
                    .HasForeignKey(d => d.PhysioId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PhysioPlan_Registration");
            });

            modelBuilder.Entity<TPhysioTreatmentPlanDetail>(entity =>
            {
                entity.HasKey(e => e.PlanDetailId)
                    .HasName("PK__T_Physio__B7E7452D64BEF7F8");

                entity.ToTable("T_PhysioTreatmentPlanDetails");

                entity.HasIndex(e => new { e.PlanId, e.IsActive }, "IX_PhysioPlanDetails_Plan");

                entity.Property(e => e.BodyPart).HasMaxLength(100);

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.Instructions).HasMaxLength(1000);

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SequenceNo).HasDefaultValueSql("((1))");

                entity.Property(e => e.Side).HasMaxLength(50);

                entity.HasOne(d => d.Plan)
                    .WithMany(p => p.TPhysioTreatmentPlanDetails)
                    .HasForeignKey(d => d.PlanId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PhysioPlanDetails_Plan");
            });

            modelBuilder.Entity<TPhysioTreatmentSession>(entity =>
            {
                entity.HasKey(e => e.SessionId)
                    .HasName("PK__T_Physio__C9F492901FA8B052");

                entity.ToTable("T_PhysioTreatmentSession");

                entity.HasIndex(e => new { e.PlanId, e.SessionDate }, "IX_PhysioSession_Plan_Date");

                entity.HasIndex(e => new { e.UnitId, e.SessionDate, e.SessionStatus }, "IX_PhysioSession_Unit_Date_Status");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.IsCancelledDateTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PatientFeedback).HasMaxLength(500);

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.Property(e => e.SessionStatus)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('Scheduled')");

                entity.HasOne(d => d.Physio)
                    .WithMany(p => p.TPhysioTreatmentSessions)
                    .HasForeignKey(d => d.PhysioId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PhysioSession_Registration");

                entity.HasOne(d => d.Plan)
                    .WithMany(p => p.TPhysioTreatmentSessions)
                    .HasForeignKey(d => d.PlanId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PhysioSession_Plan");
            });

            modelBuilder.Entity<TPhysioTreatmentSessionDetail>(entity =>
            {
                entity.HasKey(e => e.SessionDetailId)
                    .HasName("PK__T_Physio__C090CDC94561B7CD");

                entity.ToTable("T_PhysioTreatmentSessionDetails");

                entity.HasIndex(e => e.SessionId, "IX_PhysioSessionDetails_Session");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.TherapistRemarks).HasMaxLength(500);

                entity.HasOne(d => d.PlanDetail)
                    .WithMany(p => p.TPhysioTreatmentSessionDetails)
                    .HasForeignKey(d => d.PlanDetailId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PhysioSessionDetails_PlanDetails");

                entity.HasOne(d => d.Session)
                    .WithMany(p => p.TPhysioTreatmentSessionDetails)
                    .HasForeignKey(d => d.SessionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PhysioSessionDetails_Session");
            });

            modelBuilder.Entity<TPrdetail>(entity =>
            {
                entity.HasKey(e => e.PrdetId);

                entity.ToTable("T_PRDetails");

                entity.Property(e => e.PrdetId).HasColumnName("PRDetId");

                entity.Property(e => e.Prid).HasColumnName("PRId");

                entity.Property(e => e.PrrequestDetId).HasColumnName("PRRequestDetId");

                entity.Property(e => e.PrrequestHeaderId).HasColumnName("PRRequestHeaderId");

                entity.HasOne(d => d.Pr)
                    .WithMany(p => p.TPrdetails)
                    .HasForeignKey(d => d.Prid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_PRDetails_T_PRHeader");
            });

            modelBuilder.Entity<TPrePostOperativeNote>(entity =>
            {
                entity.HasKey(e => e.Otid);

                entity.ToTable("T_PrePostOperativeNotes");

                entity.Property(e => e.Otid).HasColumnName("OTId");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AnesthetishId).HasColumnName("AnesthetishID");

                entity.Property(e => e.AnesthetishId1).HasColumnName("AnesthetishID1");

                entity.Property(e => e.AnesthetishId2).HasColumnName("AnesthetishID2");

                entity.Property(e => e.AnesthetishType)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Assistant).HasMaxLength(500);

                entity.Property(e => e.ClosureTechnique).HasColumnType("text");

                entity.Property(e => e.DetSpecimenForLab).HasColumnType("text");

                entity.Property(e => e.ExtraProPerformed).HasColumnType("text");

                entity.Property(e => e.FromTime).HasColumnType("datetime");

                entity.Property(e => e.Incision).HasMaxLength(1000);

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.OperativeDiagnosis).HasColumnType("text");

                entity.Property(e => e.OperativeFindings).HasColumnType("text");

                entity.Property(e => e.OperativeProcedure).HasColumnType("text");

                entity.Property(e => e.Otdate)
                    .HasColumnType("datetime")
                    .HasColumnName("OTDate");

                entity.Property(e => e.Ottime)
                    .HasColumnType("datetime")
                    .HasColumnName("OTTime");

                entity.Property(e => e.PostOpertiveInstru).HasColumnType("text");

                entity.Property(e => e.SurgeonId).HasColumnName("SurgeonID");

                entity.Property(e => e.SurgeryName).HasMaxLength(300);

                entity.Property(e => e.SurgeryType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.ToTime).HasColumnType("datetime");

                entity.Property(e => e.TranDate).HasColumnType("datetime");

                entity.Property(e => e.TranTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPrescription>(entity =>
            {
                entity.HasKey(e => e.PrecriptionId);

                entity.ToTable("T_Prescription");

                entity.Property(e => e.Advice).HasMaxLength(500);

                entity.Property(e => e.Allergy).HasMaxLength(50);

                entity.Property(e => e.AllergyRemark)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.BloodGroup).HasMaxLength(50);

                entity.Property(e => e.Bmi)
                    .HasMaxLength(20)
                    .HasColumnName("BMI");

                entity.Property(e => e.Bp)
                    .HasMaxLength(10)
                    .HasColumnName("BP");

                entity.Property(e => e.Bsl)
                    .HasMaxLength(20)
                    .HasColumnName("BSL");

                entity.Property(e => e.ChiefComplaint).HasMaxLength(500);

                entity.Property(e => e.ClassId).HasColumnName("ClassID");

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Diagnosis).HasMaxLength(500);

                entity.Property(e => e.DrugAllergy)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Examination).HasMaxLength(500);

                entity.Property(e => e.ExternalReferDoctor).HasMaxLength(100);

                entity.Property(e => e.Height).HasMaxLength(10);

                entity.Property(e => e.Instruction).HasMaxLength(200);

                entity.Property(e => e.IsClosed).HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

                entity.Property(e => e.OpdIpdIp).HasColumnName("OPD_IPD_IP");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.PrescDoctorId).HasColumnName("prescDoctorId");

                entity.Property(e => e.Ptime)
                    .HasColumnType("datetime")
                    .HasColumnName("PTime");

                entity.Property(e => e.Pulse).HasMaxLength(10);

                entity.Property(e => e.Pweight)
                    .HasMaxLength(20)
                    .HasColumnName("PWeight");

                entity.Property(e => e.Remark).HasMaxLength(200);

                entity.Property(e => e.SpO2).HasMaxLength(20);

                entity.Property(e => e.Temp).HasMaxLength(10);
            });

            modelBuilder.Entity<TPrheader>(entity =>
            {
                entity.HasKey(e => e.Prid)
                    .HasName("PK_t_PRHeader");

                entity.ToTable("T_PRHeader");

                entity.Property(e => e.Prid).HasColumnName("PRId");

                entity.Property(e => e.Comments).HasMaxLength(500);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDateTime).HasColumnType("datetime");

                entity.Property(e => e.IsVerifyDateTime).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Prdate)
                    .HasColumnType("datetime")
                    .HasColumnName("PRDate");

                entity.Property(e => e.Prno)
                    .HasMaxLength(50)
                    .HasColumnName("PRNo");

                entity.Property(e => e.Prtime)
                    .HasColumnType("datetime")
                    .HasColumnName("PRTime");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<TProcessOtp>(entity =>
            {
                entity.HasKey(e => e.MsgId);

                entity.ToTable("T_ProcessOTP");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EmailId).HasMaxLength(255);

                entity.Property(e => e.Message).HasMaxLength(255);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Otpno)
                    .HasMaxLength(10)
                    .HasColumnName("OTPNo");
            });

            modelBuilder.Entity<TPurchaseDetail>(entity =>
            {
                entity.HasKey(e => e.PurDetId)
                    .HasName("PK_M_Purchase Detail");

                entity.ToTable("T_PurchaseDetail");

                entity.Property(e => e.Cgstamt)
                    .HasColumnType("money")
                    .HasColumnName("CGSTAmt");

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.DefRate).HasColumnType("money");

                entity.Property(e => e.Igstamt)
                    .HasColumnType("money")
                    .HasColumnName("IGSTAmt");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.IsClosed).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsGrnQty).HasDefaultValueSql("((0))");

                entity.Property(e => e.Mrp).HasColumnName("MRP");

                entity.Property(e => e.PobalQty)
                    .HasColumnName("POBalQty")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Sgstamt)
                    .HasColumnType("money")
                    .HasColumnName("SGSTAmt");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.Specification).HasMaxLength(200);

                entity.Property(e => e.Uomid).HasColumnName("UOMID");

                entity.Property(e => e.VendDiscAmt).HasColumnType("money");

                entity.HasOne(d => d.Purchase)
                    .WithMany(p => p.TPurchaseDetails)
                    .HasForeignKey(d => d.PurchaseId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_PurchaseDetail_T_PurchaseHeader");
            });

            modelBuilder.Entity<TPurchaseHeader>(entity =>
            {
                entity.HasKey(e => e.PurchaseId)
                    .HasName("PK_m_PurchaseOrder");

                entity.ToTable("T_PurchaseHeader");

                entity.Property(e => e.PurchaseId).HasColumnName("PurchaseID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("decimal(15, 4)");

                entity.Property(e => e.FreightCharges).HasColumnType("money");

                entity.Property(e => e.GrandTotal).HasColumnType("money");

                entity.Property(e => e.HandlingCharges).HasColumnType("money");

                entity.Property(e => e.InchVerifiedDateTime).HasColumnType("datetime");

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsInchVerified).HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Prefix).HasMaxLength(20);

                entity.Property(e => e.PurchaseDate).HasColumnType("datetime");

                entity.Property(e => e.PurchaseNo).HasMaxLength(20);

                entity.Property(e => e.PurchaseTime).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.Property(e => e.SupplierId).HasColumnName("SupplierID");

                entity.Property(e => e.TaxAmount).HasColumnType("decimal(10, 4)");

                entity.Property(e => e.TaxId).HasColumnName("TaxID");

                entity.Property(e => e.TotCgstamt)
                    .HasColumnType("money")
                    .HasColumnName("TotCGSTAmt");

                entity.Property(e => e.TotIgstamt)
                    .HasColumnType("money")
                    .HasColumnName("TotIGSTAmt");

                entity.Property(e => e.TotSgstamt)
                    .HasColumnType("money")
                    .HasColumnName("TotSGSTAmt");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.TransportChanges).HasColumnType("money");

                entity.Property(e => e.VerifiedDateTime).HasColumnType("datetime");

                entity.Property(e => e.Worrenty).HasMaxLength(50);
            });

            modelBuilder.Entity<TPurchaseRequisitionDetail>(entity =>
            {
                entity.HasKey(e => e.PurchaseRequisitionDetId);

                entity.ToTable("T_PurchaseRequisitionDetails");

                entity.HasOne(d => d.PurchaseRequisition)
                    .WithMany(p => p.TPurchaseRequisitionDetails)
                    .HasForeignKey(d => d.PurchaseRequisitionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_PurchaseRequisitionDetails_T_PurchaseRequisitionHeader");
            });

            modelBuilder.Entity<TPurchaseRequisitionHeader>(entity =>
            {
                entity.HasKey(e => e.PurchaseRequisitionId)
                    .HasName("PK_t_PurchaseRequisitionHeader");

                entity.ToTable("T_PurchaseRequisitionHeader");

                entity.Property(e => e.Comments).HasMaxLength(500);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.IsCancelledDateTime).HasColumnType("datetime");

                entity.Property(e => e.IsInchargeVerifyDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PurchaseRequisitionDate).HasColumnType("datetime");

                entity.Property(e => e.PurchaseRequisitionNo).HasMaxLength(50);

                entity.Property(e => e.PurchaseRequisitionTime).HasColumnType("datetime");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<TRadiologyReportHeader>(entity =>
            {
                entity.HasKey(e => e.RadReportId);

                entity.ToTable("T_RadiologyReportHeader");

                entity.Property(e => e.AdmVisitDoctorId).HasColumnName("AdmVisitDoctorID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DoctorName).HasMaxLength(255);

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsVerifyedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpdIpdId).HasColumnName("OPD_IPD_ID");

                entity.Property(e => e.OpdIpdType).HasColumnName("OPD_IPD_Type");

                entity.Property(e => e.Opipnumber)
                    .HasMaxLength(50)
                    .HasColumnName("OPIPNumber");

                entity.Property(e => e.OutSourceCreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.OutSourceLabName).HasMaxLength(255);

                entity.Property(e => e.OutSourceModifiedDateTime).HasColumnType("datetime");

                entity.Property(e => e.OutSourceReportCollectedDateTime).HasColumnType("datetime");

                entity.Property(e => e.OutSourceSampleSentDateTime).HasColumnType("datetime");

                entity.Property(e => e.PatientName).HasMaxLength(255);

                entity.Property(e => e.RadDate).HasColumnType("datetime");

                entity.Property(e => e.RadTestId).HasColumnName("RadTestID");

                entity.Property(e => e.RadTime).HasColumnType("datetime");

                entity.Property(e => e.RefDoctorId).HasColumnName("RefDoctorID");

                entity.Property(e => e.RegNo).HasMaxLength(50);

                entity.Property(e => e.ReportDate).HasColumnType("datetime");

                entity.Property(e => e.ReportTime).HasColumnType("datetime");

                entity.Property(e => e.ResultEntry).HasColumnType("text");

                entity.Property(e => e.SuggestionNotes).HasMaxLength(500);

                entity.Property(e => e.UnVerifyComment).HasMaxLength(255);

                entity.Property(e => e.UnVerifyDateTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TRefundDetail>(entity =>
            {
                entity.HasKey(e => e.RefundDetId);

                entity.ToTable("T_RefundDetails");

                entity.Property(e => e.DoctorAmount).HasColumnType("money");

                entity.Property(e => e.HospitalAmount).HasColumnType("money");

                entity.Property(e => e.RefundAmount).HasColumnType("money");

                entity.Property(e => e.RefundId).HasColumnName("RefundID");

                entity.Property(e => e.Remark).HasMaxLength(50);

                entity.Property(e => e.ServiceAmount).HasColumnType("money");

                entity.HasOne(d => d.Refund)
                    .WithMany(p => p.TRefundDetails)
                    .HasForeignKey(d => d.RefundId)
                    .HasConstraintName("constraint_name");
            });

            modelBuilder.Entity<TReportLog>(entity =>
            {
                entity.HasKey(e => e.LogId);

                entity.ToTable("T_ReportLog");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.LogDate).HasColumnType("datetime");

                entity.Property(e => e.LogTime).HasColumnType("datetime");

                entity.Property(e => e.LogTypeName).HasMaxLength(50);

                entity.Property(e => e.Opipid).HasColumnName("OPIPID");

                entity.Property(e => e.Opiptype).HasColumnName("OPIPType");
            });

            modelBuilder.Entity<TReturnFromDepartmentDetail>(entity =>
            {
                entity.HasKey(e => e.ReturnDetId);

                entity.ToTable("T_ReturnFromDepartmentDetail");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Remark).HasMaxLength(100);

                entity.Property(e => e.TotalLandedRate).HasColumnType("money");

                entity.Property(e => e.TotalMrpamount)
                    .HasColumnType("money")
                    .HasColumnName("TotalMRPAmount");

                entity.Property(e => e.TotalPurAmount).HasColumnType("money");

                entity.Property(e => e.UnitLandedRate).HasColumnType("money");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.UnitPurchaseRate).HasColumnType("money");
            });

            modelBuilder.Entity<TReturnFromDepartmentHeader>(entity =>
            {
                entity.HasKey(e => e.ReturnId);

                entity.ToTable("T_ReturnFromDepartmentHeader");

                entity.Property(e => e.LandedRateTotalAmount).HasColumnType("money");

                entity.Property(e => e.MrptotalAmount)
                    .HasColumnType("money")
                    .HasColumnName("MRPTotalAmount");

                entity.Property(e => e.PurchaseTotalAmount).HasColumnType("money");

                entity.Property(e => e.Remark).HasMaxLength(100);

                entity.Property(e => e.ReturnDate).HasColumnType("datetime");

                entity.Property(e => e.ReturnNo).HasMaxLength(50);

                entity.Property(e => e.ReturnTime).HasColumnType("datetime");

                entity.Property(e => e.TotalVatAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TSalesDetail>(entity =>
            {
                entity.HasKey(e => e.SalesDetId);

                entity.ToTable("T_SalesDetails");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstamt)
                    .HasColumnType("money")
                    .HasColumnName("CGSTAmt");

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.GrossAmount).HasColumnType("money");

                entity.Property(e => e.Igstamt)
                    .HasColumnType("money")
                    .HasColumnName("IGSTAmt");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.LandedPrice).HasColumnType("money");

                entity.Property(e => e.Mrp).HasColumnType("money");

                entity.Property(e => e.MrpTotal).HasColumnType("money");

                entity.Property(e => e.PurRateWf).HasColumnType("money");

                entity.Property(e => e.PurTotAmt).HasColumnType("money");

                entity.Property(e => e.ReturnQty).HasDefaultValueSql("((0))");

                entity.Property(e => e.Sgstamt)
                    .HasColumnType("money")
                    .HasColumnName("SGSTAmt");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.StkId).HasColumnName("StkID");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.TotalLandedAmount).HasColumnType("money");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatAmount).HasColumnType("money");

                entity.HasOne(d => d.Sales)
                    .WithMany(p => p.TSalesDetails)
                    .HasForeignKey(d => d.SalesId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_SalesDetails_T_SalesHeader");
            });

            modelBuilder.Entity<TSalesDraftDet>(entity =>
            {
                entity.HasKey(e => e.SalDetId);

                entity.ToTable("T_SalesDraftDet");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.DsalesId).HasColumnName("DSalesId");

                entity.Property(e => e.GrossAmount).HasColumnType("money");

                entity.Property(e => e.LandedPrice).HasColumnType("money");

                entity.Property(e => e.PurRateWf).HasColumnType("money");

                entity.Property(e => e.PurTotAmt).HasColumnType("money");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.TotalLandedAmount).HasColumnType("money");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TSalesDraftHeader>(entity =>
            {
                entity.HasKey(e => e.DsalesId);

                entity.ToTable("T_SalesDraftHeader");

                entity.Property(e => e.DsalesId).HasColumnName("DSalesId");

                entity.Property(e => e.BalanceAmount).HasColumnType("money");

                entity.Property(e => e.CashCounterId).HasColumnName("CashCounterID");

                entity.Property(e => e.ConcessionReasonId).HasColumnName("ConcessionReasonID");

                entity.Property(e => e.CreditReason).HasMaxLength(100);

                entity.Property(e => e.CreditReasonId).HasColumnName("CreditReasonID");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.DoctorName).HasMaxLength(200);

                entity.Property(e => e.ExtAddress)
                    .HasMaxLength(500)
                    .HasColumnName("extAddress");

                entity.Property(e => e.ExtMobileNo).HasMaxLength(20);

                entity.Property(e => e.ExternalPatientName).HasMaxLength(200);

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.SalesNo).HasMaxLength(50);

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");

                entity.Property(e => e.VatAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TSalesHeader>(entity =>
            {
                entity.HasKey(e => e.SalesId);

                entity.ToTable("T_SalesHeader");

                entity.Property(e => e.BalanceAmount).HasColumnType("money");

                entity.Property(e => e.CashCounterId).HasColumnName("CashCounterID");

                entity.Property(e => e.Cgstsgatamt)
                    .HasColumnType("money")
                    .HasColumnName("CGSTSGATAmt");

                entity.Property(e => e.Cgstsgatper).HasColumnName("CGSTSGATPer");

                entity.Property(e => e.ConcessionReasonId).HasColumnName("ConcessionReasonID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreditReason).HasMaxLength(100);

                entity.Property(e => e.CreditReasonId).HasColumnName("CreditReasonID");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.DiscperH).HasColumnName("Discper_H");

                entity.Property(e => e.DoctorName).HasMaxLength(200);

                entity.Property(e => e.ExtAddress).HasMaxLength(200);

                entity.Property(e => e.ExtMobileNo).HasMaxLength(11);

                entity.Property(e => e.ExtRegNo).HasDefaultValueSql("((0))");

                entity.Property(e => e.ExternalPatientName).HasMaxLength(200);

                entity.Property(e => e.Igstamt)
                    .HasColumnType("money")
                    .HasColumnName("IGSTAmt");

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.Isgtper).HasColumnName("ISGTPer");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.NetPayAmt).HasColumnType("money");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PatientName).HasMaxLength(500);

                entity.Property(e => e.RefundAmt)
                    .HasColumnType("money")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RegNo).HasMaxLength(50);

                entity.Property(e => e.RoundOff).HasColumnType("money");

                entity.Property(e => e.SalesHeadName).HasMaxLength(100);

                entity.Property(e => e.SalesNo).HasMaxLength(50);

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");

                entity.Property(e => e.VatAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TSalesInPatientReturnDetail>(entity =>
            {
                entity.HasKey(e => e.SalesReturnDetId);

                entity.ToTable("T_SalesInPatientReturnDetails");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstamt)
                    .HasColumnType("money")
                    .HasColumnName("CGSTAmt");

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.GrossAmount).HasColumnType("money");

                entity.Property(e => e.Igstamt)
                    .HasColumnType("money")
                    .HasColumnName("IGSTAmt");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.LandedPrice).HasColumnType("money");

                entity.Property(e => e.Mrp)
                    .HasColumnType("money")
                    .HasColumnName("MRP");

                entity.Property(e => e.Mrptotal)
                    .HasColumnType("money")
                    .HasColumnName("MRPTotal");

                entity.Property(e => e.PurRate).HasColumnType("money");

                entity.Property(e => e.PurTot).HasColumnType("money");

                entity.Property(e => e.SalesDetId).HasColumnName("SalesDetID");

                entity.Property(e => e.SalesId).HasColumnName("SalesID");

                entity.Property(e => e.Sgstamt)
                    .HasColumnType("money")
                    .HasColumnName("SGSTAmt");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.StkId).HasColumnName("StkID");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.TotalLandedAmount).HasColumnType("money");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatAmount).HasColumnType("money");

                entity.HasOne(d => d.SalesReturn)
                    .WithMany(p => p.TSalesInPatientReturnDetails)
                    .HasForeignKey(d => d.SalesReturnId)
                    .HasConstraintName("FK_T_SalesInPatientReturnDetails_T_SalesReturnHeader");
            });

            modelBuilder.Entity<TSalesInPatientReturnHeader>(entity =>
            {
                entity.HasKey(e => e.SalesReturnId);

                entity.ToTable("T_SalesInPatientReturnHeader");

                entity.Property(e => e.Address).HasMaxLength(255);

                entity.Property(e => e.BalanceAmount).HasColumnType("money");

                entity.Property(e => e.CashCounterId).HasColumnName("CashCounterID");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.DoctorName).HasMaxLength(255);

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.Narration).HasMaxLength(500);

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.NetPayAmt).HasColumnType("money");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PatientName).HasMaxLength(255);

                entity.Property(e => e.SalesId).HasColumnName("SalesID");

                entity.Property(e => e.SalesReturnNo).HasMaxLength(50);

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");

                entity.Property(e => e.VatAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TSalesInpatientDetail>(entity =>
            {
                entity.HasKey(e => e.SalesDetId)
                    .HasName("PK_T_Sales_InpatientDetails");

                entity.ToTable("T_SalesInpatientDetails");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstamt)
                    .HasColumnType("money")
                    .HasColumnName("CGSTAmt");

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.GrossAmount).HasColumnType("money");

                entity.Property(e => e.Igstamt)
                    .HasColumnType("money")
                    .HasColumnName("IGSTAmt");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.LandedPrice).HasColumnType("money");

                entity.Property(e => e.Mrp).HasColumnType("money");

                entity.Property(e => e.MrpTotal).HasColumnType("money");

                entity.Property(e => e.PurRateWf).HasColumnType("money");

                entity.Property(e => e.PurTotAmt).HasColumnType("money");

                entity.Property(e => e.ReturnQty).HasDefaultValueSql("((0))");

                entity.Property(e => e.Sgstamt)
                    .HasColumnType("money")
                    .HasColumnName("SGSTAmt");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.StkId).HasColumnName("StkID");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.TotalLandedAmount).HasColumnType("money");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatAmount).HasColumnType("money");

                entity.HasOne(d => d.Sales)
                    .WithMany(p => p.TSalesInpatientDetails)
                    .HasForeignKey(d => d.SalesId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_SalesInpatientDetails_T_SalesInpatientHeader");
            });

            modelBuilder.Entity<TSalesInpatientHeader>(entity =>
            {
                entity.HasKey(e => e.SalesId);

                entity.ToTable("T_SalesInpatientHeader");

                entity.Property(e => e.BalanceAmount).HasColumnType("money");

                entity.Property(e => e.CashCounterId).HasColumnName("CashCounterID");

                entity.Property(e => e.Cgstsgatamt)
                    .HasColumnType("money")
                    .HasColumnName("CGSTSGATAmt");

                entity.Property(e => e.Cgstsgatper).HasColumnName("CGSTSGATPer");

                entity.Property(e => e.ConcessionReasonId).HasColumnName("ConcessionReasonID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreditReason).HasMaxLength(100);

                entity.Property(e => e.CreditReasonId).HasColumnName("CreditReasonID");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.DiscperH).HasColumnName("Discper_H");

                entity.Property(e => e.DoctorName).HasMaxLength(200);

                entity.Property(e => e.ExtAddress).HasMaxLength(200);

                entity.Property(e => e.ExtMobileNo).HasMaxLength(11);

                entity.Property(e => e.ExtRegNo).HasDefaultValueSql("((0))");

                entity.Property(e => e.ExternalPatientName).HasMaxLength(200);

                entity.Property(e => e.Igstamt)
                    .HasColumnType("money")
                    .HasColumnName("IGSTAmt");

                entity.Property(e => e.IsCancelled).HasDefaultValueSql("((0))");

                entity.Property(e => e.Isgtper).HasColumnName("ISGTPer");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.NetPayAmt).HasColumnType("money");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PatientName).HasMaxLength(500);

                entity.Property(e => e.RefundAmt)
                    .HasColumnType("money")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RegNo).HasMaxLength(50);

                entity.Property(e => e.RoundOff).HasColumnType("money");

                entity.Property(e => e.SalesHeadName).HasMaxLength(100);

                entity.Property(e => e.SalesNo).HasMaxLength(50);

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");

                entity.Property(e => e.VatAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TSalesReturnDetail>(entity =>
            {
                entity.HasKey(e => e.SalesReturnDetId);

                entity.ToTable("T_SalesReturnDetails");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstamt)
                    .HasColumnType("money")
                    .HasColumnName("CGSTAmt");

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.GrossAmount).HasColumnType("money");

                entity.Property(e => e.Igstamt)
                    .HasColumnType("money")
                    .HasColumnName("IGSTAmt");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.LandedPrice).HasColumnType("money");

                entity.Property(e => e.Mrp)
                    .HasColumnType("money")
                    .HasColumnName("MRP");

                entity.Property(e => e.Mrptotal)
                    .HasColumnType("money")
                    .HasColumnName("MRPTotal");

                entity.Property(e => e.PurRate).HasColumnType("money");

                entity.Property(e => e.PurTot).HasColumnType("money");

                entity.Property(e => e.SalesDetId).HasColumnName("SalesDetID");

                entity.Property(e => e.SalesId).HasColumnName("SalesID");

                entity.Property(e => e.Sgstamt)
                    .HasColumnType("money")
                    .HasColumnName("SGSTAmt");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.StkId).HasColumnName("StkID");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.TotalLandedAmount).HasColumnType("money");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatAmount).HasColumnType("money");

                entity.HasOne(d => d.SalesReturn)
                    .WithMany(p => p.TSalesReturnDetails)
                    .HasForeignKey(d => d.SalesReturnId)
                    .HasConstraintName("FK_T_SalesReturnDetails_T_SalesReturnHeader");
            });

            modelBuilder.Entity<TSalesReturnHeader>(entity =>
            {
                entity.HasKey(e => e.SalesReturnId);

                entity.ToTable("T_SalesReturnHeader");

                entity.Property(e => e.Address).HasMaxLength(255);

                entity.Property(e => e.BalanceAmount).HasColumnType("money");

                entity.Property(e => e.CashCounterId).HasColumnName("CashCounterID");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.DoctorName).HasMaxLength(255);

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.Narration).HasMaxLength(500);

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.NetPayAmt).HasColumnType("money");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.OpIpType).HasColumnName("OP_IP_Type");

                entity.Property(e => e.PaidAmount).HasColumnType("money");

                entity.Property(e => e.PatientName).HasMaxLength(255);

                entity.Property(e => e.SalesId).HasColumnName("SalesID");

                entity.Property(e => e.SalesReturnNo).HasMaxLength(50);

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");

                entity.Property(e => e.VatAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TSmsOutgoing>(entity =>
            {
                entity.HasKey(e => e.SmsoutGoingId);

                entity.ToTable("T_SMS_Outgoing");

                entity.Property(e => e.SmsoutGoingId).HasColumnName("SMSOutGoingID");

                entity.Property(e => e.LastResponse).HasMaxLength(200);

                entity.Property(e => e.LastTry).HasColumnType("datetime");

                entity.Property(e => e.MobileNumber).HasMaxLength(50);

                entity.Property(e => e.Smsdate)
                    .HasColumnType("datetime")
                    .HasColumnName("SMSDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Smsflag)
                    .HasMaxLength(20)
                    .HasColumnName("SMSFlag");

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(500)
                    .HasColumnName("SMSString");

                entity.Property(e => e.Smstype)
                    .HasMaxLength(100)
                    .HasColumnName("SMSType");

                entity.Property(e => e.Smsurl)
                    .HasMaxLength(1000)
                    .HasColumnName("SMSurl");
            });

            modelBuilder.Entity<TStockAdjustment>(entity =>
            {
                entity.HasKey(e => e.StockAdgId);

                entity.ToTable("T_StockAdjustment");

                entity.Property(e => e.AdDdQty).HasColumnName("Ad_DD_Qty");

                entity.Property(e => e.AdDdType).HasColumnName("Ad_DD_Type");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");
            });

            modelBuilder.Entity<TStockLedger>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_StockLedger");

                entity.HasIndex(e => new { e.StockId, e.StoreId, e.ItemId, e.BatchNo }, "idx_Covering_idx");

                entity.HasIndex(e => e.LedgerDate, "idx_LedgerDate")
                    .IsClustered();

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.IstkId).HasColumnName("IStkId");

                entity.Property(e => e.LandedRate).HasColumnType("money");

                entity.Property(e => e.LedgerDate).HasColumnType("datetime");

                entity.Property(e => e.PurUnitRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRateWf)
                    .HasColumnType("money")
                    .HasColumnName("PurUnitRateWF");

                entity.Property(e => e.PurchaseRate).HasColumnType("money");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatPercentage).HasColumnType("money");
            });

            modelBuilder.Entity<TStockUpdate>(entity =>
            {
                entity.HasKey(e => e.StockId);

                entity.ToTable("T_StockUpdate");
            });

            modelBuilder.Entity<TSupPayDet>(entity =>
            {
                entity.HasKey(e => e.SupTranId);

                entity.ToTable("T_SupPayDet");

                entity.HasOne(d => d.SupPay)
                    .WithMany(p => p.TSupPayDets)
                    .HasForeignKey(d => d.SupPayId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_T_SupPayDet_T_GRNSupPayment");
            });

            modelBuilder.Entity<TTokenNoDoctorWiseMannual>(entity =>
            {
                entity.HasKey(e => e.TokenId);

                entity.ToTable("T_TokenNoDoctorWise_Mannual");

                entity.Property(e => e.VisitDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TTokenNumberGroupWise>(entity =>
            {
                entity.HasKey(e => e.TokenId);

                entity.ToTable("T_TokenNumberGroupWise");

                entity.Property(e => e.BillDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TTokenNumberWithDepartmentWise>(entity =>
            {
                entity.HasKey(e => e.TokenId);

                entity.ToTable("T_TokenNumberWithDepartmentWise");

                entity.Property(e => e.VisitDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TTokenNumberWithDoctorWise>(entity =>
            {
                entity.HasKey(e => e.TokenId);

                entity.ToTable("T_TokenNumberWithDoctorWise");

                entity.Property(e => e.VisitDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TVaccineInformation>(entity =>
            {
                entity.HasKey(e => e.VaccineId);

                entity.ToTable("T_VaccineInformation");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.BrandName).HasMaxLength(255);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DiluentVolume).HasMaxLength(20);

                entity.Property(e => e.DiseaseIndication).HasMaxLength(255);

                entity.Property(e => e.Dose).HasMaxLength(10);

                entity.Property(e => e.ExpiryDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(255);

                entity.Property(e => e.ShelfLife).HasMaxLength(50);

                entity.Property(e => e.StorageTemperature).HasMaxLength(255);

                entity.Property(e => e.VaccineCode).HasMaxLength(20);

                entity.Property(e => e.VaccineName).HasMaxLength(255);

                entity.Property(e => e.VaccineType).HasMaxLength(50);

                entity.Property(e => e.VialSize).HasMaxLength(20);

                entity.Property(e => e.VialType).HasMaxLength(20);
            });

            modelBuilder.Entity<TWhatsAppSmsOutgoing>(entity =>
            {
                entity.HasKey(e => e.SmsoutGoingId);

                entity.ToTable("T_WhatsAppSMS_Outgoing");

                entity.Property(e => e.SmsoutGoingId).HasColumnName("SMSOutGoingID");

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.FilePath).HasMaxLength(500);

                entity.Property(e => e.LastTry).HasColumnType("datetime");

                entity.Property(e => e.MobileNumber).HasMaxLength(50);

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

                entity.Property(e => e.Smsdate)
                    .HasColumnType("datetime")
                    .HasColumnName("SMSDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Smsflag)
                    .HasMaxLength(20)
                    .HasColumnName("SMSFlag");

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(500)
                    .HasColumnName("SMSString");

                entity.Property(e => e.Smstype)
                    .HasMaxLength(100)
                    .HasColumnName("SMSType");

                entity.Property(e => e.Smsurl)
                    .HasMaxLength(1000)
                    .HasColumnName("SMSurl");

                entity.Property(e => e.TemplateId).HasMaxLength(255);
            });

            modelBuilder.Entity<TWhatsAppSmsOutgoingOct2026>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("T_WhatsAppSMS_Outgoing_Oct2026");

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.FilePath).HasMaxLength(500);

                entity.Property(e => e.LastTry).HasColumnType("datetime");

                entity.Property(e => e.MobileNumber).HasMaxLength(50);

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

                entity.Property(e => e.Smsdate)
                    .HasColumnType("datetime")
                    .HasColumnName("SMSDate");

                entity.Property(e => e.Smsflag)
                    .HasMaxLength(20)
                    .HasColumnName("SMSFlag");

                entity.Property(e => e.SmsoutGoingId)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("SMSOutGoingID");

                entity.Property(e => e.Smsstring)
                    .HasMaxLength(500)
                    .HasColumnName("SMSString");

                entity.Property(e => e.Smstype)
                    .HasMaxLength(100)
                    .HasColumnName("SMSType");

                entity.Property(e => e.Smsurl)
                    .HasMaxLength(1000)
                    .HasColumnName("SMSurl");
            });

            modelBuilder.Entity<TWorkOrderDetail>(entity =>
            {
                entity.HasKey(e => e.WodetId)
                    .HasName("PK_TWODet");

                entity.ToTable("T_WorkOrderDetail");

                entity.Property(e => e.WodetId).HasColumnName("WODetId");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.DiscPer).HasColumnType("money");

                entity.Property(e => e.ItemName).HasMaxLength(200);

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.Rate).HasColumnType("money");

                entity.Property(e => e.Remark).HasMaxLength(200);

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.Vatamount)
                    .HasColumnType("money")
                    .HasColumnName("VATAmount");

                entity.Property(e => e.Vatper)
                    .HasColumnType("money")
                    .HasColumnName("VATPer");

                entity.Property(e => e.Woid).HasColumnName("WOId");
            });

            modelBuilder.Entity<TWorkOrderHeader>(entity =>
            {
                entity.HasKey(e => e.Woid);

                entity.ToTable("T_WorkOrderHeader");

                entity.Property(e => e.Woid).HasColumnName("WOId");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DiscAmount).HasColumnType("money");

                entity.Property(e => e.IsCancelDate).HasColumnType("datetime");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.Remark).HasMaxLength(250);

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.TotalAmount).HasColumnType("money");

                entity.Property(e => e.VatAmount).HasColumnType("money");

                entity.Property(e => e.Wono)
                    .HasMaxLength(50)
                    .HasColumnName("WONo");
            });

            modelBuilder.Entity<TabhaPatientEncounterCareContextDetail>(entity =>
            {
                entity.HasKey(e => e.Peccid)
                    .HasName("PK__TAbhaPat__4CAAEB63636173E5");

                entity.ToTable("TAbhaPatientEncounterCareContextDetails");

                entity.Property(e => e.Peccid).HasColumnName("PECCID");

                entity.Property(e => e.AbhaAddress)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.AbhaNumber)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.CcErrMessage)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("CC_ErrMessage");

                entity.Property(e => e.CcHipId)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CC_HipId");

                entity.Property(e => e.CcMessage)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("CC_Message");

                entity.Property(e => e.CcWorkflowId)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CC_WorkflowId");

                entity.Property(e => e.PeCareContext)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PE_CareContext");

                entity.Property(e => e.PeErrMessage)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("PE_ErrMessage");

                entity.Property(e => e.PeHipId)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PE_HipId");

                entity.Property(e => e.PeMessage)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("PE_Message");

                entity.Property(e => e.PePatientReferenceNumber)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PE_PatientReferenceNumber");
            });

            modelBuilder.Entity<TableSubhash>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("table subhash");

                entity.Property(e => e.CashCounterId).HasColumnName("CashCounterID");

                entity.Property(e => e.CashPayAmount).HasColumnType("money");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");

                entity.Property(e => e.PayTmamount)
                    .HasColumnType("money")
                    .HasColumnName("PayTMAmount");

                entity.Property(e => e.SalesNo).HasMaxLength(50);

                entity.Property(e => e.TotalAmount).HasColumnType("money");
            });

            modelBuilder.Entity<TariffMaster>(entity =>
            {
                entity.HasKey(e => e.TariffId);

                entity.ToTable("TariffMaster");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TariffName).HasMaxLength(100);
            });

            modelBuilder.Entity<TempPathReportId>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("Temp_PathReportId");
            });

            modelBuilder.Entity<TempPkCurrStkIssueToDept>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TempPK_CurrStk_IssueToDept");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.IssueDate).HasColumnType("datetime");

                entity.Property(e => e.UnitPurRate).HasColumnType("money");
            });

            modelBuilder.Entity<TempPkCurrStkNewBatchNo>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TempPK_CurrStk_NewBatchNo");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.IstkId).HasColumnName("IStkId");

                entity.Property(e => e.LandedRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRateWf)
                    .HasColumnType("money")
                    .HasColumnName("PurUnitRateWF");

                entity.Property(e => e.PurchaseRate).HasColumnType("money");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.StockId).ValueGeneratedOnAdd();

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatPercentage).HasColumnType("money");
            });

            modelBuilder.Entity<TempPkCurrStkNewRecord>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TempPK_CurrStk_NewRecords");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Cgstper).HasColumnName("CGSTPer");

                entity.Property(e => e.Igstper).HasColumnName("IGSTPer");

                entity.Property(e => e.IstkId).HasColumnName("IStkId");

                entity.Property(e => e.LandedRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRate).HasColumnType("money");

                entity.Property(e => e.PurUnitRateWf)
                    .HasColumnType("money")
                    .HasColumnName("PurUnitRateWF");

                entity.Property(e => e.PurchaseRate).HasColumnType("money");

                entity.Property(e => e.Sgstper).HasColumnName("SGSTPer");

                entity.Property(e => e.StockId).ValueGeneratedOnAdd();

                entity.Property(e => e.UnitMrp)
                    .HasColumnType("money")
                    .HasColumnName("UnitMRP");

                entity.Property(e => e.VatPercentage).HasColumnType("money");
            });

            modelBuilder.Entity<TempPkCurrStkReceivedQty>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TempPK_CurrStk_ReceivedQty");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.IssueDate).HasColumnType("datetime");

                entity.Property(e => e.UnitPurRate).HasColumnType("money");
            });

            modelBuilder.Entity<TempPkCurrStkSale>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TempPK_CurrStk_Sales");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.StkId).HasColumnName("StkID");
            });

            modelBuilder.Entity<TempPkCurrStkSales1>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TempPK_CurrStk_Sales_1");

                entity.Property(e => e.BatchExpDate).HasColumnType("datetime");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.PurRateWf).HasColumnType("money");

                entity.Property(e => e.StkId).HasColumnName("StkID");
            });

            modelBuilder.Entity<TempSalesId>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("Temp_SalesId");
            });

            modelBuilder.Entity<TempStrId>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("Temp_StrId");
            });

            modelBuilder.Entity<TempSulpId>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("Temp_SulpId");
            });

            modelBuilder.Entity<TemppkCurrstkNegativeBalQty>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("temppk_currstk_NegativeBalQty");
            });

            modelBuilder.Entity<TgHtlTmp>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("Tg_Htl_Tmp");

                entity.Property(e => e.TempKeys).HasMaxLength(1000);

                entity.Property(e => e.TempName).HasMaxLength(100);
            });

            modelBuilder.Entity<Tpr>(entity =>
            {
                entity.ToTable("TPR");

                entity.Property(e => e.Tprid).HasColumnName("TPRId");

                entity.Property(e => e.Avpu).HasColumnName("AVPU");

                entity.Property(e => e.Bp)
                    .HasMaxLength(10)
                    .HasColumnName("BP")
                    .IsFixedLength();

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Height)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.IsSynchronised).HasDefaultValueSql("((0))");

                entity.Property(e => e.Pulse)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Respiration)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Temperature)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.Property(e => e.Weight)
                    .HasMaxLength(10)
                    .IsFixedLength();
            });

            modelBuilder.Entity<UserChatMailSystem>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("UserChatMAil_System");

                entity.Property(e => e.LoopId).HasColumnName("loop_id");

                entity.Property(e => e.Mgs)
                    .HasMaxLength(50)
                    .HasColumnName("mgs");

                entity.Property(e => e.UserReceive)
                    .HasMaxLength(50)
                    .HasColumnName("user_receive");

                entity.Property(e => e.UserSend)
                    .HasMaxLength(50)
                    .HasColumnName("user_send");

                entity.Property(e => e.Xdate)
                    .HasColumnType("datetime")
                    .HasColumnName("xdate");

                entity.Property(e => e.Xdefine)
                    .HasMaxLength(50)
                    .HasColumnName("xdefine");

                entity.Property(e => e.Xtime)
                    .HasColumnType("datetime")
                    .HasColumnName("xtime");
            });

            modelBuilder.Entity<UserMailSystemBlog>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("UserMAilSystem_blog");

                entity.Property(e => e.Whatmind)
                    .HasMaxLength(50)
                    .HasColumnName("whatmind");

                entity.Property(e => e.Xdate)
                    .HasColumnType("datetime")
                    .HasColumnName("xdate");

                entity.Property(e => e.Xdefine)
                    .HasMaxLength(50)
                    .HasColumnName("xdefine");

                entity.Property(e => e.Xtime)
                    .HasColumnType("datetime")
                    .HasColumnName("xtime");

                entity.Property(e => e.Xuser)
                    .HasMaxLength(50)
                    .HasColumnName("xuser");
            });

            modelBuilder.Entity<VAdmissionMsg>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("v_AdmissionMsg");

                entity.Property(e => e.AdmissionId).HasColumnName("AdmissionID");

                entity.Property(e => e.AgeYear).HasMaxLength(10);

                entity.Property(e => e.BedNo).HasMaxLength(100);

                entity.Property(e => e.Doa)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("DOA");

                entity.Property(e => e.DoctorMobileNo).HasMaxLength(20);

                entity.Property(e => e.DoctorName).HasMaxLength(202);

                entity.Property(e => e.Dot)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("DOT");

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.RefDoctorMobileNo).HasMaxLength(20);

                entity.Property(e => e.RefDoctorName).HasMaxLength(202);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.WardName).HasMaxLength(100);
            });

            modelBuilder.Entity<VCheckingBalQty>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("v_CheckingBalQty");

                entity.Property(e => e.StockId).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<VInpatientSalesAmount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_INPATIENT_SALES_AMOUNT");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");
            });

            modelBuilder.Entity<VInpatientSalesreturnAmount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_INPATIENT_SALESRETURN_AMOUNT");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");
            });

            modelBuilder.Entity<VPaymentBillwisesumAmount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_PAYMENT_BILLWISESUM_AMOUNT");

                entity.Property(e => e.AdvUsedPay).HasColumnType("money");

                entity.Property(e => e.CardPay).HasColumnType("money");

                entity.Property(e => e.CashPay).HasColumnType("money");

                entity.Property(e => e.ChequePay).HasColumnType("money");

                entity.Property(e => e.Neftpay)
                    .HasColumnType("money")
                    .HasColumnName("NEFTPay");

                entity.Property(e => e.PayTmpay)
                    .HasColumnType("money")
                    .HasColumnName("PayTMPay");

                entity.Property(e => e.Tdsamount).HasColumnName("TDSAmount");
            });

            modelBuilder.Entity<VTPayment>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_T_PAYMENT");

                entity.Property(e => e.CardAmount).HasColumnType("money");

                entity.Property(e => e.CashAmount).HasColumnType("money");

                entity.Property(e => e.ChequeAmount).HasColumnType("money");

                entity.Property(e => e.IsSelfOrcompany).HasColumnName("IsSelfORCompany");

                entity.Property(e => e.OnlineAmount).HasColumnType("money");

                entity.Property(e => e.Opdipdtype).HasColumnName("OPDIPDType");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentId).ValueGeneratedOnAdd();

                entity.Property(e => e.PaymentTime).HasColumnType("datetime");

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);

                entity.Property(e => e.TranMode).HasMaxLength(55);

                entity.Property(e => e.TransactionLabel).HasMaxLength(55);

                entity.Property(e => e.UpitranNo)
                    .HasMaxLength(50)
                    .HasColumnName("UPITranNo");
            });

            modelBuilder.Entity<VTPaymentBillwisesumAmount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_T_PAYMENT_BILLWISESUM_AMOUNT");

                entity.Property(e => e.CardAmount).HasColumnType("money");

                entity.Property(e => e.CashAmount).HasColumnType("money");

                entity.Property(e => e.ChequeAmount).HasColumnType("money");

                entity.Property(e => e.OnlineAmount).HasColumnType("money");

                entity.Property(e => e.UpitranNo)
                    .HasMaxLength(50)
                    .HasColumnName("UPITranNo");
            });

            modelBuilder.Entity<VTPaymentDoctorAmount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_T_PAYMENT_DOCTOR_AMOUNT");

                entity.Property(e => e.CardAmount).HasColumnType("money");

                entity.Property(e => e.CashAmount).HasColumnType("money");

                entity.Property(e => e.ChequeAmount).HasColumnType("money");

                entity.Property(e => e.OnlineAmount).HasColumnType("money");

                entity.Property(e => e.UpitranNo)
                    .HasMaxLength(50)
                    .HasColumnName("UPITranNo");
            });

            modelBuilder.Entity<VVisitMsg>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("v_VisitMsg");

                entity.Property(e => e.AgeYear).HasMaxLength(10);

                entity.Property(e => e.Doa)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("DOA");

                entity.Property(e => e.DoctorMobileNo).HasMaxLength(20);

                entity.Property(e => e.DoctorName).HasMaxLength(202);

                entity.Property(e => e.Dot)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("DOT");

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.PatientName).HasMaxLength(302);

                entity.Property(e => e.RefDoctorMobileNo).HasMaxLength(20);

                entity.Property(e => e.RefDoctorName).HasMaxLength(202);

                entity.Property(e => e.RegNo).HasMaxLength(20);
            });

            modelBuilder.Entity<View1>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("View_1");

                entity.Property(e => e.Address).HasMaxLength(200);

                entity.Property(e => e.Age).HasMaxLength(10);

                entity.Property(e => e.City).HasMaxLength(100);

                entity.Property(e => e.DateofBirth).HasColumnType("datetime");

                entity.Property(e => e.Expr1).HasMaxLength(100);

                entity.Property(e => e.Expr2).HasMaxLength(50);

                entity.Property(e => e.Expr3).HasMaxLength(50);

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.PhoneNo).HasMaxLength(20);

                entity.Property(e => e.PinNo).HasMaxLength(10);

                entity.Property(e => e.PrefixName).HasMaxLength(100);

                entity.Property(e => e.VisitDate).HasColumnType("datetime");

                entity.Property(e => e.VisitTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<ViewDoctorshare>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("View_doctorshare");

                entity.Property(e => e.Doctorname).HasMaxLength(163);

                entity.Property(e => e.ServiceShortDesc).HasMaxLength(200);
            });

            modelBuilder.Entity<ViewTallyPharSalesReceiptNewOld>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("View_Tally_PharSalesReceiptNewOld");

                entity.Property(e => e.Amount).HasColumnType("money");

                entity.Property(e => e.CreditLedger)
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DebitLedger).HasMaxLength(403);

                entity.Property(e => e.ReceiptNo).HasMaxLength(50);
            });

            modelBuilder.Entity<VisitDetail>(entity =>
            {
                entity.HasKey(e => e.VisitId);

                entity.Property(e => e.AppPurposeId).HasDefaultValueSql("((0))");

                entity.Property(e => e.Bmi)
                    .HasMaxLength(20)
                    .HasColumnName("BMI");

                entity.Property(e => e.Bp)
                    .HasMaxLength(10)
                    .HasColumnName("BP");

                entity.Property(e => e.Bsl)
                    .HasMaxLength(20)
                    .HasColumnName("BSL");

                entity.Property(e => e.CheckInTime).HasColumnType("datetime");

                entity.Property(e => e.CheckOutTime).HasColumnType("datetime");

                entity.Property(e => e.Comments).HasMaxLength(500);

                entity.Property(e => e.CompRefNo).HasMaxLength(20);

                entity.Property(e => e.CompanyApprovedAmt).HasColumnType("money");

                entity.Property(e => e.ConEndTime).HasColumnType("datetime");

                entity.Property(e => e.ConStartTime).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FirstFollowupVisit).HasDefaultValueSql("((0))");

                entity.Property(e => e.FollowUpDepartmentId).HasColumnName("FollowUpDepartmentID");

                entity.Property(e => e.FollowUpDescription)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.FollowUpReason)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.FollowupDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(((1)/(1))/(1900))");

                entity.Property(e => e.GovtApprovedAmt).HasColumnType("money");

                entity.Property(e => e.GovtRefNo).HasMaxLength(20);

                entity.Property(e => e.Height).HasMaxLength(10);

                entity.Property(e => e.IsCancelledDate).HasColumnType("datetime");

                entity.Property(e => e.IsConvertRequestForIp).HasColumnName("IsConvertRequestForIP");

                entity.Property(e => e.IsMark).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsXray).HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Opdno)
                    .HasMaxLength(50)
                    .HasColumnName("OPDNo");

                entity.Property(e => e.PatientOldNew).HasDefaultValueSql("((0))");

                entity.Property(e => e.Pulse).HasMaxLength(10);

                entity.Property(e => e.Pweight)
                    .HasMaxLength(20)
                    .HasColumnName("PWeight");

                entity.Property(e => e.RegId).HasColumnName("RegID");

                entity.Property(e => e.SpO2).HasMaxLength(20);

                entity.Property(e => e.Temp).HasMaxLength(10);

                entity.Property(e => e.VisitDate).HasColumnType("datetime");

                entity.Property(e => e.VisitTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<VwDoctormaster>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_DOCTORMASTER");

                entity.Property(e => e.DoctorName).HasMaxLength(253);

                entity.Property(e => e.GenderName).HasMaxLength(100);
            });

            modelBuilder.Entity<VwInpatientSalesAmount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_INPATIENT_SALES_AMOUNT");

                entity.Property(e => e.NetAmount).HasColumnType("money");

                entity.Property(e => e.OpIpId).HasColumnName("OP_IP_ID");
            });

            modelBuilder.Entity<VwLabPatientRegistrationInfo>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_Lab_Patient_Registration_Info");

                entity.Property(e => e.Address).HasMaxLength(255);

                entity.Property(e => e.AgeDay).HasMaxLength(5);

                entity.Property(e => e.AgeMonth).HasMaxLength(5);

                entity.Property(e => e.AgeYear).HasMaxLength(5);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasMaxLength(10);

                entity.Property(e => e.DateofBirth).HasMaxLength(10);

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.LabRequestNo).HasMaxLength(50);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.MobileNo).HasMaxLength(11);

                entity.Property(e => e.ModifiedBy).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasMaxLength(10);

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.RegDate).HasMaxLength(10);

                entity.Property(e => e.RegTime).HasMaxLength(7);
            });

            modelBuilder.Entity<VwLabPatientRegistrationInfo1>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_LabPatient_Registration_Info");

                entity.Property(e => e.Address).HasMaxLength(255);

                entity.Property(e => e.AgeDay).HasMaxLength(5);

                entity.Property(e => e.AgeMonth).HasMaxLength(5);

                entity.Property(e => e.AgeYear).HasMaxLength(5);

                entity.Property(e => e.CompanyName).HasMaxLength(500);

                entity.Property(e => e.DateofBirth).HasMaxLength(10);

                entity.Property(e => e.DepartmentName).HasMaxLength(50);

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.HospitalName).HasMaxLength(100);

                entity.Property(e => e.LabRequestNo).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.MobileNo).HasMaxLength(11);

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.RegDate).HasMaxLength(10);

                entity.Property(e => e.RegNo).HasMaxLength(50);

                entity.Property(e => e.RegTime).HasMaxLength(7);
            });

            modelBuilder.Entity<VwLabPatientTLabPatientRegisteredmasterInfo>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_Lab_PATIENT_T_LabPatientRegisteredmaster_INFO");

                entity.Property(e => e.Address).HasMaxLength(255);

                entity.Property(e => e.AgeDay).HasMaxLength(5);

                entity.Property(e => e.AgeMonth).HasMaxLength(5);

                entity.Property(e => e.AgeYear).HasMaxLength(5);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasMaxLength(10);

                entity.Property(e => e.DateofBirth).HasMaxLength(10);

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.LabRequestNo).HasMaxLength(50);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.MobileNo).HasMaxLength(11);

                entity.Property(e => e.ModifiedBy).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasMaxLength(10);

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.RegDate).HasMaxLength(10);

                entity.Property(e => e.RegTime).HasMaxLength(7);
            });

            modelBuilder.Entity<VwPatientRegistrationInfo>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_PATIENT_REGISTRATION_INFO");

                entity.Property(e => e.AadharCardNo).HasMaxLength(25);

                entity.Property(e => e.Address).HasMaxLength(200);

                entity.Property(e => e.Age).HasMaxLength(10);

                entity.Property(e => e.AgeDay).HasMaxLength(10);

                entity.Property(e => e.AgeGender).HasMaxLength(138);

                entity.Property(e => e.AgeMonth).HasMaxLength(10);

                entity.Property(e => e.AgeYear).HasMaxLength(10);

                entity.Property(e => e.City).HasMaxLength(100);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasMaxLength(10);

                entity.Property(e => e.DateofBirth).HasMaxLength(10);

                entity.Property(e => e.EmailId)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.FirstName).HasMaxLength(100);

                entity.Property(e => e.GenderName).HasMaxLength(100);

                entity.Property(e => e.LastName).HasMaxLength(100);

                entity.Property(e => e.MiddleName).HasMaxLength(100);

                entity.Property(e => e.MobileNo).HasMaxLength(20);

                entity.Property(e => e.ModifiedBy).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasMaxLength(10);

                entity.Property(e => e.PatientName).HasMaxLength(403);

                entity.Property(e => e.PinNo).HasMaxLength(10);

                entity.Property(e => e.RegDate).HasMaxLength(10);

                entity.Property(e => e.RegNo).HasMaxLength(20);

                entity.Property(e => e.RegPrefix).HasMaxLength(20);

                entity.Property(e => e.RegTime).HasMaxLength(7);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
