using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Masayef.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Infrastructure.Services;

public partial class TripExperienceService : ITripExperienceService
{
    private readonly IApplicationDbContext db;
    private readonly ICurrentUserService currentUser;
    private readonly IImageStorage imageStorage;

    public TripExperienceService(IApplicationDbContext db, ICurrentUserService currentUser, IImageStorage imageStorage)
    {
        this.db = db;
        this.currentUser = currentUser;
        this.imageStorage = imageStorage;
    }

    public async Task<ApiResponse<TripExperienceDto>> CreateAsync(CreateTripExperienceRequest request)
    {
        if (currentUser.UserId is null)
            return ApiResponse<TripExperienceDto>.Fail("يجب تسجيل الدخول", statusCode: 401);
        if (request.EndDate <= request.StartDate)
            return ApiResponse<TripExperienceDto>.Fail("تاريخ الرجوع يجب أن يكون بعد تاريخ السفر");
        if (request.PeopleCount <= 0)
            return ApiResponse<TripExperienceDto>.Fail("عدد الأفراد غير صحيح");
        if (!await db.Cities.AnyAsync(x => x.Id == request.CityId))
            return ApiResponse<TripExperienceDto>.Fail("المدينة غير موجودة", statusCode: 404);

        var days = Math.Max(1, (request.EndDate.Date - request.StartDate.Date).Days);
        var expensesTotal = request.Expenses.Sum(x => x.Amount);
        var accommodationTotal = request.Accommodation is null ? 0 : request.Accommodation.NightsCount * request.Accommodation.PricePerNight;
        var visitedPlacesTotal = request.VisitedPlaces.Sum(x => x.Cost);
        var total = expensesTotal > 0 ? expensesTotal : accommodationTotal + visitedPlacesTotal;

        var entity = new TripExperience
        {
            UserId = currentUser.UserId.Value,
            CityId = request.CityId,
            AreaId = request.AreaId,
            Title = request.Title,
            StartDate = request.StartDate.Date,
            EndDate = request.EndDate.Date,
            DaysCount = days,
            PeopleCount = request.PeopleCount,
            AdultsCount = request.AdultsCount,
            ChildrenCount = request.ChildrenCount,
            TripType = request.TripType,
            TransportType = request.TransportType,
            SeasonType = ResolveSeason(request.StartDate),
            TotalCost = total,
            CostPerPerson = decimal.Round(total / request.PeopleCount, 2),
            CostPerDay = decimal.Round(total / days, 2),
            CostPerPersonPerDay = decimal.Round(total / request.PeopleCount / days, 2),
            Rating = request.Rating,
            Summary = request.Summary,
            AllowUseInSearch = request.AllowUseInSearch,
            Status = ModerationStatus.Pending
        };

        foreach (var item in request.Expenses)
            entity.Expenses.Add(new TripExpenseItem { Category = item.Category, Amount = item.Amount, Note = item.Note });

        foreach (var item in request.VisitedPlaces)
            entity.VisitedPlaces.Add(new TripVisitedPlace { PlaceId = item.PlaceId, VisitDate = item.VisitDate, Cost = item.Cost, Rating = item.Rating, Comment = item.Comment });

        if (request.TripRating is not null)
        {
            entity.TripRating = new TripRating
            {
                SeaCleanliness = request.TripRating.SeaCleanliness,
                Prices = request.TripRating.Prices,
                CrowdLevel = 0,
                Safety = request.TripRating.Safety,
                Transportation = request.TripRating.Transportation,
                FamilyFriendly = request.TripRating.FamilyFriendly,
                KidsFriendly = request.TripRating.KidsFriendly,
                ValueForMoney = request.TripRating.ValueForMoney,
                Recommend = request.TripRating.Recommend
            };
        }

        if (request.Accommodation is not null)
        {
            entity.Accommodation = new TripAccommodation
            {
                AccommodationType = request.Accommodation.AccommodationType,
                AreaId = request.Accommodation.AreaId,
                NightsCount = request.Accommodation.NightsCount,
                PricePerNight = request.Accommodation.PricePerNight,
                TotalPrice = request.Accommodation.NightsCount * request.Accommodation.PricePerNight,
                RoomsCount = request.Accommodation.RoomsCount,
                BedsCount = request.Accommodation.BedsCount,
                WasClean = request.Accommodation.WasClean,
                CleanlinessRate = request.Accommodation.CleanlinessRate,
                NearBeach = request.Accommodation.NearBeach,
                Comment = request.Accommodation.Comment
            };
        }

        var requestedPhotos = (request.Photos ?? new List<CreateTripExperiencePhotoRequest>()).Take(20).ToList();
        var nextSortOrder = entity.Photos.Count == 0 ? 0 : entity.Photos.Max(x => x.SortOrder) + 1;
        var hasCover = entity.Photos.Any(x => x.IsCover);
        var requestedHasCover = requestedPhotos.Any(x => x.IsCover);
        for (var index = 0; index < requestedPhotos.Count; index++)
        {
            var photo = requestedPhotos[index];
            var shouldBeCover = photo.IsCover || (!requestedHasCover && !hasCover && index == 0);
            entity.Photos.Add(new TripExperiencePhoto
            {
                ImageUrl = photo.ImageUrl,
                Caption = photo.Caption?.Trim(),
                IsCover = shouldBeCover,
                SortOrder = nextSortOrder + index,
                UploadedByUserId = currentUser.UserId
            });
            hasCover = hasCover || shouldBeCover;
        }

        try
        {
            db.TripExperiences.Add(entity);
            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            var msg = ex.InnerException?.Message ?? ex.Message;

            throw new Exception(msg, ex);
        }

        var city = await db.Cities.FindAsync(entity.CityId);
        return ApiResponse<TripExperienceDto>.Ok(ToDto(entity, city!.Name), "تم تسجيل التجربة وستظهر بعد مراجعة الإدارة");
    }

