using Masayef.Domain.Common;

namespace Masayef.Domain.Entities;

public class SystemPermission : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public string Controller { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? MenuGroup { get; set; }
    public int SortOrder { get; set; }
    public bool IsMenuItem { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
