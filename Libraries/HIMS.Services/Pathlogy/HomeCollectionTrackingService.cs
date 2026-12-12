using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using HIMS.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HIMS.Services.Pathlogy
{
    public class HomeCollectionTrackingService : IHomeCollectionTrackingService
    {
        private readonly Data.Models.HIMSDbContext _context;
        public HomeCollectionTrackingService(HIMSDbContext HIMSDbContext)
        {
            _context = HIMSDbContext;
        }


        public virtual async Task InsertAsync(THomeCollectionTracking ObjTHomeCollectionTracking, int UserId, string Username)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
            {
                _context.THomeCollectionTrackings.Add(ObjTHomeCollectionTracking);
                await _context.SaveChangesAsync();

                scope.Complete();
            }
        }

        public virtual async Task UpdateAsync(THomeCollectionTracking ObjTHomeCollectionTracking, int UserId, string Username, string[]? ignoreColumns = null)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
            {
                // 1. Attach the entity without marking everything as modified
                _context.Attach(ObjTHomeCollectionTracking);
                _context.Entry(ObjTHomeCollectionTracking).State = EntityState.Modified;

                // 2. Ignore specific columns
                if (ignoreColumns?.Length > 0)
                {
                    foreach (var column in ignoreColumns)
                    {
                        _context.Entry(ObjTHomeCollectionTracking).Property(column).IsModified = false;
                    }
                }
               

                await _context.SaveChangesAsync();

                scope.Complete();
            }
        }
    }
}
