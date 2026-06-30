using Masayef.Domain.Common;
using Masayef.Domain.Enums;
namespace Masayef.Domain.Entities;
public class TripExperience : BaseEntity
{
    public Guid UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public Guid CityId { get; set; }
    public City? City { get; set; }
    public Guid? AreaId { get; set; }
    public CityArea? Area { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? TripMonth { get; set; }
    public int? TripYear { get; set; }
    public int DaysCount { get; set; }
    public int NightsCount { get; set; }
    public int PeopleCount { get; set; }
    public int AdultsCount { get; set; }
    public int ChildrenCount { get; set; }
    public TripType TripType { get; set; }
    public SeasonType SeasonType { get; set; }
    public TransportType TransportType { get; set; }
    public decimal TotalCost { get; set; }
    public decimal UserReportedTotalCost { get; set; }
    public decimal TotalTransportationCost { get; set; }
    public decimal TotalAccommodationCost { get; set; }
    public decimal TotalFoodCost { get; set; }
    public decimal TotalActivitiesCost { get; set; }
    public decimal TotalOtherCost { get; set; }
    public decimal CostDifference { get; set; }
    public CostAccuracyType CostAccuracyType { get; set; } = CostAccuracyType.Approximate;
    public decimal CostPerPerson { get; set; }
    public decimal CostPerDay { get; set; }
    public decimal CostPerPersonPerDay { get; set; }
    public int Rating { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string? BestThing { get; set; }
    public string? WorstThing { get; set; }
    public bool? RecommendToOthers { get; set; }
    public bool AllowUseInSearch { get; set; } = true;
    public bool HasPaidActivities { get; set; }
    public ModerationStatus Status { get; set; } = ModerationStatus.Pending;
    public DateTime? ApprovedAt { get; set; }
    public Guid? ApprovedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public Guid? ReviewedByUserId { get; set; }
    public string? RejectionReason { get; set; }
    public ICollection<TripExpenseItem> Expenses { get; set; } = new List<TripExpenseItem>();
    public ICollection<TripVisitedPlace> VisitedPlaces { get; set; } = new List<TripVisitedPlace>();
    public ICollection<TripExperiencePhoto> Photos { get; set; } = new List<TripExperiencePhoto>();
    public TripRating? TripRating { get; set; }
    public TripAccommodation? Accommodation { get; set; }
    public ExperienceTransportation? Transportation { get; set; }
    public ExperienceFood? Food { get; set; }
    public ICollection<ExperienceActivity> Activities { get; set; } = new List<ExperienceActivity>();
    public ICollection<ExperienceOtherCost> OtherCosts { get; set; } = new List<ExperienceOtherCost>();
}
