using Masayef.Domain.Common;

namespace Masayef.Domain.Entities;

public class LookupItem : BaseEntity
{
    public Guid LookupTypeId { get; set; }
    public LookupType? LookupType { get; set; }
    public string Code { get; set; } = string.Empty;
    public int? NumericValue { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string? Icon { get; set; }
    public string? Color { get; set; }
    public bool IsAccommodationType { get; set; }
    public bool IsAttractionType { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public bool IsSystem { get; set; } = true;
}
