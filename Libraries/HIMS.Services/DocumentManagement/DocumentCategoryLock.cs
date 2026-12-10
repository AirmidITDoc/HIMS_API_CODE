using HIMS.Data.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace HIMS.Services.DocumentManagement
{
    internal static class DocumentCategoryLock
    {
        public static async Task<bool?> LockAsync(HIMSDbContext context, long id, bool exclusive = false)
        {
            await using var command = context.Database.GetDbConnection().CreateCommand();
            command.Transaction = context.Database.CurrentTransaction!.GetDbTransaction();
            command.CommandText = exclusive
                ? "SELECT IsActive FROM dbo.DocumentCategories WITH (UPDLOCK, HOLDLOCK, ROWLOCK) WHERE Id = @id AND IsDeleted = 0"
                : "SELECT IsActive FROM dbo.DocumentCategories WITH (HOLDLOCK, ROWLOCK) WHERE Id = @id AND IsDeleted = 0";
            command.Parameters.Add(new SqlParameter("@id", SqlDbType.BigInt) { Value = id });
            var value = await command.ExecuteScalarAsync();
            return value == null || value == DBNull.Value ? null : Convert.ToBoolean(value);
        }
    }
}
