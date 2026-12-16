using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.OPPatient;
using HIMS.Data.DTO.OTManagement;
using HIMS.Data.Models;

namespace HIMS.Services.OTManagment
{
    public partial interface IOTService
    {
        Task<IPagedList<OTReservationListDto>> GetListOtReservationAsync(GridRequestModel objGrid);
        Task<IPagedList<ReservationSurgeryDetailListDto>> OTreservationGetListAsync(GridRequestModel objGrid);

        Task<IPagedList<OtListCalendarDto>> OTreservationListAsync(GridRequestModel objGrid);
        Task<IPagedList<OTbillTemplatedetaillistDTO>> OTbillTemplatedetaillistAsync(GridRequestModel objGrid);
        Task<IPagedList<WorkflowInfolistDto>> WorkflowInfoList(GridRequestModel objGrid);


        Task<IPagedList<requestAttendentListDto>> OTGetListAsync(GridRequestModel objGrid);
        Task InsertAsync(TOtReservation OBJTOtbooking, int UserId, string Username);
        void InsertSP(TOtReservationHeader ObjTOtReservation, int UserId, string Username);
        Task UpdateSP(TOtReservationHeader ObjTOtReservation, int UserId, string Username);
        Task<List<OtCalendarDto>> GetAppoinments(int OtTable, DateTime FromDate, DateTime ToDate);
        Task UpdateAsync(TOtReservation OBJTOtbooking, int UserId, string Username);
        void Cancel(TOtReservationHeader objTOtReservation, int UserId, string Username);
        Task<TOtReservation?> GetByIdAsync(int id);
        List<OTRequestDetailsListSearchDto> SearchPatient(string Keyword);
        Task InsertAsync(TOtReservationHeader ObjTOtReservationHeader, int UserId, string Username);
        Task UpdateAsync(TOtReservationHeader ObjTOtReservationHeader, int UserId, string Username, string[]? references);
        Task<List<ReservationDiagnosisListDto>> GetDiagnosisListAsync(string descriptionType);
        Task InsertAsync(TOtReservationCheckInOut objTOtReservationCheckInOut, int UserId, string Username);
        Task UpdateAsync(TOtReservationCheckInOut objTOtReservationCheckInOut, int UserId, string Username, string[]? references);




    }
}
