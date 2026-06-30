using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Masayef.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Masayef.Infrastructure.Services;

public class PlaceService : IPlaceService
{
    private const string ActivePlacesCachePrefix = "places:active:";
    private readonly IApplicationDbContext db;
    private readonly ICurrentUserService currentUser;
    private readonly IMemoryCache cache;
    private readonly IImageStorage imageStorage;

    public PlaceService(IApplicationDbContext db, ICurrentUserService currentUser, IMemoryCache cache, IImageStorage imageStorage)
    {
        this.db = db;
        this.currentUser = currentUser;
        this.cache = cache;
        this.imageStorage = imageStorage;
    }

    public async Task<ApiResponse<List<PlaceDto>>> GetPlacesAsync(Guid? cityId, PlaceType? type, ModerationStatus? status)
    {
        var query = db.Places.Include(x => x.City).Include(x => x.Area).AsQueryable();
        if (cityId.HasValue) query = query.Where(x => x.CityId == cityId);
        if (type.HasValue) query = query.Where(x => x.Type == type);
        if (status.HasValue) query = query.Where(x => x.Status == status);

        var data = await query
            .OrderBy(x => x.Name)
            .Select(x => new PlaceDto(x.Id, x.CityId, x.City!.Name, x.AreaId, x.Area != null ? x.Area.Name : null, x.Name, x.Type, x.Description, x.PriceFrom, x.PriceTo, x.IsVerified, x.Status))
            .ToListAsync();

        return ApiResponse<List<PlaceDto>>.Ok(data);
    }

    public async Task<ApiResponse<PagedResult<PlaceSearchResultDto>>> SearchAsync(PlaceSearchRequest request, bool accommodationTypesOnly = false, bool attractionTypesOnly = false)
    {
        var cacheKey = $"{ActivePlacesCachePrefix}{request.CityId}:{request.AreaId}:{request.Type}:{request.MinPrice}:{request.MaxPrice}:{request.MinCapacity}:{request.MinRating}:{request.SearchTerm}:{request.SortBy}:{request.SortDirection}:{request.PageNumber}:{request.PageSize}:{accommodationTypesOnly}:{attractionTypesOnly}";

        var result = await cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
            var query = BuildAvailablePlacesQuery(accommodationTypesOnly, attractionTypesOnly);

            if (request.CityId.HasValue) query = query.Where(x => x.CityId == request.CityId);
            if (request.AreaId.HasValue) query = query.Where(x => x.AreaId == request.AreaId);
            if (request.Type.HasValue) query = query.Where(x => x.Type == request.Type);
            if (request.MinPrice.HasValue) query = query.Where(x => (x.PriceFrom ?? x.PricePerNight ?? 0) >= request.MinPrice.Value);
            if (request.MaxPrice.HasValue) query = query.Where(x => (x.PriceFrom ?? x.PricePerNight ?? 0) <= request.MaxPrice.Value);
            if (request.MinCapacity.HasValue) query = query.Where(x => x.Capacity == null || x.Capacity >= request.MinCapacity);
            if (request.MinRating.HasValue) query = query.Where(x => (x.AverageRating ?? 0) >= request.MinRating);

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim();
                query = query.Where(x => x.Name.Contains(term) || x.Description.Contains(term) || (x.Category != null && x.Category.Contains(term)));
            }

