using HIMS.Core.Domain.Grid;
using HIMS.Data.Models;

namespace HIMS.Services.Masters
{
    public interface IPhysioTherapyService
    {
        Task<IPagedList<MPhysioTherapy>> GetAllPagedAsync(GridRequestModel objGrid);
    }
}