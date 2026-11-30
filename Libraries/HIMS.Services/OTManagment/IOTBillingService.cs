using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.OTManagement;
using HIMS.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Services.OTManagment
{
    public partial interface IOTBillingService
    {
        Task<IPagedList<OTBillingListDto>> OTBillingListAsync(GridRequestModel objGrid);
        Task Insert(TOtBilling objOTBilling, int CurrentUserId, string CurrentUserName);
        Task Update(TOtBilling objOTBilling, int CurrentUserId, string CurrentUserName);
    }



}