            query = request.SortBy?.ToLowerInvariant() switch
            {
                "price" => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.PriceFrom ?? x.PricePerNight ?? 0) : query.OrderBy(x => x.PriceFrom ?? x.PricePerNight ?? 0),
                "rating" => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.AverageRating ?? 0) : query.OrderBy(x => x.AverageRating ?? 0),
                "duration" => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.DurationHours ?? 0) : query.OrderBy(x => x.DurationHours ?? 0),
                _ => query.OrderBy(x => x.Name)
            };

            var total = await query.CountAsync();
            var items = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new PlaceSearchResultDto(
                    x.Id,
                    x.CityId,
                    x.City!.Name,
                    x.AreaId,
                    x.Area != null ? x.Area.Name : null,
                    x.Name,
                    x.Type,
                    x.Description,
                    x.Address,
                    x.PriceFrom,
                    x.PriceTo,
                    x.PricePerNight,
                    x.Capacity,
                    x.AverageRating,
                    x.DurationHours,
                    x.Category,
                    x.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).Select(i => i.ImageUrl).FirstOrDefault()))
                .ToListAsync();

            return new PagedResult<PlaceSearchResultDto>
            {
                Items = items,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = total
            };
        });

        return ApiResponse<PagedResult<PlaceSearchResultDto>>.Ok(result!);
    }

    public async Task<ApiResponse<PlaceDetailsDto>> GetDetailsAsync(Guid id, bool accommodationTypesOnly = false, bool attractionTypesOnly = false)
    {
        var place = await BuildAvailablePlacesQuery(accommodationTypesOnly, attractionTypesOnly)
            .Include(x => x.Images)
            .Include(x => x.Ratings.Where(r => r.Status == ModerationStatus.Approved))
                .ThenInclude(r => r.User)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (place is null)
            return ApiResponse<PlaceDetailsDto>.Fail("المكان غير موجود", statusCode: 404);

        return ApiResponse<PlaceDetailsDto>.Ok(new(
            place.Id,
            place.CityId,
            place.City!.Name,
            place.AreaId,
            place.Area?.Name,
            place.Name,
            place.Type,
            place.Description,
            place.Address,
            place.Latitude,
            place.Longitude,
            place.PriceFrom,
            place.PriceTo,
            place.PricePerNight,
            place.Capacity,
            place.AverageRating,
            place.DurationHours,
            place.Category,
            place.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).ThenBy(i => i.CreatedAt)
                .Select(i => new PlaceImageDto(i.Id, i.ImageUrl, i.Caption, i.IsMain, i.SortOrder))
                .ToList(),
            new PlaceRatingSummaryDto(place.AverageRating ?? 0, place.Ratings.Count),
            place.Ratings.OrderByDescending(x => x.CreatedAt).Select(ToReviewDto).ToList()));
    }

    public async Task<ApiResponse<PlaceDto>> CreatePlaceAsync(CreatePlaceRequest request)
    {
        if (!await db.Cities.AnyAsync(x => x.Id == request.CityId))
            return ApiResponse<PlaceDto>.Fail("المدينة غير موجودة", statusCode: 404);

        var entity = new Place
        {
            CityId = request.CityId,
            AreaId = request.AreaId,
            Name = request.Name.Trim(),
            Type = request.Type,
            Description = request.Description,
            Address = request.Address,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            PriceFrom = request.PriceFrom,
            PriceTo = request.PriceTo,
            CreatedByUserId = currentUser.UserId,
            Status = ModerationStatus.Pending
        };

        db.Places.Add(entity);
        await db.SaveChangesAsync();
        RemovePlacesCache();

        var city = await db.Cities.FindAsync(entity.CityId);
        return ApiResponse<PlaceDto>.Ok(new(entity.Id, entity.CityId, city!.Name, entity.AreaId, null, entity.Name, entity.Type, entity.Description, entity.PriceFrom, entity.PriceTo, entity.IsVerified, entity.Status), "تمت إضافة المكان وسيتم مراجعته");
    }

    public async Task<ApiResponse<bool>> ApproveAsync(Guid id)
    {
        var entity = await db.Places.FindAsync(id);
        if (entity is null)
            return ApiResponse<bool>.Fail("المكان غير موجود", statusCode: 404);

        entity.Status = ModerationStatus.Approved;
        entity.IsVerified = true;
        await db.SaveChangesAsync();
        RemovePlacesCache();

        return ApiResponse<bool>.Ok(true, "تم قبول المكان");
    }

    public async Task<ApiResponse<bool>> RejectAsync(Guid id, string reason)
    {
        var entity = await db.Places.FindAsync(id);
        if (entity is null)
            return ApiResponse<bool>.Fail("المكان غير موجود", statusCode: 404);

        entity.Status = ModerationStatus.Rejected;
        await db.SaveChangesAsync();
        RemovePlacesCache();

        return ApiResponse<bool>.Ok(true, "تم رفض المكان");
    }

    public async Task<ApiResponse<List<UploadedImageDto>>> AddImagesAsync(Guid id, IReadOnlyList<ImageUploadFile> files, int? mainImageIndex, CancellationToken cancellationToken = default)
    {
        var place = await db.Places.Include(x => x.Images).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (place is null) return ApiResponse<List<UploadedImageDto>>.Fail("Place not found.", statusCode: 404);
        if (files.Count is < 1 or > 10) return ApiResponse<List<UploadedImageDto>>.Fail("Upload between 1 and 10 images at a time.");
        if (files.Any(x => x.Length is <= 0 or > 5 * 1024 * 1024)) return ApiResponse<List<UploadedImageDto>>.Fail("Each image must be non-empty and no larger than 5 MB.");
        if (mainImageIndex.HasValue && (mainImageIndex < 0 || mainImageIndex >= files.Count)) return ApiResponse<List<UploadedImageDto>>.Fail("Main image index is outside the uploaded files range.");

        var savedUrls = new List<string>();
        try
        {
            if (mainImageIndex.HasValue) foreach (var current in place.Images) current.IsMain = false;
            var hasMain = place.Images.Any(x => x.IsMain);
            var nextSortOrder = place.Images.Count == 0 ? 0 : place.Images.Max(x => x.SortOrder) + 1;
            for (var index = 0; index < files.Count; index++)
            {
                var file = files[index];
                var url = await imageStorage.SaveAsync(file.Content, file.FileName, file.ContentType, cancellationToken);
                savedUrls.Add(url);
                place.Images.Add(new PlaceImage
                {
                    ImageUrl = url,
                    IsMain = mainImageIndex == index || (!mainImageIndex.HasValue && !hasMain && index == 0),
                    SortOrder = nextSortOrder + index,
                    Caption = null,
                    UploadedByUserId = currentUser.UserId
                });
                hasMain = true;
            }

            await db.SaveChangesAsync(cancellationToken);
            RemovePlacesCache();
            var result = place.Images
                .Where(x => savedUrls.Contains(x.ImageUrl))
                .OrderByDescending(x => x.IsMain)
                .ThenBy(x => x.SortOrder)
                .Select((x, index) => new UploadedImageDto(x.Id, x.ImageUrl, x.IsMain, index)).ToList();
            return ApiResponse<List<UploadedImageDto>>.Ok(result, "Images uploaded successfully.", 201);
        }
        catch (InvalidOperationException exception)
        {
            foreach (var url in savedUrls) await imageStorage.DeleteAsync(url, cancellationToken);
            return ApiResponse<List<UploadedImageDto>>.Fail(exception.Message);
        }
        catch
        {
            foreach (var url in savedUrls) await imageStorage.DeleteAsync(url, cancellationToken);
            throw;
        }
    }

    public async Task<ApiResponse<List<PlaceImageDto>>> GetImagesAsync(Guid placeId, CancellationToken cancellationToken = default)
    {
        var place = await db.Places
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == placeId, cancellationToken);

        if (place is null)
            return ApiResponse<List<PlaceImageDto>>.Fail("Place not found.", statusCode: 404);

        var images = place.Images
            .OrderByDescending(x => x.IsMain)
            .ThenBy(x => x.SortOrder)
            .ThenBy(x => x.CreatedAt)
            .Select(x => new PlaceImageDto(x.Id, x.ImageUrl, x.Caption, x.IsMain, x.SortOrder))
            .ToList();

        return ApiResponse<List<PlaceImageDto>>.Ok(images);
    }

    public async Task<ApiResponse<bool>> UpdateImageAsync(Guid placeId, Guid imageId, UpdatePlaceImageRequest request, CancellationToken cancellationToken = default)
    {
        var place = await db.Places.Include(x => x.Images).FirstOrDefaultAsync(x => x.Id == placeId, cancellationToken);
        if (place is null) return ApiResponse<bool>.Fail("Place not found.", statusCode: 404);

        var image = place.Images.FirstOrDefault(x => x.Id == imageId);
        if (image is null) return ApiResponse<bool>.Fail("Image not found.", statusCode: 404);

        if (request.Caption is not null)
            image.Caption = request.Caption.Trim();
        if (request.SortOrder.HasValue)
            image.SortOrder = Math.Max(0, request.SortOrder.Value);
        if (request.IsMain.HasValue)
        {
            if (request.IsMain.Value)
                foreach (var current in place.Images) current.IsMain = false;

            image.IsMain = request.IsMain.Value;
        }

        if (!place.Images.Any(x => x.IsMain))
        {
            var fallback = place.Images.OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt).FirstOrDefault();
            if (fallback is not null)
                fallback.IsMain = true;
        }

        await db.SaveChangesAsync(cancellationToken);
        RemovePlacesCache();
        return ApiResponse<bool>.Ok(true, "Image updated successfully.");
    }

    public async Task<ApiResponse<bool>> ReorderImagesAsync(Guid placeId, IReadOnlyList<Guid> imageIds, CancellationToken cancellationToken = default)
    {
        var place = await db.Places.Include(x => x.Images).FirstOrDefaultAsync(x => x.Id == placeId, cancellationToken);
        if (place is null) return ApiResponse<bool>.Fail("Place not found.", statusCode: 404);
        if (imageIds is null || imageIds.Count == 0) return ApiResponse<bool>.Fail("Image order is required.");

        var orderedIds = imageIds.Distinct().ToList();
        var imagesById = place.Images.ToDictionary(x => x.Id);
        if (orderedIds.Any(id => !imagesById.ContainsKey(id)))
            return ApiResponse<bool>.Fail("One or more images are invalid.");

        var remaining = place.Images.Where(x => !orderedIds.Contains(x.Id)).OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt).ToList();
        var sequence = orderedIds.Concat(remaining.Select(x => x.Id)).ToList();
        for (var index = 0; index < sequence.Count; index++)
            imagesById[sequence[index]].SortOrder = index;

        if (!place.Images.Any(x => x.IsMain))
            place.Images.OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt).First().IsMain = true;

        await db.SaveChangesAsync(cancellationToken);
        RemovePlacesCache();
        return ApiResponse<bool>.Ok(true, "Image order updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteImageAsync(Guid placeId, Guid imageId, CancellationToken cancellationToken = default)
    {
        var place = await db.Places.Include(x => x.Images).FirstOrDefaultAsync(x => x.Id == placeId, cancellationToken);
        if (place is null) return ApiResponse<bool>.Fail("Place not found.", statusCode: 404);

        var image = place.Images.FirstOrDefault(x => x.Id == imageId);
        if (image is null) return ApiResponse<bool>.Fail("Image not found.", statusCode: 404);
        var wasMain = image.IsMain;
        db.PlaceImages.Remove(image);
        await db.SaveChangesAsync(cancellationToken);
        await imageStorage.DeleteAsync(image.ImageUrl, cancellationToken);

        if (wasMain && place.Images.Any(x => x.Id != imageId))
        {
            var fallback = place.Images.Where(x => x.Id != imageId).OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt).FirstOrDefault();
            if (fallback is not null)
            {
                fallback.IsMain = true;
                await db.SaveChangesAsync(cancellationToken);
            }
        }

        RemovePlacesCache();
        return ApiResponse<bool>.Ok(true, "Image deleted successfully.");
    }

    public async Task<ApiResponse<PlaceReviewDto>> AddOrUpdateReviewAsync(Guid placeId, CreatePlaceReviewRequest request)
    {
        if (currentUser.UserId is null) return ApiResponse<PlaceReviewDto>.Fail("Authentication is required.", statusCode: 401);
        if (!await db.Places.AnyAsync(x => x.Id == placeId && x.IsActive)) return ApiResponse<PlaceReviewDto>.Fail("Place not found.", statusCode: 404);
        var rates = new[] { request.CleanlinessRate, request.PriceRate, request.CrowdRate, request.FamilyRate, request.SafetyRate, request.ValueForMoneyRate };
        if (rates.Any(x => x is < 1 or > 5) || request.VisitDate.Date > DateTime.UtcNow.Date)
            return ApiResponse<PlaceReviewDto>.Fail("All ratings must be from 1 to 5 and visit date cannot be in the future.");

        var rating = await db.PlaceRatings.Include(x => x.User).FirstOrDefaultAsync(x => x.PlaceId == placeId && x.UserId == currentUser.UserId.Value);
        if (rating is null)
        {
            rating = new PlaceRating { PlaceId = placeId, UserId = currentUser.UserId.Value };
            db.PlaceRatings.Add(rating);
        }
        rating.CleanlinessRate = request.CleanlinessRate;
        rating.PriceRate = request.PriceRate;
        rating.CrowdRate = request.CrowdRate;
        rating.FamilyRate = request.FamilyRate;
        rating.SafetyRate = request.SafetyRate;
        rating.ValueForMoneyRate = request.ValueForMoneyRate;
        rating.Comment = request.Comment?.Trim();
        rating.VisitDate = request.VisitDate.Date;
        rating.Status = ModerationStatus.Pending;
        await db.SaveChangesAsync();
        RemovePlacesCache();
        rating.User ??= await db.Users.FindAsync(currentUser.UserId.Value);
        return ApiResponse<PlaceReviewDto>.Ok(ToReviewDto(rating), "Review submitted for moderation.", 201);
    }

    public async Task<ApiResponse<List<PlaceReviewDto>>> GetReviewsAsync(Guid placeId)
    {
        if (!await db.Places.AnyAsync(x => x.Id == placeId && x.IsActive)) return ApiResponse<List<PlaceReviewDto>>.Fail("Place not found.", statusCode: 404);
        var reviews = await db.PlaceRatings.Include(x => x.User).Where(x => x.PlaceId == placeId && x.Status == ModerationStatus.Approved).OrderByDescending(x => x.CreatedAt).ToListAsync();
        return ApiResponse<List<PlaceReviewDto>>.Ok(reviews.Select(ToReviewDto).ToList());
    }

    public async Task<ApiResponse<bool>> ModerateReviewAsync(Guid reviewId, bool approve)
    {
        var review = await db.PlaceRatings.FindAsync(reviewId);
        if (review is null) return ApiResponse<bool>.Fail("Review not found.", statusCode: 404);
        review.Status = approve ? ModerationStatus.Approved : ModerationStatus.Rejected;
        await db.SaveChangesAsync();
        await RecalculatePlaceRatingAsync(review.PlaceId);
        RemovePlacesCache();
        return ApiResponse<bool>.Ok(true, approve ? "Review approved." : "Review rejected.");
    }

    private async Task RecalculatePlaceRatingAsync(Guid placeId)
    {
        var reviews = await db.PlaceRatings.Where(x => x.PlaceId == placeId && x.Status == ModerationStatus.Approved).ToListAsync();
        var place = await db.Places.FindAsync(placeId);
        if (place is null) return;
        place.AverageRating = reviews.Count == 0 ? null : decimal.Round(reviews.Average(ReviewAverage), 2);
        await db.SaveChangesAsync();
    }

    private static decimal ReviewAverage(PlaceRating review) => (review.CleanlinessRate + review.PriceRate + review.CrowdRate + review.FamilyRate + review.SafetyRate + review.ValueForMoneyRate) / 6m;

    private static PlaceReviewDto ToReviewDto(PlaceRating review) => new(review.Id, review.User?.FullName ?? "Masayef user", review.CleanlinessRate, review.PriceRate, review.CrowdRate, review.FamilyRate, review.SafetyRate, review.ValueForMoneyRate, decimal.Round(ReviewAverage(review), 2), review.Comment, review.VisitDate, review.CreatedAt);

    private IQueryable<Place> BuildAvailablePlacesQuery(bool accommodationTypesOnly = false, bool attractionTypesOnly = false)
    {
        var query = db.Places
            .Include(x => x.City)
            .Include(x => x.Area)
            .Where(x => x.IsActive && (x.Status == ModerationStatus.Approved || x.IsVerified));

        if (accommodationTypesOnly)
            query = query.Where(x => db.LookupItems.Any(i => i.LookupType!.Code == "PlaceType"
                && i.IsActive
                && i.IsAccommodationType
                && i.NumericValue == (int)x.Type));

        if (attractionTypesOnly)
            query = query.Where(x => db.LookupItems.Any(i => i.LookupType!.Code == "PlaceType"
                && i.IsActive
                && i.IsAttractionType
                && i.NumericValue == (int)x.Type));

        return query;
    }

    private void RemovePlacesCache()
    {
        if (cache is MemoryCache memoryCache)
            memoryCache.Compact(0.05);
    }
}
