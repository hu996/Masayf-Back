namespace Masayef.Application.DTOs;
public record GovernorateDto(Guid Id, string Name);
public record CityDto(Guid Id, string Name, string GovernorateName, string Description, string? MainImageUrl, int CrowdLevel, int PriceLevel);
public record CityImageDto(Guid Id, string ImageUrl, string? Caption, bool IsMain, int SortOrder);
public record CityDetailsDto(
    Guid Id,
    string Name,
    string GovernorateName,
    string Description,
    string? MainImageUrl,
    int CrowdLevel,
    int PriceLevel,
    bool SuitableForFamilies,
    bool SuitableForYouth,
    bool SuitableForKids,
    bool IsActive,
    IReadOnlyList<CityImageDto> Images);
public record CreateGovernorateRequest(string Name);
public record CreateCityRequest(Guid GovernorateId, string Name, string Description, string? MainImageUrl, bool SuitableForFamilies, bool SuitableForYouth, bool SuitableForKids, int CrowdLevel, int PriceLevel);
public record UpdateCityRequest(string Name, string Description, string? MainImageUrl, bool SuitableForFamilies, bool SuitableForYouth, bool SuitableForKids, int CrowdLevel, int PriceLevel, bool IsActive);
public record CreateCityAreaRequest(Guid CityId, string Name, string Description, bool NearBeach, int CrowdLevel, decimal AvgAccommodationPrice);
public record CityAreaDto(Guid Id, Guid CityId, string Name, string Description, bool NearBeach, int CrowdLevel, decimal AvgAccommodationPrice);
