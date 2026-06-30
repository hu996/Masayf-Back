using Masayef.Application.Interfaces;
using Masayef.Domain.Common;
using Masayef.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace Masayef.Infrastructure.Persistence;
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Governorate> Governorates => Set<Governorate>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<CityImage> CityImages => Set<CityImage>();
    public DbSet<CityArea> CityAreas => Set<CityArea>();
    public DbSet<Place> Places => Set<Place>();
    public DbSet<PlaceImage> PlaceImages => Set<PlaceImage>();
    public DbSet<PlaceRating> PlaceRatings => Set<PlaceRating>();
    public DbSet<TripExperience> TripExperiences => Set<TripExperience>();
    public DbSet<TripExpenseItem> TripExpenseItems => Set<TripExpenseItem>();
    public DbSet<TripVisitedPlace> TripVisitedPlaces => Set<TripVisitedPlace>();
    public DbSet<TripExperiencePhoto> TripExperiencePhotos => Set<TripExperiencePhoto>();
    public DbSet<TripRating> TripRatings => Set<TripRating>();
    public DbSet<TripAccommodation> TripAccommodations => Set<TripAccommodation>();
    public DbSet<ExperienceTransportation> ExperienceTransportations => Set<ExperienceTransportation>();
    public DbSet<ExperienceFood> ExperienceFoods => Set<ExperienceFood>();
    public DbSet<ExperienceActivity> ExperienceActivities => Set<ExperienceActivity>();
    public DbSet<ExperienceOtherCost> ExperienceOtherCosts => Set<ExperienceOtherCost>();
    public DbSet<FoodCostProfile> FoodCostProfiles => Set<FoodCostProfile>();
    public DbSet<AccommodationPriceProfile> AccommodationPriceProfiles => Set<AccommodationPriceProfile>();
    public DbSet<TransportRoute> TransportRoutes => Set<TransportRoute>();
    public DbSet<TripPlan> TripPlans => Set<TripPlan>();
    public DbSet<TripPlanScenario> TripPlanScenarios => Set<TripPlanScenario>();
    public DbSet<TripPlanScenarioItem> TripPlanScenarioItems => Set<TripPlanScenarioItem>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<LookupType> LookupTypes => Set<LookupType>();
    public DbSet<LookupItem> LookupItems => Set<LookupItem>();
    public DbSet<AppSetting> AppSettings => Set<AppSetting>();
    public DbSet<SitePageView> SitePageViews => Set<SitePageView>();
    public DbSet<SystemPermission> SystemPermissions => Set<SystemPermission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<AdminPermissionGrant> AdminPermissionGrants => Set<AdminPermissionGrant>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<SupportTicketAttachment> SupportTicketAttachments => Set<SupportTicketAttachment>();
    public DbSet<SupportTicketReply> SupportTicketReplies => Set<SupportTicketReply>();
    public DbSet<SavedTripPlan> SavedTripPlans => Set<SavedTripPlan>();
    public DbSet<SavedDestination> SavedDestinations => Set<SavedDestination>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Governorate>().HasIndex(x => x.Name).IsUnique();
        builder.Entity<LookupType>().HasIndex(x => x.Code).IsUnique();
        builder.Entity<LookupItem>().HasIndex(x => new { x.LookupTypeId, x.Code }).IsUnique();
        builder.Entity<AppSetting>().HasIndex(x => x.Key).IsUnique();
        builder.Entity<SitePageView>().HasIndex(x => new { x.PageKey, x.CreatedAt });
        builder.Entity<SitePageView>().HasIndex(x => new { x.VisitorKey, x.CreatedAt });
        builder.Entity<SitePageView>().HasIndex(x => x.UserId);
        builder.Entity<SystemPermission>().HasIndex(x => x.Code).IsUnique();
        builder.Entity<SystemPermission>().HasIndex(x => new { x.Controller, x.Action }).IsUnique();
        builder.Entity<RolePermission>().HasIndex(x => new { x.RoleName, x.SystemPermissionId }).IsUnique();
        builder.Entity<AdminPermissionGrant>().HasIndex(x => new { x.UserId, x.PermissionKey }).IsUnique();
        builder.Entity<SupportTicket>().HasIndex(x => x.TicketNumber).IsUnique();
        builder.Entity<SupportTicket>().HasIndex(x => new { x.Status, x.Priority, x.CreatedAt });
        builder.Entity<SupportTicket>().HasIndex(x => new { x.Type, x.CreatedAt });
        builder.Entity<SupportTicket>().HasMany(x => x.Attachments).WithOne(x => x.SupportTicket).HasForeignKey(x => x.SupportTicketId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<SupportTicket>().HasMany(x => x.Replies).WithOne(x => x.SupportTicket).HasForeignKey(x => x.SupportTicketId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<SupportTicket>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
        builder.Entity<SupportTicket>().HasOne(x => x.AssignedToUser).WithMany().HasForeignKey(x => x.AssignedToUserId).OnDelete(DeleteBehavior.NoAction);
        builder.Entity<SupportTicketAttachment>().HasIndex(x => new { x.SupportTicketId, x.CreatedAt });
        builder.Entity<SupportTicketReply>().HasIndex(x => new { x.SupportTicketId, x.CreatedAt });
        builder.Entity<LookupType>().HasMany(x => x.Items).WithOne(x => x.LookupType).HasForeignKey(x => x.LookupTypeId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<LookupType>().Property(x => x.IsSystem).HasDefaultValue(true);
        builder.Entity<AppSetting>().Property(x => x.Key).HasMaxLength(200);
        builder.Entity<AppSetting>().Property(x => x.Group).HasMaxLength(200);
        builder.Entity<AppSetting>().Property(x => x.Description).HasMaxLength(1000);
        builder.Entity<SitePageView>().Property(x => x.VisitorKey).HasMaxLength(100);
        builder.Entity<SitePageView>().Property(x => x.PageKey).HasMaxLength(200);
        builder.Entity<SitePageView>().Property(x => x.PageTitle).HasMaxLength(200);
        builder.Entity<SitePageView>().Property(x => x.Path).HasMaxLength(1000);
        builder.Entity<SitePageView>().Property(x => x.Referrer).HasMaxLength(1000);
        builder.Entity<SitePageView>().Property(x => x.IpAddress).HasMaxLength(45);
        builder.Entity<SitePageView>().Property(x => x.UserAgent).HasMaxLength(500);
        builder.Entity<SystemPermission>().Property(x => x.Code).HasMaxLength(200);
        builder.Entity<SystemPermission>().Property(x => x.NameAr).HasMaxLength(300);
        builder.Entity<SystemPermission>().Property(x => x.NameEn).HasMaxLength(300);
        builder.Entity<SystemPermission>().Property(x => x.Controller).HasMaxLength(200);
        builder.Entity<SystemPermission>().Property(x => x.Action).HasMaxLength(200);
        builder.Entity<SystemPermission>().Property(x => x.MenuGroup).HasMaxLength(200);
        builder.Entity<RolePermission>().Property(x => x.RoleName).HasMaxLength(256);
        builder.Entity<AdminPermissionGrant>().Property(x => x.PermissionKey).HasMaxLength(300);
        builder.Entity<SupportTicket>().Property(x => x.TicketNumber).HasMaxLength(50);
        builder.Entity<SupportTicket>().Property(x => x.Subject).HasMaxLength(200);
        builder.Entity<SupportTicket>().Property(x => x.Message).HasMaxLength(4000);
        builder.Entity<SupportTicket>().Property(x => x.Category).HasMaxLength(100);
        builder.Entity<SupportTicket>().Property(x => x.FullName).HasMaxLength(150);
        builder.Entity<SupportTicket>().Property(x => x.Email).HasMaxLength(256);
        builder.Entity<SupportTicket>().Property(x => x.Phone).HasMaxLength(30);
        builder.Entity<SupportTicket>().Property(x => x.AdminSummary).HasMaxLength(4000);
        builder.Entity<SupportTicketAttachment>().Property(x => x.FileName).HasMaxLength(255);
        builder.Entity<SupportTicketAttachment>().Property(x => x.StoredFileName).HasMaxLength(255);
        builder.Entity<SupportTicketAttachment>().Property(x => x.ContentType).HasMaxLength(100);
        builder.Entity<SupportTicketAttachment>().Property(x => x.FilePath).HasMaxLength(1000);
        builder.Entity<SupportTicketReply>().Property(x => x.Message).HasMaxLength(4000);
        builder.Entity<SitePageView>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
        builder.Entity<City>().HasIndex(x => new { x.GovernorateId, x.Name }).IsUnique();
        builder.Entity<City>().HasIndex(x => new { x.IsActive, x.Name });
        builder.Entity<City>().HasMany(x => x.Images).WithOne(x => x.City).HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<CityArea>().HasIndex(x => new { x.CityId, x.Name }).IsUnique();
        builder.Entity<CityImage>().HasIndex(x => new { x.CityId, x.IsMain }).HasFilter("[IsMain] = 1").IsUnique();
        builder.Entity<CityImage>().HasIndex(x => new { x.CityId, x.SortOrder });
        builder.Entity<Place>().HasIndex(x => new { x.CityId, x.Name, x.Type });
        builder.Entity<Place>().HasIndex(x => new { x.CityId, x.Type, x.Status, x.IsVerified });
        builder.Entity<Place>().HasIndex(x => new { x.AreaId, x.Type });
        builder.Entity<Place>().HasIndex(x => new { x.PriceFrom, x.PriceTo });
        builder.Entity<Place>().HasMany(x => x.Images).WithOne(x => x.Place).HasForeignKey(x => x.PlaceId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Place>().HasMany(x => x.Ratings).WithOne(x => x.Place).HasForeignKey(x => x.PlaceId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<PlaceImage>().HasIndex(x => new { x.PlaceId, x.IsMain }).HasFilter("[IsMain] = 1").IsUnique();
        builder.Entity<PlaceImage>().HasIndex(x => new { x.PlaceId, x.SortOrder });
        builder.Entity<TripExperiencePhoto>().HasIndex(x => new { x.TripExperienceId, x.IsCover }).HasFilter("[IsCover] = 1").IsUnique();
        builder.Entity<TripExperiencePhoto>().HasIndex(x => new { x.TripExperienceId, x.SortOrder });
        builder.Entity<PlaceImage>().Property(x => x.ImageUrl).HasMaxLength(1000);
        builder.Entity<CityImage>().Property(x => x.ImageUrl).HasMaxLength(1000);
        builder.Entity<TripExperiencePhoto>().Property(x => x.ImageUrl).HasMaxLength(1000);
        builder.Entity<PlaceImage>().Property(x => x.Caption).HasMaxLength(500);
        builder.Entity<CityImage>().Property(x => x.Caption).HasMaxLength(500);
        builder.Entity<TripExperiencePhoto>().Property(x => x.Caption).HasMaxLength(500);
        builder.Entity<PlaceRating>().HasIndex(x => new { x.PlaceId, x.UserId }).IsUnique();
        builder.Entity<Favorite>().HasIndex(x => new { x.UserId, x.PlaceId }).IsUnique();
        builder.Entity<SavedTripPlan>().HasIndex(x => new { x.UserId, x.TripPlanId });
        builder.Entity<SavedTripPlan>().HasIndex(x => new { x.ClientId, x.TripPlanId });
        builder.Entity<SavedDestination>().HasIndex(x => new { x.UserId, x.CityId });
        builder.Entity<SavedDestination>().HasIndex(x => new { x.ClientId, x.CityId });
        builder.Entity<TripPlan>().HasIndex(x => new { x.UserId, x.CityId, x.CreatedAt });
        builder.Entity<TransportRoute>().HasIndex(x => new { x.FromGovernorateId, x.ToCityId, x.TransportType });
        builder.Entity<TransportRoute>().HasOne(x => x.FromGovernorate).WithMany().HasForeignKey(x => x.FromGovernorateId).OnDelete(DeleteBehavior.NoAction);
        builder.Entity<TransportRoute>().HasOne(x => x.ToCity).WithMany().HasForeignKey(x => x.ToCityId).OnDelete(DeleteBehavior.NoAction);
        builder.Entity<TripExperience>().HasOne(x => x.TripRating).WithOne(x => x.TripExperience).HasForeignKey<TripRating>(x => x.TripExperienceId);
        builder.Entity<TripExperience>().HasOne(x => x.Accommodation).WithOne(x => x.TripExperience).HasForeignKey<TripAccommodation>(x => x.TripExperienceId);
        builder.Entity<TripExperience>().HasOne(x => x.Transportation).WithOne(x => x.TripExperience).HasForeignKey<ExperienceTransportation>(x => x.TripExperienceId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TripExperience>().HasOne(x => x.Food).WithOne(x => x.TripExperience).HasForeignKey<ExperienceFood>(x => x.TripExperienceId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TripExperience>().HasMany(x => x.Activities).WithOne(x => x.TripExperience).HasForeignKey(x => x.TripExperienceId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TripExperience>().HasMany(x => x.OtherCosts).WithOne(x => x.TripExperience).HasForeignKey(x => x.TripExperienceId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TripExperience>().Property(x => x.AllowUseInSearch).HasDefaultValue(true);
        builder.Entity<TripVisitedPlace>().HasOne(x => x.TripExperience).WithMany(x => x.VisitedPlaces).HasForeignKey(x => x.TripExperienceId).OnDelete(DeleteBehavior.NoAction);
        builder.Entity<TripVisitedPlace>().HasOne(x => x.Place).WithMany().HasForeignKey(x => x.PlaceId).OnDelete(DeleteBehavior.NoAction);
        builder.Entity<TripExperiencePhoto>().HasOne(x => x.TripExperience).WithMany(x => x.Photos).HasForeignKey(x => x.TripExperienceId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TripPlan>().HasMany(x => x.Scenarios).WithOne(x => x.TripPlan).HasForeignKey(x => x.TripPlanId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TripPlanScenario>().HasMany(x => x.Items).WithOne(x => x.TripPlanScenario).HasForeignKey(x => x.TripPlanScenarioId).OnDelete(DeleteBehavior.Cascade);
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            var clr = entityType.ClrType;
            if (typeof(BaseEntity).IsAssignableFrom(clr))
            {
                builder.Entity(clr).Property(nameof(BaseEntity.CreatedAt)).HasDefaultValueSql("GETUTCDATE()");
            }

            foreach (var property in entityType.GetProperties().Where(x => x.ClrType == typeof(decimal) || x.ClrType == typeof(decimal?)))
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }
        }
    }
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
