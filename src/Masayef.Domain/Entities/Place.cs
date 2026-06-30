using Masayef.Domain.Common;
using Masayef.Domain.Enums;

namespace Masayef.Domain.Entities;

public class Place : BaseEntity
{
    public Guid CityId { get; set; }
    public City? City { get; set; }
    public Guid? AreaId { get; set; }
    public CityArea? Area { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public ApplicationUser? CreatedByUser { get; set; }
    public string Name { get; set; } = string.Empty;
    public PlaceType Type { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Address { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public decimal? PriceFrom { get; set; }
    public decimal? PriceTo { get; set; }
    public int? Capacity { get; set; }
    public decimal? AverageRating { get; set; }
    public decimal? DurationHours { get; set; }
    public decimal? PricePerNight { get; set; }
    public string? Category { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsVerified { get; set; }
    public ModerationStatus Status { get; set; } = ModerationStatus.Pending;
    public ICollection<PlaceImage> Images { get; set; } = new List<PlaceImage>();
    public ICollection<PlaceRating> Ratings { get; set; } = new List<PlaceRating>();
}
