using HIMS.Core.Domain.Grid;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.OPPatient.PhysioTherapy;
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
    }
}
