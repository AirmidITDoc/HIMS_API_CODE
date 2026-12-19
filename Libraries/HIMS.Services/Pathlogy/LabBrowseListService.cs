using HIMS.Core.Domain.Grid;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.Inventory;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Models;
using HIMS.Services.OTManagment;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Services.Pathlogy
{
    public class LabBrowseListService : ILabBrowseListService
    {
        private readonly Data.Models.HIMSDbContext _context;
        public LabBrowseListService(HIMSDbContext HIMSDbContext)
        {
            _context = HIMSDbContext;
        }

        public virtual async Task<IPagedList<LabBrowsListDto>> GetLabListListAsync(GridRequestModel model, long UnitId)
        {
            var extraParams = new List<SqlParameter>
            {
                new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId }
            };
            return await DatabaseHelper.GetGridDataBySp<LabBrowsListDto>(model, "ps_Rtrv_BrowseLABBill_Pagi", extraParams);
        }


        public virtual async Task<IPagedList<LabBrowsePaymentListDto>> GetLabPaymentListListAsync(GridRequestModel model, long UnitId)
        {
            var extraParams = new List<SqlParameter>
            {
                new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId }
            };
            return await DatabaseHelper.GetGridDataBySp<LabBrowsePaymentListDto>(model, "ps_Rtrv_BrowseLabPaymentList", extraParams);
        }

        public virtual async Task<IPagedList<LabBrowseRefundListDto>> GetLabRefundListListAsync(GridRequestModel model, long UnitId)
        {
            var extraParams = new List<SqlParameter>
            {
                new SqlParameter("@UnitId", SqlDbType.BigInt) { Value = UnitId }
            };
            return await DatabaseHelper.GetGridDataBySp<LabBrowseRefundListDto>(model, "ps_Rtrv_BrowseLABRefundBillList", extraParams);
        }

    }

}
