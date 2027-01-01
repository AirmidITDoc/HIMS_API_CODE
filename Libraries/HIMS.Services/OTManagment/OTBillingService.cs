using HIMS.Core.Domain.Grid;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.Administration;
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

        public virtual async Task Insert(TOtBilling objOTBilling, int CurrentUserId, string CurrentUserName, List<TOtBillingDoctorInfo>? doctorInfos = null)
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

                // 3) Doctor info (stored procedure, in loop)  <-- NEW BLOCK
                if (doctorInfos != null && doctorInfos.Count > 0)
                {
                    string[] ADocEntity = { "Opipid", "Opiptype", "OtbillingDetId", "OtbillingId","SurgeryId", "ServiceId", "DoctorId", "NetAmount", "IsPrimary", "CreatedBy", "DoctorPercentage", "DoctorShareAmt" };

                    foreach (var doc in doctorInfos)
                    {
                        doc.OtbillingId = objOTBilling.OtbillingId;
                        doc.Opipid = objOTBilling.Opipid;
                        doc.Opiptype = objOTBilling.Opiptype;

                        var detail = objOTBilling.TOtBillingDetails.FirstOrDefault(d =>d.OtbillingId == doc.OtbillingId && d.SurgeryId == doc.SurgeryId && d.ServiceId == doc.ServiceId);

                        if (detail == null)
                            throw new InvalidOperationException(
                                $"No billing detail found for OtbillingId {doc.OtbillingId}, SurgeryId {doc.SurgeryId}, ServiceId {doc.ServiceId}.");

                        doc.OtbillingDetId = detail.OtbillingDetId;
                        var docEntity = doc.ToDictionary();
                        foreach (var key in docEntity.Keys.ToList())
                        {
                            if (!ADocEntity.Contains(key))
                                docEntity.Remove(key);
                        }
                        docEntity.Add("Mode", "INSERT");
                        string docId = odal.ExecuteNonQueryNew("ps_Insert_Update_OT_BillingDoctorInfo", CommandType.StoredProcedure, "OTBillDetDetId", docEntity);
                        doc.OtbillDetDetId = Convert.ToInt64(docId);
                        await _context.LogProcedureExecution(docEntity, nameof(TOtBillingDoctorInfo),doc.OtbillDetDetId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);
                    }
                }
                await transaction.CommitAsync();   
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public virtual async Task Update(TOtBilling objOTBilling, int CurrentUserId, string CurrentUserName,
            List<TOtBillingDoctorInfo>? doctorInfos = null)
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

                var incomingDocIds = (doctorInfos ?? new List<TOtBillingDoctorInfo>())
                .Where(x => x.OtbillDetDetId > 0)
                .Select(x => x.OtbillDetDetId)
                .ToList();

                var deletedDocs = await _context.TOtBillingDoctorInfos
                    .Where(x => x.OtbillingId == objOTBilling.OtbillingId
                             && !incomingDocIds.Contains(x.OtbillDetDetId))
                    .ToListAsync();

                if (deletedDocs.Any())
                {
                    _context.TOtBillingDoctorInfos.RemoveRange(deletedDocs);
                    await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);
                }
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

                if (doctorInfos != null && doctorInfos.Count > 0)
                {
                    string[] ADocEntity = { "OtbillDetDetId", "Opipid", "Opiptype", "OtbillingDetId", "OtbillingId","SurgeryId", "ServiceId", "DoctorId", "NetAmount", "IsPrimary", "CreatedBy", "DoctorPercentage", "DoctorShareAmt" };

                    foreach (var doc in doctorInfos)
                    {
                        doc.OtbillingId = objOTBilling.OtbillingId;
                        doc.Opipid = objOTBilling.Opipid;
                        doc.Opiptype = objOTBilling.Opiptype;

                        var docEntity = doc.ToDictionary();
                        foreach (var key in docEntity.Keys.ToList())
                            if (!ADocEntity.Contains(key))
                                docEntity.Remove(key);

                        if (doc.OtbillDetDetId == 0)
                        {
                            docEntity.Remove("OtbillDetDetId");
                            docEntity.Add("Mode", "INSERT");

                            string docId = odal.ExecuteNonQueryNew("ps_Insert_Update_OT_BillingDoctorInfo",CommandType.StoredProcedure, "OTBillDetDetId", docEntity);
                            doc.OtbillDetDetId = Convert.ToInt64(docId);
                            await _context.LogProcedureExecution(docEntity, nameof(TOtBillingDoctorInfo),doc.OtbillDetDetId.ToInt(), Core.Domain.Logging.LogAction.Add,CurrentUserId, CurrentUserName);
                        }
                        else
                        {
                            docEntity.Add("Mode", "UPDATE");
                            odal.ExecuteNonQuery("ps_Insert_Update_OT_BillingDoctorInfo",CommandType.StoredProcedure, docEntity);
                            await _context.LogProcedureExecution(docEntity, nameof(TOtBillingDoctorInfo),doc.OtbillDetDetId.ToInt(), Core.Domain.Logging.LogAction.Edit,CurrentUserId, CurrentUserName);
                        }
                    }
                }
                await transaction.CommitAsync();   
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public virtual async Task<IPagedList<OtBillingDoctorInfoListDto>> OtBillingDoctorInfoListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<OtBillingDoctorInfoListDto>(model, "ps_rtrv_OT_BillingDoctorInfo_List");
        }

    }
}
