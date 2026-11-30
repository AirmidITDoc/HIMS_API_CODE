using HIMS.Core.Domain.Grid;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.OTManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Services.OTManagment
{
    public class OTBillingService : IOTBillingService
    {

        public virtual async Task<IPagedList<OTBillingListDto>> OTBillingListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<OTBillingListDto>(model, "ps_Rtrv_OT_BillingDetails");
        }

    }
}
