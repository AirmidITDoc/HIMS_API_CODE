using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.OTManagement;
using HIMS.Data.Models;
using HIMS.Services.Utilities;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Transactions;

namespace HIMS.Services.OTManagment
{
    public class OTCheckListService : IOTCheckListService
    {
        private readonly HIMSDbContext _context;

        public OTCheckListService(HIMSDbContext context)
        {
            _context = context;
        }


        public virtual async Task<IPagedList<TOtCheckListDto>> TOtCheckListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<TOtCheckListDto>(model, "ps_rtrv_OTChecklist");
        }

        public virtual async Task InsertAsync(TOtCheckList objTOtCheckList, int userId, string username)
        {
            using var scope = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted },
                TransactionScopeAsyncFlowOption.Enabled);

            objTOtCheckList.CreatedBy = userId;
            objTOtCheckList.CreatedDate = AppTime.Now;

            _context.TOtCheckLists.Add(objTOtCheckList);
            await _context.SaveChangesAsync();

            // Update Patient Workflow Action
            var workflowAction = await _context.TPatientWorkflowActions.FirstOrDefaultAsync(x => x.Opipid == objTOtCheckList.Opipid && x.Opiptype == objTOtCheckList.Opiptype && x.WorkflowId == 1);

            if (workflowAction != null)
            {
                workflowAction.ActionStatus = "Completed";
                workflowAction.ModifiedBy = userId;
                workflowAction.ModifiedDate = AppTime.Now;

                await _context.SaveChangesAsync();
            }
            scope.Complete();
        }

        public virtual async Task UpdateAsync(TOtCheckList objTOtCheckList, int userId, string username, string[]? ignoreColumns = null)
        {
            using var scope = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted },
                TransactionScopeAsyncFlowOption.Enabled);

            _context.Attach(objTOtCheckList);
            var entry = _context.Entry(objTOtCheckList);
            entry.State = EntityState.Modified;

            if (ignoreColumns?.Length > 0)
            {
                foreach (var column in ignoreColumns)
                {
                    entry.Property(column).IsModified = false;
                }
            }

            objTOtCheckList.ModifiedBy = userId;
            objTOtCheckList.ModifiedDate = AppTime.Now;

            await _context.SaveChangesAsync();
            var workflowAction = await _context.TPatientWorkflowActions.FirstOrDefaultAsync(x => x.Opipid == objTOtCheckList.Opipid && x.Opiptype == objTOtCheckList.Opiptype && x.WorkflowId == 1);

            if (workflowAction != null)
            {
                workflowAction.ActionStatus = "Completed";
                workflowAction.ModifiedBy = userId;
                workflowAction.ModifiedDate = AppTime.Now;

                await _context.SaveChangesAsync();
            }
            scope.Complete();
        }
    }
}