    public async Task<ApiResponse<List<TripExperienceDto>>> GetAsync(Guid? cityId, ModerationStatus? status)
    {
        var query = db.TripExperiences.Include(x => x.City).Where(x => x.Status == ModerationStatus.Approved);
        if (cityId.HasValue) query = query.Where(x => x.CityId == cityId);

        var data = await query
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new TripExperienceDto(x.Id, x.Title, x.City!.Name, x.StartDate, x.EndDate, x.DaysCount, x.PeopleCount, x.TotalCost, x.CostPerPerson, x.CostPerDay, x.SeasonType, x.Status, x.Rating, x.Summary, x.Photos.OrderByDescending(p => p.IsCover).ThenBy(p => p.SortOrder).Select(p => p.ImageUrl).FirstOrDefault() ?? x.Photos.Select(p => p.ImageUrl).FirstOrDefault(), x.AllowUseInSearch, x.UserId, x.User!.FullName, x.User.UserName))
            .ToListAsync();
        return ApiResponse<List<TripExperienceDto>>.Ok(data);
    }

    public async Task<ApiResponse<PagedResult<TripExperienceDto>>> SearchAsync(TripExperienceSearchRequest request)
    {
        var query = db.TripExperiences
            .Include(x => x.City)
            .Where(x => x.Status == ModerationStatus.Approved && x.AllowUseInSearch);

        if (request.CityId.HasValue) query = query.Where(x => x.CityId == request.CityId);
        if (request.MaxBudget.HasValue) query = query.Where(x => x.TotalCost <= request.MaxBudget);
        if (request.DaysCount.HasValue) query = query.Where(x => x.DaysCount == request.DaysCount);
        if (request.PeopleCount.HasValue) query = query.Where(x => x.PeopleCount == request.PeopleCount);
        if (request.MinRating.HasValue) query = query.Where(x => x.Rating >= request.MinRating);
        if (request.TripType.HasValue) query = query.Where(x => x.TripType == request.TripType);
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(x => x.Title.Contains(term) || x.Summary.Contains(term) || x.City!.Name.Contains(term));
        }

        query = request.SortBy?.ToLowerInvariant() switch
        {
            "cost" => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.TotalCost) : query.OrderBy(x => x.TotalCost),
            "rating" => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.Rating) : query.OrderBy(x => x.Rating),
            _ => query.OrderByDescending(x => x.CreatedAt)
        };

        var total = await query.CountAsync();
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new TripExperienceDto(x.Id, x.Title, x.City!.Name, x.StartDate, x.EndDate, x.DaysCount, x.PeopleCount, x.TotalCost, x.CostPerPerson, x.CostPerDay, x.SeasonType, x.Status, x.Rating, x.Summary, x.Photos.OrderByDescending(p => p.IsCover).ThenBy(p => p.SortOrder).Select(p => p.ImageUrl).FirstOrDefault() ?? x.Photos.Select(p => p.ImageUrl).FirstOrDefault(), x.AllowUseInSearch, x.UserId, x.User!.FullName, x.User.UserName))
            .ToListAsync();

        return ApiResponse<PagedResult<TripExperienceDto>>.Ok(new PagedResult<TripExperienceDto>
        {
            Items = items,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = total
        });
    }

    public async Task<ApiResponse<TripExperienceDetailsDto>> GetDetailsAsync(Guid id)
    {
        var entity = await db.TripExperiences
            .Include(x => x.City)
            .Include(x => x.Area)
            .Include(x => x.User)
            .Include(x => x.Accommodation)
            .Include(x => x.Expenses)
            .Include(x => x.VisitedPlaces).ThenInclude(x => x.Place)
            .Include(x => x.TripRating)
            .Include(x => x.Photos)
            .FirstOrDefaultAsync(x => x.Id == id && x.Status == ModerationStatus.Approved && x.AllowUseInSearch);

        if (entity is null)
            return ApiResponse<TripExperienceDetailsDto>.Fail("التجربة غير موجودة", statusCode: 404);

        return ApiResponse<TripExperienceDetailsDto>.Ok(ToDetailsDto(entity));
    }

    public async Task<ApiResponse<List<TripExperienceDto>>> GetPendingAsync()
    {
        var data = await db.TripExperiences
            .Include(x => x.City)
            .Where(x => x.Status == ModerationStatus.Pending || x.Status == ModerationStatus.PendingReview)
            .OrderBy(x => x.CreatedAt)
            .Select(x => new TripExperienceDto(x.Id, x.Title, x.City!.Name, x.StartDate, x.EndDate, x.DaysCount, x.PeopleCount, x.TotalCost, x.CostPerPerson, x.CostPerDay, x.SeasonType, x.Status, x.Rating, x.Summary, x.Photos.Where(p => p.IsCover).Select(p => p.ImageUrl).FirstOrDefault() ?? x.Photos.Select(p => p.ImageUrl).FirstOrDefault(), x.AllowUseInSearch, x.UserId, x.User!.FullName, x.User.UserName))
            .ToListAsync();

        return ApiResponse<List<TripExperienceDto>>.Ok(data);
    }

    public async Task<ApiResponse<bool>> ApproveAsync(Guid id)
    {
        var entity = await db.TripExperiences.FindAsync(id);
        if (entity is null)
            return ApiResponse<bool>.Fail("التجربة غير موجودة", statusCode: 404);

        if (entity.Status is not (ModerationStatus.Pending or ModerationStatus.PendingReview))
            return ApiResponse<bool>.Fail("يمكن نشر التجارب المعلقة أو المرسلة للمراجعة فقط.", statusCode: 409);

        entity.Status = ModerationStatus.Approved;
        entity.ApprovedAt = DateTime.UtcNow;
        entity.ApprovedByUserId = currentUser.UserId;
        entity.ReviewedAt = DateTime.UtcNow;
        entity.ReviewedByUserId = currentUser.UserId;
        entity.RejectionReason = null;
        await db.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "تم قبول التجربة");
    }

    public async Task<ApiResponse<bool>> RejectAsync(Guid id, string reason)
    {
        var entity = await db.TripExperiences.FindAsync(id);
        if (entity is null)
            return ApiResponse<bool>.Fail("التجربة غير موجودة", statusCode: 404);

        if (entity.Status is not (ModerationStatus.Pending or ModerationStatus.PendingReview))
            return ApiResponse<bool>.Fail("يمكن رفض التجارب المعلقة أو المرسلة للمراجعة فقط.", statusCode: 409);
        if (string.IsNullOrWhiteSpace(reason))
            return ApiResponse<bool>.Fail("سبب الرفض مطلوب.");

        entity.Status = ModerationStatus.Rejected;
        entity.ReviewedAt = DateTime.UtcNow;
        entity.ReviewedByUserId = currentUser.UserId;
        entity.RejectionReason = reason.Trim();
        await db.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "تم رفض التجربة");
    }

    public async Task<ApiResponse<List<UploadedImageDto>>> AddPhotosAsync(Guid id, IReadOnlyList<ImageUploadFile> files, int? coverImageIndex, CancellationToken cancellationToken = default)
    {
        if (currentUser.UserId is null) return ApiResponse<List<UploadedImageDto>>.Fail("Authentication is required.", statusCode: 401);
        var experience = await db.TripExperiences.Include(x => x.Photos).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (experience is null) return ApiResponse<List<UploadedImageDto>>.Fail("Experience not found.", statusCode: 404);
        if (experience.UserId != currentUser.UserId.Value) return ApiResponse<List<UploadedImageDto>>.Fail("You can only edit your own experience.", statusCode: 403);
        if (experience.Status is ModerationStatus.Approved or ModerationStatus.Flagged) return ApiResponse<List<UploadedImageDto>>.Fail("لا يمكن تعديل صور التجربة بعد نشرها.", statusCode: 409);
        if (files.Count is < 1 or > 10 || experience.Photos.Count + files.Count > 20) return ApiResponse<List<UploadedImageDto>>.Fail("Upload 1 to 10 images at a time, with a maximum of 20 per experience.");
        if (files.Any(x => x.Length is <= 0 or > 5 * 1024 * 1024)) return ApiResponse<List<UploadedImageDto>>.Fail("Each image must be non-empty and no larger than 5 MB.");
        if (coverImageIndex.HasValue && (coverImageIndex < 0 || coverImageIndex >= files.Count)) return ApiResponse<List<UploadedImageDto>>.Fail("Cover image index is outside the uploaded files range.");

        var savedUrls = new List<string>();
        try
        {
            if (coverImageIndex.HasValue) foreach (var current in experience.Photos) current.IsCover = false;
            var hasCover = experience.Photos.Any(x => x.IsCover);
            for (var index = 0; index < files.Count; index++)
            {
                var file = files[index];
                var url = await imageStorage.SaveAsync(file.Content, file.FileName, file.ContentType, cancellationToken);
                savedUrls.Add(url);
                experience.Photos.Add(new TripExperiencePhoto
                {
                    ImageUrl = url,
                    IsCover = coverImageIndex == index || (!hasCover && index == 0)
                });
                hasCover = true;
            }
            await db.SaveChangesAsync(cancellationToken);
            var result = experience.Photos.Where(x => savedUrls.Contains(x.ImageUrl))
                .Select((x, index) => new UploadedImageDto(x.Id, x.ImageUrl, x.IsCover, index)).ToList();
            return ApiResponse<List<UploadedImageDto>>.Ok(result, "Photos uploaded successfully.", 201);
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

    public async Task<ApiResponse<bool>> DeletePhotoAsync(Guid experienceId, Guid photoId, CancellationToken cancellationToken = default)
    {
        if (currentUser.UserId is null) return ApiResponse<bool>.Fail("Authentication is required.", statusCode: 401);
        var experience = await db.TripExperiences.Include(x => x.Photos).FirstOrDefaultAsync(x => x.Id == experienceId, cancellationToken);
        if (experience is null) return ApiResponse<bool>.Fail("Experience not found.", statusCode: 404);
        if (experience.UserId != currentUser.UserId.Value) return ApiResponse<bool>.Fail("You can only edit your own experience.", statusCode: 403);
        if (experience.Status is ModerationStatus.Approved or ModerationStatus.Flagged) return ApiResponse<bool>.Fail("لا يمكن تعديل صور التجربة بعد نشرها.", statusCode: 409);
        var photo = experience.Photos.FirstOrDefault(x => x.Id == photoId);
        if (photo is null) return ApiResponse<bool>.Fail("Photo not found.", statusCode: 404);
        var wasCover = photo.IsCover;
        db.TripExperiencePhotos.Remove(photo);
        await db.SaveChangesAsync(cancellationToken);
        await imageStorage.DeleteAsync(photo.ImageUrl, cancellationToken);
        if (wasCover && experience.Photos.Any(x => x.Id != photoId))
        {
            var fallback = experience.Photos.Where(x => x.Id != photoId).OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt).FirstOrDefault();
            if (fallback is not null)
            {
                fallback.IsCover = true;
                await db.SaveChangesAsync(cancellationToken);
            }
        }
        return ApiResponse<bool>.Ok(true, "Photo deleted successfully.");
    }

    public async Task<ApiResponse<List<TripExperiencePhotoDto>>> GetPhotosAsync(Guid experienceId, CancellationToken cancellationToken = default)
    {
        var experience = await db.TripExperiences
            .Include(x => x.Photos)
            .FirstOrDefaultAsync(x => x.Id == experienceId, cancellationToken);

        if (experience is null)
            return ApiResponse<List<TripExperiencePhotoDto>>.Fail("Experience not found.", statusCode: 404);

        var photos = experience.Photos
            .OrderByDescending(x => x.IsCover)
            .ThenBy(x => x.SortOrder)
            .ThenBy(x => x.CreatedAt)
            .Select(x => new TripExperiencePhotoDto(x.Id, x.ImageUrl, x.Caption, x.IsCover, x.SortOrder))
            .ToList();

        return ApiResponse<List<TripExperiencePhotoDto>>.Ok(photos);
    }

    public async Task<ApiResponse<bool>> UpdatePhotoAsync(Guid experienceId, Guid photoId, UpdateTripExperiencePhotoRequest request, CancellationToken cancellationToken = default)
    {
        var experience = await db.TripExperiences
            .Include(x => x.Photos)
            .FirstOrDefaultAsync(x => x.Id == experienceId, cancellationToken);

        if (experience is null)
            return ApiResponse<bool>.Fail("Experience not found.", statusCode: 404);

        var photo = experience.Photos.FirstOrDefault(x => x.Id == photoId);
        if (photo is null)
            return ApiResponse<bool>.Fail("Photo not found.", statusCode: 404);

        if (request.Caption is not null)
            photo.Caption = request.Caption.Trim();
        if (request.SortOrder.HasValue)
            photo.SortOrder = Math.Max(0, request.SortOrder.Value);
        if (request.IsCover.HasValue)
        {
            if (request.IsCover.Value)
                foreach (var current in experience.Photos) current.IsCover = false;

            photo.IsCover = request.IsCover.Value;
        }

        if (!experience.Photos.Any(x => x.IsCover))
        {
            var fallback = experience.Photos.OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt).FirstOrDefault();
            if (fallback is not null)
                fallback.IsCover = true;
        }

        await db.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Ok(true, "Photo updated successfully.");
    }

    public async Task<ApiResponse<bool>> ReorderPhotosAsync(Guid experienceId, IReadOnlyList<Guid> photoIds, CancellationToken cancellationToken = default)
    {
        var experience = await db.TripExperiences
            .Include(x => x.Photos)
            .FirstOrDefaultAsync(x => x.Id == experienceId, cancellationToken);

        if (experience is null)
            return ApiResponse<bool>.Fail("Experience not found.", statusCode: 404);
        if (photoIds is null || photoIds.Count == 0)
            return ApiResponse<bool>.Fail("Photo order is required.");

        var orderedIds = photoIds.Distinct().ToList();
        var photosById = experience.Photos.ToDictionary(x => x.Id);
        if (orderedIds.Any(id => !photosById.ContainsKey(id)))
            return ApiResponse<bool>.Fail("One or more photos are invalid.");

        var remaining = experience.Photos.Where(x => !orderedIds.Contains(x.Id)).OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt).ToList();
        var sequence = orderedIds.Concat(remaining.Select(x => x.Id)).ToList();
        for (var index = 0; index < sequence.Count; index++)
            photosById[sequence[index]].SortOrder = index;

        if (!experience.Photos.Any(x => x.IsCover))
            experience.Photos.OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt).First().IsCover = true;

        await db.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Ok(true, "Photo order updated successfully.");
    }

    private static SeasonType ResolveSeason(DateTime date)
    {
        if (date.Month is 7 or 8) return SeasonType.High;
        if (date.Month is 6 or 9) return SeasonType.Mid;
        return SeasonType.Low;
    }

    private static TripExperienceDto ToDto(TripExperience entity, string cityName)
    {
        return new(entity.Id, entity.Title, cityName, entity.StartDate, entity.EndDate, entity.DaysCount, entity.PeopleCount, entity.TotalCost, entity.CostPerPerson, entity.CostPerDay, entity.SeasonType, entity.Status, entity.Rating, entity.Summary, entity.Photos.Where(x => x.IsCover).Select(x => x.ImageUrl).FirstOrDefault() ?? entity.Photos.Select(x => x.ImageUrl).FirstOrDefault(), entity.AllowUseInSearch, entity.UserId, entity.User?.FullName, entity.User?.UserName);
    }

    private static TripExperienceDetailsDto ToDetailsDto(TripExperience entity)
    {
        return new(
            entity.Id,
            entity.Title,
            entity.City!.Name,
            entity.Area?.Name,
            entity.StartDate,
            entity.EndDate,
            entity.DaysCount,
            entity.PeopleCount,
            entity.AdultsCount,
            entity.ChildrenCount,
            entity.TripType,
            entity.TransportType,
            entity.TotalCost,
            entity.Rating,
            entity.Summary,
            entity.Accommodation is null ? null : new TripAccommodationDto(entity.Accommodation.AccommodationType, entity.Accommodation.AreaId, entity.Accommodation.NightsCount, entity.Accommodation.PricePerNight, entity.Accommodation.TotalPrice, entity.Accommodation.NearBeach, entity.Accommodation.CleanlinessRate, entity.Accommodation.Comment),
            entity.Expenses.Select(x => new TripExpenseItemDto(x.Category, x.Amount, x.Note)).ToList(),
            entity.VisitedPlaces.Select(x => new TripVisitedPlaceDto(x.PlaceId, x.Place?.Name, x.Cost, x.Rating, x.Comment)).ToList(),
            entity.TripRating is null ? null : new TripRatingDto(entity.TripRating.SeaCleanliness, entity.TripRating.Prices, entity.TripRating.Safety, entity.TripRating.Transportation, entity.TripRating.FamilyFriendly, entity.TripRating.KidsFriendly, entity.TripRating.ValueForMoney, entity.TripRating.Recommend),
            entity.Photos.OrderByDescending(x => x.IsCover).ThenBy(x => x.SortOrder).ThenBy(x => x.CreatedAt)
                .Select(x => new TripExperiencePhotoDto(x.Id, x.ImageUrl, x.Caption, x.IsCover, x.SortOrder)).ToList(),
            entity.UserId,
            entity.User?.FullName,
            entity.User?.UserName);
    }
}
