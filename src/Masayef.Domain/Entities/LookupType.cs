using Masayef.Domain.Common;

namespace Masayef.Domain.Entities;

public class LookupType : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsSystem { get; set; } = true;
    public int SortOrder { get; set; }
    public ICollection<LookupItem> Items { get; set; } = new List<LookupItem>();
}
