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
    public class PhysioAssessmentService : IPhysioAssessmentService
    {
        public virtual async Task<IPagedList<PhysioAssessmentListDto>> PhysioAssessmentListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<PhysioAssessmentListDto>(model, "ps_rtrv_PhysioAssessment_List");
        }

        public virtual async Task<IPagedList<PhysioAssessmentByRegIdListDto>> PhysioAssessmentByRegIdAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<PhysioAssessmentByRegIdListDto>(model, "ps_Rtrv_T_PhysioAssessmentByRegId");
        }
    }
}
