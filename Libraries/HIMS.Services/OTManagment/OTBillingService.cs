using HIMS.Core.Domain.Grid;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.OTManagement;
using HIMS.Data.Extensions;
using HIMS.Data.Models;
using HIMS.Services.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Services.OTManagment
{
    public class OTBillingService : IOTBillingService
    {

        private readonly HIMSDbContext _context;

        public OTBillingService(HIMSDbContext HIMSDbContext)
        {
            _context = HIMSDbContext;
        }

        public virtual async Task<IPagedList<OTBillingListDto>> OTBillingListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<OTBillingListDto>(model, "ps_Rtrv_OT_BillingDetails");
        }

        public virtual async Task Insert(TOtBilling objOTBilling, int CurrentUserId, string CurrentUserName)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
                odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

                // 1️⃣ Insert Sales Header
                string[] AEntity = { "Opipid", "Opiptype", "OtbillDate", "OtbillTime", "OtbookingId", "SurgeryAmount", "DiscPerc", "DiscAmount", 
                    "EmgAmount", "HighRiskAmount", "SurgeryTotalAmount", "SurgeonId", "AnathesiaId", "CreatedBy"};
                var entity = objOTBilling.ToDictionary();

                foreach (var rProperty in entity.Keys.ToList())
                {
                    if (!AEntity.Contains(rProperty))
                        entity.Remove(rProperty);
                }
                // Add Mode parameter
                entity.Add("Mode", "INSERT");

                string SalesId = odal.ExecuteNonQueryNew("ps_Insert_Update_OT_Billing", CommandType.StoredProcedure, "OTBillingId", entity);
                objOTBilling.OtbillingId = Convert.ToInt32(SalesId);
                await _context.LogProcedureExecution(entity, nameof(TOtBilling), objOTBilling.OtbillingId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

                // 2️⃣ Insert Sales Details (EF)
                foreach (var item in objOTBilling.TOtBillingDetails)
                    item.OtbillingId = objOTBilling.OtbillingId;

                _context.TOtBillingDetails.AddRange(objOTBilling.TOtBillingDetails);
                await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);

                await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);
                //Commit if all good
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                //Rollback on error
                await transaction.RollbackAsync();
                throw;
            }
        }

        public virtual async Task Update(TOtBilling objOTBilling, int CurrentUserId, string CurrentUserName)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
                odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

                // 1️⃣ Insert Sales Header
                string[] AEntity = { "Opipid", "Opiptype", "OtbillDate", "OtbillTime", "OtbookingId", "SurgeryAmount", "DiscPerc", "DiscAmount",
                    "EmgAmount", "HighRiskAmount", "SurgeryTotalAmount", "SurgeonId", "AnathesiaId", "CreatedBy","OTBillingId"};
                var entity = objOTBilling.ToDictionary();

                foreach (var rProperty in entity.Keys.ToList())
                {
                    if (!AEntity.Contains(rProperty))
                        entity.Remove(rProperty);
                }
                // Add Mode parameter
                entity.Add("Mode", "UPDATE");

                odal.ExecuteNonQuery("ps_Insert_Update_OT_Billing", CommandType.StoredProcedure, entity);
                await _context.LogProcedureExecution(entity, nameof(TOtBilling), objOTBilling.OtbillingId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

                // 2️⃣ Udpate OT Billing Details (EF)

                var existingDetails = await _context.TOtBillingDetails.Where(x => x.OtbillingId == objOTBilling.OtbillingId).ToListAsync();

                var incomingDetails = objOTBilling.TOtBillingDetails ?? new List<TOtBillingDetail>();

                // Incoming detail IDs
                var incomingIds = incomingDetails.Where(x => x.OtbillingDetId > 0).Select(x => x.OtbillingDetId).ToList();

                // 1. DELETE removed details
                var deletedDetails = existingDetails.Where(x => !incomingIds.Contains(x.OtbillingDetId)).ToList();

                _context.TOtBillingDetails.RemoveRange(deletedDetails);

                // 2. INSERT / UPDATE
                foreach (var item in incomingDetails)
                {
                    item.OtbillingId = objOTBilling.OtbillingId;

                    if (item.OtbillingDetId > 0)
                    {
                        // UPDATE existing record
                        var existing = existingDetails.FirstOrDefault(x => x.OtbillingDetId == item.OtbillingDetId);

                        if (existing != null)
                        {
                            _context.Entry(existing).CurrentValues.SetValues(item);
                        }
                    }
                    else
                    {
                        // INSERT new record
                        _context.TOtBillingDetails.Add(item);
                    }
                }
                await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);

                //Commit if all good
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                //Rollback on error
                await transaction.RollbackAsync();
                throw;
            }
        }


    }
}
