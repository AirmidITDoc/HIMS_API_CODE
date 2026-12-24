using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.OPPatient.PhysioTherapy;
using HIMS.Data.Models;

namespace HIMS.Services.OPPatient
{
    public interface IPhysioTreatmentPlanService
    {
        Task<long> InsertAsync(TPhysioTreatmentPlan model, long userId, string userName);
        Task<IPagedList<PhysioTreatmentPlanListDto>> PhysioTreatmentPlanListAsync(GridRequestModel model);
        Task UpdateAsync(TPhysioTreatmentPlan model, long userId, string userName);
    }
}
