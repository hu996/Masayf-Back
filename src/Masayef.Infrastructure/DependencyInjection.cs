using System.Text;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Masayef.Infrastructure.Persistence;
using Masayef.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
namespace Masayef.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required.");
        var jwtKey = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key is required.");

        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options => { options.Password.RequiredLength = 8; options.User.RequireUniqueEmail = true; }).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
        var key = Encoding.UTF8.GetBytes(jwtKey);
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidAudience = configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ClockSkew = TimeSpan.FromMinutes(2)
            };
        });
        services.AddHttpContextAccessor();
        services.AddHttpClient();
        services.AddMemoryCache();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IAuthTokenService, AuthTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IGoogleAuthService, GoogleAuthService>();
        services.AddScoped<ICityService, CityService>();
        services.AddScoped<IPlaceService, PlaceService>();
        services.AddScoped<ITripExperienceService, TripExperienceService>();
        services.AddScoped<IBudgetPlannerService, BudgetPlannerService>();
        services.AddScoped<ITripPlannerService, TripPlannerService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<ILookupService, LookupService>();
        services.AddScoped<IAdminPermissionService, AdminPermissionService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();
        services.AddScoped<ISupportTicketService, SupportTicketService>();
        services.AddScoped<ISavedTripPlanService, SavedTripPlanService>();
        services.AddScoped<ISavedDestinationService, SavedDestinationService>();
        services.AddSingleton<IImageStorage, LocalImageStorage>();
        return services;
    }
}
