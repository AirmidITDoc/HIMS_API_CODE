using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.OTManagement;
using HIMS.Data.Models;
using System.Threading.Tasks;

namespace HIMS.Services.OTManagment
{
    public partial interface IOTCheckListService
    {
        Task<IPagedList<TOtCheckListDto>> TOtCheckListAsync(GridRequestModel objGrid);

        Task InsertAsync(TOtCheckList objTOtCheckList, int userId, string username);
        Task UpdateAsync(TOtCheckList objTOtCheckList, int userId, string username, string[]? ignoreColumns = null);
    }
}