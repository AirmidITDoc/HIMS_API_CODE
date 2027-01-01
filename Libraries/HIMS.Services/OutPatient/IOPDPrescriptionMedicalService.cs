using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.OPPatient;
using HIMS.Data.Models;

namespace HIMS.Services.OutPatient
{
    public partial interface IOPDPrescriptionMedicalService
    {
        Task InsertPrescriptionSP(List<TPrescription> objTPrescription, VisitDetail ObjVisitDetail, List<TOprequestList> objTOprequestList, List<MOpcasepaperDignosisMaster> objmOpcasepaperDignosisMaster, TOpprescriptionTemplate objPrescriptionTemplate, int UserId, string UserName);
        Task<IPagedList<GetVisitInfoListDto>> GetListAsync(GridRequestModel objGrid);
        Task<IPagedList<OPRequestListFromEMRDto>> GetListAsyncE(GridRequestModel objGrid);

        Task<IPagedList<GetPrevVisitDiagnosisListDto>> VGetListAsync(GridRequestModel objGrid);

        Task<IPagedList<PrescriptionDetailsVisitWiseListDto>> GetListAsyncL(GridRequestModel objGrid);
        Task<IPagedList<GetLabInformationListDto>> GetListAsynL(GridRequestModel objGrid);


        Task<IPagedList<MOpcasepaperDignosisMaster>> GetDignosisListAsync(GridRequestModel objGrid);
        Task<IPagedList<OPRequestListDto>> TOprequestList(GridRequestModel objGrid);
        Task<IPagedList<OPrtrvDignosisListDto>> TDignosisrRtrvList(GridRequestModel objGrid);
        Task<IPagedList<getPrescriptionTemplateDetailsListDto>> TemplateDetailsList(GridRequestModel objGrid);
        Task UpdateAsync(TPrescription ObjTPrescription, int UserId, string Username);
        Task UpdateAsyncGeneric(TPrescription ObjTPrescription, int UserId, string Username);
        //Task<List<OPrtrvDignosisListDto>> GetOPrtrvDignosisList(string DescriptionType);
        Task<List<OPrtrvDignosisListDto>> GetDignosisListAsync(string DescriptionType);
        Task<List<PrescriptionDignosisListDto>> GetPrescriptionDignosisListAsync(string DescriptionType);

        Task<IPagedList<OPPrescriptionTemplateListDto>> OPPrescriptionTemplateList(GridRequestModel model);







    }
}
