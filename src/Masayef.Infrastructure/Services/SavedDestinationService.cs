using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Infrastructure.Services;

public class SavedDestinationService : ISavedDestinationService
{
    private readonly IApplicationDbContext db;
    private readonly ICurrentUserService currentUser;

    public SavedDestinationService(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        this.db = db;
        this.currentUser = currentUser;
    }

    public async Task<ApiResponse<bool>> SaveAsync(Guid cityId, SaveDestinationRequest request)
    {
        if (currentUser.UserId is null && string.IsNullOrWhiteSpace(request.ClientId))
            return ApiResponse<bool>.Fail("حفظ المدينة يتطلب تسجيل الدخول أو إرسال clientId.");

        if (!await db.Cities.AnyAsync(x => x.Id == cityId && x.IsActive))
            return ApiResponse<bool>.Fail("المدينة غير موجودة", statusCode: 404);

        var exists = currentUser.UserId.HasValue
            ? await db.SavedDestinations.AnyAsync(x => x.UserId == currentUser.UserId.Value && x.CityId == cityId)
            : await db.SavedDestinations.AnyAsync(x => x.ClientId == request.ClientId && x.CityId == cityId);

        if (exists)
            return ApiResponse<bool>.Ok(true, "المدينة محفوظة بالفعل");

        db.SavedDestinations.Add(new SavedDestination
        {
            UserId = currentUser.UserId,
            ClientId = currentUser.UserId is null ? request.ClientId : null,
            CityId = cityId
        });
        await db.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "تم حفظ المدينة");
    }

    public async Task<ApiResponse<List<SavedDestinationDto>>> GetAsync(string? clientId)
    {
        var data = await BuildOwnerQuery(clientId)
            .Include(x => x.City)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new SavedDestinationDto(x.Id, x.CityId, x.City!.Name, x.City.MainImageUrl, x.CreatedAt))
            .ToListAsync();

        return ApiResponse<List<SavedDestinationDto>>.Ok(data);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(Guid cityId, string? clientId)
    {
        var entity = await BuildOwnerQuery(clientId).FirstOrDefaultAsync(x => x.CityId == cityId);
        if (entity is null)
            return ApiResponse<bool>.Fail("المدينة غير موجودة في المحفوظات", statusCode: 404);

        db.SavedDestinations.Remove(entity);
        await db.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "تم حذف المدينة من المحفوظات");
    }

    private IQueryable<SavedDestination> BuildOwnerQuery(string? clientId)
    {
        if (currentUser.UserId.HasValue)
            return db.SavedDestinations.Where(x => x.UserId == currentUser.UserId.Value);

        if (!string.IsNullOrWhiteSpace(clientId))
            return db.SavedDestinations.Where(x => x.ClientId == clientId);

        return db.SavedDestinations.Where(x => false);
    }
}
