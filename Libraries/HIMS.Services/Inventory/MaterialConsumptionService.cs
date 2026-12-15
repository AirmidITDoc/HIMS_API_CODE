using HIMS.Core.Domain.Grid;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.Inventory;
using HIMS.Data.Models;
using HIMS.Services.Utilities;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using System.Data;
using HIMS.Data.Extensions;

namespace HIMS.Services.Inventory
{
    public class MaterialConsumptionService : IMaterialConsumption
    {
        private readonly Data.Models.HIMSDbContext _context;
        public MaterialConsumptionService(HIMSDbContext HIMSDbContext)
        {
            _context = HIMSDbContext;
        }
        public virtual async Task<IPagedList<MaterialConsumptionListDto>> MaterialConsumptionList(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<MaterialConsumptionListDto>(model, "Rtrv_MaterialConsumption_ByName");
        }

        public virtual async Task<IPagedList<MaterialConsumDetailListDto>> MaterialConsumptiondetailList(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<MaterialConsumDetailListDto>(model, "m_Rtrv_MaterialConsumptionDetails_ByName");
        }


        //public virtual async Task InsertAsync(TMaterialConsumptionHeader ObjTMaterialConsumptionHeader, List<TMaterialConsumptionDetail> ObjTMaterialConsumptionDetail, int UserId, string Username)
        //{
        //    //Add header table records
        //    DatabaseHelper odal = new();
        //    string[] rEntity = { "ConsumptionNo", "UpdatedBy", "AdmId" };
        //    var entity = ObjTMaterialConsumptionHeader.ToDictionary();
        //    foreach (var rProperty in rEntity)
        //    {
        //        entity.Remove(rProperty);
        //    }
        //    string VMaterialConsumptionId = odal.ExecuteNonQuery("PS_insert_MaterialConsumption_1", CommandType.StoredProcedure, "MaterialConsumptionId", entity);
        //    ObjTMaterialConsumptionHeader.MaterialConsumptionId = Convert.ToInt32(VMaterialConsumptionId);


        //    string[] MEntity = { "MaterialConDetId", "AdmId", };
        //    var rentity = ObjTMaterialConsumptionDetail.ToDictionary();
        //    foreach (var rProperty in MEntity)
        //    {
        //        rentity.Remove(rProperty);
        //    }
        //    odal.ExecuteNonQuery("PS_insert_IMaterialConsumptionDetails", CommandType.StoredProcedure, rentity);


        //}

        public virtual async Task InsertAsync(TMaterialConsumptionHeader ObjTMaterialConsumptionHeader, List<TCurrentStock> ObjTCurrentStock, int UserId, string Username)
        {
            // Begin Transaction
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
                odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

                string[] rEntity = { "TMaterialConsumptionDetails","CreatedDate", "ModifiedBy", "ModifiedDate" };
            var entity = ObjTMaterialConsumptionHeader.ToDictionary();
            foreach (var rProperty in rEntity)
            {
                entity.Remove(rProperty);
            }
            string vMaterialConsumptionId = odal.ExecuteNonQuery("ps_insert_MaterialConsumption_1", CommandType.StoredProcedure, "MaterialConsumptionId", entity);
            ObjTMaterialConsumptionHeader.MaterialConsumptionId = Convert.ToInt32(vMaterialConsumptionId);
           await _context.LogProcedureExecution(entity, nameof(TMaterialConsumptionHeader), ObjTMaterialConsumptionHeader.MaterialConsumptionId.ToInt(), Core.Domain.Logging.LogAction.Add, UserId, Username);

                // Add details table records
                foreach (var objissue in ObjTMaterialConsumptionHeader.TMaterialConsumptionDetails)
            {
                objissue.MaterialConsumptionId = ObjTMaterialConsumptionHeader.MaterialConsumptionId;
            }
            _context.TMaterialConsumptionDetails.AddRange(ObjTMaterialConsumptionHeader.TMaterialConsumptionDetails);
            await _context.SaveChangesAsync(UserId, Username);
            foreach (var item in ObjTCurrentStock)
            {
                string[] CEntity = { "StockId", "OpeningBalance", "ReceivedQty", "BalanceQty", "UnitMrp", "PurchaseRate", "LandedRate", "VatPercentage", "BatchNo", "BatchExpDate", "PurUnitRate", "PurUnitRateWf", "Cgstper", "Sgstper", "Igstper", "BarCodeSeqNo", "GrnRetQty", "IssDeptQty" };
                var Centity = item.ToDictionary();
                foreach (var rProperty in CEntity)
                {
                    Centity.Remove(rProperty);
                }
                odal.ExecuteNonQuery("ps_Upd_T_Curstk_MatC_1", CommandType.StoredProcedure, Centity);
                await _context.LogProcedureExecution(Centity, nameof(AddCharge), item.StockId.ToInt(), Core.Domain.Logging.LogAction.Add, UserId, Username);

                }
                await _context.SaveChangesAsync(UserId, Username);
                // Commit Transaction
                await transaction.CommitAsync();

            }
            catch (Exception)
            {
                // Rollback Transaction
                await transaction.RollbackAsync();
                throw;
            }
        }

