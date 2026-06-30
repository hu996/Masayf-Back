using Microsoft.EntityFrameworkCore;
using Masayef.Domain.Entities;
namespace Masayef.Application.Interfaces;
public interface IApplicationDbContext
{
    DbSet<ApplicationUser> Users { get; }
    DbSet<Governorate> Governorates { get; }
    DbSet<City> Cities { get; }
    DbSet<CityImage> CityImages { get; }
    DbSet<CityArea> CityAreas { get; }
    DbSet<Place> Places { get; }
    DbSet<PlaceImage> PlaceImages { get; }
    DbSet<PlaceRating> PlaceRatings { get; }
    DbSet<TripExperience> TripExperiences { get; }
    DbSet<TripExpenseItem> TripExpenseItems { get; }
    DbSet<TripVisitedPlace> TripVisitedPlaces { get; }
    DbSet<TripExperiencePhoto> TripExperiencePhotos { get; }
    DbSet<TripRating> TripRatings { get; }
    DbSet<TripAccommodation> TripAccommodations { get; }
    DbSet<ExperienceTransportation> ExperienceTransportations { get; }
    DbSet<ExperienceFood> ExperienceFoods { get; }
    DbSet<ExperienceActivity> ExperienceActivities { get; }
    DbSet<ExperienceOtherCost> ExperienceOtherCosts { get; }
    DbSet<FoodCostProfile> FoodCostProfiles { get; }
    DbSet<AccommodationPriceProfile> AccommodationPriceProfiles { get; }
    DbSet<TransportRoute> TransportRoutes { get; }
    DbSet<TripPlan> TripPlans { get; }
    DbSet<TripPlanScenario> TripPlanScenarios { get; }
    DbSet<TripPlanScenarioItem> TripPlanScenarioItems { get; }
    DbSet<Favorite> Favorites { get; }
    DbSet<LookupType> LookupTypes { get; }
    DbSet<LookupItem> LookupItems { get; }
    DbSet<AppSetting> AppSettings { get; }
    DbSet<SitePageView> SitePageViews { get; }
    DbSet<SystemPermission> SystemPermissions { get; }
    DbSet<RolePermission> RolePermissions { get; }
    DbSet<AdminPermissionGrant> AdminPermissionGrants { get; }
    DbSet<SupportTicket> SupportTickets { get; }
    DbSet<SupportTicketAttachment> SupportTicketAttachments { get; }
    DbSet<SupportTicketReply> SupportTicketReplies { get; }
    DbSet<SavedTripPlan> SavedTripPlans { get; }
    DbSet<SavedDestination> SavedDestinations { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
