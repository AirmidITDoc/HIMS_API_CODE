using HIMS.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HIMS.API.Utility;

public static class AiSettingsAccess
{
    private static readonly string[] AdminRoles = { "ADMIN", "ADMINISTRATOR", "SUPER ADMIN", "SUPERADMIN" };

    public static Task<bool> AllowedAsync(HIMSDbContext db, int userId) =>
        db.LoginManagers.AnyAsync(user => userId > 0 && user.UserId == userId && user.IsActive == true &&
            (user.IsAdminMultiview == true || db.RoleMasters.Any(role => role.IsActive &&
                role.RoleId == user.WebRoleId && AdminRoles.Contains(role.RoleName.Trim().ToUpper()))));
}
