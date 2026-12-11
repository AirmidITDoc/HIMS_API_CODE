using HIMS.Core.Domain.Dashboard;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Extensions;
using HIMS.Data.Models;
using HIMS.Services.Utilities;
using LinqToDB.SqlQuery;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;


namespace HIMS.Services.Pathlogy
{
    public class EstimateSerive : IEstimasteService
    {
        private readonly Data.Models.HIMSDbContext _context;
        public EstimateSerive(HIMSDbContext HIMSDbContext)
        {
            _context = HIMSDbContext;
        }
        public virtual async Task<IPagedList<PatientEstimateListDto>> EstimateListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<PatientEstimateListDto>(model, "ps_Rtrv_T_EstimatePatietwise");
        }

        public virtual async Task<IPagedList<PatientEstimateDetailsListDto>> EstimateDetailsListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<PatientEstimateDetailsListDto>(model, "ps_Rtrv_T_EstimateDetailsPatietwise");
        }


        public virtual async Task<IPagedList<EstimateDashboardListDto>> EstimateDashboardListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<EstimateDashboardListDto>(model, "ps_Rtrv_EstimateServiceSummary");
        }

        public virtual async Task<IPagedList<EstimateUnitWiseListDto>> EstimateUnitWiseListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<EstimateUnitWiseListDto>(model, "ps_Rtrv_T_EstimateDetailsUnitwise");
        }


        public virtual async Task InsertAsync(TEstimateHeader ObjTEstimateHeader, int UserId, string Username)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);

            {

                DateTime currentDate = AppTime.Now;

                string month = currentDate.ToString("MM");
                string year = currentDate.ToString("yy");

                string prefix = $"EST-{month}-{year}-";

                // Get last sequence number for current month and year
                var lastSeqNoStr = await _context.TEstimateHeaders
                    .Where(x => x.EstimateNo.StartsWith(prefix))
                    .OrderByDescending(x => x.EstimateNo)
                    .Select(x => x.EstimateNo)
                    .FirstOrDefaultAsync();

                int lastSeqNo = 0;

                if (!string.IsNullOrEmpty(lastSeqNoStr))
                {
                    string sequencePart = lastSeqNoStr.Substring(prefix.Length);
                    int.TryParse(sequencePart, out lastSeqNo);
                }

                // Generate next sequence number
                int newSeqNo = lastSeqNo + 1;

                ObjTEstimateHeader.EstimateNo = $"{prefix}{newSeqNo:D3}";

                ObjTEstimateHeader.CreatedBy = UserId;
                ObjTEstimateHeader.CreatedDate = AppTime.Now;

                _context.TEstimateHeaders.Add(ObjTEstimateHeader);
                await _context.SaveChangesAsync();

                scope.Complete();
            }      
        }
        public virtual async Task UpdateAsync(TEstimateHeader ObjTEstimateHeader, int CurrentUserId, string currentUserName, string[]? ignoreColumns = null)
        {
            using var scope = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted },
                TransactionScopeAsyncFlowOption.Enabled);

            long estimateId = ObjTEstimateHeader.EstimateId;
            var now = AppTime.Now;

           
            var oldDetails = await _context.TEstimateDetails
                .Where(x => x.EstimateId == estimateId)
                .ToListAsync();
            if (oldDetails.Count > 0)
                _context.TEstimateDetails.RemoveRange(oldDetails);
            await _context.SaveChangesAsync();

    
            _context.Attach(ObjTEstimateHeader);
            var headerEntry = _context.Entry(ObjTEstimateHeader);
            headerEntry.State = EntityState.Modified;

            ObjTEstimateHeader.ModifiedBy = CurrentUserId;
            ObjTEstimateHeader.ModifiedDate = now;

         
            var skip = new List<string>
    {
        nameof(TEstimateHeader.EstimateNo),
        nameof(TEstimateHeader.CreatedBy),
        nameof(TEstimateHeader.CreatedDate),
        nameof(TEstimateHeader.IsCancelled),
        nameof(TEstimateHeader.IsCancelledBy),
        nameof(TEstimateHeader.IsCancelledDate),
        nameof(TEstimateHeader.CancelledReason)
    };
            if (ignoreColumns?.Length > 0)
                skip.AddRange(ignoreColumns);

            foreach (var column in skip)
            {
                var prop = headerEntry.Properties.FirstOrDefault(p => p.Metadata.Name == column);
                if (prop != null)
                    prop.IsModified = false;
            }

        
            var minSqlDate = new DateTime(1753, 1, 1);
            foreach (var e in _context.ChangeTracker.Entries().ToList())
            {
                if (e.State != EntityState.Added) continue;

                foreach (var p in e.Properties)
                {
                    if (p.Metadata.ClrType == typeof(DateTime) &&
                        p.CurrentValue is DateTime dt && dt < minSqlDate)
                    {
                        p.CurrentValue = now;
                    }
                }
            }

            await _context.SaveChangesAsync();
            scope.Complete();
        }
        public virtual async Task Cancel(TEstimateHeader ObjTEstimateHeader, int UserId, string Username)
        {
            DatabaseHelper odal = new();
            string[] Entity = { "EstimateId", "IsCancelledBy", "CancelledReason" };
            var HEntity = ObjTEstimateHeader.ToDictionary();
            foreach (var rProperty in HEntity.Keys.ToList())
            {
                if (!Entity.Contains(rProperty))
                    HEntity.Remove(rProperty);
            }
            odal.ExecuteNonQuery("PS_Cancel_Estimate", CommandType.StoredProcedure, HEntity);
        }
    }
}
