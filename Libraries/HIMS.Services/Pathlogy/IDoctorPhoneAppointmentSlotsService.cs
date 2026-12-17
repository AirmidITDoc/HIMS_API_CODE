using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Models;

namespace HIMS.Services.Pathlogy
{
    public interface IDoctorPhoneAppointmentSlotsService
    {
        Task<IPagedList<DoctorAppointmentSlotsListDto>> GetListAsync(GridRequestModel model);
        Task Insert(TDoctorPhoneAppointmentSlot Obj, int SlotDuration, int CurrentUserId, string CurrentUserName);
        Task Cancel(TDoctorPhoneAppointmentSlot Obj, int CurrentUserId, string CurrentUserName);
    }
}
