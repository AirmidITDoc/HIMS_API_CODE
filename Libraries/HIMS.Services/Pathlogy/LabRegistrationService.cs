using HIMS.Data;
using HIMS.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Services.Pathlogy
{
    public class LabRegistrationService : ILabRegistrationService
    {
        private readonly Data.Models.HIMSDbContext _context;
        public LabRegistrationService(HIMSDbContext HIMSDbContext)
        {
            _context = HIMSDbContext;
        }

        public virtual async Task InsertAsync(TLabPatientRegisteredMaster ObjTLabPatientRegisteredMaster, int UserId, string Username)
        {
            var lastSeqNoList = await _context.TLabPatientRegisteredMasters.Select(x => x.LabRequestNo).ToListAsync();

            int lastSeqNo = 0;

            if (lastSeqNoList.Any())
                lastSeqNo = lastSeqNoList.Where(x => int.TryParse(x, out _)).Select(x => int.Parse(x)).DefaultIfEmpty(0).Max();

            ObjTLabPatientRegisteredMaster.LabRequestNo = (lastSeqNo + 1).ToString();

            _context.TLabPatientRegisteredMasters.Add(ObjTLabPatientRegisteredMaster);
            await _context.SaveChangesAsync();
        }
    }
}
