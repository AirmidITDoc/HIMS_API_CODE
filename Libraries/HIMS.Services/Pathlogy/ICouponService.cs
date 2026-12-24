using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Services.Pathlogy
{
    public interface ICouponService
    {
        Task<IPagedList<CouponPatientListDto>> CouponPatientListAsync(GridRequestModel model);
        Task<IPagedList<CouponDetailListDto>> CouponDetailListAsync(GridRequestModel model);
        Task<IPagedList<CouponServiceDetailListDto>> CouponServiceDetailListAsync(GridRequestModel model);
        Task Insert(long BillNo, long OPIPID);
        Task Update(TChargesServiceDetDet ObjTChargesServiceDetDet, int UserId, string Username);
    }
}
