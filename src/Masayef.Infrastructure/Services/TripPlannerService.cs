using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Masayef.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Infrastructure.Services;

public class TripPlannerService : ITripPlannerService
{
    private const decimal DefaultFoodCostPerPersonPerDay = 300;
    private readonly IApplicationDbContext db;
    private readonly ICurrentUserService currentUser;

    public TripPlannerService(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        this.db = db;
        this.currentUser = currentUser;
    }

    public async Task<ApiResponse<TripPlannerResponse>> GenerateAsync(TripPlannerGenerateRequest request)
    {
        request = NormalizeRequest(request);
        ValidateRequest(request);

        var city = await db.Cities.Include(x => x.Governorate).FirstOrDefaultAsync(x => x.Id == request.CityId && x.IsActive);
        if (city is null)
            return ApiResponse<TripPlannerResponse>.Fail("المدينة غير موجودة", statusCode: 404);

        var warnings = new List<string>();
        var nightsCount = Math.Max(1, request.DaysCount - 1);

        var accommodations = await LoadAccommodationsAsync(request);
        if (accommodations.Count == 0)
            warnings.Add("لا توجد إقامة مناسبة لعدد الأشخاص داخل المدينة، سيتم إنشاء السيناريوهات بدون اقتراح إقامة.");

        var attractions = await LoadAttractionsAsync(request.CityId);
        if (attractions.Count == 0)
            warnings.Add("لا توجد أنشطة متاحة داخل المدينة، سيتم حساب الخطة بدون أنشطة.");

        var foodProfiles = await db.FoodCostProfiles.Where(x => x.CityId == request.CityId).ToListAsync();
        if (foodProfiles.Count == 0)
            warnings.Add("لا توجد بيانات تكلفة أكل لهذه المدينة، تم استخدام قيمة تقديرية.");

        var transportRoutes = await LoadTransportRoutesAsync(request);
        if (request.FromGovernorateId.HasValue && transportRoutes.Count == 0)
            warnings.Add("لا توجد تكلفة مواصلات مسجلة لهذا المسار، تم استخدام تكلفة تقديرية حسب نوع المواصلات.");
        else if (!request.FromGovernorateId.HasValue)
            warnings.Add("لم يتم تحديد محافظة الانطلاق، تم حساب المواصلات بقيمة صفر.");

        var scenarios = new List<ScenarioBuildResult>
        {
            BuildScenario(ScenarioType.Economic, request, nightsCount, accommodations, attractions, foodProfiles, transportRoutes, warnings),
            BuildScenario(ScenarioType.Standard, request, nightsCount, accommodations, attractions, foodProfiles, transportRoutes, warnings),
            BuildScenario(ScenarioType.Comfortable, request, nightsCount, accommodations, attractions, foodProfiles, transportRoutes, warnings)
        };

        var allOverBudget = scenarios.All(x => x.Dto.IsOverBudget);
        if (allOverBudget)
            warnings.Add("الميزانية الحالية غير كافية للخطة المطلوبة، جرّب تقليل عدد الأيام أو تغيير نوع الإقامة.");

        var plan = new TripPlan
        {
            UserId = currentUser.UserId,
            CityId = request.CityId,
            Budget = request.Budget,
            DaysCount = request.DaysCount,
            PersonsCount = request.PersonsCount,
            TripType = request.TripType,
            TotalEstimatedCost = scenarios.Min(x => x.Dto.TotalCost),
            RemainingBudget = scenarios.Max(x => x.Dto.RemainingBudget),
            Notes = string.Join(" | ", warnings.Distinct())
        };


        foreach (var scenario in scenarios)
        {
            var entity = new TripPlanScenario
            {
                ScenarioType = scenario.Dto.ScenarioType,
                AccommodationCost = scenario.Dto.AccommodationCost,
                FoodCost = scenario.Dto.FoodCost,
                TransportationCost = scenario.Dto.TransportationCost,
                AttractionsCost = scenario.Dto.AttractionsCost,
                TotalCost = scenario.Dto.TotalCost,
                RemainingBudget = scenario.Dto.RemainingBudget,
                IsOverBudget = scenario.Dto.IsOverBudget,
                WarningMessage = scenario.Dto.WarningMessage,
                Notes = string.Join(" | ", scenario.Dto.Notes)
            };

            foreach (var item in scenario.Items)
            {
                entity.Items.Add(new TripPlanScenarioItem
                {
                    PlaceId = item.PlaceId,
                    ItemType = item.ItemType,
                    Name = item.Name,
                    EstimatedCost = item.EstimatedCost,
                    DayNumber = item.DayNumber,
                    Notes = item.Notes
                });
            }

            plan.Scenarios.Add(entity);
        }

        db.TripPlans.Add(plan);
        await db.SaveChangesAsync();
        var response = new TripPlannerResponse(
            plan.Id,
            new CityPlanInfoDto(city.Id, city.Name, city.MainImageUrl),
            city.Name,
            request.Budget,
            allOverBudget,
            warnings.Distinct().ToList(),
            scenarios.Select(x => x.Dto).ToList(),
            await BuildAlternativesAsync(request.CityId, null, request.InterestCodes, Math.Max(0, request.Budget - scenarios.Min(x => x.Dto.TotalCost))));

        return ApiResponse<TripPlannerResponse>.Ok(response, allOverBudget ? "تم توليد الخطة مع تحذير بخصوص الميزانية" : "تم توليد الخطة بنجاح");
    }

