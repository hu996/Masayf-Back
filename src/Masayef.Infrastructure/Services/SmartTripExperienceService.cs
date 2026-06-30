using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Domain.Entities;
using Masayef.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Infrastructure.Services;

public partial class TripExperienceService
{
    public async Task<ApiResponse<SmartExperienceDto>> CreateDraftAsync(SaveExperienceDraftRequest request, CancellationToken cancellationToken = default)
    {
        if (currentUser.UserId is null)
            return ApiResponse<SmartExperienceDto>.Fail("يجب تسجيل الدخول أولاً.", statusCode: 401);

        var errors = ValidateDraft(request);
        var city = await db.Cities.FirstOrDefaultAsync(x => x.Id == request.DestinationId && x.IsActive, cancellationToken);
        if (city is null) errors.Add("المدينة المختارة غير موجودة أو غير متاحة.");
        if (errors.Count > 0)
            return ApiResponse<SmartExperienceDto>.Fail("راجع بيانات التجربة.", errors);

        var entity = new TripExperience
        {
            UserId = currentUser.UserId.Value,
            CityId = request.DestinationId,
            Status = ModerationStatus.Draft
        };
        ApplyRequest(entity, request, city!.Name);
        db.TripExperiences.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return ApiResponse<SmartExperienceDto>.Ok(ToSmartDto(entity, city.Name), "تم حفظ التجربة كمسودة بنجاح.", 201);
    }

    public async Task<ApiResponse<SmartExperienceDto>> UpdateDraftAsync(Guid id, SaveExperienceDraftRequest request, CancellationToken cancellationToken = default)
    {
        if (currentUser.UserId is null)
            return ApiResponse<SmartExperienceDto>.Fail("يجب تسجيل الدخول أولاً.", statusCode: 401);

        var entity = await LoadSmartExperienceAsync(id, cancellationToken);
        if (entity is null)
            return ApiResponse<SmartExperienceDto>.Fail("التجربة غير موجودة.", statusCode: 404);
        if (entity.UserId != currentUser.UserId.Value)
            return ApiResponse<SmartExperienceDto>.Fail("لا يمكنك تعديل تجربة تخص مستخدماً آخر.", statusCode: 403);
        if (entity.Status is not (ModerationStatus.Draft or ModerationStatus.Rejected))
            return ApiResponse<SmartExperienceDto>.Fail("لا يمكن تعديل التجربة أثناء المراجعة أو بعد النشر.", statusCode: 409);

        var errors = ValidateDraft(request);
        var city = await db.Cities.FirstOrDefaultAsync(x => x.Id == request.DestinationId && x.IsActive, cancellationToken);
        if (city is null) errors.Add("المدينة المختارة غير موجودة أو غير متاحة.");
        if (errors.Count > 0)
            return ApiResponse<SmartExperienceDto>.Fail("راجع بيانات التجربة.", errors);

        RemoveSmartDetails(entity);
        entity.CityId = request.DestinationId;
        entity.AreaId = request.AreaId;
        entity.Status = ModerationStatus.Draft;
        entity.RejectionReason = null;
        ApplyRequest(entity, request, city!.Name);
        await db.SaveChangesAsync(cancellationToken);

        return ApiResponse<SmartExperienceDto>.Ok(ToSmartDto(entity, city.Name), "تم تحديث المسودة بنجاح.");
    }

    public async Task<ApiResponse<SmartExperienceDto>> SubmitForReviewAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (currentUser.UserId is null)
            return ApiResponse<SmartExperienceDto>.Fail("يجب تسجيل الدخول أولاً.", statusCode: 401);

        var entity = await LoadSmartExperienceAsync(id, cancellationToken);
        if (entity is null)
            return ApiResponse<SmartExperienceDto>.Fail("التجربة غير موجودة.", statusCode: 404);
        if (entity.UserId != currentUser.UserId.Value)
            return ApiResponse<SmartExperienceDto>.Fail("لا يمكنك إرسال تجربة تخص مستخدماً آخر.", statusCode: 403);
        if (entity.Status is not (ModerationStatus.Draft or ModerationStatus.Rejected))
            return ApiResponse<SmartExperienceDto>.Fail("تم إرسال هذه التجربة للمراجعة من قبل.", statusCode: 409);

