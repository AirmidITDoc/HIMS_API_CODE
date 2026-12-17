using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Models;

namespace HIMS.Services.Pathlogy
{
    public interface IDoctorPhoneAppointmentSlotsService
    {
        Task<IPagedList<DoctorAppointmentSlotsListDto>> GetListAsync(GridRequestModel model);
        Task Insert(TDoctorAppointmentSlot model, int slotDuration, int currentUserId, string currentUserName);
    }
}
