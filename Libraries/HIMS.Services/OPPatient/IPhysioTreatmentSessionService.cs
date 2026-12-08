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
    }
}