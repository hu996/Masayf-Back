using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Infrastructure.Services;

public class FavoriteService : IFavoriteService
{
    private readonly IApplicationDbContext db;
    private readonly ICurrentUserService currentUser;

    public FavoriteService(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        this.db = db;
        this.currentUser = currentUser;
    }

    public async Task<ApiResponse<bool>> AddAsync(Guid placeId)
    {
        if (currentUser.UserId is null)
            return ApiResponse<bool>.Fail("يجب تسجيل الدخول أولا", statusCode: 401);

        if (!await db.Places.AnyAsync(x => x.Id == placeId && x.IsActive))
            return ApiResponse<bool>.Fail("المكان غير موجود", statusCode: 404);

        if (await db.Favorites.AnyAsync(x => x.UserId == currentUser.UserId.Value && x.PlaceId == placeId))
            return ApiResponse<bool>.Ok(true, "المكان موجود بالفعل في المفضلة");

        db.Favorites.Add(new Favorite { UserId = currentUser.UserId.Value, PlaceId = placeId });
        await db.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "تمت إضافة المكان إلى المفضلة");
    }

    public async Task<ApiResponse<bool>> RemoveAsync(Guid placeId)
    {
        if (currentUser.UserId is null)
            return ApiResponse<bool>.Fail("يجب تسجيل الدخول أولا", statusCode: 401);

        var favorite = await db.Favorites.FirstOrDefaultAsync(x => x.UserId == currentUser.UserId.Value && x.PlaceId == placeId);
        if (favorite is null)
            return ApiResponse<bool>.Fail("المكان غير موجود في المفضلة", statusCode: 404);

        db.Favorites.Remove(favorite);
        await db.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "تم حذف المكان من المفضلة");
    }

    public async Task<ApiResponse<List<FavoriteDto>>> GetAsync()
    {
        if (currentUser.UserId is null)
            return ApiResponse<List<FavoriteDto>>.Fail("يجب تسجيل الدخول أولا", statusCode: 401);

        var data = await db.Favorites
            .Include(x => x.Place)
            .ThenInclude(x => x!.City)
            .Include(x => x.Place)
            .ThenInclude(x => x!.Area)
            .Include(x => x.Place)
            .ThenInclude(x => x!.Images)
            .Where(x => x.UserId == currentUser.UserId.Value)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new FavoriteDto(
                x.Id,
                x.PlaceId,
                x.Place!.Name,
                x.Place.Name,
                x.Place.CityId,
                x.Place.City!.Name,
                x.Place.AreaId,
                x.Place.Area != null ? x.Place.Area.Name : null,
                x.Place.Type,
                x.Place.Type.ToString(),
                x.Place.PriceFrom,
                x.Place.PriceTo,
                x.Place.PriceFrom ?? x.Place.PricePerNight ?? x.Place.PriceTo,
                x.Place.Images.Where(i => i.IsMain).Select(i => i.ImageUrl).FirstOrDefault(),
                x.Place.AverageRating,
                x.Place.AverageRating))
            .ToListAsync();

        return ApiResponse<List<FavoriteDto>>.Ok(data);
    }
}
