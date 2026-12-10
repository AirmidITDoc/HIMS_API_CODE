using HIMS.Core.Domain.Grid;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.OPPatient.PhysioTherapy;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Services.OPPatient
{

    public class PhysioRegistrationService : IPhysioRegistrationService
    {
        public virtual async Task<IPagedList<PhysioRegistrationListDto>> PhysioRegistrationListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<PhysioRegistrationListDto>(model, "ps_rtrv_PhysioRegistration_List");
        }
        public List<PhysioAutoCompleteDto> SearchPhysioRegistration(string str)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[1];

            para[0] = new SqlParameter("@SearchText", str);

            List<PhysioAutoCompleteDto> lstServiceList =sql.FetchListBySP<PhysioAutoCompleteDto>("ps_SearchPhysioRegistration", para);

            return lstServiceList;
        }
    }
}
