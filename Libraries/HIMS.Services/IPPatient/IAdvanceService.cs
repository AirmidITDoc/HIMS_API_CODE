using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.IPPatient;
using HIMS.Data.DTO.OPPatient;
using HIMS.Data.Models;

namespace HIMS.Services.IPPatient
{
    public partial interface IAdvanceService
    {
        Task<IPagedList<AdvanceListDto>> GetAdvanceListAsync(GridRequestModel objGrid);
        Task<IPagedList<OPAdvanceListDto>> GetOPAdvanceListAsync(GridRequestModel objGrid);
        Task<IPagedList<RefundOfAdvanceListDto>> GetRefundOfAdvanceListAsync(GridRequestModel objGrid);
        Task<IPagedList<OPAdvanceRefundReceiptListDto>> GetOPRefundOfAdvanceListAsync(GridRequestModel objGrid);
        Task InsertAdvanceAsyncSP(AdvanceHeader objAdvanceHeader, AdvanceDetail objAdvanceDetail, Payment objpayment, List<TPayment> ObjTPayment, int CurrentUserId, string CurrentUserName);
        Task UpdateAdvanceSP(AdvanceHeader objAdvanceHeader, AdvanceDetail objAdvanceDetail, Payment objPayment, List<TPayment> ObjTPayment, int CurrentUserId, string CurrentUserName);

        Task<IPagedList<PatientWiseAdvanceListDto>> PatientWiseAdvanceList(GridRequestModel objGrid);

        Task<IPagedList<RefundOfAdvancesListDto>> GetAdvancesListAsync(GridRequestModel objGrid);
        Task<IPagedList<AdvanceRefundOPReceiptListDto>> RefundOfAdvbrowselist(GridRequestModel objGrid);
        Task<IPagedList<OPAdvanceReceiptDetailListDto>> OPDAdvanceReceiptList(GridRequestModel objGrid);


        Task IPInsertSP(Refund Objrefund, AdvanceHeader ObjAdvanceHeader, List<AdvRefundDetail> ObjadvRefundDetailList, List<AdvanceDetail> ObjAdvanceDetailList, Payment ObjPayment, List<TPayment> ObjTPayment ,int UserId, string UserName);
        Task UpdateAdvance(AdvanceDetail OBJAdvanceDetail, int CurrentUserId, string CurrentUserName);
        Task Cancel(AdvanceHeader ObjAdvanceHeader, long AdvanceDetailId, int CurrentUserId, string CurrentUserName);


    }
}
