using Masayef.Domain.Common;

namespace Masayef.Domain.Entities;

public class RolePermission : BaseEntity
{
    public string RoleName { get; set; } = string.Empty;
    public Guid SystemPermissionId { get; set; }
    public SystemPermission? SystemPermission { get; set; }
}
