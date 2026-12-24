using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.OPPatient;
using HIMS.Data.Extensions;
using HIMS.Data.Models;
using HIMS.Services.OutPatient;
using HIMS.Services.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Transactions;
using static LinqToDB.SqlQuery.SqlPredicate;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace HIMS.Services.Common
{
    public class OPBillingService : IOPBillingService
    {
        private readonly HIMSDbContext _context;
        public OPBillingService(HIMSDbContext HIMSDbContext)
        {
            _context = HIMSDbContext;
        }

        public virtual async Task<IPagedList<CertificateInformationListDto>> GetListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<CertificateInformationListDto>(model, "m_Rtrv_T_CertificateInformation_List");
        }

        public virtual async Task<IPagedList<OPDRBillListDto>> GeOPBillListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<OPDRBillListDto>(model, "ps_rtrv_DRBill");
        }

        public virtual async Task<IPagedList<OPDRChargesDto>> OPDRChargeslListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<OPDRChargesDto>(model, "ps_rtrv_DRAddCharges");
        }
        public virtual async Task InsertAsync(TCertificateInformation ObjCertificateInformation, int UserId, string Username)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
            {
                _context.TCertificateInformations.Add(ObjCertificateInformation);
                await _context.SaveChangesAsync();

                scope.Complete();
            }
        }


        public virtual async Task UpdateAsync(TCertificateInformation ObjCertificateInformation, int UserId, string Username)
        {
            // throw new NotImplementedException();
            _context.TCertificateInformations.Update(ObjCertificateInformation);
            _context.Entry(ObjCertificateInformation).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            //scope.Complete();
        }

        //public virtual async Task InsertAsyncSP(Bill objBill, Payment objPayment, List<AddCharge> ObjaddCharge, List<TPayment> ObjTPayment, TDrbill ObjTDrbill ,int CurrentUserId, string CurrentUserName)
        //{

        //    try
        //    {
        //        DatabaseHelper odal = new();
        //        odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
        //        //odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction
        //        string[] BEntity = { "OpdIpdId", "RegNo",  "PatientName", "Ipdno", "AgeYear", "AgeMonth", "AgeDays", "DoctorId", "DoctorName", "WardId", "BedId","PatientType", "CompanyName", "CompanyAmt",
        //            "PatientAmt","TotalAmt","ConcessionAmt","NetPayableAmt","PaidAmt","BalanceAmt","BillDate","OpdIpdType","AddedBy","TotalAdvanceAmount","AdvanceUsedAmount","BillTime","ConcessionReasonId",
        //            "IsSettled","IsPrinted","IsFree","CompanyId","TariffId","UnitId","InterimOrFinal","CompanyRefNo","ConcessionAuthorizationName","SpeTaxPer","SpeTaxAmt","CompDiscAmt","DiscComments"/*"CashCounterId"*/,"CreatedBy","BillNo","GovtApprovedAmt"};
        //        var bentity = objBill.ToDictionary();
        //        foreach (var rProperty in bentity.Keys.ToList())
        //        {
        //            if (!BEntity.Contains(rProperty))
        //                bentity.Remove(rProperty);
        //        }
        //        string vBillNo = odal.ExecuteNonQuery("ps_insert_Bill_1", CommandType.StoredProcedure, "BillNo", bentity);
        //        objBill.BillNo = Convert.ToInt32(vBillNo);
        //        await _context.LogProcedureExecution(bentity, nameof(Bill), objBill.BillNo.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


        //        using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
        //        {
        //            foreach (var objItem1 in objBill.AddCharges)
        //            {
        //                // Add Charges Code
        //                objItem1.BillNo = objBill.BillNo;
        //                objItem1.ChargesDate = Convert.ToDateTime(objItem1.ChargesDate);
        //                objItem1.IsCancelledDate = Convert.ToDateTime(objItem1.IsCancelledDate);
        //                objItem1.ChargesTime = Convert.ToDateTime(objItem1.ChargesTime);
        //                _context.AddCharges.Add(objItem1);
        //                await _context.SaveChangesAsync();

        //                // Bill Details Code
        //                BillDetail objBillDet = new()
        //                {
        //                    BillNo = objBill.BillNo,
        //                    ChargesId = objItem1?.ChargesId
        //                };
        //                _context.BillDetails.Add(objBillDet);
        //                await _context.SaveChangesAsync();

        //                // Pathology Code
        //                if (objItem1.IsPathology == 1)
        //                {
        //                    TPathologyReportHeader objPatho = new()
        //                    {
        //                        PathDate = objItem1.ChargesDate,
        //                        PathTime = objItem1?.ChargesTime,
        //                        OpdIpdType = objItem1?.OpdIpdType,
        //                        OpdIpdId = objItem1?.OpdIpdId,
        //                        PathTestId = objItem1?.ServiceId,
        //                        AddedBy = objItem1?.AddedBy,
        //                        ChargeId = objItem1?.ChargesId,
        //                        IsCompleted = false,
        //                        IsPrinted = false,
        //                        IsSampleCollection = false,
        //                        TestType = false,
        //                        PatientName = objBill.PatientName,
        //                        RegNo = objBill.RegNo.ToString(),
        //                        Opipnumber = objBill.Ipdno,
        //                        DoctorName = objBill.DoctorName,
        //                        CreatedBy = CurrentUserId,
        //                        CreatedDate = AppTime.Now
        //                    };

        //                    _context.TPathologyReportHeaders.Add(objPatho);
        //                    await _context.SaveChangesAsync();
        //                }
        //                // Radiology Code
        //                if (objItem1?.IsRadiology == 1)
        //                {
        //                    TRadiologyReportHeader objRadio = new()
        //                    {
        //                        RadDate = objItem1.ChargesDate,
        //                        RadTime = objItem1?.ChargesTime,
        //                        OpdIpdType = objItem1?.OpdIpdType,
        //                        OpdIpdId = objItem1?.OpdIpdId,
        //                        RadTestId = objItem1?.ServiceId,
        //                        AddedBy = objItem1?.AddedBy,
        //                        ChargeId = objItem1?.ChargesId,
        //                        IsCompleted = false,
        //                        IsCancelled = 0,
        //                        IsPrinted = false,
        //                        TestType = false,
        //                        RegNo = objBill.RegNo.ToString(),
        //                        Opipnumber = objBill.Ipdno,
        //                        DoctorName = objBill.DoctorName,
        //                        CreatedBy = CurrentUserId,
        //                        CreatedDate = AppTime.Now,
        //                        PatientName = objBill.PatientName,

        //                    };

        //                    _context.TRadiologyReportHeaders.Add(objRadio);
        //                    await _context.SaveChangesAsync();
        //                }
        //                if (objItem1.IsPackage == 1)
        //                {
        //                    foreach (var item in ObjaddCharge)
        //                    {
        //                        string[] AEntity = { "ChargesId", "ChargesDate", "OpdIpdType", "OpdIpdId", "ServiceId", "Price", "Qty", "UnitId", "TotalAmt", "ConcessionPercentage", "ConcessionAmount", "NetAmount", "DoctorId", "DoctorName", "DocPercentage", "DocAmt", "HospitalAmt", "RefundAmount", "IsGenerated", "IsComServ", "IsPrintCompSer", "AddedBy", "IsCancelled", "IsCancelledBy", "IsCancelledDate", "IsPathology", "IsRadiology", "IsPackage", "WardId", "BedId", "ServiceCode", "ServiceName", "CompanyServiceName", "IsInclusionExclusion", "IsHospMrk", "PackageMainChargeID", "IsSelfOrCompanyService", "PackageId", "ChargesTime", "ClassId", "TariffId", "BillNo", "CreatedBy" };
        //                        var Packagescharge = item.ToDictionary();

        //                        foreach (var rProperty in Packagescharge.Keys.ToList())
        //                        {
        //                            if (!AEntity.Contains(rProperty))
        //                                Packagescharge.Remove(rProperty);
        //                        }
        //                        Packagescharge["PackageMainChargeId"] = objItem1.ChargesId;
        //                        Packagescharge["BillNo"] = objBill.BillNo;

        //                        var VChargesId = odal.ExecuteNonQuery("ps_insert_AddChargesPackages_1", CommandType.StoredProcedure, "ChargesId", Packagescharge);
        //                        item.ChargesId = Convert.ToInt32(VChargesId);
        //                        await _context.LogProcedureExecution(Packagescharge, nameof(AddCharge), item.ChargesId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


        //                        // //   Package Service add in Bill Details
        //                        Dictionary<string, object> OPBillDet2 = new()
        //                        {
        //                            ["BillNo"] = objBill.BillNo,
        //                            ["ChargesId"] = VChargesId
        //                        };

        //                        odal.ExecuteNonQuery("ps_insert_BillDetails_1", CommandType.StoredProcedure, OPBillDet2);
        //                        await _context.LogProcedureExecution(bentity, nameof(Bill), objBill.BillNo.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

        //                    }

        //                }


        //            }

        //            string[] rPaymentEntity = { "PaymentId", "UnitId", "BillNo", "ReceiptNo", "PaymentDate", "PaymentTime", "CashPayAmount", "ChequePayAmount", "ChequeNo", "BankName", "ChequeDate", "CardPayAmount", "CardNo", "CardBankName", "CardDate", "AdvanceUsedAmount", "AdvanceId", "RefundId", "TransactionType", "Remark", "AddBy", "IsCancelled", "SalesId", "IsCancelledBy", "IsCancelledDate", "NeftpayAmount", "Neftno", "NeftbankMaster", "Neftdate", "PayTmamount", "PayTmtranNo", "PayTmdate", "Tdsamount", "Wfamount", "CompanyId" };
        //            Payment objPay = new();
        //            objPay = objPayment;
        //            objPay.BillNo = objBill.BillNo;
        //            var entity2 = objPayment.ToDictionary();
        //            foreach (var rProperty in entity2.Keys.ToList())
        //            {
        //                if (!rPaymentEntity.Contains(rProperty))
        //                    entity2.Remove(rProperty);
        //            }
        //            entity2["OPDIPDType"] = 0; // Ensure objpayment has OPDIPDType
        //            string PaymentId = odal.ExecuteNonQuery("ps_Commoninsert_Payment_1", CommandType.StoredProcedure, "PaymentId", entity2);
        //            objPayment.PaymentId = Convert.ToInt32(PaymentId);
        //            await _context.LogProcedureExecution(entity2, nameof(Payment), objPayment.PaymentId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


        //            foreach (var item in ObjTPayment)
        //            {
        //                string[] PEntity = { "PaymentId", "UnitId",  "BillNo", "Opdipdtype", "PaymentDate", "PaymentTime", "PayAmount", "TranNo", "BankName", "ValidationDate", "AdvanceUsedAmount","Comments", "PayMode", "OnlineTranNo",
        //                                   "OnlineTranResponse","CompanyId","AdvanceId","RefundId","CashCounterId","TransactionType","IsSelfOrcompany","TranMode","CreatedBy","TransactionLabel"};

        //                TPayment objTPay = new();
        //                objTPay = item;
        //                objTPay.BillNo = objBill.BillNo;

        //                var pentity = item.ToDictionary();
        //                foreach (var rProperty in pentity.Keys.ToList())
        //                {
        //                    if (!PEntity.Contains(rProperty))
        //                        pentity.Remove(rProperty);
        //                }
        //                string VPaymentId = odal.ExecuteNonQuery("ps_insert_T_Payment", CommandType.StoredProcedure, "PaymentId", pentity);
        //                item.PaymentId = Convert.ToInt32(VPaymentId);
        //                await _context.LogProcedureExecution(pentity, nameof(TPayment), item.PaymentId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

        //            }


        //            if (ObjTDrbill != null && ObjTDrbill.Drbno > 0)
        //            {
        //                Dictionary<string, object> tentity = new()
        //                {
        //                    ["DRBNo"] = ObjTDrbill.Drbno
        //                };

        //                odal.ExecuteNonQuery("PS_UpdateDraft", CommandType.StoredProcedure, tentity);
        //                await _context.LogProcedureExecution(bentity, nameof(TDrbill), ObjTDrbill.Drbno.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

        //            }
        //            scope.Complete();

        //        }

        //    }

        //    catch (Exception ex)
        //    {
        //        Bill? objBills = await _context.Bills.FindAsync(objBill.BillNo);
        //        _context.Bills.Remove(objBills);
        //        await _context.SaveChangesAsync();
        //    }
        //}
        public virtual async Task InsertAsyncSP(Bill objBill, Payment objPayment, List<AddCharge> ObjaddCharge, List<TPayment> ObjTPayment, TDrbill ObjTDrbill, int CurrentUserId, string CurrentUserName)
        {
            
           await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
                odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

                string[] BEntity = { "OpdIpdId", "RegNo",  "PatientName", "Ipdno", "AgeYear", "AgeMonth", "AgeDays", "DoctorId", "DoctorName", "WardId", "BedId","PatientType", "CompanyName", "CompanyAmt",
                    "PatientAmt","TotalAmt","ConcessionAmt","NetPayableAmt","PaidAmt","BalanceAmt","BillDate","OpdIpdType","AddedBy","TotalAdvanceAmount","AdvanceUsedAmount","BillTime","ConcessionReasonId",
                    "IsSettled","IsPrinted","IsFree","CompanyId","TariffId","UnitId","InterimOrFinal","CompanyRefNo","ConcessionAuthorizationName","SpeTaxPer","SpeTaxAmt","CompDiscAmt","DiscComments","CashCounterId","CreatedBy","BillNo","GovtApprovedAmt"};
                var bentity = objBill.ToDictionary();
                foreach (var rProperty in bentity.Keys.ToList())
                {
                    if (!BEntity.Contains(rProperty))
                        bentity.Remove(rProperty);
                }
                string vBillNo = odal.ExecuteNonQueryNew("ps_insert_Bill_1", CommandType.StoredProcedure, "BillNo", bentity);
                objBill.BillNo = Convert.ToInt32(vBillNo);
                await _context.LogProcedureExecution(bentity, nameof(Bill), objBill.BillNo.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


                foreach (var objItem1 in objBill.AddCharges)
                {
                        // Add Charges Code
                        objItem1.BillNo = objBill.BillNo;
                        objItem1.ChargesDate = Convert.ToDateTime(objItem1.ChargesDate);
                        objItem1.IsCancelledDate = Convert.ToDateTime(objItem1.IsCancelledDate);
                        objItem1.ChargesTime = Convert.ToDateTime(objItem1.ChargesTime);
                        _context.AddCharges.Add(objItem1);
                        await _context.SaveChangesAsync();

                        // Bill Details Code
                        BillDetail objBillDet = new()
                        {
                            BillNo = objBill.BillNo,
                            ChargesId = objItem1?.ChargesId
                        };
                        _context.BillDetails.Add(objBillDet);
                        await _context.SaveChangesAsync();

                        // Pathology Code
                        if (objItem1.IsPathology == 1)
                        {
                            TPathologyReportHeader objPatho = new()
                            {
                                PathDate = objItem1.ChargesDate,
                                PathTime = objItem1?.ChargesTime,
                                OpdIpdType = objItem1?.OpdIpdType,
                                OpdIpdId = objItem1?.OpdIpdId,
                                PathTestId = objItem1?.ServiceId,
                                AddedBy = objItem1?.AddedBy,
                                ChargeId = objItem1?.ChargesId,
                                IsCompleted = false,
                                IsPrinted = false,
                                IsSampleCollection = false,
                                TestType = false,
                                PatientName = objBill.PatientName,
                                RegNo = objBill.RegNo.ToString(),
                                Opipnumber = objBill.Ipdno,
                                DoctorName = objBill.DoctorName,
                                CreatedBy = CurrentUserId,
                                CreatedDate = AppTime.Now
                            };

                            _context.TPathologyReportHeaders.Add(objPatho);
                            await _context.SaveChangesAsync();
                        }
                        // Radiology Code
                        if (objItem1?.IsRadiology == 1)
                        {
                            TRadiologyReportHeader objRadio = new()
                            {
                                RadDate = objItem1.ChargesDate,
                                RadTime = objItem1?.ChargesTime,
                                OpdIpdType = objItem1?.OpdIpdType,
                                OpdIpdId = objItem1?.OpdIpdId,
                                RadTestId = objItem1?.ServiceId,
                                AddedBy = objItem1?.AddedBy,
                                ChargeId = objItem1?.ChargesId,
                                IsCompleted = false,
                                IsCancelled = 0,
                                IsPrinted = false,
                                TestType = false,
                                RegNo = objBill.RegNo.ToString(),
                                Opipnumber = objBill.Ipdno,
                                DoctorName = objBill.DoctorName,
                                CreatedBy = CurrentUserId,
                                CreatedDate = AppTime.Now,
                                PatientName = objBill.PatientName,

                            };

                            _context.TRadiologyReportHeaders.Add(objRadio);
                            await _context.SaveChangesAsync();
                        }
                        if (objItem1.IsPackage == 1)
                        {
                            foreach (var item in ObjaddCharge)
                            {
                                string[] AEntity = { "ChargesId", "ChargesDate", "OpdIpdType", "OpdIpdId", "ServiceId", "Price", "Qty", "UnitId", "TotalAmt", "ConcessionPercentage", "ConcessionAmount", "NetAmount", "DoctorId", "DoctorName", "DocPercentage", "DocAmt", "HospitalAmt", "RefundAmount", "IsGenerated", "IsComServ", "IsPrintCompSer", "AddedBy", "IsCancelled", "IsCancelledBy", "IsCancelledDate", "IsPathology", "IsRadiology", "IsPackage", "WardId", "BedId", "ServiceCode", "ServiceName", "CompanyServiceName", "IsInclusionExclusion", "IsHospMrk", "PackageMainChargeID", "IsSelfOrCompanyService", "PackageId", "ChargesTime", "ClassId", "TariffId", "BillNo", "CreatedBy", "IsOtherService" };
                                var Packagescharge = item.ToDictionary();

                                foreach (var rProperty in Packagescharge.Keys.ToList())
                                {
                                    if (!AEntity.Contains(rProperty))
                                        Packagescharge.Remove(rProperty);
                                }
                                Packagescharge["PackageMainChargeId"] = objItem1.ChargesId;
                                Packagescharge["BillNo"] = objBill.BillNo;

                                var VChargesId = odal.ExecuteNonQueryNew("ps_insert_AddChargesPackages_1", CommandType.StoredProcedure, "ChargesId", Packagescharge);
                                item.ChargesId = Convert.ToInt32(VChargesId);
                                await _context.LogProcedureExecution(Packagescharge, nameof(AddCharge), item.ChargesId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


                                // //   Package Service add in Bill Details
                                Dictionary<string, object> OPBillDet2 = new()
                                {
                                    ["BillNo"] = objBill.BillNo,
                                    ["ChargesId"] = VChargesId
                                };

                                //odal.ExecuteNonQueryNew("ps_insert_BillDetails_1", CommandType.StoredProcedure, OPBillDet2);
                                odal.ExecuteNonQueryNew("m_insert_BillDetails_1", CommandType.StoredProcedure, "", OPBillDet2);
                            await _context.LogProcedureExecution( OPBillDet2, nameof(BillDetail), Convert.ToInt32(VChargesId), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);
                            }

                        }

                }

                    string[] rPaymentEntity = { "PaymentId", "UnitId", "BillNo", "ReceiptNo", "PaymentDate", "PaymentTime", "CashPayAmount", "ChequePayAmount", "ChequeNo", "BankName", "ChequeDate", "CardPayAmount", "CardNo", "CardBankName", "CardDate", "AdvanceUsedAmount", "AdvanceId", "RefundId", "TransactionType", "Remark", "AddBy", "IsCancelled", "SalesId", "IsCancelledBy", "IsCancelledDate", "NeftpayAmount", "Neftno", "NeftbankMaster", "Neftdate", "PayTmamount", "PayTmtranNo", "PayTmdate", "Tdsamount", "Wfamount", "CompanyId" };
                    Payment objPay = new();
                    objPay = objPayment;
                    objPay.BillNo = objBill.BillNo;
                    var entity2 = objPayment.ToDictionary();
                    foreach (var rProperty in entity2.Keys.ToList())
                    {
                        if (!rPaymentEntity.Contains(rProperty))
                            entity2.Remove(rProperty);
                    }
                    entity2["OPDIPDType"] = 0; // Ensure objpayment has OPDIPDType
                    string PaymentId = odal.ExecuteNonQueryNew("ps_Commoninsert_Payment_1", CommandType.StoredProcedure, "PaymentId", entity2);
                    objPayment.PaymentId = Convert.ToInt32(PaymentId);
                    await _context.LogProcedureExecution(entity2, nameof(Payment), objPayment.PaymentId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


                    foreach (var item in ObjTPayment)
                    {
                        string[] PEntity = { "PaymentId", "UnitId",  "BillNo", "Opdipdtype", "PaymentDate", "PaymentTime", "PayAmount", "TranNo", "BankName", "ValidationDate", "AdvanceUsedAmount","Comments", "PayMode", "OnlineTranNo",
                        "OnlineTranResponse","CompanyId","AdvanceId","RefundId","CashCounterId","TransactionType","IsSelfOrcompany","TranMode","CreatedBy","TransactionLabel"};

                        TPayment objTPay = new();
                        objTPay = item;
                        objTPay.BillNo = objBill.BillNo;

                        var pentity = item.ToDictionary();
                        foreach (var rProperty in pentity.Keys.ToList())
                        {
                            if (!PEntity.Contains(rProperty))
                                pentity.Remove(rProperty);
                        }
                        string VPaymentId = odal.ExecuteNonQueryNew("ps_insert_T_Payment", CommandType.StoredProcedure, "PaymentId", pentity);
                        item.PaymentId = Convert.ToInt32(VPaymentId);
                        await _context.LogProcedureExecution(pentity, nameof(TPayment), item.PaymentId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);
                    }


                    if (ObjTDrbill != null && ObjTDrbill.Drbno > 0)
                    {
                        Dictionary<string, object> tentity = new()
                        {
                            ["DRBNo"] = ObjTDrbill.Drbno,
                            ["PBillNo"] = vBillNo
                        };

                        odal.ExecuteNonQuery("PS_UpdateDraft", CommandType.StoredProcedure, tentity);
                       await _context.LogProcedureExecution(  tentity,  nameof(TDrbill),  ObjTDrbill.Drbno.ToInt(),  Core.Domain.Logging.LogAction.Edit,  CurrentUserId,   CurrentUserName);
                    }
                    // Save Log
                    await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);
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

                

        public virtual async Task InsertCreditBillAsyncSP(Bill objBill, int currentUserId, string currentUserName)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
                odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

                string[] rEntity = { "IsCancelled", "PbillNo", "AdvanceUsedAmount", "CashCounterId", "IsBillCheck", "IsBillShrHold", "ChTotalAmt", "ChConcessionAmt", "ChNetPayAmt", "BillPrefix", "BillMonth", "BillYear", "PrintBillNo", "AddCharges", "BillDetails", "Payments" };
                var entity = objBill.ToDictionary();
                foreach (var rProperty in rEntity)
                {
                    entity.Remove(rProperty);
                }
                string vBillNo = odal.ExecuteNonQuery("ps_insert_Bill_1", CommandType.StoredProcedure, "BillNo", entity);
                objBill.BillNo = Convert.ToInt32(vBillNo);
                await _context.LogProcedureExecution(entity, nameof(Bill), objBill.BillNo.ToInt(), Core.Domain.Logging.LogAction.Add, currentUserId, currentUserName);



                    foreach (var objItem1 in objBill.AddCharges)
                    {
                        objItem1.BillNo = objBill.BillNo;
                        objItem1.ChargesDate = Convert.ToDateTime(objItem1.ChargesDate);
                        objItem1.IsCancelledDate = Convert.ToDateTime(objItem1.IsCancelledDate);
                        objItem1.ChargesTime = Convert.ToDateTime(objItem1.ChargesTime);

                        _context.AddCharges.Add(objItem1);
                        await _context.SaveChangesAsync();

                        foreach (var objItem in objBill.BillDetails)
                        {
                            objItem.BillNo = objBill.BillNo;
                            objItem.ChargesId = objItem1?.ChargesId;
                            _context.BillDetails.Add(objItem);
                            await _context.SaveChangesAsync();

                        }

                        // Pathology Code
                        if (objItem1.IsPathology == 1)
                        {
                            TPathologyReportHeader objPatho = new()
                            {
                                PathDate = objItem1.ChargesDate,
                                PathTime = objItem1?.ChargesTime,
                                OpdIpdType = objItem1?.OpdIpdType,
                                OpdIpdId = objItem1?.OpdIpdId,
                                PathTestId = objItem1?.ServiceId,
                                AddedBy = objItem1?.AddedBy,
                                ChargeId = objItem1?.ChargesId,
                                IsCompleted = false,
                                IsPrinted = false,
                                IsSampleCollection = false,
                                TestType = false,
                                RegNo = objBill.RegNo.ToString(),
                                Opipnumber = objBill.Ipdno,
                                DoctorName = objBill.DoctorName,
                                CreatedBy = currentUserId,
                                CreatedDate = AppTime.Now
                            };

                            _context.TPathologyReportHeaders.Add(objPatho);
                            await _context.SaveChangesAsync();
                        }
                        // Radiology Code
                        if (objItem1?.IsRadiology == 1)
                        {
                            TRadiologyReportHeader objRadio = new()
                            {
                                RadDate = objItem1.ChargesDate,
                                RadTime = objItem1?.ChargesTime,
                                OpdIpdType = objItem1?.OpdIpdType,
                                OpdIpdId = objItem1?.OpdIpdId,
                                RadTestId = objItem1?.ServiceId,
                                AddedBy = objItem1?.AddedBy,
                                ChargeId = objItem1?.ChargesId,
                                IsCompleted = false,
                                IsCancelled = 0,
                                IsPrinted = false,
                                TestType = false,
                                RegNo = objBill.RegNo.ToString(),
                                Opipnumber = objBill.Ipdno,
                                DoctorName = objBill.DoctorName,
                                CreatedBy = currentUserId,
                                CreatedDate = AppTime.Now
                            };

                            _context.TRadiologyReportHeaders.Add(objRadio);
                            await _context.SaveChangesAsync();
                        }
                    }

            }

            catch (Exception)
            {
                // Rollback Transaction
                await transaction.RollbackAsync();
                throw;
            }
        }

        public virtual async Task AppBillInsert(Registration objRegistration, VisitDetail objVisitDetail, Bill objBill, Payment objPayment, List<AddCharge> ObjaddCharge, int CurrentUserId, string CurrentUserName)
        {

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper odal1 = new();
                odal1.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
                odal1.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

                string[] rEntity = { "RegDate", "RegTime", "PrefixId", "FirstName", "MiddleName", "LastName", "Address", "City", "PinNo", "DateofBirth", "Age", "GenderId", "PhoneNo", "MobileNo", "AddedBy", "AgeYear", "AgeMonth", "AgeDay", "CountryId", "StateId", "CityId", "MaritalStatusId", "IsCharity",
                    "ReligionId","AreaId","IsSeniorCitizen","AadharCardNo","PanCardNo","Photo","EmgContactPersonName","EmgRelationshipId","EmgMobileNo","EmgLandlineNo","EngAddress","EmgAadharCardNo","EmgDrivingLicenceNo","MedTourismPassportNo","MedTourismVisaIssueDate","MedTourismVisaValidityDate","MedTourismNationalityId","MedTourismCitizenship","MedTourismPortOfEntry","MedTourismDateOfEntry","MedTourismResidentialAddress","MedTourismOfficeWorkAddress","EmailId","RegId","MembershipId","IsMember","AbhaTranId","DistrictId" };
                var entity = objRegistration.ToDictionary();
                foreach (var rProperty in entity.Keys.ToList())
                {
                    if (!rEntity.Contains(rProperty))
                        entity.Remove(rProperty);
                }
                string RegId = odal1.ExecuteNonQueryNew("ps_insert_Registration_1", CommandType.StoredProcedure, "RegId", entity);
                objRegistration.RegId = Convert.ToInt32(RegId);
                objVisitDetail.RegId = Convert.ToInt32(RegId);
                 //  ( For RegNo fetch )
                var regNo = await _context.Registrations
                           .Where(x => x.RegId == objRegistration.RegId)
                           .Select(x => x.RegNo)
                           .FirstOrDefaultAsync();

                objRegistration.RegNo = regNo;

                await _context.LogProcedureExecution(entity, nameof(Registration), objRegistration.RegId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

                string[] rVisitEntity = { "RegId", "VisitDate", "VisitTime", "UnitId", "PatientTypeId", "ConsultantDocId", "RefDocId", "TariffId", "CompanyId", "AddedBy", "UpdatedBy", "IsCancelledBy", "IsCancelled", "IsCancelledDate", "ClassId", "DepartmentId", "PatientOldNew", "FirstFollowupVisit", "AppPurposeId", "FollowupDate", "CrossConsulFlag", "PhoneAppId", "CampId", "CrossConsultantDrId", "VisitId" };
                var visitentity = objVisitDetail.ToDictionary();
                foreach (var rProperty in visitentity.Keys.ToList())
                {
                    if (!rVisitEntity.Contains(rProperty))
                        visitentity.Remove(rProperty);
                }
                string VisitId = odal1.ExecuteNonQueryNew("ps_insert_VisitDetails_1", CommandType.StoredProcedure, "VisitId", visitentity);
                objVisitDetail.VisitId = Convert.ToInt32(VisitId);
                objBill.OpdIpdId = objVisitDetail.VisitId;
                objBill.RegNo = Convert.ToInt64(objRegistration.RegNo);
                await _context.LogProcedureExecution(visitentity, nameof(VisitDetail), objVisitDetail.VisitId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

                var tokenObj = new
                {
                    VisitId = Convert.ToInt32(VisitId)
                };
                odal1.ExecuteNonQueryNew("ps_Insert_TokenNumber_DoctorWise", CommandType.StoredProcedure,"", tokenObj.ToDictionary());
                await _context.LogProcedureExecution(tokenObj.ToDictionary(), nameof(VisitDetail), objVisitDetail.VisitId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

                //objVisitDetail.RegId = objRegistration.RegId;
                //objVisitDetail.CreatedBy = CurrentUserId;
                //objVisitDetail.CreatedDate = AppTime.Now;   
                //_context.VisitDetails.Add(objVisitDetail);
                //await _context.SaveChangesAsync();
                //objBill.OpdIpdId = objVisitDetail.VisitId;

           


               // DatabaseHelper odal = new();
                string[] BEntity = { "OpdIpdId", "RegNo",  "PatientName", "Ipdno", "AgeYear", "AgeMonth", "AgeDays", "DoctorId", "DoctorName", "WardId", "BedId","PatientType", "CompanyName", "CompanyAmt",
                    "PatientAmt","TotalAmt","ConcessionAmt","NetPayableAmt","PaidAmt","BalanceAmt","BillDate","OpdIpdType","AddedBy","TotalAdvanceAmount","AdvanceUsedAmount","BillTime","ConcessionReasonId","IsSettled","IsPrinted","IsFree",
                    "CompanyId","TariffId","UnitId","InterimOrFinal","CompanyRefNo","ConcessionAuthorizationName","SpeTaxPer","SpeTaxAmt","CompDiscAmt","DiscComments","CashCounterId","CreatedBy","GovtApprovedAmt","BillNo"};
                var bentity = objBill.ToDictionary();


                foreach (var rProperty in bentity.Keys.ToList())
                {
                    if (!BEntity.Contains(rProperty))
                        bentity.Remove(rProperty);
                }
                string vBillNo = odal1.ExecuteNonQueryNew("ps_insert_Bill_1", CommandType.StoredProcedure, "BillNo", bentity);
                objBill.BillNo = Convert.ToInt32(vBillNo);
                await _context.LogProcedureExecution(bentity, nameof(Bill), objBill.BillNo.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


               
                    foreach (var objItem1 in objBill.AddCharges)
                    {
                        // Add Charges Code
                        objItem1.BillNo = objBill.BillNo;
                        objItem1.ChargesDate = Convert.ToDateTime(objItem1.ChargesDate);
                        objItem1.IsCancelledDate = Convert.ToDateTime(objItem1.IsCancelledDate);
                        objItem1.ChargesTime = Convert.ToDateTime(objItem1.ChargesTime);
                        objItem1.OpdIpdId = objVisitDetail.VisitId;

                        _context.AddCharges.Add(objItem1);
                        await _context.SaveChangesAsync();

                        // Bill Details Code
                        BillDetail objBillDet = new()
                        {
                            BillNo = objBill.BillNo,
                            ChargesId = objItem1?.ChargesId
                        };
                        _context.BillDetails.Add(objBillDet);
                        await _context.SaveChangesAsync();

                        // Pathology Code
                        if (objItem1.IsPathology == 1)
                        {
                            TPathologyReportHeader objPatho = new()
                            {
                                PathDate = objItem1.ChargesDate,
                                PathTime = objItem1?.ChargesDate,
                                OpdIpdType = objItem1?.OpdIpdType,
                                OpdIpdId = objItem1?.OpdIpdId,
                                PathTestId = objItem1?.ServiceId,
                                AddedBy = objItem1?.AddedBy,
                                ChargeId = objItem1?.ChargesId,
                                IsCompleted = false,
                                IsPrinted = false,
                                IsSampleCollection = false,
                                TestType = false,
                                RegNo = objBill.RegNo.ToString(),
                                Opipnumber = objBill.Ipdno,
                                DoctorName = objBill.DoctorName,
                                CreatedBy = CurrentUserId,
                                CreatedDate = AppTime.Now
                            };

                            _context.TPathologyReportHeaders.Add(objPatho);
                            await _context.SaveChangesAsync();
                        }
                        // Radiology Code
                        if (objItem1?.IsRadiology == 1)
                        {
                            TRadiologyReportHeader objRadio = new()
                            {
                                RadDate = objItem1.ChargesDate,
                                RadTime = objItem1?.ChargesDate,
                                OpdIpdType = objItem1?.OpdIpdType,
                                OpdIpdId = objItem1?.OpdIpdId,
                                RadTestId = objItem1?.ServiceId,
                                AddedBy = objItem1?.AddedBy,
                                ChargeId = objItem1?.ChargesId,
                                IsCompleted = false,
                                IsCancelled = 0,
                                IsPrinted = false,
                                TestType = false,
                                RegNo = objBill.RegNo.ToString(),
                                Opipnumber = objBill.Ipdno,
                                DoctorName = objBill.DoctorName,
                                CreatedBy = CurrentUserId,
                                CreatedDate = AppTime.Now
                            };

                            _context.TRadiologyReportHeaders.Add(objRadio);
                            await _context.SaveChangesAsync();
                        }
                        if (objItem1.IsPackage == 1)
                        {
                            foreach (var item in ObjaddCharge)
                            {
                                string[] AEntity = { "ChargesId", "ChargesDate", "OpdIpdType", "ServiceId", "Price", "Qty", "UnitId", "TotalAmt", "ConcessionPercentage", "ConcessionAmount", "NetAmount", "DoctorId", "DoctorName", "DocPercentage", "DocAmt", "HospitalAmt", "RefundAmount", "IsGenerated", "IsComServ", "IsPrintCompSer", "AddedBy", "IsCancelled", "IsCancelledBy", "IsCancelledDate", "IsPathology", "IsRadiology", "IsPackage", "WardId", "BedId", "ServiceCode", "ServiceName", "CompanyServiceName", "IsInclusionExclusion", "IsHospMrk", "PackageMainChargeID", "IsSelfOrCompanyService", "PackageId", "ChargesTime", "ClassId", "TariffId", "BillNo", "CreatedBy" };
                                var Packagescharge = item.ToDictionary();

                                foreach (var rProperty in Packagescharge.Keys.ToList())
                                {
                                    if (!AEntity.Contains(rProperty))
                                        Packagescharge.Remove(rProperty);
                                }
                                Packagescharge["PackageMainChargeId"] = objItem1.ChargesId;
                                Packagescharge["BillNo"] = objBill.BillNo;
                                var VChargesId = odal1.ExecuteNonQueryNew("ps_insert_AddChargesPackages_1", CommandType.StoredProcedure, "ChargesId", Packagescharge);
                                item.ChargesId = Convert.ToInt32(VChargesId);
                                await _context.LogProcedureExecution(Packagescharge, nameof(AddCharge), item.ChargesId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

                                // //   Package Service add in Bill Details
                                Dictionary<string, object> OPBillDet2 = new()
                                {
                                    ["BillNo"] = objBill.BillNo,
                                    ["ChargesId"] = VChargesId
                                };

                                odal1.ExecuteNonQueryNew("ps_insert_BillDetails_1", CommandType.StoredProcedure, "", OPBillDet2);
                                await _context.LogProcedureExecution(bentity, nameof(Bill), objBill.BillNo.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

                            }

                        }


                    }

                    string[] rPaymentEntity = { "PaymentId", "UnitId", "BillNo", "ReceiptNo", "PaymentDate", "PaymentTime", "CashPayAmount", "ChequePayAmount", "ChequeNo", "BankName", "ChequeDate", "CardPayAmount", "CardNo", "CardBankName", "CardDate", "AdvanceUsedAmount", "AdvanceId", "RefundId", "TransactionType", "Remark", "AddBy", "IsCancelled", "SalesId", "IsCancelledBy", "IsCancelledDate", "NeftpayAmount", "Neftno", "NeftbankMaster", "Neftdate", "PayTmamount", "PayTmtranNo", "PayTmdate", "Tdsamount", "Wfamount", "CompanyId" };
                    Payment objPay = new();
                    objPay = objPayment;
                    objPay.BillNo = objBill.BillNo;
                    var entity2 = objPayment.ToDictionary();
                    foreach (var rProperty in entity2.Keys.ToList())
                    {
                        if (!rPaymentEntity.Contains(rProperty))
                            entity2.Remove(rProperty);
                    }
                    entity2["OPDIPDType"] = 0; // Ensure objpayment has OPDIPDType
                    string PaymentId = odal1.ExecuteNonQueryNew("ps_Commoninsert_Payment_1", CommandType.StoredProcedure, "PaymentId", entity2);
                    objPayment.PaymentId = Convert.ToInt32(PaymentId);
                    await _context.LogProcedureExecution(entity2, nameof(Payment), objPayment.PaymentId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);
                    // Save Log
                    await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);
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

        public virtual async Task InsertAppointmentCreditBillAsyncSP(Registration objRegistration, VisitDetail objVisitDetail, Bill objBill, Payment objPayment, List<AddCharge> ObjaddCharge, int CurrentUserId, string currentUserName)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper odal1 = new();
                odal1.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
                odal1.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

                string[] rEntity = { "RegDate", "RegTime", "PrefixId", "FirstName", "MiddleName", "LastName", "Address", "City", "PinNo", "DateofBirth", "Age", "GenderId", "PhoneNo", "MobileNo", "AddedBy", "AgeYear", "AgeMonth", "AgeDay", "CountryId", "StateId", "CityId", "MaritalStatusId", "IsCharity",
                    "ReligionId","AreaId","IsSeniorCitizen","AadharCardNo","PanCardNo","Photo","EmgContactPersonName","EmgRelationshipId","EmgMobileNo","EmgLandlineNo","EngAddress","EmgAadharCardNo","EmgDrivingLicenceNo","MedTourismPassportNo","MedTourismVisaIssueDate","MedTourismVisaValidityDate","MedTourismNationalityId","MedTourismCitizenship","MedTourismPortOfEntry","MedTourismDateOfEntry","MedTourismResidentialAddress","MedTourismOfficeWorkAddress","EmailId","RegId","MembershipId","AbhaTranId","IsMember","DistrictId" };
                var entity = objRegistration.ToDictionary();
                foreach (var rProperty in entity.Keys.ToList())
                {
                    if (!rEntity.Contains(rProperty))
                        entity.Remove(rProperty);
                }
                string RegId = odal1.ExecuteNonQueryNew("ps_insert_Registration_1", CommandType.StoredProcedure, "RegId", entity);
                objRegistration.RegId = Convert.ToInt32(RegId);
                objVisitDetail.RegId = objRegistration.RegId;
                await _context.LogProcedureExecution(entity, nameof(Registration), objRegistration.RegId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, currentUserName);

                //  ( For RegNo fetch )
                var regNo = await _context.Registrations
                           .Where(x => x.RegId == objRegistration.RegId)
                           .Select(x => x.RegNo)
                           .FirstOrDefaultAsync();

                objRegistration.RegNo = regNo;
                string[] rVisitEntity = { "RegId", "VisitDate", "VisitTime", "UnitId", "PatientTypeId", "ConsultantDocId", "RefDocId", "TariffId", "CompanyId", "AddedBy", "UpdatedBy", "IsCancelledBy", "IsCancelled", "IsCancelledDate", "ClassId", "DepartmentId", "PatientOldNew", "FirstFollowupVisit", "AppPurposeId", "FollowupDate", "CrossConsulFlag", "PhoneAppId", "CampId", "CrossConsultantDrId", "VisitId" };
                var visitentity = objVisitDetail.ToDictionary();
                foreach (var rProperty in visitentity.Keys.ToList())
                {
                    if (!rVisitEntity.Contains(rProperty))
                        visitentity.Remove(rProperty);
                }
                string VisitId = odal1.ExecuteNonQueryNew("ps_insert_VisitDetails_1", CommandType.StoredProcedure, "VisitId", visitentity);
                objVisitDetail.VisitId = Convert.ToInt32(VisitId);
                objBill.OpdIpdId = objVisitDetail.VisitId;
                objBill.RegNo = Convert.ToInt64(objRegistration.RegNo);
                await _context.LogProcedureExecution(visitentity, nameof(VisitDetail), objVisitDetail.VisitId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, currentUserName);
                var tokenObj = new
                {
                    VisitId = Convert.ToInt32(VisitId)
                };
                odal1.ExecuteNonQueryNew("ps_Insert_TokenNumber_DoctorWise", CommandType.StoredProcedure,"", tokenObj.ToDictionary());
                await _context.LogProcedureExecution(tokenObj.ToDictionary(), nameof(VisitDetail), objVisitDetail.VisitId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, currentUserName);


                //objVisitDetail.RegId = objRegistration.RegId;
                //_context.VisitDetails.Add(objVisitDetail);
                //await _context.SaveChangesAsync();
                //objBill.OpdIpdId = objVisitDetail.VisitId;



                //DatabaseHelper odal1 = new();
                string[] BEntity = { "OpdIpdId", "RegNo",  "PatientName", "Ipdno", "AgeYear", "AgeMonth", "AgeDays", "DoctorId", "DoctorName", "WardId", "BedId","PatientType", "CompanyName", "CompanyAmt",
                    "PatientAmt","TotalAmt","ConcessionAmt","NetPayableAmt","PaidAmt","BalanceAmt","BillDate","OpdIpdType","AddedBy","TotalAdvanceAmount","AdvanceUsedAmount","BillTime","ConcessionReasonId","IsSettled","IsPrinted","IsFree","CompanyId","TariffId","UnitId","InterimOrFinal","CompanyRefNo","ConcessionAuthorizationName","SpeTaxPer","SpeTaxAmt","CompDiscAmt","DiscComments","CashCounterId","CreatedBy","GovtApprovedAmt","BillNo"};
                var bentity = objBill.ToDictionary();


                foreach (var rProperty in bentity.Keys.ToList())
                {
                    if (!BEntity.Contains(rProperty))
                        bentity.Remove(rProperty);
                }
                string vBillNo = odal1.ExecuteNonQueryNew("ps_insert_Bill_1", CommandType.StoredProcedure, "BillNo", bentity);
                objBill.BillNo = Convert.ToInt32(vBillNo);
                await _context.LogProcedureExecution(bentity, nameof(Bill), objBill.BillNo.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, currentUserName);

                foreach (var objItem1 in objBill.AddCharges)
                {
                    // Add Charges Code
                    objItem1.BillNo = objBill.BillNo;
                    objItem1.ChargesDate = Convert.ToDateTime(objItem1.ChargesDate);
                    objItem1.IsCancelledDate = Convert.ToDateTime(objItem1.IsCancelledDate);
                    objItem1.ChargesTime = Convert.ToDateTime(objItem1.ChargesTime);
                    objItem1.OpdIpdId = objVisitDetail.VisitId;

                    _context.AddCharges.Add(objItem1);
                    await _context.SaveChangesAsync();

                    // Bill Details Code
                    BillDetail objBillDet = new()
                    {
                        BillNo = objBill.BillNo,
                        ChargesId = objItem1?.ChargesId
                    };
                    _context.BillDetails.Add(objBillDet);
                    await _context.SaveChangesAsync();

                    // Pathology Code
                    if (objItem1.IsPathology == 1)
                    {
                        TPathologyReportHeader objPatho = new()
                        {
                            PathDate = objItem1.ChargesDate,
                            PathTime = objItem1?.ChargesDate,
                            OpdIpdType = objItem1?.OpdIpdType,
                            OpdIpdId = objItem1?.OpdIpdId,
                            PathTestId = objItem1?.ServiceId,
                            AddedBy = objItem1?.AddedBy,
                            ChargeId = objItem1?.ChargesId,
                            IsCompleted = false,
                            IsPrinted = false,
                            IsSampleCollection = false,
                            TestType = false,
                            RegNo = objBill.RegNo.ToString(),
                            Opipnumber = objBill.Ipdno,
                            DoctorName = objBill.DoctorName,
                            CreatedBy = CurrentUserId,
                            CreatedDate = AppTime.Now
                        };

                        _context.TPathologyReportHeaders.Add(objPatho);
                        await _context.SaveChangesAsync();
                    }
                    // Radiology Code
                    if (objItem1?.IsRadiology == 1)
                    {
                        TRadiologyReportHeader objRadio = new()
                        {
                            RadDate = objItem1.ChargesDate,
                            RadTime = objItem1?.ChargesDate,
                            OpdIpdType = objItem1?.OpdIpdType,
                            OpdIpdId = objItem1?.OpdIpdId,
                            RadTestId = objItem1?.ServiceId,
                            AddedBy = objItem1?.AddedBy,
                            ChargeId = objItem1?.ChargesId,
                            IsCompleted = false,
                            IsCancelled = 0,
                            IsPrinted = false,
                            TestType = false,
                            RegNo = objBill.RegNo.ToString(),
                            Opipnumber = objBill.Ipdno,
                            DoctorName = objBill.DoctorName,
                            CreatedBy = CurrentUserId,
                            CreatedDate = AppTime.Now
                        };

                        _context.TRadiologyReportHeaders.Add(objRadio);
                        await _context.SaveChangesAsync();
                    }
                    if (objItem1.IsPackage == 1)
                    {
                        foreach (var item in ObjaddCharge)
                        {
                            string[] AEntity = { "ChargesId", "ChargesDate", "OpdIpdType", "ServiceId", "Price", "Qty", "UnitId", "TotalAmt", "ConcessionPercentage", "ConcessionAmount", "NetAmount", "DoctorId", "DoctorName", "DocPercentage", "DocAmt", "HospitalAmt", "RefundAmount", "IsGenerated", "IsComServ", "IsPrintCompSer", "AddedBy", "IsCancelled", "IsCancelledBy", "IsCancelledDate", "IsPathology", "IsRadiology", "IsPackage", "WardId", "BedId", "ServiceCode", "ServiceName", "CompanyServiceName", "IsInclusionExclusion", "IsHospMrk", "PackageMainChargeID", "IsSelfOrCompanyService", "PackageId", "ChargesTime", "ClassId", "TariffId", "BillNo", "CreatedBy" };
                            var Packagescharge = item.ToDictionary();

                            foreach (var rProperty in Packagescharge.Keys.ToList())
                            {
                                if (!AEntity.Contains(rProperty))
                                    Packagescharge.Remove(rProperty);
                            }
                            Packagescharge["PackageMainChargeId"] = objItem1.ChargesId;
                            Packagescharge["BillNo"] = objBill.BillNo;
                            var VChargesId = odal1.ExecuteNonQueryNew("ps_insert_AddChargesPackages_1", CommandType.StoredProcedure, "ChargesId", Packagescharge);
                            item.ChargesId = Convert.ToInt32(VChargesId);
                            await _context.LogProcedureExecution(Packagescharge, nameof(AddCharge), item.ChargesId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, currentUserName);

                            // //   Package Service add in Bill Details
                            Dictionary<string, object> OPBillDet2 = new()
                            {
                                ["BillNo"] = objBill.BillNo,
                                ["ChargesId"] = VChargesId
                            };

                            odal1.ExecuteNonQueryNew("ps_insert_BillDetails_1", CommandType.StoredProcedure,"", OPBillDet2);
                            await _context.LogProcedureExecution(bentity, nameof(Bill), objBill.BillNo.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, currentUserName);


                        }
                    }
                    // Save Log
                    await _context.SaveChangesAsync(CurrentUserId, currentUserName);

                } 

                // Commit Transaction (Only Once)
                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                // Rollback Transaction
                await transaction.RollbackAsync();
                throw;
            }
          
        }
    

        public virtual async Task RegisteredAppBillInsert(Registration objRegistration, VisitDetail objVisitDetail, Bill objBill, Payment objPayment, List<AddCharge> ObjaddCharge, int CurrentUserId, string CurrentUserName)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
                odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

                string[] rEntity = { "RegDate", "RegTime", "PrefixId", "FirstName", "MiddleName", "LastName", "Address", "City", "PinNo", "DateofBirth", "Age", "GenderId", "PhoneNo", "MobileNo", "AddedBy", "AgeYear", "AgeMonth", "AgeDay", "CountryId", "StateId", "CityId", "MaritalStatusId", "IsCharity", "ReligionId", "AreaId", "IsSeniorCitizen", "AadharCardNo", "PanCardNo", "Photo", "EmgContactPersonName", "EmgRelationshipId", "EmgMobileNo", "EmgLandlineNo", "EngAddress", "EmgAadharCardNo", "EmgDrivingLicenceNo", "MedTourismPassportNo", "MedTourismVisaIssueDate", "MedTourismVisaValidityDate", "MedTourismNationalityId", "MedTourismCitizenship", "MedTourismPortOfEntry", "MedTourismDateOfEntry", "MedTourismResidentialAddress", "MedTourismOfficeWorkAddress", "RegId", "EmailId", "MembershipId" };
                var entity = objRegistration.ToDictionary();
                foreach (var rProperty in entity.Keys.ToList())
                {
                    if (!rEntity.Contains(rProperty))
                        entity.Remove(rProperty);
                }
                odal.ExecuteNonQueryNew("ps_update_Registration_1", CommandType.StoredProcedure, "", entity);
                await _context.LogProcedureExecution(entity, nameof(Registration), objRegistration.RegId.ToInt(), Core.Domain.Logging.LogAction.Edit, CurrentUserId, CurrentUserName);


                string[] rVisitEntity = { "RegId", "VisitDate", "VisitTime", "UnitId", "PatientTypeId", "ConsultantDocId", "RefDocId", "TariffId", "CompanyId", "AddedBy", "UpdatedBy", "IsCancelledBy", "IsCancelled", "IsCancelledDate", "ClassId", "DepartmentId", "PatientOldNew", "FirstFollowupVisit", "AppPurposeId", "FollowupDate", "CrossConsulFlag", "PhoneAppId", "CampId", "CrossConsultantDrId", "VisitId" };
                var visitentity = objVisitDetail.ToDictionary();
                foreach (var rProperty in visitentity.Keys.ToList())
                {
                    if (!rVisitEntity.Contains(rProperty))
                        visitentity.Remove(rProperty);
                }
                string VisitId = odal.ExecuteNonQueryNew("ps_insert_VisitDetails_1", CommandType.StoredProcedure, "VisitId", visitentity);
                objVisitDetail.VisitId = Convert.ToInt32(VisitId);
                objBill.OpdIpdId = objVisitDetail.VisitId;
                //objBill.RegNo = Convert.ToInt64(objRegistration.RegNo);
                await _context.LogProcedureExecution(visitentity, nameof(VisitDetail), objVisitDetail.VisitId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);
                var tokenObj = new
                {
                    VisitId = Convert.ToInt32(VisitId)
                };
                odal.ExecuteNonQueryNew("ps_Insert_TokenNumber_DoctorWise", CommandType.StoredProcedure,"", tokenObj.ToDictionary());
                await _context.LogProcedureExecution(tokenObj.ToDictionary(), nameof(VisitDetail), objVisitDetail.VisitId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

                //_context.VisitDetails.Add(objVisitDetail);
                //await _context.SaveChangesAsync();
                //objBill.OpdIpdId = objVisitDetail.VisitId;

                

                string[] BEntity = { "OpdIpdId", "RegNo",  "PatientName", "Ipdno", "AgeYear", "AgeMonth", "AgeDays", "DoctorId", "DoctorName", "WardId", "BedId","PatientType", "CompanyName", "CompanyAmt",
                    "PatientAmt","TotalAmt","ConcessionAmt","NetPayableAmt","PaidAmt","BalanceAmt","BillDate","OpdIpdType","AddedBy","TotalAdvanceAmount","AdvanceUsedAmount","BillTime","ConcessionReasonId","IsSettled","IsPrinted","IsFree","CompanyId","TariffId","UnitId","InterimOrFinal","CompanyRefNo","ConcessionAuthorizationName","SpeTaxPer","SpeTaxAmt","CompDiscAmt","DiscComments","CashCounterId","CreatedBy","GovtApprovedAmt","BillNo"};
                var bentity = objBill.ToDictionary();
                foreach (var rProperty in bentity.Keys.ToList())
                {
                    if (!BEntity.Contains(rProperty))
                        bentity.Remove(rProperty);
                }
                string vBillNo = odal.ExecuteNonQueryNew("ps_insert_Bill_1", CommandType.StoredProcedure, "BillNo", bentity);
                objBill.BillNo = Convert.ToInt32(vBillNo);
                await _context.LogProcedureExecution(bentity, nameof(Bill), objBill.BillNo.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


               
                    foreach (var objItem1 in objBill.AddCharges)
                    {
                        // Add Charges Code
                        objItem1.BillNo = objBill.BillNo;
                        objItem1.ChargesDate = Convert.ToDateTime(objItem1.ChargesDate);
                        objItem1.IsCancelledDate = Convert.ToDateTime(objItem1.IsCancelledDate);
                        objItem1.ChargesTime = Convert.ToDateTime(objItem1.ChargesTime);
                        objItem1.OpdIpdId = objVisitDetail.VisitId;
                        objItem1.CreatedDate = AppTime.Now;
                        
                        _context.AddCharges.Add(objItem1);
                    objItem1.CreatedDate = AppTime.Now;
                    _context.AddCharges.Add(objItem1);
                        await _context.SaveChangesAsync();

                        // Bill Details Code
                        BillDetail objBillDet = new()
                        {
                            BillNo = objBill.BillNo,
                            ChargesId = objItem1?.ChargesId
                        };
                        _context.BillDetails.Add(objBillDet);
                        await _context.SaveChangesAsync();

                        // Pathology Code
                        if (objItem1.IsPathology == 1)
                        {
                            TPathologyReportHeader objPatho = new()
                            {
                                PathDate = objItem1.ChargesDate,
                                PathTime = objItem1?.ChargesDate,
                                OpdIpdType = objItem1?.OpdIpdType,
                                OpdIpdId = objItem1?.OpdIpdId,
                                PathTestId = objItem1?.ServiceId,
                                AddedBy = objItem1?.AddedBy,
                                ChargeId = objItem1?.ChargesId,
                                IsCompleted = false,
                                IsPrinted = false,
                                IsSampleCollection = false,
                                TestType = false,
                                RegNo = objBill.RegNo.ToString(),
                                Opipnumber = objBill.Ipdno,
                                DoctorName = objBill.DoctorName,
                                CreatedBy = CurrentUserId,
                                CreatedDate = AppTime.Now

                            };

                            _context.TPathologyReportHeaders.Add(objPatho);
                            await _context.SaveChangesAsync();
                        }
                        // Radiology Code
                        if (objItem1?.IsRadiology == 1)
                        {
                            TRadiologyReportHeader objRadio = new()
                            {
                                RadDate = objItem1.ChargesDate,
                                RadTime = objItem1?.ChargesDate,
                                OpdIpdType = objItem1?.OpdIpdType,
                                OpdIpdId = objItem1?.OpdIpdId,
                                RadTestId = objItem1?.ServiceId,
                                AddedBy = objItem1?.AddedBy,
                                ChargeId = objItem1?.ChargesId,
                                IsCompleted = false,
                                IsCancelled = 0,
                                IsPrinted = false,
                                TestType = false,
                                RegNo = objBill.RegNo.ToString(),
                                Opipnumber = objBill.Ipdno,
                                DoctorName = objBill.DoctorName,
                                CreatedBy = CurrentUserId,
                                CreatedDate = AppTime.Now
                            };

                            _context.TRadiologyReportHeaders.Add(objRadio);
                            await _context.SaveChangesAsync();
                        }
                        if (objItem1.IsPackage == 1)
                        {
                            foreach (var item in ObjaddCharge)
                            {
                                string[] AEntity = { "ChargesId", "ChargesDate", "OpdIpdType", "OpdIpdId", "ServiceId", "Price", "Qty", "UnitId", "TotalAmt", "ConcessionPercentage", "ConcessionAmount", "NetAmount", "DoctorId", "DoctorName", "DocPercentage", "DocAmt", "HospitalAmt", "RefundAmount", "IsGenerated", "IsComServ", "IsPrintCompSer", "AddedBy", "IsCancelled", "IsCancelledBy", "IsCancelledDate", "IsPathology", "IsRadiology", "IsPackage", "WardId", "BedId", "ServiceCode", "ServiceName", "CompanyServiceName", "IsInclusionExclusion", "IsHospMrk", "PackageMainChargeID", "IsSelfOrCompanyService", "PackageId", "ChargesTime", "ClassId", "TariffId", "BillNo", "CreatedBy" };
                                var Packagescharge = item.ToDictionary();

                                foreach (var rProperty in Packagescharge.Keys.ToList())
                                {
                                    if (!AEntity.Contains(rProperty))
                                        Packagescharge.Remove(rProperty);
                                }
                                Packagescharge["PackageMainChargeId"] = objItem1.ChargesId;
                                Packagescharge["BillNo"] = objBill.BillNo;
                                var VChargesId = odal.ExecuteNonQueryNew("ps_insert_AddChargesPackages_1", CommandType.StoredProcedure, "ChargesId", Packagescharge);
                                item.ChargesId = Convert.ToInt32(VChargesId);
                                await _context.LogProcedureExecution(Packagescharge, nameof(AddCharge), item.ChargesId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

                                // //   Package Service add in Bill Details
                                Dictionary<string, object> OPBillDet2 = new()
                                {
                                    ["BillNo"] = objBill.BillNo,
                                    ["ChargesId"] = VChargesId
                                };

                                odal.ExecuteNonQueryNew("ps_insert_BillDetails_1", CommandType.StoredProcedure,"", OPBillDet2);
                                await _context.LogProcedureExecution(bentity, nameof(Bill), objBill.BillNo.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

                            }

                        }


                    }

                    string[] rPaymentEntity = { "PaymentId", "UnitId", "BillNo", "ReceiptNo", "PaymentDate", "PaymentTime", "CashPayAmount", "ChequePayAmount", "ChequeNo", "BankName", "ChequeDate", "CardPayAmount", "CardNo", "CardBankName", "CardDate", "AdvanceUsedAmount", "AdvanceId", "RefundId", "TransactionType", "Remark", "AddBy", "IsCancelled", "SalesId", "IsCancelledBy", "IsCancelledDate", "NeftpayAmount", "Neftno", "NeftbankMaster", "Neftdate", "PayTmamount", "PayTmtranNo", "PayTmdate", "Tdsamount", "Wfamount", "CompanyId" };
                    Payment objPay = new();
                    objPay = objPayment;
                    objPay.BillNo = objBill.BillNo;
                    var entity2 = objPayment.ToDictionary();
                    foreach (var rProperty in entity2.Keys.ToList())
                    {
                        if (!rPaymentEntity.Contains(rProperty))
                            entity2.Remove(rProperty);
                    }
                    entity2["OPDIPDType"] = 0; // Ensure objpayment has OPDIPDType
                    string PaymentId = odal.ExecuteNonQueryNew("ps_Commoninsert_Payment_1", CommandType.StoredProcedure, "PaymentId", entity2);
                    objPayment.PaymentId = Convert.ToInt32(PaymentId);
                    await _context.LogProcedureExecution(entity2, nameof(Payment), objPayment.PaymentId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);
                    // Save Log
                    await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);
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

        public virtual async Task InsertAsyncTDrbill(TDrbill ObjTDrbill, List<TDrbillDet> ObjTDrbillDet, List<TDraddCharge> ObjTDraddCharge, TApprovalHeader ObjTApprovalHeader, int CurrentUserId, string CurrentUserName)
        {
            // Begin Transaction
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
                odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

                string[] DEntity = { "Drbno", "OpdIpdId",  "TotalAmt", "ConcessionAmt", "NetPayableAmt", "PaidAmt", "BalanceAmt", "BillDate", "OpdIpdType", "IsCancelled", "PbillNo","TotalAdvanceAmount", "AdvanceUsedAmount", "AddedBy",
                    "CashCounterId","BillTime","ConcessionReasonId","IsSettled","IsPrinted","IsFree","CompanyId","TariffId","UnitId","InterimOrFinal","CompanyRefNo","ConcessionAuthorizationName","TaxPer", "TaxAmount","IsApproved","StageStatus"};
                var bentity = ObjTDrbill.ToDictionary();
                foreach (var rProperty in bentity.Keys.ToList())
                {
                    if (!DEntity.Contains(rProperty))
                        bentity.Remove(rProperty);
                }
                string VDrbno = odal.ExecuteNonQueryNew("PS_Insert_T_DRBill", CommandType.StoredProcedure, "Drbno", bentity);
                ObjTDrbill.Drbno = Convert.ToInt32(VDrbno);
                await _context.LogProcedureExecution(bentity, nameof(TDrbill), ObjTDrbill.Drbno.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

                foreach (var item in ObjTDraddCharge)
                {
                    item.BillNo = Convert.ToInt32(VDrbno);

                    string[] CREntity = { "ChargesId", "ChargesDate", "ChargesTime", "OpdIpdType", "OpdIpdId", "UnitId", "ServiceId", "ClassId", "TariffId", "Price", "Qty", "TotalAmt", "ConcessionPercentage", "ConcessionAmount", "NetAmount", "DoctorId", "DoctorName", "DocPercentage", "DocAmt", "HospitalAmt", "RefundAmount", "IsPathology", "IsRadiology", "IsDoctorShareGenerated", "IsInterimBillFlag", "IsPackage", "PackageId", "PackageMainChargeId", "IsSelfOrCompanyService" ,
                        "CPrice", "CQty","CTotalAmount","IsComServ","IsPrintCompSer","ChPrice","ChQty","ChTotalAmount","IsBillableCharity","SalesId","IsGenerated","IsApprovedByCamp","WardId","BedId","ServiceCode","ServiceName","CompanyServiceName","IsInclusionExclusion","IsHospMrk","BillNo","IsCancelled","IsCancelledBy","IsCancelledDate","AddedBy","CreatedBy" };
                    var centity = item.ToDictionary();
                    foreach (var rProperty in centity.Keys.ToList())
                    {
                        if (!CREntity.Contains(rProperty))
                            centity.Remove(rProperty);
                    }
                    string VChargId = odal.ExecuteNonQueryNew("PS_Insert_T_DRAddCharges", CommandType.StoredProcedure, "ChargesId", centity);
                    item.ChargesId = Convert.ToInt32(VChargId);
                    await _context.LogProcedureExecution( centity, nameof(TDraddCharge), item.ChargesId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId,  CurrentUserName);
                    Dictionary<string, object> tokenObj = new()
                    {
                        ["DRNo"] = VDrbno,
                        ["ChargesID"] = VChargId
                    };
                   
                    odal.ExecuteNonQueryNew("PS_Insert_T_DRBillDet", CommandType.StoredProcedure,"",tokenObj);
                    await _context.LogProcedureExecution( tokenObj, nameof(TDrbillDet), item.ChargesId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

                    if (ObjTApprovalHeader != null)
                    {
                        ObjTApprovalHeader.TranId = Convert.ToInt32(VDrbno);
                        string[] AEntity = { "ApprovalId", "ApprovalNo", "Date", "Time", "TranId", "TransactionType", "ApprovalStatus", "AuthorizeBy", "ApprovedDateTime", "Comment", "CreatedBy" };
                        var aentity = ObjTApprovalHeader.ToDictionary();
                        foreach (var rProperty in aentity.Keys.ToList())
                        {
                            if (!AEntity.Contains(rProperty))
                                aentity.Remove(rProperty);
                        }
                        string Approval = odal.ExecuteNonQueryNew("PS_Insert_T_ApprovalHeader", CommandType.StoredProcedure, "ApprovalId", aentity);
                        ObjTApprovalHeader.ApprovalId = Convert.ToInt32(Approval);

                        await _context.LogProcedureExecution(tokenObj, nameof(TApprovalHeader), item.ChargesId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);
                    }
                }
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
        public virtual async Task UpdateAsyncTDrbill(TDrbill ObjTDrbill, List<TDrbillDet> ObjTDrbillDet, List<TDraddCharge> ObjTDraddCharge, int CurrentUserId, string CurrentUserName)
        {

            // Begin Transaction
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
            DatabaseHelper odal = new();
            odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
            odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction
            var tokensObj = new
            {
                Drbno = Convert.ToInt32(ObjTDrbill.Drbno)
            };
            odal.ExecuteNonQueryNew("Delete_OPDraftBill", CommandType.StoredProcedure,"", tokensObj.ToDictionary());
            await _context.LogProcedureExecution(tokensObj.ToDictionary(),nameof(TDrbill),ObjTDrbill.Drbno.ToInt(),Core.Domain.Logging.LogAction.Delete,CurrentUserId,CurrentUserName);

            string[] DEntity = { "Drbno", "OpdIpdId",  "TotalAmt", "ConcessionAmt", "NetPayableAmt", "PaidAmt", "BalanceAmt", "BillDate", "OpdIpdType", "IsCancelled", "PbillNo","TotalAdvanceAmount", "AdvanceUsedAmount", "AddedBy",
                    "CashCounterId","BillTime","ConcessionReasonId","IsSettled","IsPrinted","IsFree","CompanyId","TariffId","UnitId","InterimOrFinal","CompanyRefNo","ConcessionAuthorizationName","TaxPer", "TaxAmount","IsApproved","StageStatus"};
            var bentity = ObjTDrbill.ToDictionary();
            foreach (var rProperty in bentity.Keys.ToList())
            {
                if (!DEntity.Contains(rProperty))
                    bentity.Remove(rProperty);
            }
            odal.ExecuteNonQueryNew("PS_Update_T_DRBill", CommandType.StoredProcedure,"", bentity);
            await _context.LogProcedureExecution(bentity, nameof(TDrbill), ObjTDrbill.Drbno.ToInt(), Core.Domain.Logging.LogAction.Edit, CurrentUserId, CurrentUserName);


                foreach (var item in ObjTDraddCharge)
                {
                    item.BillNo = Convert.ToInt32(ObjTDrbill.Drbno);

                    string[] CREntity = { "ChargesId", "ChargesDate", "ChargesTime", "OpdIpdType", "OpdIpdId", "UnitId", "ServiceId", "ClassId", "TariffId", "Price", "Qty", "TotalAmt", "ConcessionPercentage", "ConcessionAmount", "NetAmount", "DoctorId", "DoctorName", "DocPercentage", "DocAmt", "HospitalAmt", "RefundAmount", "IsPathology", "IsRadiology", "IsDoctorShareGenerated", "IsInterimBillFlag", "IsPackage", "PackageId", "PackageMainChargeId", "IsSelfOrCompanyService" ,
                        "CPrice", "CQty","CTotalAmount","IsComServ","IsPrintCompSer","ChPrice","ChQty","ChTotalAmount","IsBillableCharity","SalesId","IsGenerated","IsApprovedByCamp","WardId","BedId","ServiceCode","ServiceName","CompanyServiceName","IsInclusionExclusion","IsHospMrk","BillNo","IsCancelled","IsCancelledBy","IsCancelledDate","AddedBy","CreatedBy" };
                    var centity = item.ToDictionary();
                    foreach (var rProperty in centity.Keys.ToList())
                    {
                        if (!CREntity.Contains(rProperty))
                            centity.Remove(rProperty);
                    }
                    string VChargId = odal.ExecuteNonQueryNew("PS_Insert_T_DRAddCharges", CommandType.StoredProcedure, "ChargesId", centity);
                    item.ChargesId = Convert.ToInt32(VChargId);
                    await _context.LogProcedureExecution(centity, nameof(TDraddCharge), item.ChargesId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

                    Dictionary<string, object> tokenObj = new()
                    {
                        ["DRNo"] = ObjTDrbill.Drbno,
                        ["ChargesID"] = VChargId
                    };

                    odal.ExecuteNonQueryNew("PS_Insert_T_DRBillDet", CommandType.StoredProcedure,"", tokenObj);
                    await _context.LogProcedureExecution(tokenObj, nameof(TDrbillDet), Convert.ToInt32(VChargId), Core.Domain.Logging.LogAction.Add,  CurrentUserId,  CurrentUserName);

                }
                // Save Log
                await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);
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

        public virtual async Task Cancel(TDrbill ObjTDrbill, int CurrentUserId, string CurrentUserName)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
            DatabaseHelper odal = new();
            odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
            odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

            string[] DEntity = { "Drbno", "IsCancelled", "IsCancelledBy", "IsCancelledDate" };
            var dentity = ObjTDrbill.ToDictionary();
            foreach (var rProperty in dentity.Keys.ToList())
            {
                if (!DEntity.Contains(rProperty))
                    dentity.Remove(rProperty);
        
            }
            dentity["IsCancelledBy"] = CurrentUserId;
            dentity["IsCancelledDate"] = DateTime.Now;
            odal.ExecuteNonQueryNew("ps_opDraftBillCancel", CommandType.StoredProcedure,"", dentity);
            await _context.LogProcedureExecution(dentity, nameof(TDrbill), ObjTDrbill.Drbno.ToInt(), Core.Domain.Logging.LogAction.Delete, CurrentUserId, CurrentUserName);
            // Save Log
            await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);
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




        public virtual async Task InsertAsyncSP1(Bill objBill, Payment objPayment, List<AddCharge> ObjaddCharge, List<TPayment> ObjTPayment, TDrbill ObjTDrbill, List<AdvanceDetail> ObjadvanceDetailList, AdvanceHeader ObjadvanceHeader, int CurrentUserId, string CurrentUserName)
        {

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
                odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

                string[] BEntity = { "OpdIpdId", "RegNo",  "PatientName", "Ipdno", "AgeYear", "AgeMonth", "AgeDays", "DoctorId", "DoctorName", "WardId", "BedId","PatientType", "CompanyName", "CompanyAmt",
                    "PatientAmt","TotalAmt","ConcessionAmt","NetPayableAmt","PaidAmt","BalanceAmt","BillDate","OpdIpdType","AddedBy","TotalAdvanceAmount","AdvanceUsedAmount","BillTime","ConcessionReasonId",
                    "IsSettled","IsPrinted","IsFree","CompanyId","TariffId","UnitId","InterimOrFinal","CompanyRefNo","ConcessionAuthorizationName","SpeTaxPer","SpeTaxAmt","CompDiscAmt","DiscComments","CashCounterId","CreatedBy","BillNo","GovtApprovedAmt"};
                var bentity = objBill.ToDictionary();
                foreach (var rProperty in bentity.Keys.ToList())
                {
                    if (!BEntity.Contains(rProperty))
                        bentity.Remove(rProperty);
                }
                string vBillNo = odal.ExecuteNonQueryNew("ps_insert_Bill_1", CommandType.StoredProcedure, "BillNo", bentity);
                objBill.BillNo = Convert.ToInt32(vBillNo);
                await _context.LogProcedureExecution(bentity, nameof(Bill), objBill.BillNo.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


                foreach (var objItem1 in objBill.AddCharges)
                {
                    // Add Charges Code
                    objItem1.BillNo = objBill.BillNo;
                    objItem1.ChargesDate = Convert.ToDateTime(objItem1.ChargesDate);
                    objItem1.IsCancelledDate = Convert.ToDateTime(objItem1.IsCancelledDate);
                    objItem1.ChargesTime = Convert.ToDateTime(objItem1.ChargesTime);
                    _context.AddCharges.Add(objItem1);
                    await _context.SaveChangesAsync();

                    // Bill Details Code
                    BillDetail objBillDet = new()
                    {
                        BillNo = objBill.BillNo,
                        ChargesId = objItem1?.ChargesId
                    };
                    _context.BillDetails.Add(objBillDet);
                    await _context.SaveChangesAsync();

                    // Pathology Code
                    if (objItem1.IsPathology == 1)
                    {
                        TPathologyReportHeader objPatho = new()
                        {
                            PathDate = objItem1.ChargesDate,
                            PathTime = objItem1?.ChargesTime,
                            OpdIpdType = objItem1?.OpdIpdType,
                            OpdIpdId = objItem1?.OpdIpdId,
                            PathTestId = objItem1?.ServiceId,
                            AddedBy = objItem1?.AddedBy,
                            ChargeId = objItem1?.ChargesId,
                            IsCompleted = false,
                            IsPrinted = false,
                            IsSampleCollection = false,
                            TestType = false,
                            PatientName = objBill.PatientName,
                            RegNo = objBill.RegNo.ToString(),
                            Opipnumber = objBill.Ipdno,
                            DoctorName = objBill.DoctorName,
                            CreatedBy = CurrentUserId,
                            CreatedDate = AppTime.Now
                        };

                        _context.TPathologyReportHeaders.Add(objPatho);
                        await _context.SaveChangesAsync();
                    }
                    // Radiology Code
                    if (objItem1?.IsRadiology == 1)
                    {
                        TRadiologyReportHeader objRadio = new()
                        {
                            RadDate = objItem1.ChargesDate,
                            RadTime = objItem1?.ChargesTime,
                            OpdIpdType = objItem1?.OpdIpdType,
                            OpdIpdId = objItem1?.OpdIpdId,
                            RadTestId = objItem1?.ServiceId,
                            AddedBy = objItem1?.AddedBy,
                            ChargeId = objItem1?.ChargesId,
                            IsCompleted = false,
                            IsCancelled = 0,
                            IsPrinted = false,
                            TestType = false,
                            RegNo = objBill.RegNo.ToString(),
                            Opipnumber = objBill.Ipdno,
                            DoctorName = objBill.DoctorName,
                            CreatedBy = CurrentUserId,
                            CreatedDate = AppTime.Now,
                            PatientName = objBill.PatientName,

                        };

                        _context.TRadiologyReportHeaders.Add(objRadio);
                        await _context.SaveChangesAsync();
                    }
                    if (objItem1.IsPackage == 1)
                    {
                        foreach (var item in ObjaddCharge)
                        {
                            string[] AEntity = { "ChargesId", "ChargesDate", "OpdIpdType", "OpdIpdId", "ServiceId", "Price", "Qty", "UnitId", "TotalAmt", "ConcessionPercentage", "ConcessionAmount", "NetAmount", "DoctorId", "DoctorName", "DocPercentage", "DocAmt", "HospitalAmt", "RefundAmount", "IsGenerated", "IsComServ", "IsPrintCompSer", "AddedBy", "IsCancelled", "IsCancelledBy", "IsCancelledDate", "IsPathology", "IsRadiology", "IsPackage", "WardId", "BedId", "ServiceCode", "ServiceName", "CompanyServiceName", "IsInclusionExclusion", "IsHospMrk", "PackageMainChargeID", "IsSelfOrCompanyService", "PackageId", "ChargesTime", "ClassId", "TariffId", "BillNo", "CreatedBy", "IsOtherService" };
                            var Packagescharge = item.ToDictionary();

                            foreach (var rProperty in Packagescharge.Keys.ToList())
                            {
                                if (!AEntity.Contains(rProperty))
                                    Packagescharge.Remove(rProperty);
                            }
                            Packagescharge["PackageMainChargeId"] = objItem1.ChargesId;
                            Packagescharge["BillNo"] = objBill.BillNo;

                            var VChargesId = odal.ExecuteNonQueryNew("ps_insert_AddChargesPackages_1", CommandType.StoredProcedure, "ChargesId", Packagescharge);
                            item.ChargesId = Convert.ToInt32(VChargesId);
                            await _context.LogProcedureExecution(Packagescharge, nameof(AddCharge), item.ChargesId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


                            // //   Package Service add in Bill Details
                            Dictionary<string, object> OPBillDet2 = new()
                            {
                                ["BillNo"] = objBill.BillNo,
                                ["ChargesId"] = VChargesId
                            };

                            //odal.ExecuteNonQueryNew("ps_insert_BillDetails_1", CommandType.StoredProcedure, OPBillDet2);
                            odal.ExecuteNonQueryNew("m_insert_BillDetails_1", CommandType.StoredProcedure, "", OPBillDet2);
                            await _context.LogProcedureExecution(OPBillDet2, nameof(BillDetail), Convert.ToInt32(VChargesId), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);
                        }

                    }

                }

                string[] rPaymentEntity = { "PaymentId", "UnitId", "BillNo", "ReceiptNo", "PaymentDate", "PaymentTime", "CashPayAmount", "ChequePayAmount", "ChequeNo", "BankName", "ChequeDate", "CardPayAmount", "CardNo", "CardBankName", "CardDate", "AdvanceUsedAmount", "AdvanceId", "RefundId", "TransactionType", "Remark", "AddBy", "IsCancelled", "SalesId", "IsCancelledBy", "IsCancelledDate", "NeftpayAmount", "Neftno", "NeftbankMaster", "Neftdate", "PayTmamount", "PayTmtranNo", "PayTmdate", "Tdsamount", "Wfamount", "CompanyId" };
                Payment objPay = new();
                objPay = objPayment;
                objPay.BillNo = objBill.BillNo;
                var entity2 = objPayment.ToDictionary();
                foreach (var rProperty in entity2.Keys.ToList())
                {
                    if (!rPaymentEntity.Contains(rProperty))
                        entity2.Remove(rProperty);
                }
                entity2["OPDIPDType"] = 0; // Ensure objpayment has OPDIPDType
                string PaymentId = odal.ExecuteNonQueryNew("ps_Commoninsert_Payment_1", CommandType.StoredProcedure, "PaymentId", entity2);
                objPayment.PaymentId = Convert.ToInt32(PaymentId);
                await _context.LogProcedureExecution(entity2, nameof(Payment), objPayment.PaymentId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


                foreach (var item in ObjTPayment)
                {
                    string[] PEntity = { "PaymentId", "UnitId",  "BillNo", "Opdipdtype", "PaymentDate", "PaymentTime", "PayAmount", "TranNo", "BankName", "ValidationDate", "AdvanceUsedAmount","Comments", "PayMode", "OnlineTranNo",
                        "OnlineTranResponse","CompanyId","AdvanceId","RefundId","CashCounterId","TransactionType","IsSelfOrcompany","TranMode","CreatedBy","TransactionLabel"};

                    TPayment objTPay = new();
                    objTPay = item;
                    objTPay.BillNo = objBill.BillNo;

                    var pentity = item.ToDictionary();
                    foreach (var rProperty in pentity.Keys.ToList())
                    {
                        if (!PEntity.Contains(rProperty))
                            pentity.Remove(rProperty);
                    }
                    string VPaymentId = odal.ExecuteNonQueryNew("ps_insert_T_Payment", CommandType.StoredProcedure, "PaymentId", pentity);
                    item.PaymentId = Convert.ToInt32(VPaymentId);
                    await _context.LogProcedureExecution(pentity, nameof(TPayment), item.PaymentId.ToInt(), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);
                }


                if (ObjTDrbill != null && ObjTDrbill.Drbno > 0)
                {
                    Dictionary<string, object> tentity = new()
                    {
                        ["DRBNo"] = ObjTDrbill.Drbno,
                        ["PBillNo"] = vBillNo
                    };

                    odal.ExecuteNonQuery("PS_UpdateDraft", CommandType.StoredProcedure, tentity);
                    await _context.LogProcedureExecution(tentity, nameof(TDrbill), ObjTDrbill.Drbno.ToInt(), Core.Domain.Logging.LogAction.Edit, CurrentUserId, CurrentUserName);
                }


                foreach (var item in ObjadvanceDetailList)
                {

                    string[] ADetailEntity = { "AdvanceDetailId", "UsedAmount", "BalanceAmount" };
                    var AdvanceDetailEntity = item.ToDictionary();
                    foreach (var rProperty in AdvanceDetailEntity.Keys.ToList())
                    {
                        if (!ADetailEntity.Contains(rProperty))
                            AdvanceDetailEntity.Remove(rProperty);
                    }
                    odal.ExecuteNonQuery("ps_update_AdvanceDetail_1", CommandType.StoredProcedure, AdvanceDetailEntity);
                    await _context.LogProcedureExecution(AdvanceDetailEntity, nameof(AdvanceDetail), item.AdvanceDetailId.ToInt(), Core.Domain.Logging.LogAction.Edit, CurrentUserId, CurrentUserName);
                }

                string[] AHeaderEntity = { "AdvanceId", "AdvanceUsedAmount", "BalanceAmount" };
                var AdvanceHeaderEntity = ObjadvanceHeader.ToDictionary();
                foreach (var rProperty in AdvanceHeaderEntity.Keys.ToList())
                {
                    if (!AHeaderEntity.Contains(rProperty))
                        AdvanceHeaderEntity.Remove(rProperty);
                }
                odal.ExecuteNonQuery("ps_update_AdvanceHeader_1", CommandType.StoredProcedure, AdvanceHeaderEntity);

                // Save Log
                await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);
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

    }
}

