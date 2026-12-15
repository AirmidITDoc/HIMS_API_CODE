using HIMS.Data.DataProviders;
using HIMS.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Services.Pathlogy
{
    public class CouponService : ICouponService
    {
        private readonly HIMSDbContext _context;

        public CouponService(HIMSDbContext context)
        {
            _context = context;
        }
        public virtual async Task Insert(long BillNo, long OPIPID)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection());
                odal.SetTransaction(transaction.GetDbTransaction());

                var parameters = new Dictionary<string, object>
                    {
                        { "BillNo", BillNo },
                        { "OPIPID", OPIPID }
                    };

                odal.ExecuteNonQueryNew("ps_Generate_Insert_ChargesServiceDetails", CommandType.StoredProcedure, "", parameters);

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
