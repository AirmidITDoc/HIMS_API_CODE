using HIMS.Data.Models;
using System.Threading.Tasks;

namespace HIMS.Services.OTManagment
{
    public partial interface IOTCheckListService
    {
        Task InsertAsync(TOtCheckList objTOtCheckList, int userId, string username);
        Task UpdateAsync(TOtCheckList objTOtCheckList, int userId, string username, string[]? ignoreColumns = null);
    }
}