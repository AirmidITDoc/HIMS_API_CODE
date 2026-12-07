
using HIMS.Data.Models;

namespace HIMS.Services.OPPatient
{
    public interface IPhysioTreatmentSessionService
    {
        Task<long> InsertAsync(TPhysioTreatmentSession model, long userId, string userName);
        Task UpdateAsync(TPhysioTreatmentSession model, long userId, string userName);
    }
}
