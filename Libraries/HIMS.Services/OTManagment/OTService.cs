using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.OPPatient;
using HIMS.Data.DTO.OTManagement;
using HIMS.Data.Models;
using HIMS.Services.OTManagment;
using HIMS.Services.OutPatient;
using HIMS.Services.Utilities;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Transactions;


namespace HIMS.Services.IPPatient
{
    public class OTService : IOTService
    {
        private readonly Data.Models.HIMSDbContext _context;
        public OTService(HIMSDbContext HIMSDbContext)
        {
            _context = HIMSDbContext;
        }
        public async Task<TOtReservation?> GetByIdAsync(int id)
        {
            return await _context.TOtReservations.FirstOrDefaultAsync(x => x.OtreservationId == id);
        }
        public virtual async Task<IPagedList<OTReservationListDto>> GetListOtReservationAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<OTReservationListDto>(model, "ps_Rtrv_OT_ReservationList");
        }
        public virtual async Task<IPagedList<requestAttendentListDto>> OTGetListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<requestAttendentListDto>(model, "rtrv_reservationAttendentList");
        }
        public virtual async Task<IPagedList<ReservationSurgeryDetailListDto>> OTreservationGetListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<ReservationSurgeryDetailListDto>(model, "rtrv_reservationsurgeryList");
        }
        public virtual async Task<List<ReservationDiagnosisListDto>> GetDiagnosisListAsync(string DescriptionType)
        {
            var query = _context.TOtReservationDiagnoses.AsQueryable();

            if (!string.IsNullOrEmpty(DescriptionType))
            {
                string lowered = DescriptionType.ToLower();
                query = query.Where(d => d.DescriptionType != null && d.DescriptionType.ToLower().Contains(lowered));
            }

            var data = await query
                .OrderBy(d => d.OtreservationDiagnosisDetId)
                .Select(d => new ReservationDiagnosisListDto
                {
                    OtreservationDiagnosisDetId = d.OtreservationDiagnosisDetId,
                    DescriptionType = d.DescriptionType,
                    DescriptionName = d.DescriptionName
                })
                .Take(50)
                .ToListAsync();

            return data;
        }

        public List<OTRequestDetailsListSearchDto> SearchPatient(string Keyword)
        {
            DatabaseHelper sql = new();
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@Keyword", Keyword);
            return sql.FetchListBySP<OTRequestDetailsListSearchDto>("ps_Rtrv_PatientOTRequestListSearch", para);
        }



        public virtual async Task InsertAsync(TOtReservationHeader ObjTOtReservationHeader, int UserId, string Username)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);

            {
                var lastSeqNoStr = await _context.TOtReservationHeaders
                    .OrderByDescending(x => x.OtreservationNo)
                    .Select(x => x.OtreservationNo)
                    .FirstOrDefaultAsync();

                int lastSeqNo = 0;
                if (!string.IsNullOrEmpty(lastSeqNoStr) && int.TryParse(lastSeqNoStr, out var parsed))
                    lastSeqNo = parsed;

                // Increment the sequence number
                int newSeqNo = lastSeqNo + 1;
                ObjTOtReservationHeader.OtreservationNo = newSeqNo.ToString();


                ObjTOtReservationHeader.Createdby = UserId;
                ObjTOtReservationHeader.CreatedDate = AppTime.Now;

                _context.TOtReservationHeaders.Add(ObjTOtReservationHeader);
                await _context.SaveChangesAsync(UserId, Username);       // fixed


                scope.Complete();
            }
        }
       
        public virtual async Task UpdateAsync(TOtReservationHeader ObjTOtReservationHeader, int UserId, string Username, string[]? ignoreColumns = null)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);


            {
                long reservationId = ObjTOtReservationHeader.OtreservationId;

                // Delete related details first
                var lstAttend = await _context.TOtReservationAttendingDetails
                    .Where(x => x.OtreservationId == reservationId)
                    .ToListAsync();
                if (lstAttend.Any())
                    _context.TOtReservationAttendingDetails.RemoveRange(lstAttend);

                var lstSurgery = await _context.TOtReservationSurgeryDetails
                    .Where(x => x.OtreservationId == reservationId)
                    .ToListAsync();
                if (lstSurgery.Any())
                    _context.TOtReservationSurgeryDetails.RemoveRange(lstSurgery);

                var lstDiagnosis = await _context.TOtReservationDiagnoses
                    .Where(x => x.OtreservationId == reservationId)
                    .ToListAsync();
                if (lstDiagnosis.Any())
                    _context.TOtReservationDiagnoses.RemoveRange(lstDiagnosis);

                //Save deletion first
                await _context.SaveChangesAsync(UserId, Username);       // fixed

                // Then attach and update header
                _context.Attach(ObjTOtReservationHeader);
                _context.Entry(ObjTOtReservationHeader).State = EntityState.Modified;

                _context.Entry(ObjTOtReservationHeader).Property(x => x.Createdby).IsModified = false;
                _context.Entry(ObjTOtReservationHeader).Property(x => x.CreatedDate).IsModified = false;
                _context.Entry(ObjTOtReservationHeader).Property(x => x.OtreservationNo).IsModified = false;

                ObjTOtReservationHeader.ModifiedBy = UserId;
                ObjTOtReservationHeader.ModifiedDate = AppTime.Now;

                if (ignoreColumns?.Length > 0)
                {
                    foreach (var column in ignoreColumns)
                        _context.Entry(ObjTOtReservationHeader).Property(column).IsModified = false;
                }

                await _context.SaveChangesAsync(UserId, Username);       // fixed

                scope.Complete();
            }
        }

    




        public virtual async Task InsertAsync(TOtReservation OBJTOtbooking, int UserId, string Username)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
            {
                _context.TOtReservations.Add(OBJTOtbooking);

                await _context.SaveChangesAsync();

                scope.Complete();
            }
        }
        public virtual async Task UpdateAsync(TOtReservation OBJTOtbooking, int UserId, string Username)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
            {
                // Update header & detail table records
                _context.TOtReservations.Update(OBJTOtbooking);
                _context.Entry(OBJTOtbooking).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                scope.Complete();
            }
        }
        public virtual void Cancel(TOtReservationHeader objTOtReservation, int UserId, string Username)
        {
            //throw new NotImplementedException();
            DatabaseHelper odal = new();
            string[] rDetailEntity = { "OtreservationId", "Reason", "IsCancelledBy" };
            var CAdvanceEntity = objTOtReservation.ToDictionary();
            foreach (var rProperty in CAdvanceEntity.Keys.ToList())
            {
                if (!rDetailEntity.Contains(rProperty))
                    CAdvanceEntity.Remove(rProperty);
            }
            odal.ExecuteNonQuery("PS_Cancel_T_OTBooking", CommandType.StoredProcedure, CAdvanceEntity);
        }
     

        public virtual void InsertSP(TOtReservationHeader ObjTOtReservation, int UserId, string UserName)
        {
            DatabaseHelper odal = new();

            string[] Entity = { "Opipid", "SurgeryDate", "Createdby", "Reason", "OtreservationId" };

            var entity = ObjTOtReservation.ToDictionary();

            foreach (var rProperty in entity.Keys.ToList())
            {
                if (!Entity.Contains(rProperty))
                    entity.Remove(rProperty);
            }
            string VOtreservationId = odal.ExecuteNonQuery("ps_insert_T_OTReservation_PostPone", CommandType.StoredProcedure, "NewOTReservationId", entity);

            ObjTOtReservation.OtreservationId = Convert.ToInt32(VOtreservationId);
        }

        public virtual async Task  UpdateSP(TOtReservationHeader ObjTOtReservation, int CurrentUserId, string CurrentUserName)
        {
            

            DatabaseHelper odal = new();
            string[] rEntity = { "OtreservationId", "IsAnaesthetistPaid", "IsMaterialReplacement" };

            var entity = ObjTOtReservation.ToDictionary();
            foreach (var rProperty in entity.Keys.ToList())
            {
                if (!rEntity.Contains(rProperty))
                    entity.Remove(rProperty);
            }
            odal.ExecuteNonQuery("ps_Update_OT_ReservationHeader", CommandType.StoredProcedure, entity);
        }


        //    public virtual async Task<List<OtCalendarDto>> GetAppoinments(int OtTable, DateTime FromDate, DateTime ToDate)
        //    {
        //        var from = FromDate.Date;
        //        var to = ToDate.Date.AddDays(1);

        //        //var reservations = _context.TOtReservationHeaders
        //        //    .AsNoTracking()
        //        //    .Where(r => r.Ottable == OtTable
        //        //                && r.IsCancelled != true
        //        //                && r.SurgeryDate >= from
        //        //                && r.SurgeryDate < to);

        //        var reservations = _context.TOtReservationHeaders
        //.AsNoTracking()
        //.Where(r => (OtTable == 0 || r.Ottable == OtTable)
        //            && r.IsCancelled != true
        //            && r.SurgeryDate >= from
        //            && r.SurgeryDate < to);

        //        // OPD Appointments
        //        var opd = await (
        //            from r in reservations
        //            where r.Opiptype == 0

        //            join v in _context.VisitDetails
        //                on r.Opipid equals v.VisitId

        //            join g in _context.Registrations
        //                on v.RegId equals g.RegId

        //            join d in _context.TOtReservationSurgeryDetails
        //                on r.OtreservationId equals d.OtreservationId

        //            join s in _context.MOtSurgeryMasters
        //                on d.SurgeryId equals s.SurgeryId

        //            join ot in _context.MOttableMasters
        //                on r.Ottable equals ot.OttableId

        //            select new
        //            {
        //                r.OtreservationId,
        //                r.Opiptype,
        //                d.SurgeryFromTime,
        //                d.SurgeryEndTime,
        //                g.FirstName,
        //                g.LastName,
        //                g.MobileNo,
        //                s.SurgeryName,
        //                ot.OttableId,
        //                ot.OttableName
        //            }).ToListAsync();

        //        // IPD Appointments
        //        var ipd = await (
        //            from r in reservations
        //            where r.Opiptype == 1

        //            join a in _context.Admissions
        //                on r.Opipid equals a.AdmissionId

        //            join g in _context.Registrations
        //                on a.RegId equals g.RegId

        //            join d in _context.TOtReservationSurgeryDetails
        //                on r.OtreservationId equals d.OtreservationId

        //            join s in _context.MOtSurgeryMasters
        //                on d.SurgeryId equals s.SurgeryId

        //            join ot in _context.MOttableMasters
        //                on r.Ottable equals ot.OttableId

        //            select new
        //            {
        //                r.OtreservationId,
        //                r.Opiptype,
        //                d.SurgeryFromTime,
        //                d.SurgeryEndTime,
        //                g.FirstName,
        //                g.LastName,
        //                g.MobileNo,
        //                s.SurgeryName,
        //                ot.OttableId,
        //                ot.OttableName
        //            }).ToListAsync();

        //        return opd.Concat(ipd)
        //            .Select(x =>
        //            {
        //                var patientName = $"{x.FirstName} {x.LastName}".Trim();

        //                return new OtCalendarDto
        //                {
        //                    OtreservationId = (int)x.OtreservationId,

        //                    OtTableId = (int)x.OttableId,
        //                    OtTableName = x.OttableName,

        //                    Start = x.SurgeryFromTime ?? DateTime.MinValue,
        //                    End = x.SurgeryEndTime ?? DateTime.MinValue,

        //                    Title = $"{(x.Opiptype == 0 ? "OP" : "IP")} {patientName}",

        //                    PatientName = patientName,
        //                    SurgeryName = x.SurgeryName,

        //                    Status = "Scheduled"
        //                };
        //            })
        //            .OrderBy(x => x.Start)
        //            .ToList();
        //    }
        public virtual async Task<List<OtCalendarDto>> GetAppoinments(
      int OtTable,
      DateTime FromDate,
      DateTime ToDate)
        {
            var from = FromDate.Date;
            var to = ToDate.Date.AddDays(1);

            var reservations = _context.TOtReservationHeaders
                .AsNoTracking()
                .Where(r =>
                    (OtTable == 0 || r.Ottable == OtTable) &&
                    r.IsCancelled != true &&
                    r.SurgeryDate >= from &&
                    r.SurgeryDate < to);

            // ========================= OPD =========================

            var opd = await (
                from r in reservations
                where r.Opiptype == 0

                join v in _context.VisitDetails
                    on r.Opipid equals v.VisitId

                join reg in _context.Registrations
                    on v.RegId equals reg.RegId

                join d in _context.TOtReservationSurgeryDetails
                    on r.OtreservationId equals d.OtreservationId

                join s in _context.MOtSurgeryMasters
                    on d.SurgeryId equals s.SurgeryId

                join ot in _context.MOttableMasters
                    on r.Ottable equals ot.OttableId

                // Company LEFT JOIN
                join companyData in _context.CompanyMasters
                    on v.CompanyId equals companyData.CompanyId into companyJoin
                from company in companyJoin.DefaultIfEmpty()

                    // Department LEFT JOIN
                join departmentData in _context.MDepartmentMasters
                    on v.DepartmentId equals departmentData.DepartmentId into departmentJoin
                from department in departmentJoin.DefaultIfEmpty()

                    // Material Consumption LEFT JOIN
                join materialData in _context.TMaterialConsumptionHeaders
                    on r.Opipid equals materialData.AdmId into materialJoin
                from material in materialJoin.DefaultIfEmpty()

                    // Anesthesia Record LEFT JOIN
                join anesthesiaData in _context.TOtAnesthesiaRecords
                    on r.OtreservationId equals anesthesiaData.OtreservationId into anesthesiaJoin
                from anesthesia in anesthesiaJoin.DefaultIfEmpty()

                    // Check In Out LEFT JOIN
                join checkInData in _context.TOtReservationCheckInOuts
                    on r.OtreservationId equals checkInData.OtreservationId into checkInJoin
                from checkIn in checkInJoin.DefaultIfEmpty()

                    // Anaesthesia Clearance LEFT JOIN
                join clearanceData in _context.TOtAnaesthesiaClearances
                    on r.Opipid equals clearanceData.Opipid into clearanceJoin
                from clearance in clearanceJoin.DefaultIfEmpty()

                    // CheckList LEFT JOIN
                join checkListData in _context.TOtCheckLists
                    on r.Opipid equals checkListData.Opipid into checkListJoin
                from checkList in checkListJoin.DefaultIfEmpty()

                select new OtCalendarDto
                {
                    OtreservationId = (int)r.OtreservationId,
                    OPIPType = (byte)r.Opiptype,
                    OPIPID = r.Opipid,

                    OtTableId = (int)ot.OttableId,
                    OtTableName = ot.OttableName,

                    Start = d.SurgeryFromTime ?? DateTime.MinValue,
                    End = d.SurgeryEndTime ?? DateTime.MinValue,

                    FirstName = reg.FirstName,
                    LastName = reg.LastName,
                    MobileNo = reg.MobileNo,

                    PatientName =
                        ((reg.FirstName ?? "") + " " + (reg.LastName ?? "")).Trim(),

                    SurgeryName = s.SurgeryName,

                    Title = "OP " +
                        ((reg.FirstName ?? "") + " " + (reg.LastName ?? "")).Trim(),

                    Status = "Scheduled",

                    DepartmentName = department != null
                        ? department.DepartmentName : null,

                    CompanyName = company != null
                        ? company.CompanyName : null,

                    RegNo = reg.RegNo,

                    BedName = "",
                    RoomName = "",
                    DoctorName = "",


                    OTCheckListId = checkList != null
                        ? checkList.OtcheckListId : null,

                    OTCheckInId = checkIn != null
                        ? checkIn.OtcheckInId : null,

                    AnaesthesiaClearanceId = clearance != null
                        ? clearance.AnaesthesiaClearanceId : null,

                    MaterialConsumptionId = material != null
                        ? material.MaterialConsumptionId : null,

                    AnesthesiaId = anesthesia != null
                        ? anesthesia.AnesthesiaId : null
                }).ToListAsync();


            // ========================= IPD =========================

            var ipd = await (
                from r in reservations
                where r.Opiptype == 1

                join a in _context.Admissions
                    on r.Opipid equals a.AdmissionId

                join reg in _context.Registrations
                    on a.RegId equals reg.RegId

                join d in _context.TOtReservationSurgeryDetails
                    on r.OtreservationId equals d.OtreservationId

                join s in _context.MOtSurgeryMasters
                    on d.SurgeryId equals s.SurgeryId

                join ot in _context.MOttableMasters
                    on r.Ottable equals ot.OttableId

                // Anesthesia Record LEFT JOIN
                join anesthesiaData in _context.TOtAnesthesiaRecords
                    on r.OtreservationId equals anesthesiaData.OtreservationId into anesthesiaJoin
                from anesthesia in anesthesiaJoin.DefaultIfEmpty()

                    // Material Consumption LEFT JOIN
                join materialData in _context.TMaterialConsumptionHeaders
                    on r.Opipid equals materialData.AdmId into materialJoin
                from material in materialJoin.DefaultIfEmpty()

                    // Anaesthesia Clearance LEFT JOIN
                join clearanceData in _context.TOtAnaesthesiaClearances
                    on r.Opipid equals clearanceData.Opipid into clearanceJoin
                from clearance in clearanceJoin.DefaultIfEmpty()

                    // Check In Out LEFT JOIN
                join checkInData in _context.TOtReservationCheckInOuts
                    on r.OtreservationId equals checkInData.OtreservationId into checkInJoin
                from checkIn in checkInJoin.DefaultIfEmpty()

                    // CheckList LEFT JOIN
                join checkListData in _context.TOtCheckLists
                    on r.Opipid equals checkListData.Opipid into checkListJoin
                from checkList in checkListJoin.DefaultIfEmpty()

                    // Doctor LEFT JOIN
                join doctorData in _context.VwDoctormasters
                    on a.DocNameId equals doctorData.DoctorId into doctorJoin
                from doctor in doctorJoin.DefaultIfEmpty()

                    // Room LEFT JOIN
                join roomData in _context.RoomMasters
                    on a.WardId equals roomData.RoomId into roomJoin
                from room in roomJoin.DefaultIfEmpty()

                    // Bed LEFT JOIN
                join bedData in _context.Bedmasters
                    on a.BedId equals bedData.BedId into bedJoin
                from bed in bedJoin.DefaultIfEmpty()

                    // Department LEFT JOIN
                join departmentData in _context.MDepartmentMasters
                    on a.DepartmentId equals departmentData.DepartmentId into departmentJoin
                from department in departmentJoin.DefaultIfEmpty()

                    // Company LEFT JOIN
                join companyData in _context.CompanyMasters
                    on a.CompanyId equals companyData.CompanyId into companyJoin
                from company in companyJoin.DefaultIfEmpty()

                select new OtCalendarDto
                {
                    OtreservationId = (int)r.OtreservationId,
                    OPIPType = (byte)r.Opiptype,
                    OPIPID = r.Opipid,

                    OtTableId = (int)ot.OttableId,
                    OtTableName = ot.OttableName,

                    Start = d.SurgeryFromTime ?? DateTime.MinValue,
                    End = d.SurgeryEndTime ?? DateTime.MinValue,

                    FirstName = reg.FirstName,
                    LastName = reg.LastName,
                    MobileNo = reg.MobileNo,

                    PatientName =
                        ((reg.FirstName ?? "") + " " + (reg.LastName ?? "")).Trim(),

                    SurgeryName = s.SurgeryName,

                    Title = "IP " +
                        ((reg.FirstName ?? "") + " " + (reg.LastName ?? "")).Trim(),

                    Status = "Scheduled",

                    DepartmentName = department != null
                        ? department.DepartmentName : null,

                    CompanyName = company != null
                        ? company.CompanyName : null,

                    RegNo = reg.RegNo,

                    BedName = bed != null ? bed.BedName : null,
                    RoomName = room != null ? room.RoomName : null,
                    DoctorName = doctor != null ? doctor.DoctorName : null,

                    OTCheckListId = checkList != null
                        ? checkList.OtcheckListId : null,

                    OTCheckInId = checkIn != null
                        ? checkIn.OtcheckInId : null,

                    AnaesthesiaClearanceId = clearance != null
                        ? clearance.AnaesthesiaClearanceId : null,

                    MaterialConsumptionId = material != null
                        ? material.MaterialConsumptionId : null,

                    AnesthesiaId = anesthesia != null
                        ? anesthesia.AnesthesiaId : null
                }).ToListAsync();


            // ========================= FINAL RESULT =========================

            return opd
                .Concat(ipd)
                .OrderBy(x => x.Start)
                .ToList();
        }
        public virtual async Task InsertAsync(TOtReservationCheckInOut objTOtReservationCheckInOut, int UserId, string Username)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);

            {
                var lastSeqNoStr = await _context.TOtReservationCheckInOuts
                    .OrderByDescending(x => x.OtcheckInNo)
                    .Select(x => x.OtcheckInNo)
                    .FirstOrDefaultAsync();

                int lastSeqNo = 0;
                if (!string.IsNullOrEmpty(lastSeqNoStr) && int.TryParse(lastSeqNoStr, out var parsed))
                    lastSeqNo = parsed;

                // Increment the sequence number
                int newSeqNo = lastSeqNo + 1;
                objTOtReservationCheckInOut.OtcheckInNo = newSeqNo.ToString();


                objTOtReservationCheckInOut.CreatedBy = UserId;
                objTOtReservationCheckInOut.CreatedDate = AppTime.Now;

                _context.TOtReservationCheckInOuts.Add(objTOtReservationCheckInOut);
                await _context.SaveChangesAsync();

                scope.Complete();
            }
        }
        public virtual async Task UpdateAsync(TOtReservationCheckInOut objTOtReservationCheckInOut, int UserId, string Username, string[]? ignoreColumns = null)
        {
            using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);

            {
                // Attach entity
                _context.Attach(objTOtReservationCheckInOut);
                _context.Entry(objTOtReservationCheckInOut).State = EntityState.Modified;

                // Prevent overwriting of important fields
                _context.Entry(objTOtReservationCheckInOut).Property(x => x.CreatedBy).IsModified = false;
                _context.Entry(objTOtReservationCheckInOut).Property(x => x.CreatedDate).IsModified = false;
                _context.Entry(objTOtReservationCheckInOut).Property(x => x.OtcheckInNo).IsModified = false;

                // Update modified fields
                objTOtReservationCheckInOut.ModifiedBy = UserId;
                objTOtReservationCheckInOut.ModifiedDate = AppTime.Now;

                // Ignore any additional columns if specified
                if (ignoreColumns?.Length > 0)
                {
                    foreach (var column in ignoreColumns)
                    {
                        _context.Entry(objTOtReservationCheckInOut).Property(column).IsModified = false;
                    }
                }
              

                await _context.SaveChangesAsync();
                scope.Complete();
            }
        }

    }
}
