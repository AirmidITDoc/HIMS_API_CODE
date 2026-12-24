using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.OPPatient.PhysioTherapy;
using HIMS.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

namespace HIMS.Services.OPPatient
{
    public class PhysioTreatmentPlanService : IPhysioTreatmentPlanService
    {
        private readonly HIMSDbContext _context;

        public PhysioTreatmentPlanService(HIMSDbContext context)
        {
            _context = context;
        }

        public virtual async Task<IPagedList<PhysioTreatmentPlanListDto>> PhysioTreatmentPlanListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<PhysioTreatmentPlanListDto>(model, "ps_rtrv_PhysioTreatmentList");
        }
        public async Task<long> InsertAsync(TPhysioTreatmentPlan model, long userId, string userName)
        {
            using var scope = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
                TransactionScopeAsyncFlowOption.Enabled);

            var now = AppTime.Now;
            if (string.IsNullOrWhiteSpace(model.PlanNo))
            {
                string prefix = $"PTP-{now:MM}-{now:yy}-";
                string? lastPlanNo = await _context.TPhysioTreatmentPlans
                    .Where(x => x.PlanNo.StartsWith(prefix))
                    .OrderByDescending(x => x.PlanNo)
                    .Select(x => x.PlanNo)
                    .FirstOrDefaultAsync();

                int lastNumber = 0;
                if (!string.IsNullOrWhiteSpace(lastPlanNo))
                    int.TryParse(lastPlanNo[prefix.Length..], out lastNumber);

                model.PlanNo = $"{prefix}{lastNumber + 1:D3}";
            }

            model.CreatedBy = userId;
            model.CreatedDate = AppTime.Now;
            foreach (var detail in model.TPhysioTreatmentPlanDetails)
            {
                detail.PlanId = model.PlanId;
                detail.IsActive = true;
                detail.CreatedBy = userId;
                detail.CreatedDate = AppTime.Now;
            }

            _context.TPhysioTreatmentPlans.Add(model);
            await _context.SaveChangesAsync();
            scope.Complete();
            return model.PlanId;
        }

        public async Task UpdateAsync(TPhysioTreatmentPlan model, long userId, string userName)
        {
            using var scope = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
                TransactionScopeAsyncFlowOption.Enabled);

            var existing = await _context.TPhysioTreatmentPlans
                .FirstOrDefaultAsync(x => x.PlanId == model.PlanId);
            if (existing == null)
                throw new KeyNotFoundException("Treatment plan not found.");

            var oldDetails = await _context.TPhysioTreatmentPlanDetails
                .Where(x => x.PlanId == model.PlanId)
                .ToListAsync();
            if (oldDetails.Count > 0)
                _context.TPhysioTreatmentPlanDetails.RemoveRange(oldDetails);

            model.PlanNo = existing.PlanNo;
            model.CreatedBy = existing.CreatedBy;
            model.CreatedDate = existing.CreatedDate;
            model.ModifiedBy = userId;
            model.ModifiedDate = AppTime.Now;

            _context.Entry(existing).CurrentValues.SetValues(model);
            foreach (var detail in model.TPhysioTreatmentPlanDetails)
            {
                detail.PlanDetailId = 0;
                detail.PlanId = model.PlanId;
                detail.IsActive = true;
                detail.CreatedBy = userId;
                detail.CreatedDate = model.ModifiedDate.Value;
                detail.ModifiedBy = null;
                detail.ModifiedDate = null;
            }

            await _context.SaveChangesAsync();
            _context.TPhysioTreatmentPlanDetails.AddRange(model.TPhysioTreatmentPlanDetails);
            await _context.SaveChangesAsync();
            scope.Complete();
        }
    }
}