        var errors = ValidateForSubmission(entity);
        if (errors.Count > 0)
            return ApiResponse<SmartExperienceDto>.Fail("التجربة غير مكتملة ولا يمكن إرسالها للمراجعة.", errors);

        Recalculate(entity);
        entity.Status = ModerationStatus.PendingReview;
        entity.RejectionReason = null;
        await db.SaveChangesAsync(cancellationToken);

        return ApiResponse<SmartExperienceDto>.Ok(ToSmartDto(entity, entity.City!.Name), "تم إرسال التجربة للمراجعة بنجاح.");
    }

    public async Task<ApiResponse<SmartExperienceDto>> GetMyExperienceAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (currentUser.UserId is null)
            return ApiResponse<SmartExperienceDto>.Fail("يجب تسجيل الدخول أولاً.", statusCode: 401);
        var entity = await LoadSmartExperienceAsync(id, cancellationToken);
        if (entity is null)
            return ApiResponse<SmartExperienceDto>.Fail("التجربة غير موجودة.", statusCode: 404);
        if (entity.UserId != currentUser.UserId.Value)
            return ApiResponse<SmartExperienceDto>.Fail("لا يمكنك عرض تجربة خاصة بمستخدم آخر.", statusCode: 403);
        return ApiResponse<SmartExperienceDto>.Ok(ToSmartDto(entity, entity.City!.Name));
    }

    public async Task<ApiResponse<List<SmartExperienceDto>>> GetMyExperiencesAsync(CancellationToken cancellationToken = default)
    {
        if (currentUser.UserId is null)
            return ApiResponse<List<SmartExperienceDto>>.Fail("يجب تسجيل الدخول أولاً.", statusCode: 401);
        var entities = await SmartExperienceQuery()
            .Where(x => x.UserId == currentUser.UserId.Value)
            .OrderByDescending(x => x.UpdatedAt ?? x.CreatedAt)
            .ToListAsync(cancellationToken);
        return ApiResponse<List<SmartExperienceDto>>.Ok(entities.Select(x => ToSmartDto(x, x.City!.Name)).ToList());
    }

    public async Task<ApiResponse<bool>> DeleteDraftAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (currentUser.UserId is null)
            return ApiResponse<bool>.Fail("يجب تسجيل الدخول أولاً.", statusCode: 401);
        var entity = await db.TripExperiences.Include(x => x.Photos).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
            return ApiResponse<bool>.Fail("التجربة غير موجودة.", statusCode: 404);
        if (entity.UserId != currentUser.UserId.Value)
            return ApiResponse<bool>.Fail("لا يمكنك حذف تجربة تخص مستخدماً آخر.", statusCode: 403);
        if (entity.Status != ModerationStatus.Draft)
            return ApiResponse<bool>.Fail("يمكن حذف المسودات فقط.", statusCode: 409);

        var photoUrls = entity.Photos.Select(x => x.ImageUrl).ToList();
        db.TripExperiences.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        foreach (var photoUrl in photoUrls) await imageStorage.DeleteAsync(photoUrl, cancellationToken);
        return ApiResponse<bool>.Ok(true, "تم حذف المسودة بنجاح.");
    }

    public async Task<ApiResponse<SmartExperienceDto>> GetPublishedExperienceAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await SmartExperienceQuery().FirstOrDefaultAsync(x => x.Id == id && x.Status == ModerationStatus.Published, cancellationToken);
        return entity is null
            ? ApiResponse<SmartExperienceDto>.Fail("التجربة غير موجودة أو لم تنشر بعد.", statusCode: 404)
            : ApiResponse<SmartExperienceDto>.Ok(ToSmartDto(entity, entity.City!.Name));
    }

    public async Task<ApiResponse<SmartExperienceDto>> GetForReviewAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await SmartExperienceQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity is null
            ? ApiResponse<SmartExperienceDto>.Fail("التجربة غير موجودة.", statusCode: 404)
            : ApiResponse<SmartExperienceDto>.Ok(ToSmartDto(entity, entity.City!.Name));
    }

    private IQueryable<TripExperience> SmartExperienceQuery() => db.TripExperiences
        .Include(x => x.City)
        .Include(x => x.Transportation)
        .Include(x => x.Accommodation)
        .Include(x => x.Food)
        .Include(x => x.Activities)
        .Include(x => x.OtherCosts)
        .Include(x => x.TripRating)
        .Include(x => x.Photos);

    private Task<TripExperience?> LoadSmartExperienceAsync(Guid id, CancellationToken cancellationToken) =>
        SmartExperienceQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    private void RemoveSmartDetails(TripExperience entity)
    {
        if (entity.Transportation is not null) db.ExperienceTransportations.Remove(entity.Transportation);
        if (entity.Accommodation is not null) db.TripAccommodations.Remove(entity.Accommodation);
        if (entity.Food is not null) db.ExperienceFoods.Remove(entity.Food);
        if (entity.TripRating is not null) db.TripRatings.Remove(entity.TripRating);
        db.ExperienceActivities.RemoveRange(entity.Activities);
        db.ExperienceOtherCosts.RemoveRange(entity.OtherCosts);
        entity.Transportation = null;
        entity.Accommodation = null;
        entity.Food = null;
        entity.TripRating = null;
        entity.Activities = new List<ExperienceActivity>();
        entity.OtherCosts = new List<ExperienceOtherCost>();
    }

    private static List<string> ValidateDraft(SaveExperienceDraftRequest request)
    {
        var errors = new List<string>();
        if (request.DestinationId == Guid.Empty) errors.Add("المدينة مطلوبة.");
        if (request.DaysCount < 0 || request.NightsCount < 0 || request.PeopleCount < 0) errors.Add("الأيام والليالي وعدد الأشخاص لا يمكن أن تكون سالبة.");
        if (request.NightsCount > request.DaysCount && request.DaysCount > 0) errors.Add("عدد الليالي لا يمكن أن يزيد عن عدد الأيام.");
        if (AllAmounts(request).Any(x => x < 0)) errors.Add("لا يمكن أن تكون التكلفة أقل من صفر.");
        if (request.Activities.Any(x => x.PeopleCount < 0 || x.TimesCount < 0)) errors.Add("أعداد الأشخاص والمرات في الأنشطة لا يمكن أن تكون سالبة.");
        if (Ratings(request).Any(x => x is < 1 or > 5)) errors.Add("كل تقييم يجب أن يكون من 1 إلى 5.");
        return errors;
    }

    private static List<string> ValidateForSubmission(TripExperience entity)
    {
        var errors = new List<string>();
        if (entity.CityId == Guid.Empty) errors.Add("المدينة مطلوبة.");
        if (entity.PeopleCount <= 0) errors.Add("عدد الأشخاص يجب أن يكون أكبر من صفر.");
        if (entity.DaysCount <= 0) errors.Add("عدد الأيام يجب أن يكون أكبر من صفر.");
        if (entity.NightsCount > entity.DaysCount) errors.Add("عدد الليالي لا يمكن أن يزيد عن عدد الأيام.");
        if (entity.UserReportedTotalCost <= 0) errors.Add("إجمالي الميزانية التقريبية التي دفعتها مطلوب.");
        if (entity.Transportation is null) errors.Add("اختر وسيلة المواصلات.");
        else if (IsPaidTransportation(entity.Transportation.TransportationType))
        {
            if (string.IsNullOrWhiteSpace(entity.Transportation.FromLocation) || string.IsNullOrWhiteSpace(entity.Transportation.ToLocation)) errors.Add("حدد نقطة بداية ونهاية المواصلات المدفوعة.");
            if (entity.Transportation.TotalCost <= 0 && entity.Transportation.CostRange is null) errors.Add("يجب إدخال تكلفة المواصلات أو اختيار نطاق تقريبي.");
        }
        if (entity.Accommodation is null) errors.Add("اختر نوع السكن.");
        else if (IsPaidAccommodation(ParseAccommodationType(entity.Accommodation.AccommodationType)))
        {
            if (string.IsNullOrWhiteSpace(entity.Accommodation.PlaceName)) errors.Add("اسم مكان السكن أو المنطقة مطلوب.");
            if (entity.Accommodation.TotalPrice <= 0 && entity.Accommodation.CostRange is null) errors.Add("يجب إدخال تكلفة السكن أو اختيار نطاق تقريبي.");
        }
        if (entity.Food is null) errors.Add("اختر طريقة الأكل أثناء الرحلة.");
        else if (RequiresFoodCost(entity.Food.FoodType) && entity.Food.TotalCost <= 0 && entity.Food.CostRange is null) errors.Add("يجب إدخال تكلفة الأكل أو اختيار نطاق تقريبي.");
        if (entity.HasPaidActivities && entity.Activities.Count == 0) errors.Add("يجب إضافة نشاط واحد على الأقل أو اختيار لا توجد أنشطة مدفوعة.");
        return errors;
    }

    private static IEnumerable<decimal> AllAmounts(SaveExperienceDraftRequest request)
    {
        if (request.UserReportedTotalCost.HasValue) yield return request.UserReportedTotalCost.Value;
        if (request.Transportation is not null)
            foreach (var value in new decimal?[] { request.Transportation.PricePerPerson, request.Transportation.FuelCost, request.Transportation.TollCost, request.Transportation.ParkingCost, request.Transportation.RoadExtraCost, request.Transportation.ContributionCost, request.Transportation.TotalCost }.Where(x => x.HasValue)) yield return value!.Value;
        if (request.Accommodation is not null)
            foreach (var value in new decimal?[] { request.Accommodation.PricePerNight, request.Accommodation.CleaningFees, request.Accommodation.UtilitiesCost, request.Accommodation.ServiceCost, request.Accommodation.ContributionCost, request.Accommodation.TotalCost }.Where(x => x.HasValue)) yield return value!.Value;
        if (request.Food is not null)
            foreach (var value in new decimal?[] { request.Food.AverageCostPerDay, request.Food.ExtraFoodCost, request.Food.TotalCost }.Where(x => x.HasValue)) yield return value!.Value;
        foreach (var activity in request.Activities) yield return activity.PricePerPerson;
        foreach (var otherCost in request.OtherCosts) yield return otherCost.Amount;
    }

    private static IEnumerable<int> Ratings(SaveExperienceDraftRequest request) => new int?[]
    {
        request.OverallRating, request.CleanlinessRating, request.PriceRating, request.CrowdRating,
        request.FamilyFriendlyRating, request.YouthFriendlyRating
    }.Where(x => x.HasValue).Select(x => x!.Value);

    private static bool IsPaidTransportation(ExperienceTransportationType type) => type is
        ExperienceTransportationType.PublicTransportation or ExperienceTransportationType.Bus or
        ExperienceTransportationType.Train or ExperienceTransportationType.Flight or ExperienceTransportationType.TourismCompany;

    private static bool IsPaidAccommodation(ExperienceAccommodationType type) => type is
        ExperienceAccommodationType.RentalApartment or ExperienceAccommodationType.RentalChalet or
        ExperienceAccommodationType.Hotel or ExperienceAccommodationType.Hostel or ExperienceAccommodationType.Camp;

    private static bool RequiresFoodCost(ExperienceFoodType type) => type is
        ExperienceFoodType.HomeCooking or ExperienceFoodType.RestaurantsOnly or ExperienceFoodType.Mixed;

    private static ExperienceAccommodationType ParseAccommodationType(string value) =>
        Enum.TryParse<ExperienceAccommodationType>(value, out var result) ? result : ExperienceAccommodationType.RentalApartment;

    private static decimal RangeEstimate(CostRange? range) => range switch
    {
        CostRange.Under500 => 250,
        CostRange.From500To1000 => 750,
        CostRange.From1000To2000 => 1500,
        CostRange.From2000To5000 => 3500,
        CostRange.Over5000 => 5000,
        _ => 0
    };

    private static void ApplyRequest(TripExperience entity, SaveExperienceDraftRequest request, string cityName)
    {
        var tripDate = request.TripDate?.Date ??
            (request.Month is >= 1 and <= 12 && request.Year is >= 2000 and <= 2100 ? new DateTime(request.Year.Value, request.Month.Value, 1) : DateTime.UtcNow.Date);
        entity.AreaId = request.AreaId;
        entity.Title = string.IsNullOrWhiteSpace(request.Title) ? $"تجربة في {cityName}" : request.Title.Trim();
        entity.StartDate = tripDate;
        entity.EndDate = tripDate.AddDays(Math.Max(request.DaysCount, 1));
        entity.TripMonth = request.Month ?? tripDate.Month;
        entity.TripYear = request.Year ?? tripDate.Year;
        entity.DaysCount = request.DaysCount;
        entity.NightsCount = request.NightsCount;
        entity.PeopleCount = request.PeopleCount;
        entity.AdultsCount = request.PeopleCount;
        entity.ChildrenCount = 0;
        entity.TripType = request.TripType;
        entity.SeasonType = ResolveSeason(tripDate);
        entity.UserReportedTotalCost = request.UserReportedTotalCost ?? 0;
        entity.CostAccuracyType = request.CostAccuracyType;
        entity.Summary = request.Description?.Trim() ?? string.Empty;
        entity.BestThing = request.BestThing?.Trim();
        entity.WorstThing = request.WorstThing?.Trim();
        entity.RecommendToOthers = request.RecommendToOthers;
        entity.AllowUseInSearch = request.AllowUseInSearch;
        entity.Rating = request.OverallRating ?? 0;
        entity.HasPaidActivities = request.HasPaidActivities;

        if (request.Transportation is not null)
        {
            var item = request.Transportation;
            entity.TransportType = item.TransportationType switch
            {
                ExperienceTransportationType.Bus or ExperienceTransportationType.TourismCompany => TransportType.Bus,
                ExperienceTransportationType.Train => TransportType.Train,
                ExperienceTransportationType.Flight => TransportType.Plane,
                ExperienceTransportationType.PrivateCar or ExperienceTransportationType.FriendCar => TransportType.Car,
                _ => TransportType.PrivateTransportation
            };
            entity.Transportation = new ExperienceTransportation
            {
                TransportationType = item.TransportationType, FromLocation = item.FromLocation?.Trim(), ToLocation = item.ToLocation?.Trim(),
                PricePerPerson = item.PricePerPerson, PeopleCount = item.PeopleCount, IsRoundTrip = item.IsRoundTrip,
                FuelCost = item.FuelCost, TollCost = item.TollCost, ParkingCost = item.ParkingCost, RoadExtraCost = item.RoadExtraCost,
                ContributionCost = item.ContributionCost, CostRange = item.CostRange, IsApproximate = item.IsApproximate,
                TotalCost = item.TotalCost ?? (item.PricePerPerson * item.PeopleCount) ??
                    Sum(item.FuelCost, item.TollCost, item.ParkingCost, item.RoadExtraCost, item.ContributionCost)
            };
            if (entity.Transportation.TotalCost == 0) entity.Transportation.TotalCost = RangeEstimate(item.CostRange);
        }

        if (request.Accommodation is not null)
        {
            var item = request.Accommodation;
            var isDayTrip = item.AccommodationType == ExperienceAccommodationType.DayTrip;
            var baseCost = (item.PricePerNight ?? 0) * (item.NightsCount ?? request.NightsCount);
            entity.Accommodation = new TripAccommodation
            {
                AccommodationType = item.AccommodationType.ToString(), PlaceName = item.PlaceName?.Trim(), AreaName = item.AreaName?.Trim(),
                PricePerNight = item.PricePerNight ?? 0, NightsCount = isDayTrip ? 0 : item.NightsCount ?? request.NightsCount,
                RoomsCount = item.RoomsCount ?? 0, PeopleCount = item.PeopleCount ?? request.PeopleCount, IncludesBreakfast = item.IncludesBreakfast,
                CleaningFees = item.CleaningFees, UtilitiesCost = item.UtilitiesCost, ServiceCost = item.ServiceCost,
                ContributionCost = item.ContributionCost, CostRange = item.CostRange, IsApproximate = item.IsApproximate,
                TotalPrice = isDayTrip ? 0 : item.TotalCost ?? baseCost + Sum(item.CleaningFees, item.UtilitiesCost, item.ServiceCost, item.ContributionCost)
            };
            if (!isDayTrip && entity.Accommodation.TotalPrice == 0) entity.Accommodation.TotalPrice = RangeEstimate(item.CostRange);
        }

        if (request.Food is not null)
        {
            var item = request.Food;
            var included = item.FoodType is ExperienceFoodType.HotelIncluded or ExperienceFoodType.TourismCompanyIncluded or ExperienceFoodType.NoFoodCost;
            var calculated = included ? item.ExtraFoodCost ?? 0 : (item.AverageCostPerDay ?? 0) * (item.DaysCount ?? request.DaysCount) * Math.Max(item.PeopleCount ?? request.PeopleCount, 1) + (item.ExtraFoodCost ?? 0);
            entity.Food = new ExperienceFood
            {
                FoodType = item.FoodType, AverageCostPerDay = item.AverageCostPerDay, DaysCount = item.DaysCount ?? request.DaysCount,
                PeopleCount = item.PeopleCount ?? request.PeopleCount, ExtraFoodCost = item.ExtraFoodCost,
                TotalCost = item.TotalCost ?? calculated, CostRange = item.CostRange, IsApproximate = item.IsApproximate
            };
            if (entity.Food.TotalCost == 0 && !included) entity.Food.TotalCost = RangeEstimate(item.CostRange);
        }

        foreach (var item in request.Activities)
            entity.Activities.Add(new ExperienceActivity { ActivityName = item.ActivityName.Trim(), ActivityType = item.ActivityType, PricePerPerson = item.PricePerPerson, PeopleCount = item.PeopleCount, TimesCount = item.TimesCount, TotalCost = item.PricePerPerson * item.PeopleCount * item.TimesCount, IsApproximate = item.IsApproximate, Notes = item.Notes?.Trim() });
        foreach (var item in request.OtherCosts)
            entity.OtherCosts.Add(new ExperienceOtherCost { CostName = item.CostName.Trim(), CostType = item.CostType, Amount = item.Amount, IsApproximate = item.IsApproximate, Notes = item.Notes?.Trim() });

        if (request.RecommendToOthers.HasValue || Ratings(request).Any())
            entity.TripRating = new TripRating
            {
                SeaCleanliness = request.CleanlinessRating ?? 0, Prices = request.PriceRating ?? 0, CrowdLevel = request.CrowdRating ?? 0,
                FamilyFriendly = request.FamilyFriendlyRating ?? 0, YouthFriendly = request.YouthFriendlyRating ?? 0,
                Recommend = request.RecommendToOthers ?? false
            };
        Recalculate(entity);
    }

    private static decimal Sum(params decimal?[] values) => values.Sum(x => x ?? 0);

    private static void Recalculate(TripExperience entity)
    {
        entity.TotalTransportationCost = entity.Transportation?.TotalCost ?? 0;
        entity.TotalAccommodationCost = entity.Accommodation?.TotalPrice ?? 0;
        entity.TotalFoodCost = entity.Food?.TotalCost ?? 0;
        entity.TotalActivitiesCost = entity.Activities.Sum(x => x.TotalCost);
        entity.TotalOtherCost = entity.OtherCosts.Sum(x => x.Amount);
        entity.TotalCost = entity.TotalTransportationCost + entity.TotalAccommodationCost + entity.TotalFoodCost + entity.TotalActivitiesCost + entity.TotalOtherCost;
        entity.CostDifference = entity.TotalCost - entity.UserReportedTotalCost;
        entity.CostPerPerson = entity.PeopleCount > 0 ? decimal.Round(entity.TotalCost / entity.PeopleCount, 2) : 0;
        entity.CostPerDay = entity.DaysCount > 0 ? decimal.Round(entity.TotalCost / entity.DaysCount, 2) : 0;
        entity.CostPerPersonPerDay = entity.PeopleCount > 0 && entity.DaysCount > 0 ? decimal.Round(entity.TotalCost / entity.PeopleCount / entity.DaysCount, 2) : 0;
    }

    private static SmartExperienceDto ToSmartDto(TripExperience entity, string cityName)
    {
        var largeDifference = entity.UserReportedTotalCost > 0 && Math.Abs(entity.CostDifference) / entity.UserReportedTotalCost >= 0.2m;
        var costs = new ExperienceCostSummaryDto(entity.TotalTransportationCost, entity.TotalAccommodationCost, entity.TotalFoodCost, entity.TotalActivitiesCost, entity.TotalOtherCost, entity.TotalCost, entity.UserReportedTotalCost, entity.CostDifference, entity.CostPerPerson, entity.CostPerDay, entity.CostPerPersonPerDay, largeDifference);
        return new SmartExperienceDto(
            entity.Id, entity.CityId, cityName, entity.Title, entity.StartDate, entity.TripMonth, entity.TripYear, entity.DaysCount, entity.NightsCount,
            entity.PeopleCount, entity.TripType, entity.Status, entity.CostAccuracyType, entity.Summary, entity.BestThing, entity.WorstThing,
            entity.RecommendToOthers, entity.AllowUseInSearch, new ExperienceRatingsDto(entity.Rating, entity.TripRating?.SeaCleanliness ?? 0, entity.TripRating?.Prices ?? 0, entity.TripRating?.CrowdLevel ?? 0, entity.TripRating?.FamilyFriendly ?? 0, entity.TripRating?.YouthFriendly ?? 0), costs,
            entity.Transportation is null ? null : new ExperienceTransportationRequest { TransportationType = entity.Transportation.TransportationType, FromLocation = entity.Transportation.FromLocation, ToLocation = entity.Transportation.ToLocation, PricePerPerson = entity.Transportation.PricePerPerson, PeopleCount = entity.Transportation.PeopleCount, IsRoundTrip = entity.Transportation.IsRoundTrip, FuelCost = entity.Transportation.FuelCost, TollCost = entity.Transportation.TollCost, ParkingCost = entity.Transportation.ParkingCost, RoadExtraCost = entity.Transportation.RoadExtraCost, ContributionCost = entity.Transportation.ContributionCost, TotalCost = entity.Transportation.TotalCost, CostRange = entity.Transportation.CostRange, IsApproximate = entity.Transportation.IsApproximate },
            entity.Accommodation is null ? null : new ExperienceAccommodationRequest { AccommodationType = ParseAccommodationType(entity.Accommodation.AccommodationType), PlaceName = entity.Accommodation.PlaceName, AreaName = entity.Accommodation.AreaName, PricePerNight = entity.Accommodation.PricePerNight, NightsCount = entity.Accommodation.NightsCount, RoomsCount = entity.Accommodation.RoomsCount, PeopleCount = entity.Accommodation.PeopleCount, IncludesBreakfast = entity.Accommodation.IncludesBreakfast, CleaningFees = entity.Accommodation.CleaningFees, UtilitiesCost = entity.Accommodation.UtilitiesCost, ServiceCost = entity.Accommodation.ServiceCost, ContributionCost = entity.Accommodation.ContributionCost, TotalCost = entity.Accommodation.TotalPrice, CostRange = entity.Accommodation.CostRange, IsApproximate = entity.Accommodation.IsApproximate },
            entity.Food is null ? null : new ExperienceFoodRequest { FoodType = entity.Food.FoodType, AverageCostPerDay = entity.Food.AverageCostPerDay, DaysCount = entity.Food.DaysCount, PeopleCount = entity.Food.PeopleCount, ExtraFoodCost = entity.Food.ExtraFoodCost, TotalCost = entity.Food.TotalCost, CostRange = entity.Food.CostRange, IsApproximate = entity.Food.IsApproximate },
            entity.Activities.Select(x => new ExperienceActivityRequest { ActivityName = x.ActivityName, ActivityType = x.ActivityType, PricePerPerson = x.PricePerPerson, PeopleCount = x.PeopleCount, TimesCount = x.TimesCount, IsApproximate = x.IsApproximate, Notes = x.Notes }).ToList(),
            entity.OtherCosts.Select(x => new ExperienceOtherCostRequest { CostName = x.CostName, CostType = x.CostType, Amount = x.Amount, IsApproximate = x.IsApproximate, Notes = x.Notes }).ToList(),
            entity.Photos.OrderByDescending(x => x.IsCover).ThenBy(x => x.SortOrder).ThenBy(x => x.CreatedAt)
                .Select(x => new TripExperiencePhotoDto(x.Id, x.ImageUrl, x.Caption, x.IsCover, x.SortOrder)).ToList(),
            entity.RejectionReason, entity.CreatedAt, entity.UpdatedAt);
    }
}
