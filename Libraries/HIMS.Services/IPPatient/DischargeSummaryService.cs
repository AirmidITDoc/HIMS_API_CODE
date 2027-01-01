using HIMS.Core.Domain.Grid;
using HIMS.Data;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.IPPatient;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Extensions;
using HIMS.Data.Models;
using HIMS.Services.Utilities;
using LinqToDB;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Security.Principal;
using System.Transactions;
using System.Xml;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace HIMS.Services.IPPatient
{
    public class DischargeSummaryService : IDischargeSummaryService
    {
        private readonly HIMSDbContext _context;
        public DischargeSummaryService(HIMSDbContext HIMSDbContext)
        {
            _context = HIMSDbContext;
        }
        public virtual async Task<IPagedList<PatientClearanceAprovViewListDto>> GetListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<PatientClearanceAprovViewListDto>(model, "m_Rtrv_PatientClearanceAprovViewList");
        }
        public virtual async Task<IPagedList<PatientClearanceApprovalListDto>> GetListAsyncP(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<PatientClearanceApprovalListDto>(model, "m_Rtrv_PatientClearanceApprovalList");
        }
        public virtual async Task<IPagedList<DischrageSummaryListDTo>> IPDischargesummaryList(GridRequestModel objGrid)
        {
            return await DatabaseHelper.GetGridDataBySp<DischrageSummaryListDTo>(objGrid, "ps_Rtrv_T_DischargeSummary");
        }

        public virtual async Task<IPagedList<IPPrescriptiononDischargeListDto>> IPPrescriptionDischargesummaryList(GridRequestModel objGrid)
        {
            return await DatabaseHelper.GetGridDataBySp<IPPrescriptiononDischargeListDto>(objGrid, "ps_Rtrv_IP_Prescription_Discharge");
        }

        public virtual async Task<IPagedList<DischargeSummaryProvisionalDiagnosisListDto>> GetListAsyncK(GridRequestModel objGrid)
        {
            return await DatabaseHelper.GetGridDataBySp<DischargeSummaryProvisionalDiagnosisListDto>(objGrid, "ps_DischargeSummary_ProvisionalDiagnosis");
        }

        public List<TIpAdmissionDiagnosisInformation> GetIPDiagnosis(int AdmId)
        {
            DatabaseHelper sql = new();

            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@AdmId", AdmId);

            return sql.FetchListByQuery<TIpAdmissionDiagnosisInformation>( "EXEC ps_RrvAdmissionDiagnosisInformation @AdmId", para);
        }

        public virtual async Task InsertAsync(DischargeSummary ObjDischargeSummary, List<TIpPrescriptionDischarge> ObjTIpPrescriptionDischarge, int CurrentUserId, string CurrentUserName)
        {
            // Open transaction
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // //Add header table records
            DatabaseHelper odal = new();
            odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
            odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

            string[] rEntity = { "AdmissionId", "DischargeId", "History", "Diagnosis", "Investigation", "ClinicalFinding", "OpertiveNotes", "TreatmentGiven", "TreatmentAdvisedAfterDischarge", "Followupdate", "Remark", "DischargeSummaryDate", "OpDate", "Optime", "DischargeDoctor1", "DischargeDoctor2", "DischargeDoctor3", "DischargeSummaryTime", "DoctorAssistantName", "ClaimNumber", "PreOthNumber", "AddedBy", "UpdatedBy", "SurgeryProcDone", "Icd10code", "ClinicalConditionOnAdmisssion", "OtherConDrOpinions", "ConditionAtTheTimeOfDischarge", "PainManagementTechnique", "LifeStyle", "WarningSymptoms", "Radiology", "IsNormalOrDeath", "DischargeSummaryId" , "IsRefferal", "IsRefDepartmentId", "IsRefDoctorId", "CarePlanTitle", "CarePlanDescription", "FollowUpReason", "FollowUpDepartmentId", "FollowUpDoctorId", "FollowUpDescription", "TemplateDescriptionHtml" };
            var entity = ObjDischargeSummary.ToDictionary();
            foreach (var rProperty in entity.Keys.ToList())
            {
                if (!rEntity.Contains(rProperty))
                    entity.Remove(rProperty);
            }
            string VDischargeSummaryId = odal.ExecuteNonQuery("ps_insert_DischargeSummary_1", CommandType.StoredProcedure, "DischargeSummaryId", entity);
            ObjDischargeSummary.DischargeSummaryId = Convert.ToInt32(VDischargeSummaryId);
            await _context.LogProcedureExecution(entity, nameof(DischargeSummary), Convert.ToInt32(ObjDischargeSummary.DischargeSummaryId), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


            foreach (var item in ObjTIpPrescriptionDischarge)
            {

                string[] DEntity = { "OpdIpdId", "OpdIpdType", "Date", "Ptime", "ClassId", "GenericId", "DrugId", "DoseId", "Days", "InstructionId", "QtyPerDay", "TotalQty", "Instruction", "Remark", "IsEnglishOrIsMarathi", "StoreId", "CreatedBy" , "RouteId", "MethodId" };
                var pentity = item.ToDictionary();
                foreach (var rProperty in pentity.Keys.ToList())
                {
                    if (!DEntity.Contains(rProperty))
                        pentity.Remove(rProperty);
                }
                odal.ExecuteNonQuery("ps_insert_T_IP_Prescription_Discharge_1", CommandType.StoredProcedure, pentity);
                await _context.LogProcedureExecution(pentity, nameof(TIpPrescriptionDischarge), Convert.ToInt32(item.PrecriptionId), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


            }

                foreach (var messageType in new[] { "IPD_DISCHARGE_SUMMARY" })
                    await MessageProcessingUtility.ProcessMessageAsync(odal, _context, Convert.ToInt32(ObjDischargeSummary.DischargeSummaryId), messageType, nameof(DischargeSummary), ObjDischargeSummary.DischargeSummaryId.ToInt(), Core.Domain.Logging.LogAction.Edit, CurrentUserId, CurrentUserName);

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

        public virtual async Task UpdateSP(DischargeSummary ObjDischargeSummary, List<TIpPrescriptionDischarge> ObjTIpPrescriptionDischarge, int CurrentUserId, string CurrentUserName)
        { 
            // Open transaction
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // //Add header table records
            DatabaseHelper odal = new();
            odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
            odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

            string[] rEntity = { "DischargeSummaryId", "DischargeId", "History", "Diagnosis", "Investigation", "ClinicalFinding", "OpertiveNotes", "TreatmentGiven", "TreatmentAdvisedAfterDischarge", "Followupdate", "Remark", "OpDate", "Optime", "DischargeDoctor1", "DischargeDoctor2", "DischargeDoctor3", "DoctorAssistantName", "ClaimNumber", "PreOthNumber", "AddedBy", "UpdatedBy", "SurgeryProcDone", "Icd10code", "ClinicalConditionOnAdmisssion", "OtherConDrOpinions", "ConditionAtTheTimeOfDischarge", "PainManagementTechnique", "LifeStyle", "WarningSymptoms", "Radiology", "IsNormalOrDeath", "IsRefferal", "IsRefDepartmentId", "IsRefDoctorId", "CarePlanTitle", "CarePlanDescription", "FollowUpReason", "FollowUpDepartmentId", "FollowUpDoctorId", "FollowUpDescription", "TemplateDescriptionHtml" };
            var Uentity = ObjDischargeSummary.ToDictionary();
            foreach (var rProperty in Uentity.Keys.ToList())
            {
                if (!rEntity.Contains(rProperty))
                    Uentity.Remove(rProperty);
            }
            odal.ExecuteNonQuery("ps_update_DischargeSummary_1", CommandType.StoredProcedure, Uentity);
            await _context.LogProcedureExecution(Uentity, nameof(DischargeSummary), Convert.ToInt32(ObjDischargeSummary.DischargeSummaryId), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

            foreach (var item in ObjTIpPrescriptionDischarge)
            {
                var tokensObj = new
                {
                    OPDIPDID = Convert.ToInt32(item.OpdIpdId)
                };
                odal.ExecuteNonQuery("ps_Delete_T_IP_Prescription_Discharge", CommandType.StoredProcedure, tokensObj.ToDictionary());
                await _context.LogProcedureExecution(tokensObj.ToDictionary(), nameof(TIpPrescriptionDischarge), Convert.ToInt32(item.OpdIpdId), Core.Domain.Logging.LogAction.Delete, CurrentUserId, CurrentUserName);
            }


            foreach (var item in ObjTIpPrescriptionDischarge)
            {

                string[] DEntity1 = { "OpdIpdId", "OpdIpdType", "Date", "Ptime", "ClassId", "GenericId", "DrugId", "DoseId", "Days", "InstructionId", "QtyPerDay", "TotalQty", "Instruction", "Remark", "IsEnglishOrIsMarathi", "StoreId", "CreatedBy", "RouteId", "MethodId" };
                var pentity1 = item.ToDictionary();
                foreach (var rProperty in pentity1.Keys.ToList())
                {
                    if (!DEntity1.Contains(rProperty))
                        pentity1.Remove(rProperty);
                }
                odal.ExecuteNonQuery("ps_insert_T_IP_Prescription_Discharge_1", CommandType.StoredProcedure, pentity1);
                await _context.LogProcedureExecution(pentity1, nameof(TIpPrescriptionDischarge), Convert.ToInt32(item.PrecriptionId), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

            }

                foreach (var messageType in new[] { "IPD_DISCHARGE_SUMMARY" })
                    await MessageProcessingUtility.ProcessMessageAsync(odal, _context, Convert.ToInt32(ObjDischargeSummary.DischargeSummaryId), messageType, nameof(DischargeSummary), ObjDischargeSummary.DischargeSummaryId.ToInt(), Core.Domain.Logging.LogAction.Edit, CurrentUserId, CurrentUserName);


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

        public virtual async Task InsertTemplate(DischargeSummary ObjDischargeTemplate, List<TIpPrescriptionDischarge> ObjTIpPrescriptionTemplate, List<TIpAdmissionDiagnosisInformation> ObjTIpAdmissionDiagnosisInformation, int CurrentUserId, string CurrentUserName)
        {
            // Open transaction
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // //Add header table records
            DatabaseHelper odal = new();
            odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
            odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

            string[] rEntity = { "AdmissionId", "DischargeId", "Followupdate", "DischargeDoctor1", "DischargeDoctor2", "DischargeDoctor3", "AddedBy", "UpdatedBy", "IsNormalOrDeath", "DischargeSummaryId", "TemplateDescriptionHtml" };
            var Tentity = ObjDischargeTemplate.ToDictionary();
            foreach (var rProperty in Tentity.Keys.ToList())
            {
                if (!rEntity.Contains(rProperty))
                    Tentity.Remove(rProperty);
            }
            string TDischargeSummaryId = odal.ExecuteNonQueryNew("ps_insert_DischargeSummaryTemplate", CommandType.StoredProcedure, "DischargeSummaryId", Tentity);
            ObjDischargeTemplate.DischargeSummaryId = Convert.ToInt32(TDischargeSummaryId);
            await _context.LogProcedureExecution(Tentity, nameof(DischargeSummary), Convert.ToInt32(ObjDischargeTemplate.DischargeSummaryId), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


            foreach (var item in ObjTIpPrescriptionTemplate)
            {
                string[] DEntity = { "OpdIpdId", "OpdIpdType", "Date", "Ptime", "ClassId", "GenericId", "DrugId", "DoseId", "Days", "InstructionId", "QtyPerDay", "TotalQty", "Instruction", "Remark", "IsEnglishOrIsMarathi", "StoreId", "CreatedBy", "RouteId", "MethodId" };
                var pentity = item.ToDictionary();
                foreach (var rProperty in pentity.Keys.ToList())
                {
                    if (!DEntity.Contains(rProperty))
                        pentity.Remove(rProperty);
                }
                odal.ExecuteNonQueryNew("ps_insert_T_IP_Prescription_Discharge_1", CommandType.StoredProcedure, "", pentity);
                await _context.LogProcedureExecution(pentity, nameof(TIpPrescriptionDischarge), Convert.ToInt32(item.PrecriptionId), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

            }
            foreach (var item in ObjTIpAdmissionDiagnosisInformation)
            {

                string[] IEntity = { "IpdiagnosisId", "AdmId", "Diagnosis", "Icdcode", "Diagnosisinformation", "FlagCode", "CreatedBy" };
                var ientity = item.ToDictionary();
                foreach (var rProperty in ientity.Keys.ToList())
                {
                    if (!IEntity.Contains(rProperty))
                            ientity.Remove(rProperty);
                }
                string VIpdiagnosisId = odal.ExecuteNonQueryNew("ps_Insert_IP_AdmissionDiagnosisInformation", CommandType.StoredProcedure, "IpdiagnosisId", ientity);
                item.IpdiagnosisId = Convert.ToInt32(VIpdiagnosisId);
                await _context.LogProcedureExecution(ientity, nameof(TIpAdmissionDiagnosisInformation), Convert.ToInt32(item.IpdiagnosisId), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);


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
        public virtual async Task  UpdateTemplate(DischargeSummary ObjDischargeTemplate, List<TIpPrescriptionDischarge> ObjTIpPrescriptionTemplate, List<TIpAdmissionDiagnosisInformation> ObjTIpAdmissionDiagnosisInformation, int CurrentUserId, string CurrentUserName)
        {
            // Open transaction
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // //Add header table records
            DatabaseHelper odal = new();
            odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
            odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

            string[] rEntity = {"DischargeSummaryId", "AdmissionId", "DischargeId", "Followupdate", "DischargeDoctor1", "DischargeDoctor2", "DischargeDoctor3", "AddedBy", "UpdatedBy", "IsNormalOrDeath", "TemplateDescriptionHtml"};
            var Sentity = ObjDischargeTemplate.ToDictionary();
            foreach (var rProperty in Sentity.Keys.ToList())
            {
                if (!rEntity.Contains(rProperty))
                    Sentity.Remove(rProperty);
            }
            odal.ExecuteNonQueryNew("ps_update_DischargeSummaryTemplate", CommandType.StoredProcedure, "", Sentity);
            await _context.LogProcedureExecution(Sentity, nameof(DischargeSummary), Convert.ToInt32(ObjDischargeTemplate.DischargeSummaryId), Core.Domain.Logging.LogAction.Edit, CurrentUserId, CurrentUserName);

            var tokensObj = new
            {
                OPDIPDID = Convert.ToInt32(ObjDischargeTemplate.AdmissionId)
            };
       
            odal.ExecuteNonQuery("ps_Delete_T_IP_Prescription_Discharge", CommandType.StoredProcedure,tokensObj.ToDictionary());
            await _context.LogProcedureExecution(tokensObj.ToDictionary(), "ps_Delete_T_IP_Prescription_Discharge", ObjDischargeTemplate.AdmissionId.ToInt(), Core.Domain.Logging.LogAction.Delete, CurrentUserId, CurrentUserName);


            foreach (var item in ObjTIpPrescriptionTemplate)
            {
                string[] DEntity = { "OpdIpdId", "OpdIpdType", "Date", "Ptime", "ClassId", "GenericId", "DrugId", "DoseId", "Days", "InstructionId", "QtyPerDay", "TotalQty", "Instruction", "Remark", "IsEnglishOrIsMarathi", "StoreId", "CreatedBy", "RouteId", "MethodId" };
                var pentity = item.ToDictionary();
                foreach (var rProperty in pentity.Keys.ToList())
                {
                    if (!DEntity.Contains(rProperty))
                        pentity.Remove(rProperty);
                }
                odal.ExecuteNonQueryNew("ps_insert_T_IP_Prescription_Discharge_1", CommandType.StoredProcedure,"", pentity);
                await _context.LogProcedureExecution(pentity, nameof(TIpPrescriptionDischarge), Convert.ToInt32(item.PrecriptionId), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);
            }

                var tokensDiagnosis = new
                {
                    AdmId = Convert.ToInt32(ObjDischargeTemplate.AdmissionId)
                };

                odal.ExecuteNonQuery("Delete_T_Ip_AdmissionDiagnosisInformation",  CommandType.StoredProcedure, tokensDiagnosis.ToDictionary() );

                await _context.LogProcedureExecution(  tokensDiagnosis.ToDictionary(),  "Delete_T_Ip_AdmissionDiagnosisInformation",  Convert.ToInt32(ObjDischargeTemplate.AdmissionId),  Core.Domain.Logging.LogAction.Delete,   CurrentUserId,  CurrentUserName );

                if (ObjTIpAdmissionDiagnosisInformation != null && ObjTIpAdmissionDiagnosisInformation.Any())
                {
                    foreach (var item in ObjTIpAdmissionDiagnosisInformation)
                    {
                        string[] IEntity = {  "IpdiagnosisId",  "AdmId",  "Diagnosis",  "Icdcode",  "Diagnosisinformation",  "FlagCode",  "CreatedBy" };

                        var ientity = item.ToDictionary();

                        foreach (var rProperty in ientity.Keys.ToList())
                        {
                            if (!IEntity.Contains(rProperty))
                                ientity.Remove(rProperty);
                        }

                        string VIpdiagnosisId = odal.ExecuteNonQueryNew( "ps_Insert_IP_AdmissionDiagnosisInformation",  CommandType.StoredProcedure,  "IpdiagnosisId", ientity );

                        item.IpdiagnosisId = Convert.ToInt32(VIpdiagnosisId);

                        await _context.LogProcedureExecution(  ientity,  nameof(TIpAdmissionDiagnosisInformation),  Convert.ToInt32(item.IpdiagnosisId),  Core.Domain.Logging.LogAction.Add,  CurrentUserId,   CurrentUserName );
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
        
        public virtual async Task  InsertDischargeSP(Discharge ObjDischarge, Admission ObjAdmission, Bedmaster ObjBedmaster, int CurrentUserId, string CurrentUserName)
        {
            // Open transaction
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // //Add header table records
            DatabaseHelper odal = new();
            odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
            odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

            string[] rEntity = { "AdmissionId", "DischargeDate", "DischargeTime", "DischargeTypeId", "DischargedDocId", "DischargedRmoid", "ModeOfDischargeId", "AddedBy", "ModifiedBy", "DischargeId" };
            var entity = ObjDischarge.ToDictionary();
            foreach (var rProperty in entity.Keys.ToList())
            {
                if (!rEntity.Contains(rProperty))
                    entity.Remove(rProperty);
            }
            string DischargeId = odal.ExecuteNonQuery("ps_insert_Discharge_1", CommandType.StoredProcedure, "DischargeId", entity);
            ObjDischarge.DischargeId = Convert.ToInt32(DischargeId);
            await _context.LogProcedureExecution(entity, nameof(Discharge), Convert.ToInt32(ObjDischarge.DischargeId), Core.Domain.Logging.LogAction.Add, CurrentUserId, CurrentUserName);

            string[] AEntity = { "AdmissionId", "DischargeDate", "DischargeTime", "IsDischarged" };
            var Admientity = ObjAdmission.ToDictionary();
            foreach (var rProperty in Admientity.Keys.ToList())
            {
                if (!AEntity.Contains(rProperty))
                    Admientity.Remove(rProperty);
            }
            odal.ExecuteNonQuery("ps_update_Admission_DischareInfo_3", CommandType.StoredProcedure, Admientity);
            await _context.LogProcedureExecution(Admientity, nameof(Admission), Convert.ToInt32(ObjAdmission.AdmissionId), Core.Domain.Logging.LogAction.Edit, CurrentUserId, CurrentUserName);

            string[] BEntity = { "BedId"};
            var Bentity = ObjBedmaster.ToDictionary();
            foreach (var rProperty in Bentity.Keys.ToList())
            {
                if (!BEntity.Contains(rProperty))
                    Bentity.Remove(rProperty);
            }
            odal.ExecuteNonQuery("ps_Update_DischargeBedRelease", CommandType.StoredProcedure, Bentity);
            await _context.LogProcedureExecution(Bentity, nameof(Bedmaster), Convert.ToInt32(ObjBedmaster.BedId), Core.Domain.Logging.LogAction.Edit, CurrentUserId, CurrentUserName);


            foreach (var messageType in new[] { "IPD_PATIENT_DISCHARGED" })
            await MessageProcessingUtility.ProcessMessageAsync(odal, _context, Convert.ToInt32(ObjAdmission.AdmissionId), messageType, nameof(VisitDetail), ObjAdmission.AdmissionId.ToInt(), Core.Domain.Logging.LogAction.Edit, CurrentUserId, CurrentUserName);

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

        public virtual async Task UpdateDischargeSP(Discharge ObjDischarge, Admission ObjAdmission, int CurrentUserId, string CurrentUserName)
        {
            // Open transaction
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // //Add header table records
            DatabaseHelper odal = new();
            odal.SetConnection(_context.Database.GetDbConnection()); // <-- Share same DbConnection
            odal.SetTransaction(transaction.GetDbTransaction());     // <-- Share same DbTransaction

            string[] rEntity = { "AdmissionId", "DischargeId", "DischargeDate", "DischargeTime", "DischargeTypeId", "DischargedDocId", "DischargedRmoid", "AddedBy", "ModeOfDischargeId", "ModifiedBy" };
            var Dentity = ObjDischarge.ToDictionary();
            foreach (var rProperty in Dentity.Keys.ToList())
            {
                if (!rEntity.Contains(rProperty))
                    Dentity.Remove(rProperty);
            }
            odal.ExecuteNonQuery("ps_update_Discharge_1", CommandType.StoredProcedure, Dentity);
            await _context.LogProcedureExecution(Dentity, nameof(Discharge), ObjDischarge.DischargeId.ToInt(), Core.Domain.Logging.LogAction.Edit, CurrentUserId, CurrentUserName);


            string[] AEntity = { "AdmissionId", "DischargeDate", "DischargeTime", "IsDischarged" };
            var Aentity = ObjAdmission.ToDictionary();
            foreach (var rProperty in Aentity.Keys.ToList())
            {
                if (!AEntity.Contains(rProperty))
                    Aentity.Remove(rProperty);
            }
            odal.ExecuteNonQuery("ps_update_Admission_DischareInfo_3", CommandType.StoredProcedure, Aentity);
            await _context.LogProcedureExecution(Aentity, nameof(Admission), ObjAdmission.AdmissionId.ToInt(), Core.Domain.Logging.LogAction.Edit, CurrentUserId, CurrentUserName);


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


    

    public virtual async Task DischargeInsertAsyncSP(InitiateDischarge ObjInitiateDischarge, int currentUserId, string currentUserName)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
            {
                _context.InitiateDischarges.Add(ObjInitiateDischarge);
                await _context.SaveChangesAsync();

                Admission objAdmission = await _context.Admissions.FirstOrDefaultAsync(x => x.AdmissionId == ObjInitiateDischarge.AdmId);
                if (objAdmission != null)
                {
                    objAdmission.IsInitinatedDischarge = 1;
                    _context.Entry(objAdmission).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }
                scope.Complete();
            }
        }
        public virtual async Task UpdateAsync(InitiateDischarge ObjInitiateDischarge, int UserId, string Username)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
            {

                //Update header &detail table records
                _context.InitiateDischarges.Update(ObjInitiateDischarge);
                _context.Entry(ObjInitiateDischarge).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                scope.Complete();
            }
        }
    }
}





