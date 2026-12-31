using Asp.Versioning;
using HIMS.Core;
using HIMS.Api.Controllers;
using HIMS.API.Extensions;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualBasic;
using Microsoft.AspNetCore.Authorization;

namespace HIMS.API.Controllers.Common
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiControllerMessagetypes]
    [ApiVersion("1")]
    public class DropdownController : BaseController
    {
        private readonly IGenericService<MAreaMaster> _IAreaService;
        private readonly IGenericService<DbPrefixMaster> _IPrefixService;
        private readonly IGenericService<DbGenderMaster> _IGenderService;
        private readonly IGenericService<MRelationshipMaster> _IRelationshipMaster;
        private readonly IGenericService<MMaritalStatusMaster> _IMaritalStatusMaster;
        private readonly IGenericService<MReligionMaster> _IMreligionMaster;
        private readonly IGenericService<PatientTypeMaster> _IPatientTypeMaster;
        private readonly IGenericService<TariffMaster> _TariffMaster;
        private readonly IGenericService<MDepartmentMaster> _IMDepartmentMaster;
        private readonly IGenericService<DoctorMaster> _IMDoctorMaster;
        private readonly IGenericService<DbPurposeMaster> _IMDoPurposeMaster;

        private readonly IGenericService<MCityMaster> _IMCityService;
        private readonly IGenericService<MStateMaster> _IMStateService;
        private readonly IGenericService<MCountryMaster> _IMCountryService;
        private readonly IGenericService<ClassMaster> _IMClassService;
        private readonly IGenericService<CompanyMaster> _IMCompanysService;
        private readonly IGenericService<MSubTpacompanyMaster> _IMSubCompanysService;
        private readonly IGenericService<Bedmaster> _IMBedService;
        private readonly IGenericService<RoomMaster> _IMRoomService;
        private readonly IGenericService<MRelationshipMaster> _IMRelationshipService;
        private readonly IGenericService<ServiceMaster> _IMServiceService;
        private readonly IGenericService<MItemMaster> _IMItemService;
        private readonly IGenericService<HospitalMaster> _IMHospitalService;
        private readonly IGenericService<DischargeTypeMaster> _IMDischargetypelService;
        private readonly IGenericService<MModeOfPayment> _IMModeofpaymentService;
        private readonly IGenericService<MBankMaster> _IMbankService;
        private readonly IGenericService<MStoreMaster> _IMStoreService;
        private readonly IGenericService<MTermsOfPaymentMaster> _IMTermofpaymentService;
        private readonly IGenericService<CashCounter> _IMCashcounterService;
        private readonly IGenericService<DoctorTypeMaster> _IMDoctorTypeService;
        private readonly IGenericService<MPathCategoryMaster> _IMpathCateggoryService;
        private readonly IGenericService<MRadiologyCategoryMaster> _IMradioCateggoryService;
        private readonly IGenericService<MPathUnitMaster> _IMpathunitService;
        private readonly IGenericService<CompanyTypeMaster> _IMcompanytypeService;
        private readonly IGenericService<GroupMaster> _IMgroupService;
        private readonly IGenericService<MSubGroupMaster> _IMsubgroupService;
        private readonly IGenericService<MTemplateMaster> _IMtemplateService;

        private readonly IGenericService<MItemClassMaster> _IMItemclassService;
        private readonly IGenericService<MItemCategoryMaster> _IMItemcategoryService;
        private readonly IGenericService<MItemTypeMaster> _IMItemtypeService;
        private readonly IGenericService<MItemGenericNameMaster> _IMItemgenericService;
        private readonly IGenericService<MCurrencyMaster> _IMCurrencyeService;
        private readonly IGenericService<MItemDrugTypeMaster> _IMItemDrugtypeService;

        private readonly IGenericService<MManufactureMaster> _IMItemManufService;

        private readonly IGenericService<MUnitofMeasurementMaster> _IMUnitOfMeasurmentService;

        private readonly IGenericService<MConcessionReasonMaster> _IMConcessService;

        private readonly IGenericService<MPathParameterMaster> _IMparameterservice;
        private readonly IGenericService<RoleMaster> _IMRoleMasterservice;
        private readonly IGenericService<MenuMaster> _IMmenuMasterService;
        private readonly IGenericService<MDoseMaster> _IMDoseMaster;
        private readonly IGenericService<MPresTemplateH> _IMPresTemplateH;
        private readonly IGenericService<MOpcasepaperDignosisMaster> _IMOPCasepaperDignosisMaster;
        private readonly IGenericService<MReportTemplateConfig> _IMReportConfTemplate;
        private readonly IGenericService<MTalukaMaster> _IMTalukaMaster;
        private readonly IGenericService<MModeOfDischarge> _IMModeofdischarge;
        private readonly IGenericService<MSupplierMaster> _IMSupplierMaster;
        private readonly IGenericService<MConstant> _IMConstant;
        private readonly IGenericService<MRadiologyTemplateMaster> _IMradiotemp;
        private readonly IGenericService<MCanItemMaster> _IMcanteen;
        private readonly IGenericService<MDoctorNotesTemplateMaster> _IMDrnote;
        private readonly IGenericService<MNursingTemplateMaster> _IMNurNoteervice;
        private readonly IGenericService<MExpensesHeadMaster> _IMExpHeade;
        private readonly IGenericService<MConsentMaster> _MConsentMaster;
        private readonly IGenericService<MCertificateMaster> _MCertificateMaster;
        private readonly IGenericService<MReportConfig> _MReportConfig;
        private readonly IGenericService<MenuMaster> _MenuMaster;
        private readonly IGenericService<MCampMaster> _MCampMaster;
        private readonly IGenericService<MOtSiteDescriptionMaster> _MOtSiteDescriptionMaster;
        private readonly IGenericService<MOtSurgeryCategoryMaster> _MOtSurgeryCategoryMaster;
        private readonly IGenericService<MOtSurgeryMaster> _MOtSurgeryMaster;
        private readonly IGenericService<LocationMaster> _LocationMaster;
        private readonly IGenericService<MOttableMaster> _MOttableMaster;
        private readonly IGenericService<MExpensesHeadMaster> _MExpensesHeadMaster;
        private readonly IGenericService<MOutSourcelabMaster> _MOutSourcelabMaster;
        private readonly IGenericService<MCreditReasonMaster> _MCreditReasonMaster;
        private readonly IGenericService<MMarketingHospitalMaster> _MMarketingHospitalMaster;
        private readonly IGenericService<MVehicleMaster> _MVehicleMaster;
        private readonly IGenericService<MDriverMaster> _MDriverMaster;
        private readonly IGenericService<MOttypeMaster> _MOttypeMaster;
        private readonly IGenericService<MItemCompanyMaster> _MItemCompanyMaster;
        private readonly IGenericService<MExpensesCategoryMaster> _MExpensesCategoryMaster;
        private readonly IGenericService<MQuestionMaster> _MQuestionMaster;
        private readonly IGenericService<MSubQuestionMaster> _MSubQuestionMaster;
        private readonly IGenericService<MSubQuestionValuesMaster> _MSubQuestionValuesMaster;
        private readonly IGenericService<MPathSpecimenMaster> _MPathSpecimenMaster;
        private readonly IGenericService<MInstructionMaster> _MInstructionMaster;
        private readonly IGenericService<MAdmissionType> _AdmissionType;
        private readonly IGenericService<MPathSpecimenContainerMaster> _MPathSpecimenContainerMaster;
        private readonly IGenericService<MPathSpecimenCollectionMaster> _MPathSpecimenCollectionMaster;
        private readonly IGenericService<MPathSpecimenPreservativeMaster> _MPathSpecimenPreservativeMaster;
        private readonly IGenericService<MPathSpecimenConditionMaster> _MPathSpecimenConditionMaster;
        private readonly IGenericService<MedicalRecordConfig> _MedicalRecordConfig;
        private readonly IGenericService<MEmployeeDepartmentMaster> _MEmployeeDepartmentMaster;
        private readonly IGenericService<MEmployeeDesignationMaster> _MEmployeeDesignationMaster;
        private readonly IGenericService<MExternalDoctorMaster> _MExternalDoctorMaster;
        private readonly IGenericService<MLoginAccessConfig> _MLoginAccessConfig;
        private readonly IGenericService<MOtSpecialtyMaster> _MOtSpecialtyMaster;
        private readonly IGenericService<MOtSubSpecialtyMaster> _MOtSubSpecialtyMaster;
        private readonly IGenericService<MFoodCategoryMaster> _MFoodCategoryMaster;
        private readonly IGenericService<MMealTypeMaster> _MMealTypeMaster;
        private readonly IGenericService<MDietMenuMaster> _MDietMenuMaster;
        private readonly IGenericService<MFoodItemMaster> _MFoodItemMaster;
        private readonly IGenericService<MDietRestrictionMaster> _MDietRestrictionMaster;
        private readonly IGenericService<MFeedingRouteMaster> _MFeedingRouteMaster;
        private readonly IGenericService<MFoodPreferenceMaster> _MFoodPreferenceMaster;
        private readonly IGenericService<MAllergyMaster> _MAllergyMaster;

        private readonly IGenericService<MDietTypeMaster> _MDietTypeMaster;
        private readonly IGenericService<MDietCategoryMaster> _MDietCategoryMaster;
        private readonly IGenericService<TVaccineInformation> _TVaccineInformation;
        private readonly IGenericService<LoginManager> _LoginManager;

        private readonly IGenericService<MPhysioTherapy> _MPhysioTherapy;
        private readonly IGenericService<MPhysioProcedure> _MPhysioProcedure;

        private readonly IGenericService<TPrescription> _TPrescription;









        public DropdownController(IGenericService<MAreaMaster> areaservice, IGenericService<DbPrefixMaster> iPrefixService, IGenericService<DbGenderMaster> iGenderService, IGenericService<MRelationshipMaster> iRelationshipMaster,
                                  IGenericService<MMaritalStatusMaster> iMaritalStatusMaster, IGenericService<MReligionMaster> iMreligionMaster, IGenericService<PatientTypeMaster> iPatientTypeMaster, IGenericService<TariffMaster> tariffMaster,
                                  IGenericService<MDepartmentMaster> iMDepartmentMaster, IGenericService<DoctorMaster> iDoctorMaster, IGenericService<DbPurposeMaster> iMDoPurposeMaster, IGenericService<MCityMaster> iMDoCityMaster
                                , IGenericService<MStateMaster> iMDoStateMaster, IGenericService<MCountryMaster> iMDoCountryMaster, IGenericService<ClassMaster> iMDoClassMaster, IGenericService<CompanyMaster> iMDoCompanyMaster
                                  , IGenericService<MSubTpacompanyMaster> iMDoSubCompanyMaster, IGenericService<Bedmaster> iMDoBedMaster, IGenericService<RoomMaster> iMDoRoomMaster,
                                 IGenericService<MRelationshipMaster> iMDoRelationshipMaster, IGenericService<ServiceMaster> iMDoServiceMaster, IGenericService<MItemMaster> iMDoItemMaster
                                , IGenericService<HospitalMaster> iMDoHospitalMaster, IGenericService<DischargeTypeMaster> iMDoDischargetypelMaster,
                                 IGenericService<MModeOfPayment> iMDoModeofpaymentMaster
                                , IGenericService<MBankMaster> iMDoBankMaster, IGenericService<MStoreMaster> iMDoStoreMaster, IGenericService<MTermsOfPaymentMaster> iMDoTemofpaymentMaster
                            , IGenericService<CashCounter> iMDoCashcounterMaster, IGenericService<DoctorTypeMaster> iMDoDoctorTyperMaster, IGenericService<MPathCategoryMaster> iMDopathcateMaster,
                             IGenericService<MRadiologyCategoryMaster> iMDoradiologycateMaster, IGenericService<MPathUnitMaster> iMDpathunitMaster, IGenericService<CompanyTypeMaster> iMDcompanytypeMaster,
                              IGenericService<GroupMaster> iMDgroupMaster, IGenericService<MSubGroupMaster> iMDsubgroupMaster, IGenericService<MTemplateMaster> iMDtemplateMaster,
                              IGenericService<MItemClassMaster> iMDItemClassMaster, IGenericService<MItemCategoryMaster> iMDItemCategoryMaster, IGenericService<MItemTypeMaster> iMDItemTypeMaster
                              , IGenericService<MItemGenericNameMaster> iMDItemgenericeMaster, IGenericService<MCurrencyMaster> iMDCurrencyMaster
                            , IGenericService<MItemDrugTypeMaster> iMDItemdrugtypeMaster, IGenericService<MManufactureMaster> iMDItemanufMaster, IGenericService<MUnitofMeasurementMaster> iMDunitofmeasurementMaster
                            , IGenericService<MConcessionReasonMaster> iMDConcessionMaster, IGenericService<MNursingTemplateMaster> iMDnurNoteMaster, IGenericService<MPathParameterMaster> iMDparameterMaster
                            , IGenericService<RoleMaster> iMDrolerMaster, IGenericService<MDoctorNotesTemplateMaster> iMDrNote, IGenericService<Constants> iconstant,
                              IGenericService<MenuMaster> iMDmenuMaster,
                              IGenericService<MDoseMaster> IMDdoseMaster,
                              IGenericService<MPresTemplateH> IMDPresTemplateH,
                              IGenericService<MOpcasepaperDignosisMaster> IMDOPCasepaperDignosisMaster, IGenericService<MReportTemplateConfig> IMReportTemplateConfig,
                              IGenericService<MTalukaMaster> IMTalukaMaster,
                              IGenericService<MModeOfDischarge> iMModeofdischarge,
                              IGenericService<MSupplierMaster> iMSupplierMaster, IGenericService<MExpensesHeadMaster> iMExphede,
                              IGenericService<MConstant> iMConstant, IGenericService<MRadiologyTemplateMaster> iMRadioTemp, IGenericService<MCanItemMaster> iMCanteen,
                              IGenericService<MConsentMaster> iMConsentMaster,
                              IGenericService<MCertificateMaster> iMCertificateMaster,
                              IGenericService<MReportConfig> iMReportConfig, IGenericService<MenuMaster> iMenuMaster,
                              IGenericService<MCampMaster> iMCampMaster,
                              IGenericService<MOtSiteDescriptionMaster> iMOtSiteDescriptionMaster,
                              IGenericService<MOtSurgeryCategoryMaster> iMOtSurgeryCategoryMaster,
                              IGenericService<MOtSurgeryMaster> iMOtSurgeryMaster,
                              IGenericService<LocationMaster> iLocationMaster,
                              IGenericService<MOttableMaster> iMOttableMaster,
                              IGenericService<MPathTestMaster> IMPathTestMaster,
                              IGenericService<MExpensesHeadMaster> IMExpensesHeadMaster,
                              IGenericService<MOutSourcelabMaster> IMOutSourcelabMaster,
                              IGenericService<MCreditReasonMaster> IMCreditReasonMaster,
                              IGenericService<MMarketingHospitalMaster> IMMarketingHospitalMaster,
                              IGenericService<MVehicleMaster> MVehicleMaster,
                              IGenericService<MDriverMaster> MDriverMaster,
                              IGenericService<MOttypeMaster> MOttypeMaster,
                              IGenericService<MItemCompanyMaster> MItemCompanyMaster,
                              IGenericService<MExpensesCategoryMaster> MExpensesCategoryMaster,
                              IGenericService<MQuestionMaster> MQuestionMaster,
                              IGenericService<MSubQuestionMaster> MSubQuestionMaster,
                              IGenericService<MSubQuestionValuesMaster> MSubQuestionValuesMaster,
                              IGenericService<MPathSpecimenMaster> MPathSpecimenMaster,
                              IGenericService<MInstructionMaster> MInstructionMaster,
                              IGenericService<MAdmissionType> MAdmissionType,
                              IGenericService<MPathSpecimenContainerMaster> MPathSpecimenContainerMaster,
                              IGenericService<MPathSpecimenCollectionMaster> MPathSpecimenCollectionMaster,
                              IGenericService<MPathSpecimenPreservativeMaster> MPathSpecimenPreservativeMaster,
                              IGenericService<MPathSpecimenConditionMaster> MPathSpecimenConditionMaster,
                              IGenericService<MedicalRecordConfig> MedicalRecordConfig,
                              IGenericService<MEmployeeDepartmentMaster> MEmployeeDepartmentMaster,
                              IGenericService<MEmployeeDesignationMaster> MEmployeeDesignationMaster,
                              IGenericService<MExternalDoctorMaster> MExternalDoctorMaster,
                              IGenericService<MLoginAccessConfig> MLoginAccessConfig,
                              IGenericService<MOtSpecialtyMaster> MOtSpecialtyMaster,
                              IGenericService<MOtSubSpecialtyMaster> MOtSubSpecialtyMaster,
                              IGenericService<MFoodCategoryMaster> MFoodCategoryMaster,
                              IGenericService<MMealTypeMaster> MMealTypeMaster,
                              IGenericService<MDietMenuMaster> MDietMenuMaster,
                              IGenericService<MDietTypeMaster> MDietTypeMaster,

                              IGenericService<MFoodItemMaster> MFoodItemMaster,
                              IGenericService<MDietRestrictionMaster> MDietRestrictionMaster,
                              IGenericService<MFeedingRouteMaster> MFeedingRouteMaster,
                              IGenericService<MFoodPreferenceMaster> MFoodPreferenceMaster,
                              IGenericService<MAllergyMaster> MAllergyMaster,
                              IGenericService<MDietCategoryMaster> MDietCategoryMaster,
                              IGenericService<TVaccineInformation> TVaccineInformation,
                              IGenericService<LoginManager> LoginManager,
                              IGenericService<MPhysioTherapy> MPhysioTherapy,
                              IGenericService<MPhysioProcedure> MPhysioProcedure,
                              IGenericService<TPrescription> TPrescription




                             )
        {

            _IAreaService = areaservice;
            _IPrefixService = iPrefixService;
            _IGenderService = iGenderService;
            _IRelationshipMaster = iRelationshipMaster;
            _IMaritalStatusMaster = iMaritalStatusMaster;
            _IMreligionMaster = iMreligionMaster;
            _IPatientTypeMaster = iPatientTypeMaster;
            _TariffMaster = tariffMaster;
            _IMDepartmentMaster = iMDepartmentMaster;
            _IMDoctorMaster = iDoctorMaster;
            _IMDoPurposeMaster = iMDoPurposeMaster;
            _IMCityService = iMDoCityMaster;
            _IMStateService = iMDoStateMaster;
            _IMCountryService = iMDoCountryMaster;
            _IMClassService = iMDoClassMaster;
            _IMCompanysService = iMDoCompanyMaster;
            _IMSubCompanysService = iMDoSubCompanyMaster;

            _IMBedService = iMDoBedMaster;
            _IMRoomService = iMDoRoomMaster;
            _IMRelationshipService = iMDoRelationshipMaster;
            _IMServiceService = iMDoServiceMaster;
            _IMItemService = iMDoItemMaster;
            _IMHospitalService = iMDoHospitalMaster;
            _IMDischargetypelService = iMDoDischargetypelMaster;
            _IMModeofpaymentService = iMDoModeofpaymentMaster;
            _IMbankService = iMDoBankMaster;
            _IMStoreService = iMDoStoreMaster;
            _IMTermofpaymentService = iMDoTemofpaymentMaster;
            _IMCashcounterService = iMDoCashcounterMaster;
            _IMDoctorTypeService = iMDoDoctorTyperMaster;
            _IMradioCateggoryService = iMDoradiologycateMaster;
            _IMpathCateggoryService = iMDopathcateMaster;
            _IMpathunitService = iMDpathunitMaster;
            _IMcompanytypeService = iMDcompanytypeMaster;
            _IMgroupService = iMDgroupMaster;
            _IMsubgroupService = iMDsubgroupMaster;
            _IMtemplateService = iMDtemplateMaster;

            _IMItemclassService = iMDItemClassMaster;
            _IMItemcategoryService = iMDItemCategoryMaster;
            _IMItemtypeService = iMDItemTypeMaster;
            _IMItemgenericService = iMDItemgenericeMaster;
            _IMCurrencyeService = iMDCurrencyMaster;
            _IMItemDrugtypeService = iMDItemdrugtypeMaster;
            _IMItemManufService = iMDItemanufMaster;
            _IMUnitOfMeasurmentService = iMDunitofmeasurementMaster;
            _IMConcessService = iMDConcessionMaster;
            _IMNurNoteervice = iMDnurNoteMaster;
            _IMparameterservice = iMDparameterMaster;
            _IMRoleMasterservice = iMDrolerMaster;
            _IMmenuMasterService = iMDmenuMaster;
            _IMDoseMaster = IMDdoseMaster;
            _IMPresTemplateH = IMDPresTemplateH;
            _IMOPCasepaperDignosisMaster = IMDOPCasepaperDignosisMaster;
            _IMReportConfTemplate = IMReportTemplateConfig;
            _IMTalukaMaster = IMTalukaMaster;
            _IMModeofdischarge = iMModeofdischarge;
            _IMSupplierMaster = iMSupplierMaster;
            _IMConstant = iMConstant;
            _IMradiotemp = iMRadioTemp;
            _IMcanteen = iMCanteen;
            _IMDrnote = iMDrNote;
            _IMExpHeade = iMExphede;
            _MConsentMaster = iMConsentMaster;
            _MCertificateMaster = iMCertificateMaster;
            _MReportConfig = iMReportConfig;
            _MenuMaster = iMenuMaster;
            _MCampMaster = iMCampMaster;
            _MOtSiteDescriptionMaster = iMOtSiteDescriptionMaster;
            _MOtSurgeryCategoryMaster = iMOtSurgeryCategoryMaster;
            _MOtSurgeryMaster = iMOtSurgeryMaster;
            _LocationMaster = iLocationMaster;
            _MOttableMaster = iMOttableMaster;
            //_IMPathTestMaster = IMPathTestMaster;
            _MExpensesHeadMaster = IMExpensesHeadMaster;
            _MOutSourcelabMaster = IMOutSourcelabMaster;
            _MCreditReasonMaster = IMCreditReasonMaster;
            _MMarketingHospitalMaster = IMMarketingHospitalMaster;
            _MVehicleMaster = MVehicleMaster;
            _MDriverMaster = MDriverMaster;
            _MOttypeMaster = MOttypeMaster;
            _MItemCompanyMaster = MItemCompanyMaster;
            _MExpensesCategoryMaster = MExpensesCategoryMaster;
            _MQuestionMaster = MQuestionMaster;
            _MSubQuestionMaster = MSubQuestionMaster;
            _MSubQuestionValuesMaster = MSubQuestionValuesMaster;
            _MPathSpecimenMaster = MPathSpecimenMaster;
            _MInstructionMaster = MInstructionMaster;
            _AdmissionType = MAdmissionType;
            _MPathSpecimenContainerMaster = MPathSpecimenContainerMaster;
            _MPathSpecimenCollectionMaster = MPathSpecimenCollectionMaster;
            _MPathSpecimenPreservativeMaster = MPathSpecimenPreservativeMaster;

            _MPathSpecimenConditionMaster = MPathSpecimenConditionMaster;
            _MedicalRecordConfig = MedicalRecordConfig;
            _MEmployeeDepartmentMaster = MEmployeeDepartmentMaster;
            _MEmployeeDesignationMaster = MEmployeeDesignationMaster;
            _MExternalDoctorMaster = MExternalDoctorMaster;
            _MLoginAccessConfig = MLoginAccessConfig;
            _MOtSpecialtyMaster = MOtSpecialtyMaster;
            _MOtSubSpecialtyMaster = MOtSubSpecialtyMaster;
            _MFoodCategoryMaster = MFoodCategoryMaster;
            _MMealTypeMaster = MMealTypeMaster;
            _MDietMenuMaster = MDietMenuMaster;
            _MDietTypeMaster = MDietTypeMaster;
            _MDietCategoryMaster = MDietCategoryMaster;
            _LoginManager = LoginManager;
            _MPhysioTherapy = MPhysioTherapy;
            _MPhysioProcedure = MPhysioProcedure;






            _MFoodItemMaster = MFoodItemMaster;
            _MDietRestrictionMaster = MDietRestrictionMaster;
            _MFeedingRouteMaster = MFeedingRouteMaster;
            _MFoodPreferenceMaster = MFoodPreferenceMaster;
            _MAllergyMaster = MAllergyMaster;
            _TVaccineInformation = TVaccineInformation;
            _TPrescription = TPrescription;





        }

        [HttpGet]
        //[Permission(PageCode = "Administration", Permission = PagePermission.View)]
         [AnyPermission(Permission = PagePermission.View)]
        [Route("[action]")]
        public async Task<ActionResult> GetBindDropDown(string mode, int? Id)
        {
            IList<SelectListItem> Result = mode switch
            {
                "Hospital" => (await _IMHospitalService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(HospitalMaster.HospitalId), nameof(HospitalMaster.HospitalName)),

                "Area" => (await _IAreaService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MAreaMaster.AreaId), nameof(MAreaMaster.AreaName)),
                "Prefix" => (await _IPrefixService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(DbPrefixMaster.PrefixId), nameof(DbPrefixMaster.PrefixName), nameof(DbPrefixMaster.SexId)),
                "PrefixByGender" => (await _IPrefixService.GetAll(x => x.IsActive.Value && x.SexId == Id.Value)).ToList().ToDropDown(nameof(DbPrefixMaster.PrefixId), nameof(DbPrefixMaster.PrefixName), nameof(DbPrefixMaster.SexId)),
                "GenderByPrefix" => (await _IGenderService.GetAll(x => x.IsActive.Value && x.GenderId == Id.Value)).ToList().ToDropDown(nameof(DbGenderMaster.GenderId), nameof(DbGenderMaster.GenderName)),
                "Gender" => (await _IGenderService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(DbGenderMaster.GenderId), nameof(DbGenderMaster.GenderName)),
                "Relationship" => (await _IRelationshipMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MRelationshipMaster.RelationshipId), nameof(MRelationshipMaster.RelationshipName)),
                "MaritalStatus" => (await _IMaritalStatusMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MMaritalStatusMaster.MaritalStatusId), nameof(MMaritalStatusMaster.MaritalStatusName)),
                "Taluka" => (await _IMTalukaMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MTalukaMaster.TalukaId), nameof(MTalukaMaster.TalukaName)),
                "City" => (await _IMCityService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MCityMaster.CityId), nameof(MCityMaster.CityName)),
                "State" => (await _IMStateService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MStateMaster.StateId), nameof(MStateMaster.StateName)),
                "Country" => (await _IMCountryService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MCountryMaster.CountryId), nameof(MCountryMaster.CountryName)),
                "StateByCity" => (await _IMStateService.GetAll(x => x.IsActive.Value && x.StateId == Id.Value)).ToList().ToDropDown(nameof(MStateMaster.StateId), nameof(MStateMaster.StateId)),
                "CountryByState" => (await _IMCountryService.GetAll(x => x.CountryId == Id.Value)).ToList().ToDropDown(nameof(MCountryMaster.CountryId), nameof(MCountryMaster.CountryId)),
                "Religion" => (await _IMreligionMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MReligionMaster.ReligionId), nameof(MReligionMaster.ReligionName)),
                "PatientType" => (await _IPatientTypeMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(PatientTypeMaster.PatientTypeId), nameof(PatientTypeMaster.PatientType)),
                "Tariff" => (await _TariffMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(TariffMaster.TariffId), nameof(TariffMaster.TariffName)),
                "Department" => (await _IMDepartmentMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MDepartmentMaster.DepartmentId), nameof(MDepartmentMaster.DepartmentName)),

                "RefDoctor" => (await _IMDoctorMaster.GetAll(x => x.IsRefDoc.Value && x.IsActive == true)).Select(x => new
                {
                    DoctorId = x.DoctorId,
                    FirstName = x.FirstName + " " + x.MiddleName + " " + x.LastName, Phone = x.Phone// Concatenate FirstName and LastName
                })
                .ToList().ToDropDown("DoctorId", "FirstName", "Phone"),

                "RMODoctor" => (await _IMDoctorMaster.GetAll(x => x.IsInHouseDoctor.Value && x.IsActive == true)).Select(x => new
                {
                    DoctorId = x.DoctorId,
                    FirstName = x.FirstName + " " + x.MiddleName + " " + x.LastName // Concatenate FirstName and LastName
                })
               .ToList().ToDropDown("DoctorId", "FirstName"),


                "ConDoctor" => (await _IMDoctorMaster.GetAll(x => x.IsConsultant == true && x.IsActive == true))
                    .Select(x => new
                    {
                        DoctorId = x.DoctorId,
                        FirstName = x.FirstName + " " + x.MiddleName + " " + x.LastName,
                        Phone = x.Phone,
                        IsActive = x.IsActive
                    })
                    .ToList()
                    .ToDropDown("DoctorId", "FirstName", "Phone"),


                //"ConDoctor" => (await _IMDoctorMaster.GetAll(x => x.IsConsultant.Value)).ToList().ToDropDown(nameof(DoctorMaster.DoctorId), nameof(DoctorMaster.FirstName)),

                "DoctorType" => (await _IMDoctorTypeService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(DoctorTypeMaster.Id), nameof(DoctorTypeMaster.DoctorType)),
                //"PathologyDoctor" => (await _IMDoctorMaster.GetAll(x => x.IsConsultant.Value)).ToList().ToDropDown(nameof(DoctorMaster.DoctorId), nameof(DoctorMaster.FirstName)),
                "Class" => (await _IMClassService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(ClassMaster.ClassId), nameof(ClassMaster.ClassName)),
                "Bed" => (await _IMBedService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(Bedmaster.BedId), nameof(Bedmaster.BedName)),
                "Room" => (await _IMRoomService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(RoomMaster.RoomId), nameof(RoomMaster.RoomName)),
                "Company" => (await _IMCompanysService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(CompanyMaster.CompanyId), nameof(CompanyMaster.CompanyName)),
                "SubCompany" => (await _IMSubCompanysService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MSubTpacompanyMaster.SubCompanyId), nameof(MSubTpacompanyMaster.CompanyName)),
                "CompanyType" => (await _IMcompanytypeService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(CompanyTypeMaster.CompanyTypeId), nameof(CompanyTypeMaster.TypeName)),
                "RelationShip" => (await _IMRelationshipService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MRelationshipMaster.RelationshipId), nameof(MRelationshipMaster.RelationshipName)),
                "Service" => (await _IMServiceService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(ServiceMaster.ServiceId), nameof(ServiceMaster.ServiceName)),

                "PathologyService" => (await _IMServiceService.GetAll(x => x.IsPathology == 1)).ToList().ToDropDown(nameof(ServiceMaster.ServiceId), nameof(ServiceMaster.ServiceName)),
                "RadiologyService" => (await _IMServiceService.GetAll(x => x.IsRadiology == 1)).ToList().ToDropDown(nameof(ServiceMaster.ServiceId), nameof(ServiceMaster.ServiceName)),

                //"PathologyService" => (await _IMServiceService.GetAll(x => x.IsPathology == 1)).Where(s => !_context.PathTestMaster.Any(p => p.ServiceId == s.ServiceId)).ToList().ToDropDown(nameof(ServiceMaster.ServiceId), nameof(ServiceMaster.ServiceName)),

                "Item" => (await _IMItemService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MItemMaster.ItemId), nameof(MItemMaster.ItemName)),
                "DichargeType" => (await _IMDischargetypelService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(DischargeTypeMaster.DischargeTypeId), nameof(DischargeTypeMaster.DischargeTypeName)),
                "Bank" => (await _IMbankService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MBankMaster.BankId), nameof(MBankMaster.BankName)),
                "TermofPayment" => (await _IMTermofpaymentService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MTermsOfPaymentMaster.Id), nameof(MTermsOfPaymentMaster.TermsOfPayment)),
                "Store" => (await _IMStoreService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MStoreMaster.StoreId), nameof(MStoreMaster.StoreName)),
                "PharmacyStore" => (await _IMStoreService.GetAll(x => x.IsPharStore.Value)).ToList().ToDropDown(nameof(MStoreMaster.StoreId), nameof(MStoreMaster.StoreName)),

                "PaymentMode" => (await _IMModeofpaymentService.GetAll(x => x.IsActive)).ToList().ToDropDown(nameof(MModeOfPayment.Id), nameof(MModeOfPayment.ModeOfPayment)),

                "PathCategory" => (await _IMpathCateggoryService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MPathCategoryMaster.CategoryId), nameof(MPathCategoryMaster.CategoryName)),
                "RadioCategory" => (await _IMradioCateggoryService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MRadiologyCategoryMaster.CategoryId), nameof(MPathCategoryMaster.CategoryName)),
                "Unit" => (await _IMpathunitService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MPathUnitMaster.UnitId), nameof(MPathUnitMaster.UnitName)),
                "GroupName" => (await _IMgroupService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(GroupMaster.GroupId), nameof(GroupMaster.GroupName)),
                "SubGroupName" => (await _IMsubgroupService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MSubGroupMaster.SubGroupId), nameof(MSubGroupMaster.SubGroupName)),
                "Template" => (await _IMtemplateService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MTemplateMaster.TemplateId), nameof(MTemplateMaster.TemplateName)),
                "RadioTemplate" => (await _IMradiotemp.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MRadiologyTemplateMaster.TemplateId), nameof(MRadiologyTemplateMaster.TemplateName)),

                "ItemClass" => (await _IMItemclassService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MItemClassMaster.ItemClassId), nameof(MItemClassMaster.ItemClassName)),
                "ItemCategory" => (await _IMItemcategoryService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MItemCategoryMaster.ItemCategoryId), nameof(MItemCategoryMaster.ItemCategoryName)),
                "ItemGeneric" => (await _IMItemgenericService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MItemGenericNameMaster.ItemGenericNameId), nameof(MItemGenericNameMaster.ItemGenericName)),
                "ItemType" => (await _IMItemtypeService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MItemTypeMaster.ItemTypeId), nameof(MItemTypeMaster.ItemTypeName)),
                "Currency" => (await _IMCurrencyeService.GetAll()).ToList().ToDropDown(nameof(MCurrencyMaster.CurrencyId), nameof(MCurrencyMaster.CurrencyName)),
                "ItemDrugType" => (await _IMItemDrugtypeService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MItemDrugTypeMaster.ItemDrugTypeId), nameof(MItemDrugTypeMaster.DrugTypeName)),
                "UnitOfMeasurment" => (await _IMUnitOfMeasurmentService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MUnitofMeasurementMaster.UnitofMeasurementId), nameof(MUnitofMeasurementMaster.UnitofMeasurementName)),
                
                "ItemManufacture" => (await _IMItemManufService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MManufactureMaster.ManufId), nameof(MManufactureMaster.ManufName)),

                "SupplierMaster" => (await _IMSupplierMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MSupplierMaster.SupplierId), nameof(MSupplierMaster.SupplierName), nameof(MSupplierMaster.Gstno)),
                "GstCalcType" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "GST_CALC_TYPE")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "Anesthesiatypes" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "ANESTHESIA_TYPES")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                
                "Messagetypes" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "MessageType")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),

                "Returntypes" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "RETURN_TYPE")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),



                "CashCounter" => (await _IMCashcounterService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(CashCounter.CashCounterId), nameof(CashCounter.CashCounterName)),
                "Purpose" => (await _IMDoPurposeMaster.GetAll(x => (x.IsActive ?? 0) == 1)).ToList().ToDropDown(nameof(DbPurposeMaster.PurposeId), nameof(DbPurposeMaster.PurposeName)),
                "NurNote" => (await _IMNurNoteervice.GetAll()).ToList().ToDropDown(nameof(MNursingTemplateMaster.NursingId), nameof(MNursingTemplateMaster.NursTempName)),
                "DoctorNote" => (await _IMDrnote.GetAll()).ToList().ToDropDown(nameof(MDoctorNotesTemplateMaster.DocNoteTempId), nameof(MDoctorNotesTemplateMaster.DocsTempName)),

                "Parameter" => (await _IMparameterservice.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MPathParameterMaster.ParameterId), nameof(MPathParameterMaster.ParameterName)),
                "MenuMain" => (await _IMmenuMasterService.GetAll()).ToList().ToDropDown(nameof(MenuMaster.Id), nameof(MenuMaster.LinkName)),

                "Role" => (await _IMRoleMasterservice.GetAll()).ToList().ToDropDown(nameof(RoleMaster.RoleId), nameof(RoleMaster.RoleName)),
                "WebRole" => (await _IMRoleMasterservice.GetAll()).ToList().ToDropDown(nameof(RoleMaster.RoleId), nameof(RoleMaster.RoleName)),

                "DoseMaster" => (await _IMDoseMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MDoseMaster.DoseId), nameof(MDoseMaster.DoseName)),
                "PrescriptionTemplateMaster" => (await _IMPresTemplateH.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MPresTemplateH.PresId), nameof(MPresTemplateH.PresTemplateName)),
                "CasepaperDignosis" => (await _IMOPCasepaperDignosisMaster.GetAll()).ToList().ToDropDown(nameof(MOpcasepaperDignosisMaster.DescriptionType), nameof(MOpcasepaperDignosisMaster.DescriptionName)),
                "DischargeTemplate" => (await _IMReportConfTemplate.GetAll()).ToList().ToDropDown(nameof(MReportTemplateConfig.TemplateId), nameof(MReportTemplateConfig.TemplateName)),
                "ModeOfDischarge" => (await _IMModeofdischarge.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MModeOfDischarge.ModeOfDischargeId), nameof(MModeOfDischarge.ModeOfDischargeName)),

                "Concession" => (await _IMConcessService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MConcessionReasonMaster.ConcessionId), nameof(MConcessionReasonMaster.ConcessionReason)),
                //"CanteenItem" => (await _IMcanteen.GetAll().ToList().ToDropDown(nameof(MCanItemMaster.Ca), nameof(MConcessionReasonMaster.ConcessionReason)),

                "ConsentMaster" => (await _MConsentMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MConsentMaster.ConsentId), nameof(MConsentMaster.ConsentName)),

                "OPDEMR" => (await _MCertificateMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MCertificateMaster.CertificateId), nameof(MCertificateMaster.CertificateName), nameof(MCertificateMaster.CertificateDesc)),
                "ReportConfig" => (await _MReportConfig.GetAll(x => x.Parentid == null)).ToList().ToDropDown(nameof(MReportConfig.ReportId), nameof(MReportConfig.ReportSection)),
                "MenuMaster" => (await _MenuMaster.GetAll(x => x.UpId == 10)).ToList().ToDropDown(nameof(MenuMaster.Id), nameof(MenuMaster.LinkName)),
                "Qualification" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "DoctorQualification")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "InstitueName" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "QulificationInstitueName")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "ModeOfTransfer" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "ModeOfTransfer")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "AnesthesiaType" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "AnesthesiaType")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "BloodGroupTypes" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "BloodGroupTypes")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "CommonpaymentMode" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "PaymentMode_Types")).ToList().ToDropDown(nameof(MConstant.Value), nameof(MConstant.Name)),
                "ConsentType" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "ConsentType")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "ReportBodyFile" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "ReportBodyFile")).ToList().ToDropDown(nameof(MConstant.Name), nameof(MConstant.Value)),

                "LeaveType" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "LeaveType")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "DoctorSignPage" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "DoctorSignPage")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "GSTTypes" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "GST_TYPES")).ToList().ToDropDown(nameof(MConstant.Name), nameof(MConstant.Name)),
                "TemplateDescCategory" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "TemplateDesCategory")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),

                "SampleCollectionType" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "SampleCollectionType")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "LabPatientType" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "LabPatientType")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "PathSpecimenMaster" => (await _MPathSpecimenMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MPathSpecimenMaster.SpecimenId), nameof(MPathSpecimenMaster.SpecimenName)),
                "LabDispatchModeList" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "LabDispatchMode")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "GRN_RETURN_TYPE" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "GRN_RETURN_TYPE")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),


                "ExpensesCategory" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "ExpensesCategory")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "CampMaster" => (await _MCampMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MCampMaster.CampId), nameof(MCampMaster.CampName)),


                "ItemCompanyMaster" => (await _MItemCompanyMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MItemCompanyMaster.CompanyId), nameof(MItemCompanyMaster.CompanyName)),
                //OT MANAGMENT DROPDOWN//

                "SiteDescription" => (await _MOtSiteDescriptionMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MOtSiteDescriptionMaster.SiteDescId), nameof(MOtSiteDescriptionMaster.SiteDescriptionName)),
                "SurgeryCategory" => (await _MOtSurgeryCategoryMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MOtSurgeryCategoryMaster.SurgeryCategoryId), nameof(MOtSurgeryCategoryMaster.SurgeryCategoryName)),
                "SurgeryMaster" => (await _MOtSurgeryMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MOtSurgeryMaster.SurgeryId), nameof(MOtSurgeryMaster.SurgeryName)),
                "Location" => (await _LocationMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(LocationMaster.LocationId), nameof(LocationMaster.LocationName)),
                "OttableMaster" => (await _MOttableMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MOttableMaster.OttableId), nameof(MOttableMaster.OttableName)),
                "ExpHeadMaster" => (await _MExpensesHeadMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MExpensesHeadMaster.ExpHedId), nameof(MExpensesHeadMaster.HeadName)),
                "OutsourceLab" => (await _MOutSourcelabMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MOutSourcelabMaster.OutSourceId), nameof(MOutSourcelabMaster.OutSourceLabName)),
                "CreditReason" => (await _MCreditReasonMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MCreditReasonMaster.CreditId), nameof(MCreditReasonMaster.CreditReason)),
                "OttypeMaster" => (await _MOttypeMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MOttypeMaster.OttypeId), nameof(MOttypeMaster.TypeName)),



                "vechicle" => (await _MVehicleMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MVehicleMaster.VehicleId), nameof(MVehicleMaster.VehicleName)),
                "Driver" => (await _MDriverMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MDriverMaster.DriverId), nameof(MDriverMaster.DriverName)),

                "DailyExpHeade" => (await _IMExpHeade.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MExpensesHeadMaster.ExpHedId), nameof(MExpensesHeadMaster.HeadName)),
                "MExpensesCategory" => (await _MExpensesCategoryMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MExpensesCategoryMaster.ExpCatId), nameof(MExpensesCategoryMaster.CategoryName)),

                "LogSource" => CommonExtensions.ToSelectListItems(typeof(EnmSalesApprovalStartMeterType)),

                // Marketing Application API
                "MarketingHospital" => (await _MMarketingHospitalMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MMarketingHospitalMaster.HospitalId), nameof(MMarketingHospitalMaster.HospitalName)),
                "MarketingBedCategory" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "MarketingBedCategory")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "MarketingFollowupType" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "MarketingFollowupType")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "MarketingStatus" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "MarketingStatus")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "ResourcesTypes" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "Resources_Types")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                //GastrologyMaster//
                "QuestionMaster" => (await _MQuestionMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MQuestionMaster.QuestionId), nameof(MQuestionMaster.QuestionName)),
                "SubQuestionMaster" => (await _MSubQuestionMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MSubQuestionMaster.SubQuestionId), nameof(MSubQuestionMaster.SubQuestionName)),
                "SubQuestionValuesMaster" => (await _MSubQuestionValuesMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MSubQuestionValuesMaster.SubQuestionValId), nameof(MSubQuestionValuesMaster.SubQuestionValName)),
                "InstructionMaster" => (await _MInstructionMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MInstructionMaster.InstructionId), nameof(MInstructionMaster.InstructionDescription)),
                "AdmissionType" => (await _AdmissionType.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MAdmissionType.AdmissiontypeId), nameof(MAdmissionType.AdmissiontypeName)),
                "PathSpecimenConditionMaster" => (await _MPathSpecimenConditionMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MPathSpecimenConditionMaster.SpecimenConditionId), nameof(MPathSpecimenConditionMaster.SpecimenCondition)),
                "SpecimentColors" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "SpecimentColors")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),



                "PathSpecimenContainerMaster" => (await _MPathSpecimenContainerMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MPathSpecimenContainerMaster.SpecimenContainerId), nameof(MPathSpecimenContainerMaster.ContainerType)),
                "PathSpecimenCollectionMaster" => (await _MPathSpecimenCollectionMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MPathSpecimenCollectionMaster.SpecimenCollectionId), nameof(MPathSpecimenCollectionMaster.CollectionMethod)),
                "PathSpecimenPreservativeMaster" => (await _MPathSpecimenPreservativeMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MPathSpecimenPreservativeMaster.SpecimenPreservativeId), nameof(MPathSpecimenPreservativeMaster.PreservativeUsed)),
                "DrugTimeDurationMaster" => (await _MedicalRecordConfig.GetAll(x => x.IsActive)).ToList().ToDropDown(nameof(MedicalRecordConfig.Id), nameof(MedicalRecordConfig.Code)),
                //"PathSpecimenPreservativeMaster" => (await _MPathSpecimenPreservativeMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MPathSpecimenPreservativeMaster.SpecimenPreservativeId), nameof(MPathSpecimenPreservativeMaster.PreservativeUsed)),
                "SpecimenPreservativeMaster" => (await _MPathSpecimenPreservativeMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MPathSpecimenPreservativeMaster.SpecimenPreservativeId), nameof(MPathSpecimenPreservativeMaster.PreservativeUsed)),

                "Daytypes" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "DayType")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "Mealtypes" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "MealType")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "EmployeeDepartmentMaster" => (await _MEmployeeDepartmentMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MEmployeeDepartmentMaster.EmpDepartmentId), nameof(MEmployeeDepartmentMaster.EmpDepartmentName)),
                "EmployeeDesignationMaster" => (await _MEmployeeDesignationMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MEmployeeDesignationMaster.EmpDesignationId), nameof(MEmployeeDesignationMaster.EmpDesignationName)),
                "ExternalDoctorMaster" => (await _MExternalDoctorMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MExternalDoctorMaster.ExtDoctorId), nameof(MExternalDoctorMaster.DoctorName)),
                "PCPNDTAnyother" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "PCPNDTAnyother")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "TrustIncomerange" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "TrustIncomerange")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "TrustOccupation" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "TrustOccupation")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                //"LoginAccessConfig" => (await _MLoginAccessConfig.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MLoginAccessConfig.LoginConfigId), nameof(MLoginAccessConfig.AccessValueId)),
                "LoginAccessConfig" => (await _MLoginAccessConfig.GetAll()).ToList() .ToDropDown(nameof(MLoginAccessConfig.LoginConfigId), nameof(MLoginAccessConfig.AccessValueId)),
                "MOtSpecialtyMaster" => (await _MOtSpecialtyMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MOtSpecialtyMaster.SpecialtyId), nameof(MOtSpecialtyMaster.SpecialtyName)),
                "MOtSubSpecialtyMaster" => (await _MOtSubSpecialtyMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MOtSubSpecialtyMaster.SubSpecialtyId), nameof(MOtSubSpecialtyMaster.SubSpecialtyName)),
                "MFoodCategoryMaster" => (await _MFoodCategoryMaster.GetAll(x => x.Active.Value)).ToList().ToDropDown(nameof(MFoodCategoryMaster.FoodCategoryId), nameof(MFoodCategoryMaster.FoodCategoryName)),
                "MMealTypeMaster" => (await _MMealTypeMaster.GetAll(x => x.Active.Value)).ToList().ToDropDown(nameof(MMealTypeMaster.MealId), nameof(MMealTypeMaster.MealName)),
                "MDietMenuMaster" => (await _MDietMenuMaster.GetAll(x => x.Active.Value)).ToList().ToDropDown(nameof(MDietMenuMaster.DietMenuId), nameof(MDietMenuMaster.DietMenuName)),
                "FoodItem" => (await _MFoodItemMaster.GetAll(x => x.Active.Value)).ToList().ToDropDown(nameof(MFoodItemMaster.FoodItemId), nameof(MFoodItemMaster.FoodName)),
                "DietRestriction" => (await _MDietRestrictionMaster.GetAll(x => x.Active.Value)).ToList().ToDropDown(nameof(MDietRestrictionMaster.RestrictionId), nameof(MDietRestrictionMaster.RestrictionName)),
                "FeedingRoute" => (await _MFeedingRouteMaster.GetAll(x => x.Active.Value)).ToList().ToDropDown(nameof(MFeedingRouteMaster.FeedingRouteId), nameof(MFeedingRouteMaster.FeedingRouteName)),
                "FoodPreference" => (await _MFoodPreferenceMaster.GetAll(x => x.Active.Value)).ToList().ToDropDown(nameof(MFoodPreferenceMaster.FoodPreferenceId), nameof(MFoodPreferenceMaster.FoodPreferenceName)),
                "Allergy" => (await _MAllergyMaster.GetAll(x => x.Active.Value)).ToList().ToDropDown(nameof(MAllergyMaster.AllergyId), nameof(MAllergyMaster.AllergyName)),
                "MDietTypeMaster" => (await _MDietTypeMaster.GetAll(x => x.Active.Value)).ToList().ToDropDown(nameof(MDietTypeMaster.DietTypeId), nameof(MDietTypeMaster.DietName)),
                "MDietCategoryMaster" => (await _MDietCategoryMaster.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MDietCategoryMaster.DietCategoryId), nameof(MDietCategoryMaster.CategoryName)),
                "PatientPosition" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "PatientPosition")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "TypesOfOTLevel" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "TypesOfOTLevel")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "TypesOfFoodItemUnits" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "TypesOfFoodItemUnits")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "TypesOfSeverity" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "TypesOfSeverity")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "Route" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "Route")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "Nutritional_Status" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "Nutritional_Status")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "ASA_Grade" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "ASA_Grade")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),

                "Airway_class" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "Airway_class")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "Anaesthesia_Clearance" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "Anaesthesia_Clearance")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),

                "ActivityLevel" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "ActivityLevel")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "SmokingStatus" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "SmokingStatus")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "Method" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "Method")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "AbhaCity" => (await _IMCityService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MCityMaster.DistrictLgdcode), nameof(MCityMaster.CityName)),
                "AbhaState" => (await _IMStateService.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MStateMaster.StateCode), nameof(MStateMaster.StateName)),
                "Vaccineinformation" => (await _TVaccineInformation.GetAll(x => x.VaccineStatus.Value)).ToList().ToDropDown(nameof(TVaccineInformation.VaccineId), nameof(TVaccineInformation.VaccineName)),
                "LoginManager" => (await _LoginManager.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(LoginManager.UserId), nameof(LoginManager.UserName)),
                "MPhysioTherapy" => (await _MPhysioTherapy.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MPhysioTherapy.TherapyId), nameof(MPhysioTherapy.TherapyName)),
                "MPhysioProcedure" => (await _MPhysioProcedure.GetAll(x => x.IsActive.Value)).ToList().ToDropDown(nameof(MPhysioProcedure.ProcedureId), nameof(MPhysioProcedure.ProcedureName)),
                "PhysioRegistrationType" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "PhysioRegistration_Type")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "PhysioPriorities" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "Physio_Priorities")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "Physiostatus" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "Physio_status")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "PhysioAssessmentType" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "PhysioAssessment_Type")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "PhysioMobilityStatus" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "PhysioMobility_Status")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "PhysioMuscleStrength" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "PhysioMuscle_Strength")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "PhysioRangeOfMotion" => (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == "PhysioRangeOfMotion")).ToList().ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name)),
                "ExternalReferDoctor" => (await _TPrescription.GetAll(x => !string.IsNullOrEmpty(x.ExternalReferDoctor))).Select(x => x.ExternalReferDoctor.Trim()).Distinct().Select(x => new { ExternalReferDoctor = x }).ToList().ToDropDown("ExternalReferDoctor", "ExternalReferDoctor"),
                "PackageServiceNames" => (await _IMServiceService.GetAll(x => x.IsPackage == 1 && x.PackageType == null)).ToList().ToDropDown(nameof(ServiceMaster.ServiceId), nameof(ServiceMaster.ServiceName)),
                _ => new List<SelectListItem>()
            };
            return Result.Select(x => new { x.Value, x.Text }).ToResponse("Get Data Successfully."); 
        }


        [HttpGet]
        [AnyPermission(Permission = PagePermission.View)]
        [Route("getBindDropDownConstant")]
        public async Task<ActionResult> GetBindDropDownConstant(string vConstantType)
        {
            IList<SelectListItem> Result = (await _IMConstant.GetAll(x => x.IsActive.Value && x.ConstantType == vConstantType))
                .ToList()
                .ToDropDown(nameof(MConstant.ConstantId), nameof(MConstant.Name));
            return Result.Select(x => new { x.Value, x.Text }).ToResponse("Get Data Successfully.");
        }
    }

    internal class ApiControllerMessagetypesAttribute : Attribute
    {
    }
}