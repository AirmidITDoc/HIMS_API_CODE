using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.OPPatient.PhysioTherapy;
using HIMS.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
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

        public async Task<List<long>> InsertAsync(List<TPhysioTreatmentSession> models, long userId, string userName)
        {
            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var currentDate = AppTime.Now;

            foreach (var item in models)
            {
                item.SessionId = 0;
                item.IsCancel = 0;
                item.CreatedBy = Convert.ToInt32(userId);
                item.CreatedDate = currentDate;
                item.ModifiedBy = null;
                item.ModifiedDate = null;
                item.IsCancelledBy = null;
                item.IsCancelledDateTime = null;
            }

            await _context.TPhysioTreatmentSessions.AddRangeAsync(models);
            await _context.SaveChangesAsync();

            var sessionIds = models.Select(x => x.SessionId).ToList();

            scope.Complete();

            return sessionIds;
        }

        // 2. UPDATE SESSION HEADER
        public async Task UpdateAsync(List<TPhysioTreatmentSession> models, long userId, string userName)
        {
            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var ids = models.Select(x => x.SessionId).ToList();

            var existingRecords = await _context.TPhysioTreatmentSessions
                .Where(x => ids.Contains(x.SessionId))
                .ToListAsync();

            if (existingRecords.Count != models.Count)
                throw new KeyNotFoundException("One or more session records were not found.");

            if (existingRecords.Any(x => x.IsCancel == 1))
                throw new InvalidOperationException("Cancelled sessions cannot be updated.");

            foreach (var item in models)
            {
                var existing = existingRecords.First(x => x.SessionId == item.SessionId);

                existing.PlanId = item.PlanId;
                existing.PhysioId = item.PhysioId;
                existing.SessionNo = item.SessionNo;
                existing.SessionDate = item.SessionDate;
                existing.TherapistId = item.TherapistId;
                existing.SessionStatus = item.SessionStatus;
                existing.PainScoreBefore = item.PainScoreBefore;
                existing.PainScoreAfter = item.PainScoreAfter;
                existing.PatientFeedback = item.PatientFeedback;
                existing.Remarks = item.Remarks;
                existing.UnitId = item.UnitId;

                existing.ModifiedBy = Convert.ToInt32(userId);
                existing.ModifiedDate = AppTime.Now;
            }

            await _context.SaveChangesAsync();

            scope.Complete();
        }

        // 3. INSERT SESSION DETAILS
        public async Task<List<long>> InsertDetailAsync(List<TPhysioTreatmentSessionDetail> models, long userId, string userName)
        {
            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var sessionIds = models.Select(x => x.SessionId).Distinct().ToList();

            var sessions = await _context.TPhysioTreatmentSessions
                .Where(x => sessionIds.Contains(x.SessionId))
                .ToListAsync();

            if (sessions.Count != sessionIds.Count)
                throw new KeyNotFoundException("One or more session records were not found.");

            if (sessions.Any(x => x.IsCancel == 1))
                throw new InvalidOperationException("Details cannot be added to a cancelled session.");

            foreach (var item in models)
            {
                item.SessionDetailId = 0;
                item.CreatedBy = userId;
                item.CreatedDate = AppTime.Now;
            }

            await _context.TPhysioTreatmentSessionDetails.AddRangeAsync(models);
            await _context.SaveChangesAsync();

            var detailIds = models.Select(x => x.SessionDetailId).ToList();

            scope.Complete();

            return detailIds;
        }

        // 4. UPDATE SESSION DETAILS
        public async Task UpdateDetailAsync(List<TPhysioTreatmentSessionDetail> models, long userId, string userName)
        {
            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var ids = models.Select(x => x.SessionDetailId).ToList();

            var existingDetails = await _context.TPhysioTreatmentSessionDetails
                .Where(x => ids.Contains(x.SessionDetailId))
                .ToListAsync();

            if (existingDetails.Count != models.Count)
                throw new KeyNotFoundException("One or more session detail records were not found.");

            var sessionIds = existingDetails.Select(x => x.SessionId).Distinct().ToList();

            var sessions = await _context.TPhysioTreatmentSessions
                .Where(x => sessionIds.Contains(x.SessionId))
                .ToListAsync();

            if (sessions.Any(x => x.IsCancel == 1))
                throw new InvalidOperationException("Details of a cancelled session cannot be updated.");

            foreach (var item in models)
            {
                var existing = existingDetails.First(x => x.SessionDetailId == item.SessionDetailId);

                // Do not change SessionId while updating details.
                existing.PlanDetailId = item.PlanDetailId;
                existing.ProcedureId = item.ProcedureId;
                existing.Duration = item.Duration;
                existing.Sets = item.Sets;
                existing.Repetitions = item.Repetitions;
                existing.IsPerformed = item.IsPerformed;
                existing.TherapistRemarks = item.TherapistRemarks;
            }

            await _context.SaveChangesAsync();

            scope.Complete();
        }

        // 5. CANCEL SESSION
        public async Task CancelAsync(long sessionId, string? cancelReason, long userId, string userName)
        {
            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var session = await _context.TPhysioTreatmentSessions
                .FirstOrDefaultAsync(x => x.SessionId == sessionId);

            if (session == null)
                throw new KeyNotFoundException("Session record not found.");

            if (session.IsCancel == 1)
                throw new InvalidOperationException("Session is already cancelled.");

            session.IsCancel = 1;
            session.IsCancelledBy = Convert.ToInt32(userId);
            session.IsCancelledDateTime = AppTime.Now;
            session.CancelReason = cancelReason;
            session.ModifiedBy = Convert.ToInt32(userId);
            session.ModifiedDate = AppTime.Now;

            await _context.SaveChangesAsync();

            scope.Complete();
        }
        public virtual async Task<IPagedList<PhysioTreatmentSessionHeaderListDto>> PhysioTreatmentSessionListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<PhysioTreatmentSessionHeaderListDto>(model, "ps_rtrv_PhysioTreatmentSessionHeader_List");
        }
        public virtual async Task<IPagedList<PhysioTreatmentSessionHeaderDetailDto>> PhysioTreatmentSessionDetailListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<PhysioTreatmentSessionHeaderDetailDto>(model, "ps_rtrv_PhysioTreatmentSessionDetail_List");
        }
        public async Task GenerateSessions(int PlanId, int CurrentUserId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection());
                odal.SetTransaction(transaction.GetDbTransaction());

                var param = new Dictionary<string, object>
                {
                    { "PlanId", PlanId },
                    { "CreatedBy", CurrentUserId }
                };

                odal.ExecuteNonQueryNew("ps_GeneratePhysioSessions", CommandType.StoredProcedure, "", param);

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task SaveSessionAsync(TPhysioTreatmentSession model, long userId, string userName)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required,new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted },TransactionScopeAsyncFlowOption.Enabled);

            var session = await _context.TPhysioTreatmentSessions.FirstOrDefaultAsync(x => x.SessionId == model.SessionId)
                ?? throw new KeyNotFoundException("Session record not found.");

            if (session.IsCancel == 1)
                throw new InvalidOperationException("Cancelled session cannot be updated.");

            session.SessionDate = model.SessionDate;
            session.TherapistId = model.TherapistId;
            session.SessionStatus = model.SessionStatus;
            session.PainScoreBefore = model.PainScoreBefore;
            session.PainScoreAfter = model.PainScoreAfter;
            session.PatientFeedback = model.PatientFeedback;
            session.Remarks = model.Remarks;
            session.ModifiedBy = Convert.ToInt32(userId);
            session.ModifiedDate = AppTime.Now;

            var oldDetails = await _context.TPhysioTreatmentSessionDetails.Where(x => x.SessionId == model.SessionId).ToListAsync();
            _context.TPhysioTreatmentSessionDetails.RemoveRange(oldDetails);

            var newDetails = model.TPhysioTreatmentSessionDetails.ToList();
            foreach (var d in newDetails)
            {
                d.SessionDetailId = 0;
                d.SessionId = model.SessionId;
            }
            _context.TPhysioTreatmentSessionDetails.AddRange(newDetails);

            await _context.SaveChangesAsync();  
            scope.Complete();
        }
    }
}