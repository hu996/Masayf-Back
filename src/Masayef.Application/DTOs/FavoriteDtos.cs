using Masayef.Domain.Enums;

namespace Masayef.Application.DTOs;

public record FavoriteDto(
    Guid Id,
    Guid PlaceId,
    string PlaceName,
    string Name,
    Guid CityId,
    string CityName,
    Guid? AreaId,
    string? AreaName,
    PlaceType Type,
    string TypeCode,
    decimal? PriceFrom,
    decimal? PriceTo,
    decimal? Price,
    string? ImageUrl,
    decimal? AverageRating,
    decimal? Rating);