    public async Task<ApiResponse<List<ActivityAlternativeDto>>> GetActivityAlternativesAsync(ActivityAlternativeRequest request)
    {
        if (request.CityId == Guid.Empty)
            return ApiResponse<List<ActivityAlternativeDto>>.Fail("يجب تحديد المدينة");

        var interestCodes = request.InterestCodes?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var data = await BuildAlternativesAsync(request.CityId, request.CurrentActivityId, interestCodes, request.BudgetRemaining);
        return ApiResponse<List<ActivityAlternativeDto>>.Ok(data, "تم جلب البدائل بنجاح");
    }

    private static TripPlannerGenerateRequest NormalizeRequest(TripPlannerGenerateRequest request)
    {
        var tripType = TryParseEnum<TripType>(request.TripTypeCode) ?? request.TripType;
        var accommodationType = TryParseEnum<AccommodationType>(request.PreferredAccommodationTypeCode) ?? request.PreferredAccommodationType;
        var transportType = TryParseEnum<TransportType>(request.PreferredTransportTypeCode) ?? request.PreferredTransportType;
        return request with { TripType = tripType, PreferredAccommodationType = accommodationType, PreferredTransportType = transportType };
    }

    private static TEnum? TryParseEnum<TEnum>(string? code) where TEnum : struct
    {
        return Enum.TryParse<TEnum>(code, true, out var value) ? value : null;
    }

