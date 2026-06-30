using Masayef.Domain.Common;
using Masayef.Domain.Enums;

namespace Masayef.Domain.Entities;

public class ExperienceTransportation : BaseEntity
{
    public Guid TripExperienceId { get; set; }
    public TripExperience? TripExperience { get; set; }
    public ExperienceTransportationType TransportationType { get; set; }
    public string? FromLocation { get; set; }
    public string? ToLocation { get; set; }
    public decimal? PricePerPerson { get; set; }
    public int? PeopleCount { get; set; }
    public bool? IsRoundTrip { get; set; }
    public decimal? FuelCost { get; set; }
    public decimal? TollCost { get; set; }
    public decimal? ParkingCost { get; set; }
    public decimal? RoadExtraCost { get; set; }
    public decimal? ContributionCost { get; set; }
    public decimal TotalCost { get; set; }
    public CostRange? CostRange { get; set; }
    public bool IsApproximate { get; set; }
}
