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
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection());
                odal.SetTransaction(transaction.GetDbTransaction());

                // 1) Header (stored procedure)
                string[] AEntity = { "Opipid", "Opiptype", "OtbillDate", "OtbillTime", "OtbookingId",
            "SurgeryAmount", "DiscPerc", "DiscAmount", "EmgAmount", "HighRiskAmount",
            "SurgeryTotalAmount", "SurgeonId", "AnathesiaId", "CreatedBy","ChargeId" };

                var entity = objOTBilling.ToDictionary();
                foreach (var rProperty in entity.Keys.ToList())
                {
                    if (!AEntity.Contains(rProperty))
                        entity.Remove(rProperty);
                }
                entity.Add("Mode", "INSERT");

                string billingId = odal.ExecuteNonQueryNew("ps_Insert_Update_OT_Billing",
                    CommandType.StoredProcedure, "OTBillingId", entity);
                objOTBilling.OtbillingId = Convert.ToInt64(billingId);

                await _context.LogProcedureExecution(entity, nameof(TOtBilling),
                    objOTBilling.OtbillingId.ToInt(), Core.Domain.Logging.LogAction.Add,
                    CurrentUserId, CurrentUserName);

                // 2) Details (EF)
                foreach (var item in objOTBilling.TOtBillingDetails)
                    item.OtbillingId = objOTBilling.OtbillingId;

                _context.TOtBillingDetails.AddRange(objOTBilling.TOtBillingDetails);
                await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public virtual async Task Update(TOtBilling objOTBilling, int CurrentUserId, string CurrentUserName)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection());
                odal.SetTransaction(transaction.GetDbTransaction());

                // 1) Header (stored procedure)
                // "OtbillingId" (property cha nav, same casing) pahije. "OTBillingId" ne key remove hot hoti
                string[] AEntity = { "OtbillingId", "Opipid", "Opiptype", "OtbillDate", "OtbillTime", "OtbookingId",
            "SurgeryAmount", "DiscPerc", "DiscAmount", "EmgAmount", "HighRiskAmount",
            "SurgeryTotalAmount", "SurgeonId", "AnathesiaId", "CreatedBy","ChargeId" };

                var entity = objOTBilling.ToDictionary();
                foreach (var rProperty in entity.Keys.ToList())
                {
                    if (!AEntity.Contains(rProperty))
                        entity.Remove(rProperty);
                }
                entity.Add("Mode", "UPDATE");

                odal.ExecuteNonQuery("ps_Insert_Update_OT_Billing", CommandType.StoredProcedure, entity);
                await _context.LogProcedureExecution(entity, nameof(TOtBilling),
                    objOTBilling.OtbillingId.ToInt(), Core.Domain.Logging.LogAction.Edit,   // Add nahi, Edit
                    CurrentUserId, CurrentUserName);

                // 2) Details (EF)
                var existingDetails = await _context.TOtBillingDetails
                    .Where(x => x.OtbillingId == objOTBilling.OtbillingId)
                    .ToListAsync();

                var incomingDetails = objOTBilling.TOtBillingDetails ?? new List<TOtBillingDetail>();

                var incomingIds = incomingDetails
                    .Where(x => x.OtbillingDetId > 0)
                    .Select(x => x.OtbillingDetId)
                    .ToList();

                // DELETE: je incoming madhe nahit
                var deletedDetails = existingDetails.Where(x => !incomingIds.Contains(x.OtbillingDetId)).ToList();
                _context.TOtBillingDetails.RemoveRange(deletedDetails);

                // INSERT / UPDATE
                foreach (var item in incomingDetails)
                {
                    item.OtbillingId = objOTBilling.OtbillingId;
                    item.Otbilling = null; // header parat insert hou nye

                    if (item.OtbillingDetId > 0)
                    {
                        var existing = existingDetails.FirstOrDefault(x => x.OtbillingDetId == item.OtbillingDetId);
                        if (existing == null)
                            throw new InvalidOperationException($"Billing detail {item.OtbillingDetId} not found.");

                        // junya Created values japa, nahitar overwrite hotil
                        var createdBy = existing.CreatedBy;
                        var createdDate = existing.CreatedDate;

                        _context.Entry(existing).CurrentValues.SetValues(item);

                        existing.CreatedBy = createdBy;
                        existing.CreatedDate = createdDate;
                    }
                    else
                    {
                        _context.TOtBillingDetails.Add(item);
                    }
                }

                await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

    }
}
