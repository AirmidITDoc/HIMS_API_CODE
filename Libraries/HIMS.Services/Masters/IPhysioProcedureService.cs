using HIMS.Core.Domain.Grid;
using HIMS.Data.Models;

namespace HIMS.Services.Masters
{
    public interface IPhysioProcedureService
    {
        Task<IPagedList<MPhysioProcedure>> GetAllPagedAsync(GridRequestModel objGrid);
    }
}