        public virtual async Task UpdateAsync(TMaterialConsumptionHeader ObjTMaterialConsumptionHeader,
                                      List<TCurrentStock> ObjTCurrentStock,
                                      int UserId, string Username)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection());
                odal.SetTransaction(transaction.GetDbTransaction());

                int headerId = Convert.ToInt32(ObjTMaterialConsumptionHeader.MaterialConsumptionId);

                // 1. Old header (to keep original AddedBy) and old details
                var oldHeader = await _context.TMaterialConsumptionHeaders
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.MaterialConsumptionId == headerId);
                if (oldHeader == null)
                    throw new Exception("Material Consumption Record Not Found.");

                var oldDetails = await _context.TMaterialConsumptionDetails
                    .Where(x => x.MaterialConsumptionId == headerId)
                    .ToListAsync();

            //    // 2. Reverse OLD stock deduction (negative IssueQty)
            //    foreach (var old in oldDetails)
            //    {
            //        var rev = new Dictionary<string, object>
            //{
            //    { "ItemId",   old.ItemId },
            //    { "IssueQty", -Convert.ToSingle(old.Qty) },        // <-- your qty column name
            //    { "StoreID",  oldHeader.FromStoreId },
            //    { "IstkId",   old.IstkId }                        // <-- your stock id column name
            //};
            //        odal.ExecuteNonQuery("ps_Upd_T_Curstk_MatC_1", CommandType.StoredProcedure, rev);
            //    }

                // 3. Update header via proc (pass only the proc's parameters)
                var entity = new Dictionary<string, object>
        {
            { "MaterialConsumptionId", headerId },
            { "ConsumptionNo",         ObjTMaterialConsumptionHeader.ConsumptionNo },
            { "ConsumptionDate",       ObjTMaterialConsumptionHeader.ConsumptionDate },
            { "ConsumptionTime",       ObjTMaterialConsumptionHeader.ConsumptionTime },
            { "FromStoreId",           ObjTMaterialConsumptionHeader.FromStoreId },
            { "LandedTotalAmount",     ObjTMaterialConsumptionHeader.LandedTotalAmount },
            { "PurTotalAmount",        ObjTMaterialConsumptionHeader.PurTotalAmount },
            { "MRPTotalAmount",        ObjTMaterialConsumptionHeader.MrptotalAmount },
            { "Remark",                ObjTMaterialConsumptionHeader.Remark },
            { "Addedby",               oldHeader.AddedBy },        // keep original creator
            { "UpdatedBy",             UserId },
            { "AdmId",                 ObjTMaterialConsumptionHeader.AdmId },
            { "ModifiedBy",            UserId }
        };
                odal.ExecuteNonQuery("ps_Update_MaterialConsumption_1", CommandType.StoredProcedure, entity);
                await _context.LogProcedureExecution(entity, nameof(TMaterialConsumptionHeader),
                    headerId, Core.Domain.Logging.LogAction.Edit, UserId, Username);

                // 4. Replace details
                _context.TMaterialConsumptionDetails.RemoveRange(oldDetails);
                foreach (var d in ObjTMaterialConsumptionHeader.TMaterialConsumptionDetails)
                {
                    d.MaterialConsumptionId = headerId;
                }
                _context.TMaterialConsumptionDetails.AddRange(ObjTMaterialConsumptionHeader.TMaterialConsumptionDetails);
                await _context.SaveChangesAsync(UserId, Username);

                // 5. Apply NEW stock deduction (same as Insert)
                foreach (var item in ObjTCurrentStock)
                {
                    string[] CEntity = { "StockId", "OpeningBalance", "ReceivedQty", "BalanceQty", "UnitMrp", "PurchaseRate", "LandedRate", "VatPercentage", "BatchNo", "BatchExpDate", "PurUnitRate", "PurUnitRateWf", "Cgstper", "Sgstper", "Igstper", "BarCodeSeqNo", "GrnRetQty", "IssDeptQty" };
                    var Centity = item.ToDictionary();
                    foreach (var rProperty in CEntity)
                        Centity.Remove(rProperty);

                    odal.ExecuteNonQuery("ps_Upd_T_Currentstock_MatC_1", CommandType.StoredProcedure, Centity);
                    await _context.LogProcedureExecution(Centity, nameof(TCurrentStock),
                        item.StockId.ToInt(), Core.Domain.Logging.LogAction.Edit, UserId, Username);
                }

                await _context.SaveChangesAsync(UserId, Username);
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
