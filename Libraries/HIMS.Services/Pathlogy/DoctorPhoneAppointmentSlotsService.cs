using HIMS.Core.Domain.Grid;
using HIMS.Data;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.Pathology;
using HIMS.Data.Extensions;
using HIMS.Data.Models;
using HIMS.Services.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace HIMS.Services.Pathlogy
{
    public class DoctorPhoneAppointmentSlotsService : IDoctorPhoneAppointmentSlotsService
    {
        private readonly HIMSDbContext _context;

        public DoctorPhoneAppointmentSlotsService(HIMSDbContext context)
        {
            _context = context;
        }

        public async Task<IPagedList<DoctorAppointmentSlotsListDto>> GetListAsync(GridRequestModel model)
        {
            return await DatabaseHelper.GetGridDataBySp<DoctorAppointmentSlotsListDto>(model, "ps_Get_DoctorPhoneAppointmentSlotsList");
        }

        public async Task Insert(TDoctorPhoneAppointmentSlot Obj, int SlotDuration, int CurrentUserId, string CurrentUserName)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection());
                odal.SetTransaction(transaction.GetDbTransaction());

                string[] DEntity = { "DoctorId", "UnitId", "AppointmentDate", "StartTime", "EndTime", "SlotDuration", "SessionType", "CreatedBy","Mode" };
                var dentity = Obj.ToDictionary();
                foreach (var rProperty in dentity.Keys.ToList())
                {
                    if (!DEntity.Contains(rProperty))
                        dentity.Remove(rProperty);

                }
                dentity["SlotDuration"] = SlotDuration;
                
                odal.ExecuteNonQueryNew("ps_Generate_DoctorPhoneAppointmentSlots", CommandType.StoredProcedure, "", dentity);
                await _context.LogProcedureExecution(dentity, nameof(TDoctorPhoneAppointmentSlot), Obj.DoctorId, Core.Domain.Logging.LogAction.Delete, CurrentUserId, CurrentUserName);
                await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);
                await transaction.CommitAsync();

            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public virtual async Task Cancel(TDoctorPhoneAppointmentSlot Obj, int CurrentUserId, string CurrentUserName)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper odal = new();
                odal.SetConnection(_context.Database.GetDbConnection());
                odal.SetTransaction(transaction.GetDbTransaction());

                string[] DEntity = { "PhoneAppSlotId", "CancelledBy" };
                var dentity = Obj.ToDictionary();
                foreach (var rProperty in dentity.Keys.ToList())
                {
                    if (!DEntity.Contains(rProperty))
                        dentity.Remove(rProperty);

                }
                dentity["CancelledBy"] = Obj.IsCancelledBy;
                odal.ExecuteNonQueryNew("ps_Cancel_DoctorPhoneAppointmentSlot", CommandType.StoredProcedure, "", dentity);
                await _context.LogProcedureExecution(dentity, nameof(TDoctorPhoneAppointmentSlot), Obj.DoctorId, Core.Domain.Logging.LogAction.Delete, CurrentUserId, CurrentUserName);
                await _context.SaveChangesAsync(CurrentUserId, CurrentUserName);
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
