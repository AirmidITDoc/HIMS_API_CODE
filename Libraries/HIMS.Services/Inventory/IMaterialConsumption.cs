using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.Inventory;
using HIMS.Data.Models;

namespace HIMS.Services.Inventory
{
    public partial interface IMaterialConsumption
    {
        Task<IPagedList<MaterialConsumptionListDto>> MaterialConsumptionList(GridRequestModel objGrid);

        Task<IPagedList<MaterialConsumDetailListDto>> MaterialConsumptiondetailList(GridRequestModel objGrid);
        Task InsertAsync(TMaterialConsumptionHeader ObjTMaterialConsumptionHeader, List<TCurrentStock> ObjTCurrentStock, int UserId, string Username);
        Task UpdateAsync(TMaterialConsumptionHeader obj, List<TCurrentStock> stock, int UserId, string Username);
    }
}
