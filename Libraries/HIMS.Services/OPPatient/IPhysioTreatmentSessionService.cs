using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.OPPatient.PhysioTherapy;
using HIMS.Data.Models;

namespace HIMS.Services.OPPatient
{
    public interface IPhysioTreatmentSessionService
    {
        Task<List<long>> InsertAsync(List<TPhysioTreatmentSession> models, long userId, string userName);

        Task UpdateAsync(List<TPhysioTreatmentSession> models, long userId, string userName);

        Task<List<long>> InsertDetailAsync(List<TPhysioTreatmentSessionDetail> models, long userId, string userName);

        Task UpdateDetailAsync(List<TPhysioTreatmentSessionDetail> models, long userId, string userName);

        Task CancelAsync(long sessionId, string? cancelReason, long userId, string userName);
        Task<IPagedList<PhysioTreatmentSessionHeaderListDto>> PhysioTreatmentSessionListAsync(GridRequestModel model);
        Task<IPagedList<PhysioTreatmentSessionHeaderDetailDto>> PhysioTreatmentSessionDetailListAsync(GridRequestModel model);
        Task GenerateSessions(int PlanId, int CurrentUserId);
        Task SaveSessionAsync(TPhysioTreatmentSession model, long userId, string userName);

    }
}