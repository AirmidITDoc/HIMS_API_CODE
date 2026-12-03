using HIMS.Data.Models;

namespace HIMS.Services.OPPatient
{
    public interface IPhysioTreatmentPlanService
    {
        Task<long> InsertAsync(TPhysioTreatmentPlan model, long userId, string userName);
        Task UpdateAsync(TPhysioTreatmentPlan model, long userId, string userName);
    }
}
