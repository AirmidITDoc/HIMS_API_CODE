using HIMS.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Services.Pathlogy
{
    public interface ILabRegistrationService
    {
        Task InsertAsync(TLabPatientRegisteredMaster ObjTLabPatientRegisteredMaster, int UserId, string Username);
    }
}
