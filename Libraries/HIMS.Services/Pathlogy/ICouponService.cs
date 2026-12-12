using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Services.Pathlogy
{
    public interface ICouponService
    {
        Task Insert(long BillNo, long OPIPID);
    }
}
