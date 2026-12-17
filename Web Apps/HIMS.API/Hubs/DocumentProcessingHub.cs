using HIMS.API.Extensions;
using HIMS.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HIMS.API.Hubs
{
    [Authorize]
    public sealed class DocumentProcessingHub : Hub
    {
        private readonly HIMSDbContext _context;

        public DocumentProcessingHub(HIMSDbContext context)
        {
            _context = context;
        }

        public async Task JoinBatch(long batchId)
        {
            if (Context.User?.Identity is not ClaimsIdentity identity ||
                !SessionAuthorization.TryGetClaim(identity, "Id", out var userId))
                throw new HubException("Authentication is required.");

            var batch = await _context.DocumentProcessingBatches.AsNoTracking()
                .Where(item => item.Id == batchId)
                .Select(item => new { item.Id, item.UploadedById })
                .FirstOrDefaultAsync();
            if (batch == null) throw new HubException("The processing batch was not found.");
            if (batch.UploadedById != userId)
                throw new HubException("The processing batch does not belong to this user.");

            await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(batchId));
        }

        public Task LeaveBatch(long batchId) =>
            Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(batchId));

        public static string GroupName(long batchId) => $"document-processing:{batchId}";
    }
}
