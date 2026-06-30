namespace Masayef.Application.DTOs.Admin;

public record AdminDashboardOverviewDto(
    int ActiveUsers,
    int NewUsersThisWeek,
    int NewUsersThisMonth,
    int CitiesCount,
    int GovernoratesCount,
    int LookupTypesCount,
    int LookupItemsCount,
    int TotalExperiencesCount,
    int DraftExperiencesCount,
    int PendingExperiencesCount,
    int PendingReviewExperiencesCount,
    int PublishedExperiencesCount,
    int RejectedExperiencesCount,
    int FlaggedExperiencesCount,
    int TotalPlacesCount,
    int PendingPlacesCount,
    int ApprovedPlacesCount,
    int TripPlansCount,
    int TripPlansThisWeek,
    int TripPlansThisMonth,
    int TripExperiencesThisWeek,
    int TripExperiencesThisMonth,
    int PlacesAddedThisWeek,
    int PlacesAddedThisMonth,
    IReadOnlyList<AdminCityStatsDto> TopCities,
    IReadOnlyList<AdminTrendDto> ExperienceTrends,
    IReadOnlyList<AdminTrendDto> TripPlanTrends,
    IReadOnlyList<TripExperienceDto> RecentPendingExperiences);

public record AdminCityStatsDto(
    Guid CityId,
    string CityName,
    int TripExperiencesCount,
    int TripPlansCount,
    int PlacesCount);

public record AdminTrendDto(string Label, int Count);

public record AdminUserDto(
    Guid Id,
    string FullName,
    string UserName,
    string Email,
    bool IsActive,
    IReadOnlyList<string> Roles,
    DateTime CreatedAt);

public record AdminRoleDto(
    Guid Id,
    string Name,
    IReadOnlyList<string> PermissionKeys,
    int UsersCount);

public record AdminPermissionDto(
    Guid Id,
    string Code,
    string NameAr,
    string? NameEn,
    string Controller,
    string Action,
    string? MenuGroup,
    int SortOrder,
    bool IsMenuItem,
    bool IsActive,
    bool IsAssigned = false);

public record AdminSidebarItemDto(
    Guid Id,
    string Code,
    string NameAr,
    string? NameEn,
    string Controller,
    string Action,
    int SortOrder);

public record AdminSidebarGroupDto(
    string MenuGroup,
    IReadOnlyList<AdminSidebarItemDto> Items);

public record AdminRolePermissionDto(
    Guid Id,
    string Name,
    int UsersCount,
    IReadOnlyList<AdminPermissionDto> Permissions);

public record AdminLoginRequest(string UserName, string Password);

public record CreateAdminUserRequest(
    string FullName,
    string UserName,
    string Email,
    string Password,
    string? RoleName = null,
    IReadOnlyList<string>? Roles = null);

public record UpdateAdminUserRequest(
    string FullName,
    string Email,
    bool IsActive,
    string? RoleName = null,
    IReadOnlyList<string>? Roles = null);

public record AppSettingDto(
    Guid Id,
    string Key,
    string? Value,
    string? Group,
    string? Description,
    bool IsPublic,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record CreateAppSettingRequest(
    string Key,
    string? Value,
    string? Group,
    string? Description,
    bool IsPublic = false);

public record UpdateAppSettingRequest(
    string Key,
    string? Value,
    string? Group,
    string? Description,
    bool IsPublic);

public record AdminPermissionActionDto(string Key, string NameAr, string? Description);

public record AdminPermissionScreenDto(string Key, string NameAr, IReadOnlyList<AdminPermissionActionDto> Actions);

public record AdminUserPermissionDto(
    Guid UserId,
    string UserName,
    string FullName,
    string PermissionKey,
    bool IsAllowed,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record UpdateAdminUserPermissionsRequest(IReadOnlyList<string> PermissionKeys);

public record UpdateAdminRolePermissionsRequest(IReadOnlyList<Guid> PermissionIds);

public record CreateAdminRoleRequest(
    string Name,
    IReadOnlyList<string>? PermissionKeys = null);

public record UpdateAdminRoleRequest(
    string Name,
    IReadOnlyList<string>? PermissionKeys = null);
