using HIMS.Core.Domain.Logging;
using HIMS.Data.DataProviders;
using HIMS.Data.Extensions;
using HIMS.Data.Models;
using System.Data;

namespace HIMS.Services.Utilities
{
    public static class MessageProcessingUtility
    {
        public static void ProcessMessage(DatabaseHelper databaseHelper, int tranId, string messageType)
        {
            var messageParameters = CreateMessageParameters(tranId, messageType);
            databaseHelper.ExecuteNonQueryNew("ps_Process_Message", CommandType.StoredProcedure, "", messageParameters);
        }

        public static async Task ProcessMessageAsync(DatabaseHelper databaseHelper, HIMSDbContext context, int tranId, string messageType, string entityName, int? entityId, LogAction action, int userId, string username)
        {
            var messageParameters = CreateMessageParameters(tranId, messageType);
            databaseHelper.ExecuteNonQueryNew("ps_Process_Message", CommandType.StoredProcedure, "", messageParameters);
            await context.LogProcedureExecution(messageParameters, entityName, entityId, action, userId, username);
        }

        private static Dictionary<string, object> CreateMessageParameters(int tranId, string messageType)
        {
            return new Dictionary<string, object>
            {
                ["TranId"] = tranId,
                ["EventCode"] = messageType
            };
        }
    }
}
