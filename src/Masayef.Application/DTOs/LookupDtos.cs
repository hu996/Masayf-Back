using Masayef.Application.Common;

namespace Masayef.Application.DTOs;

public record LookupTypeDto(Guid Id, string Code, string NameAr, string? NameEn, int SortOrder);

public class LookupTypeSearchRequest : PaginationRequest
{
    public bool? IsActive { get; set; }
    public bool? IsSystem { get; set; }
}

public record LookupTypeGridDto(
    Guid Id,
    string Code,
    string NameAr,
    string? NameEn,
    int SortOrder,
    bool IsActive,
    bool IsSystem,
    int ItemsCount);

public record CreateLookupTypeRequest(string Code, string NameAr, string? NameEn, int SortOrder, bool IsActive = true);

public record UpdateLookupTypeRequest(string Code, string NameAr, string? NameEn, int SortOrder, bool IsActive);

public record LookupItemDto(
    Guid Id,
    string TypeCode,
    string Code,
    int? NumericValue,
    string NameAr,
    string? NameEn,
    string? DescriptionAr,
    string? DescriptionEn,
    string? Icon,
    string? Color,
    int SortOrder);

public class LookupItemSearchRequest : PaginationRequest
{
    public Guid? LookupTypeId { get; set; }
    public string? LookupTypeCode { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsSystem { get; set; }
}

public record LookupItemGridDto(
    Guid Id,
    Guid LookupTypeId,
    string TypeCode,
    string TypeNameAr,
    string Code,
    int? NumericValue,
    string NameAr,
    string? NameEn,
    string? DescriptionAr,
    string? DescriptionEn,
    string? Icon,
    string? Color,
    int SortOrder,
    bool IsActive,
    bool IsSystem,
    bool IsAccommodationType,
    bool IsAttractionType);

public record CreateLookupItemRequest(
    Guid LookupTypeId,
    string Code,
    int? NumericValue,
    string NameAr,
    string? NameEn,
    string? DescriptionAr,
    string? DescriptionEn,
    string? Icon,
    string? Color,
    int SortOrder,
    bool IsActive = true,
    bool IsAccommodationType = false,
    bool IsAttractionType = false,
    bool IsSystem = false);

public record UpdateLookupItemRequest(
    Guid LookupTypeId,
    string Code,
    int? NumericValue,
    string NameAr,
    string? NameEn,
    string? DescriptionAr,
    string? DescriptionEn,
    string? Icon,
    string? Color,
    int SortOrder,
    bool IsActive,
    bool IsAccommodationType,
    bool IsAttractionType);

public record LookupGroupDto(string TypeCode, string NameAr, string? NameEn, IReadOnlyList<LookupItemDto> Items);
