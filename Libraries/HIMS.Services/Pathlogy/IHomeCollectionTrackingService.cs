using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIMS.Data.Models;

namespace HIMS.Services.Pathlogy
{
    public partial interface IHomeCollectionTrackingService
    {
        Task InsertAsync(THomeCollectionTracking ObjTHomeCollectionTracking, int UserId, string Username);
        Task UpdateAsync(THomeCollectionTracking ObjTHomeCollectionTracking, int UserId, string Username, string[] strings);


    }
}
