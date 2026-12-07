
using HIMS.Core;
using HIMS.Core.Infrastructure;
using HIMS.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

namespace HIMS.Services.OPPatient
{
    public class PhysioTreatmentSessionService : IPhysioTreatmentSessionService
    {
        private readonly HIMSDbContext _context;

        public PhysioTreatmentSessionService(HIMSDbContext context)
        {
            _context = context;
        }

        public async Task<long> InsertAsync(TPhysioTreatmentSession model, long userId, string userName)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required,new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },TransactionScopeAsyncFlowOption.Enabled);
            var now = AppTime.Now;
            model.CreatedBy = Convert.ToInt32(userId);
            model.CreatedDate = now;

            foreach (var detail in model.TPhysioTreatmentSessionDetails)
            {
                detail.SessionId = model.SessionId;
                detail.CreatedBy = userId;
                detail.CreatedDate = now;
            }

            _context.TPhysioTreatmentSessions.Add(model);
            await _context.SaveChangesAsync();
            scope.Complete();
            return model.SessionId;
        }

        public async Task UpdateAsync(TPhysioTreatmentSession model, long userId, string userName)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required,new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },TransactionScopeAsyncFlowOption.Enabled);

            var existing = await _context.TPhysioTreatmentSessions.FirstOrDefaultAsync(x => x.SessionId == model.SessionId);

            if (existing == null)
                throw new KeyNotFoundException("Treatment session not found.");

            var oldDetails = await _context.TPhysioTreatmentSessionDetails.Where(x => x.SessionId == model.SessionId).ToListAsync();

            if (oldDetails.Count > 0)
                _context.TPhysioTreatmentSessionDetails.RemoveRange(oldDetails);

            model.CreatedBy = existing.CreatedBy;
            model.CreatedDate = existing.CreatedDate;
            model.ModifiedBy = Convert.ToInt32(userId);
            model.ModifiedDate = AppTime.Now;

            _context.Entry(existing).CurrentValues.SetValues(model);

            foreach (var detail in model.TPhysioTreatmentSessionDetails)
            {
                detail.SessionDetailId = 0;
                detail.SessionId = model.SessionId;
                detail.CreatedBy = userId;
                detail.CreatedDate = model.ModifiedDate.Value;
            }

            await _context.SaveChangesAsync();

            _context.TPhysioTreatmentSessionDetails.AddRange(model.TPhysioTreatmentSessionDetails);
            await _context.SaveChangesAsync();

            scope.Complete();
        }
    }
}
