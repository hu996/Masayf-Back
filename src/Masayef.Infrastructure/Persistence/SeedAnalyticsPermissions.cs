using Masayef.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Infrastructure.Persistence;

internal static class SeedAnalyticsPermissions
{
    public static async Task SeedAnalyticsPermissionsAsync(ApplicationDbContext db)
    {
        var permission = await db.SystemPermissions.FirstOrDefaultAsync(x => x.Code == "admin.analytics.view");
        if (permission is null)
        {
            permission = new SystemPermission
            {
                Id = Guid.NewGuid(),
                Code = "admin.analytics.view",
                NameAr = "عرض الإحصائيات والزيارات",
                NameEn = "View analytics",
                Controller = "AdminAnalytics",
                Action = "Overview",
                MenuGroup = "Analytics",
                SortOrder = 10,
                IsMenuItem = true,
                IsActive = true
            };

            db.SystemPermissions.Add(permission);
            await db.SaveChangesAsync();
        }
        else
        {
            permission.NameAr = "عرض الإحصائيات والزيارات";
            permission.NameEn = "View analytics";
            permission.Controller = "AdminAnalytics";
            permission.Action = "Overview";
            permission.MenuGroup = "Analytics";
            permission.SortOrder = 10;
            permission.IsMenuItem = true;
            permission.IsActive = true;
            await db.SaveChangesAsync();
        }

        var adminRolePermissionExists = await db.RolePermissions.AnyAsync(x => x.RoleName == "Admin" && x.SystemPermissionId == permission.Id);
        if (!adminRolePermissionExists)
        {
            db.RolePermissions.Add(new RolePermission
            {
                RoleName = "Admin",
                SystemPermissionId = permission.Id
            });
            await db.SaveChangesAsync();
        }
    }
}