    private async Task<List<ActivityAlternativeDto>> BuildAlternativesAsync(Guid cityId, Guid? currentActivityId, IEnumerable<string>? interestCodes, decimal budgetRemaining)
    {
        var interests = (interestCodes ?? Array.Empty<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var query = db.Places
            .Where(x => x.CityId == cityId
                && x.IsActive
                && (x.Status == ModerationStatus.Approved || x.IsVerified)
                && db.LookupItems.Any(i => i.LookupType!.Code == "PlaceType"
                    && i.IsActive
                    && i.IsAttractionType
                    && i.NumericValue == (int)x.Type));

        if (currentActivityId.HasValue)
            query = query.Where(x => x.Id != currentActivityId.Value);

        var places = await query.ToListAsync();
        return places
            .Select(x => new
            {
                Place = x,
                Cost = x.PriceFrom ?? x.PriceTo ?? 0,
                Match = interests.Count == 0 || interests.Contains(x.Type.ToString()) || (x.Category != null && interests.Contains(x.Category))
            })
            .Where(x => budgetRemaining <= 0 || x.Cost <= budgetRemaining)
            .OrderByDescending(x => x.Match)
            .ThenByDescending(x => x.Place.AverageRating ?? 0)
            .ThenBy(x => x.Cost)
            .Take(10)
            .Select(x => new ActivityAlternativeDto(
                x.Place.Id,
                x.Place.Name,
                string.IsNullOrWhiteSpace(x.Place.Category) ? x.Place.Type.ToString() : x.Place.Category,
                ResolveCategoryNameAr(x.Place.Type),
                decimal.Round(x.Cost, 0),
                x.Place.DurationHours ?? 0,
                x.Place.AverageRating ?? 0,
                x.Place.Images.Where(i => i.IsMain).Select(i => i.ImageUrl).FirstOrDefault()))
            .ToList();
    }

    private static void ValidateRequest(TripPlannerGenerateRequest request)
    {
        if (request.CityId == Guid.Empty)
            throw new FluentValidation.ValidationException("يجب تحديد المدينة.");
        if (request.Budget <= 0)
            throw new FluentValidation.ValidationException("يجب أن تكون الميزانية أكبر من صفر.");
        if (request.DaysCount <= 0)
            throw new FluentValidation.ValidationException("يجب أن يكون عدد الأيام أكبر من صفر.");
        if (request.PersonsCount <= 0)
            throw new FluentValidation.ValidationException("يجب أن يكون عدد الأشخاص أكبر من صفر.");
    }

    private async Task<List<Place>> LoadAccommodationsAsync(TripPlannerGenerateRequest request)
    {
        var query = db.Places
            .Include(x => x.Area)
            .Where(x => x.CityId == request.CityId
                && x.IsActive
                && (x.Status == ModerationStatus.Approved || x.IsVerified)
                && db.LookupItems.Any(i => i.LookupType!.Code == "PlaceType"
                    && i.IsActive
                    && i.IsAccommodationType
                    && i.NumericValue == (int)x.Type)
                && (x.Capacity == null || x.Capacity >= request.PersonsCount));

        if (request.PreferredAccommodationType.HasValue)
        {
            var type = MapAccommodationType(request.PreferredAccommodationType.Value);
            query = query.Where(x => x.Type == type || x.Category == request.PreferredAccommodationType.Value.ToString());
        }

        return await query.ToListAsync();
    }

    private async Task<List<Place>> LoadAttractionsAsync(Guid cityId)
    {
        return await db.Places
            .Where(x => x.CityId == cityId
                && x.IsActive
                && (x.Status == ModerationStatus.Approved || x.IsVerified)
                && db.LookupItems.Any(i => i.LookupType!.Code == "PlaceType"
                    && i.IsActive
                    && i.IsAttractionType
                    && i.NumericValue == (int)x.Type))
            .ToListAsync();
    }

    private async Task<List<TransportRoute>> LoadTransportRoutesAsync(TripPlannerGenerateRequest request)
    {
        if (!request.FromGovernorateId.HasValue)
            return new List<TransportRoute>();

        var query = db.TransportRoutes
            .Where(x => x.FromGovernorateId == request.FromGovernorateId.Value
                && x.ToCityId == request.CityId
                && x.IsActive);

        if (request.PreferredTransportType.HasValue)
            query = query.Where(x => x.TransportType == request.PreferredTransportType.Value);

        return await query.ToListAsync();
    }

    private ScenarioBuildResult BuildScenario(
        ScenarioType scenarioType,
        TripPlannerGenerateRequest request,
        int nightsCount,
        List<Place> accommodations,
        List<Place> attractions,
        List<FoodCostProfile> foodProfiles,
        List<TransportRoute> transportRoutes,
        List<string> globalWarnings)
    {
        var notes = new List<string>();
        var accommodation = SelectAccommodation(scenarioType, request, accommodations);
        var accommodationItems = new List<TripPlanItemDto>();
        var accommodationCost = 0m;

        if (accommodation is not null)
        {
            var pricePerNight = GetAccommodationNightPrice(accommodation);
            accommodationCost = pricePerNight * nightsCount;
            accommodationItems.Add(new TripPlanItemDto(accommodation.Id, accommodation.Name, TripPlanItemType.Accommodation, accommodationCost, 1, ScoreAccommodation(accommodation, request), $"عدد الليالي: {nightsCount}"));
        }
        else
        {
            notes.Add("لا توجد إقامة مناسبة لهذا السيناريو.");
        }

        var foodCostPerPerson = SelectFoodCost(scenarioType, foodProfiles);
        if (foodProfiles.Count == 0)
            notes.Add("تكلفة الأكل تقديرية لعدم وجود FoodCostProfile.");

        var foodTotal = foodCostPerPerson * request.PersonsCount * request.DaysCount;
        var transportationTotal = SelectTransportationCost(scenarioType, request, transportRoutes, notes);

        var fixedCost = accommodationCost + foodTotal + transportationTotal;
        var attractionBudget = CalculateAttractionBudget(scenarioType, request.Budget, fixedCost);
        var attractionItems = SelectAndDistributeAttractions(scenarioType, request, attractions, attractionBudget);
        var attractionsTotal = attractionItems.Sum(x => x.EstimatedCost);
        var totalCost = accommodationCost + foodTotal + transportationTotal + attractionsTotal;
        var remaining = request.Budget - totalCost;
        var isOverBudget = totalCost > request.Budget;
        var warning = isOverBudget ? $"هذا السيناريو يتجاوز الميزانية بمبلغ {decimal.Round(totalCost - request.Budget, 0)} جنيه" : null;

        if (warning is not null)
            notes.Add(warning);

        if (globalWarnings.Count > 0)
            notes.AddRange(globalWarnings);

        var dto = new TripPlanScenarioDto(
            scenarioType,
            accommodationItems,
            attractionItems,
            decimal.Round(accommodationCost, 0),
            decimal.Round(foodTotal, 0),
            decimal.Round(transportationTotal, 0),
            decimal.Round(attractionsTotal, 0),
            decimal.Round(totalCost, 0),
            decimal.Round(remaining, 0),
            isOverBudget,
            warning,
            notes.Distinct().ToList());

        return new ScenarioBuildResult(dto, accommodationItems.Concat(attractionItems).ToList());
    }

    private static Place? SelectAccommodation(ScenarioType scenarioType, TripPlannerGenerateRequest request, List<Place> accommodations)
    {
        if (accommodations.Count == 0)
            return null;

        var ranked = accommodations
            .Select(x => new { Place = x, Score = ScoreAccommodation(x, request), Price = GetAccommodationNightPrice(x) })
            .ToList();

        return scenarioType switch
        {
            ScenarioType.Economic => ranked.OrderBy(x => x.Price).ThenByDescending(x => x.Score).First().Place,
            ScenarioType.Comfortable => ranked.OrderByDescending(x => x.Score).ThenByDescending(x => x.Price).First().Place,
            _ => ranked.OrderBy(x => Math.Abs(x.Price - ranked.Average(r => r.Price))).ThenByDescending(x => x.Score).First().Place
        };
    }

    private static decimal SelectFoodCost(ScenarioType scenarioType, List<FoodCostProfile> profiles)
    {
        if (profiles.Count == 0)
            return DefaultFoodCostPerPersonPerDay;

        return scenarioType switch
        {
            ScenarioType.Economic => profiles.Min(x => x.CostPerPersonPerDay),
            ScenarioType.Comfortable => profiles.Max(x => x.CostPerPersonPerDay),
            _ => profiles.OrderBy(x => Math.Abs(x.CostPerPersonPerDay - profiles.Average(p => p.CostPerPersonPerDay))).First().CostPerPersonPerDay
        };
    }

    private static decimal SelectTransportationCost(ScenarioType scenarioType, TripPlannerGenerateRequest request, List<TransportRoute> routes, List<string> notes)
    {
        if (!request.FromGovernorateId.HasValue)
            return 0;

        if (routes.Count == 0)
        {
            notes.Add("تكلفة المواصلات تقديرية لعدم وجود TransportRoute مناسب.");
            return GetTransportFallback(request.PreferredTransportType ?? TransportType.Bus) * request.PersonsCount;
        }

        var routeCost = scenarioType switch
        {
            ScenarioType.Economic => routes.Min(x => x.MinCost),
            ScenarioType.Comfortable => routes.Max(x => x.MaxCost),
            _ => routes.Select(x => (x.MinCost + x.MaxCost) / 2).OrderBy(x => x).ElementAt(routes.Count / 2)
        };

        return routeCost * request.PersonsCount;
    }

    private static List<TripPlanItemDto> SelectAndDistributeAttractions(ScenarioType scenarioType, TripPlannerGenerateRequest request, List<Place> attractions, decimal attractionBudget)
    {
        if (attractions.Count == 0)
            return new List<TripPlanItemDto>();

        var maxPerDay = scenarioType switch
        {
            ScenarioType.Economic => 1,
            ScenarioType.Comfortable => request.TripType == TripType.Relaxation ? 2 : 3,
            _ => request.TripType is TripType.Budget or TripType.Relaxation ? 1 : 2
        };

        var ranked = attractions
            .Select(x => new
            {
                Place = x,
                Cost = GetAttractionUnitPrice(x) * request.PersonsCount,
                Score = ScoreAttraction(x, request, scenarioType)
            })
            .OrderByDescending(x => x.Score)
            .ToList();

        if (scenarioType == ScenarioType.Economic || request.TripType == TripType.Budget)
            ranked = ranked.OrderBy(x => x.Cost).ThenByDescending(x => x.Score).ToList();

        var selected = new List<TripPlanItemDto>();
        var dailyCount = Enumerable.Range(1, request.DaysCount).ToDictionary(x => x, _ => 0);
        var dailyHasLongActivity = Enumerable.Range(1, request.DaysCount).ToDictionary(x => x, _ => false);
        var total = 0m;

        foreach (var item in ranked)
        {
            if (scenarioType != ScenarioType.Comfortable && total + item.Cost > attractionBudget)
                continue;

            var duration = item.Place.DurationHours ?? 2;
            var day = FindBestDay(request.DaysCount, maxPerDay, duration, dailyCount, dailyHasLongActivity);
            if (day is null)
                continue;

            dailyCount[day.Value]++;
            if (duration >= 4) dailyHasLongActivity[day.Value] = true;
            total += item.Cost;

            selected.Add(new TripPlanItemDto(item.Place.Id, item.Place.Name, TripPlanItemType.Attraction, decimal.Round(item.Cost, 0), day.Value, decimal.Round(item.Score, 2), $"مدة النشاط: {duration:0.#} ساعة"));
        }

        return selected
            .OrderBy(x => x.DayNumber)
            .ThenByDescending(x => x.Score)
            .ToList();
    }

    private static int? FindBestDay(int daysCount, int maxPerDay, decimal duration, Dictionary<int, int> dailyCount, Dictionary<int, bool> dailyHasLongActivity)
    {
        for (var day = 1; day <= daysCount; day++)
        {
            if (dailyCount[day] >= maxPerDay)
                continue;

            if (duration >= 4 && dailyHasLongActivity[day])
                continue;

            if (duration >= 4 && dailyCount[day] > 0)
                continue;

            if (dailyHasLongActivity[day])
                continue;

            return day;
        }

        return null;
    }

    private static decimal CalculateAttractionBudget(ScenarioType scenarioType, decimal budget, decimal fixedCost)
    {
        var remaining = Math.Max(0, budget - fixedCost);
        return scenarioType switch
        {
            ScenarioType.Economic => remaining * 0.35m,
            ScenarioType.Comfortable => remaining * 0.95m,
            _ => remaining * 0.65m
        };
    }

    private static decimal ScoreAccommodation(Place place, TripPlannerGenerateRequest request)
    {
        var ratingWeight = (place.AverageRating ?? 3) * 15;
        var price = GetAccommodationNightPrice(place);
        var expectedNightBudget = Math.Max(1, request.Budget / Math.Max(1, request.DaysCount));
        var priceWeight = price <= expectedNightBudget ? 30 : Math.Max(0, 30 - ((price - expectedNightBudget) / expectedNightBudget * 30));
        var capacityWeight = place.Capacity.HasValue && place.Capacity.Value >= request.PersonsCount ? 20 : 5;
        var typeWeight = request.PreferredAccommodationType.HasValue && place.Type == MapAccommodationType(request.PreferredAccommodationType.Value) ? 15 : 5;
        return ratingWeight + priceWeight + capacityWeight + typeWeight;
    }

    private static decimal ScoreAttraction(Place place, TripPlannerGenerateRequest request, ScenarioType scenarioType)
    {
        var ratingWeight = (place.AverageRating ?? 3) * 12;
        var typeWeight = GetTripTypeWeight(place.Type, request.TripType);
        var duration = place.DurationHours ?? 2;
        var durationWeight = request.TripType == TripType.Relaxation
            ? Math.Max(0, 20 - duration * 3)
            : Math.Max(0, 20 - Math.Abs(duration - 2) * 4);
        var price = GetAttractionUnitPrice(place);
        var priceWeight = scenarioType == ScenarioType.Comfortable || request.TripType == TripType.Luxury
            ? Math.Min(20, price / 50)
            : Math.Max(0, 20 - price / 50);

        return ratingWeight + typeWeight + durationWeight + priceWeight;
    }

    private static decimal GetTripTypeWeight(PlaceType type, TripType tripType)
    {
        return tripType switch
        {
            TripType.Family => type is PlaceType.Beach or PlaceType.Restaurant or PlaceType.Mall or PlaceType.AquaPark ? 25 : 5,
            TripType.Youth or TripType.Friends => type is PlaceType.Activity or PlaceType.AquaPark or PlaceType.Cafe or PlaceType.Beach ? 25 : 8,
            TripType.Relaxation => type is PlaceType.Beach or PlaceType.Cafe or PlaceType.Restaurant ? 25 : 3,
            TripType.Budget => GetAttractionBudgetTypeWeight(type),
            TripType.Luxury => type is PlaceType.Restaurant or PlaceType.Mall or PlaceType.AquaPark or PlaceType.Activity ? 20 : 10,
            _ => 10
        };
    }

    private static decimal GetAttractionBudgetTypeWeight(PlaceType type)
    {
        return type is PlaceType.Beach or PlaceType.Cafe or PlaceType.Market ? 20 : 8;
    }

    private static decimal GetAccommodationNightPrice(Place place)
    {
        return place.PricePerNight ?? place.PriceFrom ?? place.PriceTo ?? 1000;
    }

    private static decimal GetAttractionUnitPrice(Place place)
    {
        return place.PriceFrom ?? place.PriceTo ?? 0;
    }

    private static decimal GetTransportFallback(TransportType type)
    {
        return type switch
        {
            TransportType.Car => 700,
            TransportType.Train => 220,
            TransportType.PrivateTransportation => 1200,
            TransportType.Plane => 1800,
            TransportType.Microbus => 200,
            _ => 250
        };
    }

    private static PlaceType MapAccommodationType(AccommodationType type)
    {
        return type switch
        {
            AccommodationType.Hotel => PlaceType.Hotel,
            AccommodationType.Chalet => PlaceType.Chalet,
            AccommodationType.Apartment => PlaceType.Apartment,
            AccommodationType.Villa => PlaceType.Villa,
            _ => PlaceType.Accommodation
        };
    }

    private static string ResolveCategoryNameAr(PlaceType type)
    {
        return type switch
        {
            PlaceType.Beach => "شاطئ",
            PlaceType.AquaPark => "أكوا بارك",
            PlaceType.Restaurant => "مطعم",
            PlaceType.Cafe => "كافيه",
            PlaceType.Mall => "مول",
            PlaceType.Museum => "متحف",
            PlaceType.Activity => "نشاط",
            PlaceType.Park => "حديقة",
            _ => type.ToString()
        };
    }

    private sealed record ScenarioBuildResult(TripPlanScenarioDto Dto, List<TripPlanItemDto> Items);
}
