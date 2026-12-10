using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.OPPatient.PhysioTherapy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Services.OPPatient
{
    public interface IPhysioRegistrationService
    {
        Task<IPagedList<PhysioRegistrationListDto>> PhysioRegistrationListAsync(GridRequestModel model);
        List<PhysioAutoCompleteDto> SearchPhysioRegistration(string str);

    }
}
