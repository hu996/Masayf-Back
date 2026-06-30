using Masayef.Domain.Common;
namespace Masayef.Domain.Entities;
public class TripAccommodation : BaseEntity
{
    public Guid TripExperienceId { get; set; }
    public TripExperience? TripExperience { get; set; }
    public string AccommodationType { get; set; } = string.Empty;
    public Guid? AreaId { get; set; }
    public int NightsCount { get; set; }
    public decimal PricePerNight { get; set; }
    public decimal TotalPrice { get; set; }
    public string? PlaceName { get; set; }
    public string? AreaName { get; set; }
    public int PeopleCount { get; set; }
    public bool? IncludesBreakfast { get; set; }
    public decimal? CleaningFees { get; set; }
    public decimal? UtilitiesCost { get; set; }
    public decimal? ServiceCost { get; set; }
    public decimal? ContributionCost { get; set; }
    public Masayef.Domain.Enums.CostRange? CostRange { get; set; }
    public bool IsApproximate { get; set; }
    public int RoomsCount { get; set; }
    public int BedsCount { get; set; }
    public bool WasClean { get; set; }
    public int CleanlinessRate { get; set; }
    public bool NearBeach { get; set; }
    public string? Comment { get; set; }
}
