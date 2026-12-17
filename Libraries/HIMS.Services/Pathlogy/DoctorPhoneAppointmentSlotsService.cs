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
            return await DatabaseHelper.GetGridDataBySp<DoctorAppointmentSlotsListDto>(model, "ps_Get_DoctorAppointmentSlotsList");
        }

        public async Task Insert(TDoctorAppointmentSlot model, int slotDuration, int currentUserId, string currentUserName)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                DatabaseHelper database = new();
                database.SetConnection(_context.Database.GetDbConnection());
                database.SetTransaction(transaction.GetDbTransaction());

                string[] allowedProperties =
                {
                    "DoctorId", "UnitId", "AppointmentDate", "StartTime",
                    "EndTime", "SlotDuration", "SessionType", "CreatedBy"
                };

                var parameters = model.ToDictionary();
                foreach (string property in parameters.Keys.ToList())
                {
                    if (!allowedProperties.Contains(property))
                        parameters.Remove(property);
                }

                parameters["SlotDuration"] = slotDuration;
                parameters["SessionType"] = "Phone";

                database.ExecuteNonQueryNew(
                    "ps_Generate_DoctorAppointmentSlots",
                    CommandType.StoredProcedure,
                    string.Empty,
                    parameters);

                await _context.LogProcedureExecution(
                    parameters,
                    nameof(TDoctorAppointmentSlot),
                    model.DoctorId,
                    Core.Domain.Logging.LogAction.Delete,
                    currentUserId,
                    currentUserName);

                await _context.SaveChangesAsync(currentUserId, currentUserName);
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
