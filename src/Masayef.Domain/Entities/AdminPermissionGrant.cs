using Masayef.Domain.Common;

namespace Masayef.Domain.Entities;

public class AdminPermissionGrant : BaseEntity
{
    public Guid UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public string PermissionKey { get; set; } = string.Empty;
    public bool IsAllowed { get; set; } = true;
}
