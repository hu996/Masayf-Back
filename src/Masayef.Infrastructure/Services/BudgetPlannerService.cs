using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Masayef.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Infrastructure.Services;

public class BudgetPlannerService : IBudgetPlannerService
{
    private const decimal DefaultFoodCostPerPersonPerDay = 300;
    private readonly IApplicationDbContext db;

    public BudgetPlannerService(IApplicationDbContext db)
    {
        this.db = db;
    }

    public async Task<ApiResponse<BudgetPlannerResponse>> FindBestCitiesAsync(BudgetPlannerRequest request)
    {
        request = NormalizeRequest(request);
        var hasBudget = request.Budget > 0;
        var activeCities = db.Cities.Where(x => x.IsActive);

        if (request.CityId.HasValue)
        {
            var selectedCity = await activeCities.FirstOrDefaultAsync(x => x.Id == request.CityId.Value);
            if (selectedCity is null)
                return ApiResponse<BudgetPlannerResponse>.Fail("المدينة المختارة غير موجودة", statusCode: 404);

            var primary = await BuildRecommendationAsync(selectedCity, request);
            var alternatives = new List<BudgetCityRecommendationDto>();

            foreach (var city in await activeCities.Where(x => x.Id != selectedCity.Id).ToListAsync())
                alternatives.Add(await BuildRecommendationAsync(city, request));

            var orderedAlternatives = OrderRecommendations(alternatives, hasBudget);

            return ApiResponse<BudgetPlannerResponse>.Ok(new BudgetPlannerResponse(
                Guid.NewGuid(),
                request.Budget,
                request.PeopleCount,
                request.DaysCount,
                [primary, .. orderedAlternatives],
                primary,
                orderedAlternatives));
        }

        var recommendations = new List<BudgetCityRecommendationDto>();
        foreach (var city in await activeCities.ToListAsync())
            recommendations.Add(await BuildRecommendationAsync(city, request));

        var ordered = OrderRecommendations(recommendations, hasBudget);

        return ApiResponse<BudgetPlannerResponse>.Ok(new BudgetPlannerResponse(
            Guid.NewGuid(),
            request.Budget,
            request.PeopleCount,
            request.DaysCount,
            ordered,
            ordered.FirstOrDefault(),
            ordered.Skip(1).ToList()));
    }

    public async Task<ApiResponse<BudgetDestinationCompareResponse>> CompareDestinationsAsync(BudgetDestinationCompareRequest request)
    {
        var cityIds = request.CityIds?.Where(x => x != Guid.Empty).Distinct().ToList() ?? [];
        if (cityIds.Count is < 2 or > 3)
            return ApiResponse<BudgetDestinationCompareResponse>.Fail("Choose between two and three destinations to compare.");

        var plannerResult = await FindBestCitiesAsync(request.Planner);
        if (!plannerResult.Success || plannerResult.Data is null)
            return ApiResponse<BudgetDestinationCompareResponse>.Fail(
                plannerResult.Message,
                plannerResult.Errors,
                plannerResult.StatusCode);

        var selected = plannerResult.Data.Results.Where(x => cityIds.Contains(x.CityId)).ToList();
        if (selected.Count != cityIds.Count)
            return ApiResponse<BudgetDestinationCompareResponse>.Fail("One or more selected destinations are unavailable.", statusCode: 404);

        var bestValue = selected
            .OrderByDescending(x => x.IsWithinBudget)
            .ThenByDescending(x => x.FitScore)
            .ThenBy(x => x.EstimatedTotalCost)
            .First();

        var tips = new List<string>
        {
            $"Best value for this budget: {bestValue.CityName}.",
            "Compare total cost, cost breakdown, confidence level, and real-experience rating before deciding."
        };

        if (selected.Any(x => x.Confidence.UsesFallbackEstimate))
            tips.Add("Some estimates use fallback prices because complete local pricing data is not yet available.");

        return ApiResponse<BudgetDestinationCompareResponse>.Ok(new BudgetDestinationCompareResponse(
            plannerResult.Data.Budget,
            plannerResult.Data.PeopleCount,
            plannerResult.Data.DaysCount,
            selected,
            tips));
    }

    private async Task<BudgetCityRecommendationDto> BuildRecommendationAsync(City city, BudgetPlannerRequest request)
    {
        var daysCount = Math.Max(1, request.DaysCount);
        var nightsCount = Math.Max(1, daysCount - 1);
        var peopleCount = Math.Max(1, request.PeopleCount);
        var budget = Math.Max(0, request.Budget);

        var accommodation = await SelectAccommodationAsync(city.Id, request);
        var transportationCost = await CalculateTransportationCostAsync(city.Id, request);
        var foodCost = await CalculateFoodCostAsync(city.Id, request);
        var activities = await SelectActivitiesAsync(city.Id, request);
        var realExperiences = await LoadRealExperiencesAsync(city.Id, request);
        var (experienceCount, averageRating, budgetMatchCount) = await GetExperienceStatsAsync(city.Id, request.TripType, budget);

        var accommodationCost = accommodation is null
            ? EstimateAccommodationFallback(city.PriceLevel, peopleCount) * nightsCount
            : GetNightPrice(accommodation) * nightsCount;

        var activitiesCost = activities.Sum(x => x.Cost);
        var totalCost = decimal.Round(accommodationCost + transportationCost + foodCost + activitiesCost, 0);
        var hasBudget = budget > 0;
        var remainingBudget = hasBudget ? budget - totalCost : 0;
        var isWithinBudget = !hasBudget || totalCost <= budget;
        var fitScore = CalculateScore(request, city, totalCost, experienceCount, averageRating, budgetMatchCount, accommodation, hasBudget);
        var confidence = BuildConfidence(accommodation, experienceCount);
        var badges = BuildBadges(city, isWithinBudget, fitScore, request.TripType);

        return new BudgetCityRecommendationDto(
            city.Id,
            city.Name,
            city.MainImageUrl,
            fitScore,
            isWithinBudget,
            totalCost,
            remainingBudget,
            new CostBreakdownDto(
                decimal.Round(accommodationCost, 0),
                decimal.Round(transportationCost, 0),
                decimal.Round(foodCost, 0),
                decimal.Round(activitiesCost, 0),
                0),
            accommodation is null ? null : new RecommendedAccommodationDto(
                accommodation.Id,
                accommodation.Name,
                accommodation.Category ?? accommodation.Type.ToString(),
                decimal.Round(GetNightPrice(accommodation), 0),
                accommodation.Capacity,
                accommodation.AverageRating),
            activities,
            experienceCount,
            decimal.Round(averageRating, 2),
            badges,
            BuildSummaryV2(hasBudget, isWithinBudget, remainingBudget, fitScore),
            confidence,
            realExperiences);
    }

    private static List<BudgetCityRecommendationDto> OrderRecommendations(IEnumerable<BudgetCityRecommendationDto> recommendations, bool hasBudget)
    {
        return hasBudget
            ? recommendations
                .OrderByDescending(x => x.IsWithinBudget)
                .ThenBy(x => x.EstimatedCost)
                .ThenByDescending(x => x.AverageRating)
                .ThenByDescending(x => x.ExperienceCount)
                .ThenByDescending(x => x.MatchScore)
                .ToList()
            : recommendations
                .OrderByDescending(x => x.AverageRating)
                .ThenByDescending(x => x.ExperienceCount)
                .ThenByDescending(x => x.MatchScore)
                .ThenBy(x => x.EstimatedCost)
                .ToList();
    }

    private async Task<IReadOnlyList<RealTripExperiencePreviewDto>> LoadRealExperiencesAsync(Guid cityId, BudgetPlannerRequest request)
    {
        try
        {
            var data = await db.TripExperiences
                .Include(x => x.City)
                .Include(x => x.User)
                .Include(x => x.Photos)
                .Include(x => x.Activities)
                .Include(x => x.VisitedPlaces).ThenInclude(x => x.Place)
                .Where(x => x.CityId == cityId && x.Status == ModerationStatus.Approved && x.AllowUseInSearch)
                .OrderByDescending(x => x.Rating)
                .ThenByDescending(x => x.CreatedAt)
                .Take(6)
                .ToListAsync();

            var budget = Math.Max(0, request.Budget);
            return data
                .OrderBy(x => budget > 0 ? (x.TotalCost <= budget ? 0 : 1) : 0)
                .ThenBy(x => budget > 0 ? Math.Abs(x.TotalCost - budget) : x.TotalCost)
                .ThenByDescending(x => x.Rating)
                .Take(3)
                .Select(x => new RealTripExperiencePreviewDto(
                    x.Id,
                    x.Title,
                    x.City!.Name,
                    x.StartDate,
                    x.EndDate,
                    x.DaysCount,
                    x.PeopleCount,
                    x.TotalCost,
                    x.Rating,
                    x.Summary,
                    x.Photos.OrderByDescending(p => p.IsCover).ThenBy(p => p.SortOrder).Select(p => p.ImageUrl).FirstOrDefault() ?? x.Photos.Select(p => p.ImageUrl).FirstOrDefault(),
                    x.User?.FullName,
                    x.User?.UserName,
                    x.Activities.OrderByDescending(a => a.TotalCost).Take(3).Select(a => a.ActivityName).ToList(),
                    x.VisitedPlaces.OrderByDescending(v => v.Rating).Take(3).Select(v => v.Place?.Name ?? "مكان").ToList()))
                .ToList();
        }
        catch
        {
            return Array.Empty<RealTripExperiencePreviewDto>();
        }
    }

    private async Task<Place?> SelectAccommodationAsync(Guid cityId, BudgetPlannerRequest request)
    {
        var query = db.Places
            .Where(x => x.CityId == cityId
                && x.IsActive
                && (x.IsVerified || x.Status == ModerationStatus.Approved)
                && db.LookupItems.Any(i => i.LookupType!.Code == "PlaceType"
                    && i.IsActive
                    && i.IsAccommodationType
                    && i.NumericValue == (int)x.Type)
                && (x.Capacity == null || x.Capacity >= request.PeopleCount));

        if (request.PreferredAccommodationType.HasValue)
        {
            var preferred = MapAccommodationType(request.PreferredAccommodationType.Value);
            query = query.Where(x => x.Type == preferred || x.Category == request.PreferredAccommodationType.Value.ToString());
        }

        var items = await query.ToListAsync();
        if (items.Count == 0)
            return null;

        return items
            .Select(x => new
            {
                Place = x,
                Score = ScoreAccommodation(x, request),
                Price = GetNightPrice(x)
            })
            .OrderBy(x => request.TripType == TripType.Luxury ? 0 : x.Price)
            .ThenByDescending(x => x.Score)
            .First()
            .Place;
    }

    private async Task<decimal> CalculateFoodCostAsync(Guid cityId, BudgetPlannerRequest request)
    {
        var profiles = await db.FoodCostProfiles.Where(x => x.CityId == cityId).ToListAsync();
        var perPerson = profiles.FirstOrDefault(x => x.Level == request.FoodLevel)?.CostPerPersonPerDay
            ?? profiles.OrderBy(x => x.CostPerPersonPerDay).FirstOrDefault()?.CostPerPersonPerDay
            ?? DefaultFoodCostPerPersonPerDay;

        if (request.TripType == TripType.Luxury && profiles.Count > 0)
            perPerson = profiles.Max(x => x.CostPerPersonPerDay);

        return perPerson * request.PeopleCount * request.DaysCount;
    }

    private async Task<decimal> CalculateTransportationCostAsync(Guid cityId, BudgetPlannerRequest request)
    {
        if (!request.FromGovernorateId.HasValue)
            return 0;

        var query = db.TransportRoutes.Where(x => x.FromGovernorateId == request.FromGovernorateId.Value && x.ToCityId == cityId && x.IsActive);
        if (request.PreferredTransport.HasValue)
            query = query.Where(x => x.TransportType == request.PreferredTransport.Value);

        var routes = await query.ToListAsync();
        if (routes.Count == 0)
            return GetTransportFallback(request.PreferredTransport ?? TransportType.Bus) * request.PeopleCount;

        var routeCost = request.TripType switch
        {
            TripType.Budget => routes.Min(x => x.MinCost),
            TripType.Luxury => routes.Max(x => x.MaxCost),
            _ => routes.Min(x => (x.MinCost + x.MaxCost) / 2)
        };

        return routeCost * request.PeopleCount;
    }

    private async Task<IReadOnlyList<RecommendedActivityDto>> SelectActivitiesAsync(Guid cityId, BudgetPlannerRequest request)
    {
        var maxActivities = request.TripType switch
        {
            TripType.Budget => Math.Max(1, request.DaysCount),
            TripType.Relaxation => Math.Max(1, request.DaysCount),
            TripType.Luxury => request.DaysCount * 3,
            _ => request.DaysCount * 2
        };

        var activities = await db.Places
            //.Include(x => x.Images)
            .Where(x => x.CityId == cityId
                && x.IsActive
                && (x.IsVerified || x.Status == ModerationStatus.Approved)
                && db.LookupItems.Any(i => i.LookupType!.Code == "PlaceType"
                    && i.IsActive
                    && i.IsAttractionType
                    && i.NumericValue == (int)x.Type))
            .ToListAsync();

        var ranked = activities
            .Select(x => new
            {
                Place = x,
                Cost = (x.PriceFrom ?? 0) * request.PeopleCount,
                Score = ScoreActivity(x, request)
            });

        if (request.TripType == TripType.Budget)
            ranked = ranked.OrderBy(x => x.Cost).ThenByDescending(x => x.Score);
        else
            ranked = ranked.OrderByDescending(x => x.Score).ThenBy(x => x.Cost);

        return ranked
            .Take(maxActivities)
            .Select(x => new RecommendedActivityDto(
                x.Place.Id,
                x.Place.Name,
                ResolveCategoryCode(x.Place),
                ResolveCategoryNameAr(x.Place),
                x.Place.Type,
                decimal.Round(x.Cost, 0),
                x.Place.DurationHours ?? 0,
                x.Place.AverageRating ?? 0,
                x.Place.Images.Where(i => i.IsMain).Select(i => i.ImageUrl).FirstOrDefault()))
            .ToList();
    }

    private static BudgetPlannerRequest NormalizeRequest(BudgetPlannerRequest request)
    {
        var tripType = TryParseEnum<TripType>(request.TripTypeCode)
            ?? (Enum.IsDefined(typeof(TripType), request.TripType) ? request.TripType : TripType.Budget);
        var foodLevel = string.IsNullOrWhiteSpace(request.FoodLevelCode) ? request.FoodLevel : request.FoodLevelCode;
        return request with
        {
            TripType = tripType,
            FoodLevel = string.IsNullOrWhiteSpace(foodLevel) ? "Economy" : foodLevel,
            Budget = Math.Max(0, request.Budget),
            PeopleCount = Math.Max(0, request.PeopleCount),
            DaysCount = Math.Max(0, request.DaysCount)
        };
    }

    private static TEnum? TryParseEnum<TEnum>(string? code) where TEnum : struct
    {
        return Enum.TryParse<TEnum>(code, true, out var value) ? value : null;
    }

    private static IReadOnlyList<string> BuildBadges(City city, bool isWithinBudget, int score, TripType tripType)
    {
        var badges = new List<string>();
        badges.Add(isWithinBudget ? "داخل الميزانية" : "يتجاوز الميزانية");
        if (score >= 80) badges.Add("أفضل اختيار");
        if (tripType == TripType.Family && city.SuitableForFamilies) badges.Add("مناسب للعائلات");
        if ((tripType == TripType.Youth || tripType == TripType.Friends) && city.SuitableForYouth) badges.Add("مناسب للشباب");
        if (city.CrowdLevel <= 2) badges.Add("هادئ نسبيا");
        return badges;
    }

    private static RecommendationConfidenceDto BuildConfidence(Place? accommodation, int experienceCount)
    {
        var reasons = new List<string>();
        if (accommodation is not null)
            reasons.Add("Includes an available accommodation price profile.");
        else
            reasons.Add("Accommodation uses a city-level fallback estimate.");

        if (experienceCount >= 3)
            reasons.Add("Supported by multiple approved community experiences.");
        else if (experienceCount > 0)
            reasons.Add("Supported by at least one approved community experience.");
        else
            reasons.Add("No approved community experience is available yet.");

        return (accommodation is not null, experienceCount) switch
        {
            (true, >= 3) => new RecommendationConfidenceDto("High", "ثقة عالية", false, reasons),
            (true, _) or (_, > 0) => new RecommendationConfidenceDto("Medium", "ثقة متوسطة", accommodation is null, reasons),
            _ => new RecommendationConfidenceDto("Low", "تقدير مبدئي", true, reasons)
        };
    }

    private static string ResolveCategoryCode(Place place)
    {
        return string.IsNullOrWhiteSpace(place.Category) ? place.Type.ToString() : place.Category;
    }

    private static string ResolveCategoryNameAr(Place place)
    {
        return place.Type switch
        {
            PlaceType.Beach => "شاطئ",
            PlaceType.AquaPark => "أكوا بارك",
            PlaceType.Restaurant => "مطعم",
            PlaceType.Cafe => "كافيه",
            PlaceType.Mall => "مول",
            PlaceType.Museum => "متحف",
            PlaceType.Activity => "نشاط",
            _ => place.Type.ToString()
        };
    }

    private async Task<(int ExperienceCount, decimal AverageRating, int BudgetMatchCount)> GetExperienceStatsAsync(Guid cityId, TripType tripType, decimal budget)
    {
        var approved = db.TripExperiences.Where(x => x.CityId == cityId && x.Status == ModerationStatus.Approved && x.AllowUseInSearch);
        var count = await approved.CountAsync();
        var avg = count == 0 ? 0 : await approved.AverageAsync(x => (decimal)x.Rating);
        var matchingTypeCount = await approved.CountAsync(x => x.TripType == tripType);
        var budgetMatchCount = await approved.CountAsync(x => x.TotalCost <= budget);
        var adjustedAvg = count == 0 ? 0 : Math.Min(5, avg + Math.Min(0.5m, (matchingTypeCount + budgetMatchCount) * 0.03m));
        return (count, adjustedAvg, budgetMatchCount);
    }

    private static int CalculateScore(BudgetPlannerRequest request, City city, decimal estimatedCost, int experienceCount, decimal rating, int budgetMatchCount, Place? accommodation, bool hasBudget)
    {
        var budgetFit = hasBudget
            ? (estimatedCost <= Math.Max(1, request.Budget)
                ? 40
                : Math.Max(0, 40 - (int)(((estimatedCost - request.Budget) / Math.Max(1, request.Budget)) * 40)))
            : 0;
        var ratingScore = (int)Math.Round(Math.Min(5, rating) * 8);
        var experienceScore = Math.Min(20, experienceCount);
        var budgetExperienceScore = Math.Min(10, budgetMatchCount * 2);
        var tripTypeScore = GetCityTripTypeScore(city, request.TripType);
        var accommodationScore = accommodation is null ? 0 : (int)Math.Min(15, ScoreAccommodation(accommodation, request) / 8);

        return Math.Clamp(budgetFit + ratingScore + experienceScore + budgetExperienceScore + tripTypeScore + accommodationScore, 0, 100);
    }

    private static int GetCityTripTypeScore(City city, TripType tripType)
    {
        return tripType switch
        {
            TripType.Family when city.SuitableForFamilies => 15,
            TripType.Youth or TripType.Friends when city.SuitableForYouth => 15,
            TripType.Relaxation when city.CrowdLevel <= 3 => 15,
            TripType.Budget when city.PriceLevel <= 3 => 15,
            TripType.Luxury when city.PriceLevel >= 4 => 15,
            _ => 5
        };
    }

    private static decimal ScoreAccommodation(Place place, BudgetPlannerRequest request)
    {
        var rating = (place.AverageRating ?? 3) * 12;
        var capacity = place.Capacity.HasValue && place.Capacity.Value >= request.PeopleCount ? 20 : 8;
        var preferred = request.PreferredAccommodationType.HasValue && place.Type == MapAccommodationType(request.PreferredAccommodationType.Value) ? 20 : 5;
        var nightPrice = GetNightPrice(place);
        var priceBudget = Math.Max(1, request.Budget) / Math.Max(1, request.DaysCount);
        var price = nightPrice <= priceBudget ? 25 : Math.Max(0, 25 - ((nightPrice - priceBudget) / priceBudget * 25));
        return rating + capacity + preferred + price;
    }

    private static decimal ScoreActivity(Place place, BudgetPlannerRequest request)
    {
        var rating = (place.AverageRating ?? 3) * 10;
        var typeMatch = request.TripType switch
        {
            TripType.Family => place.Type is PlaceType.Beach or PlaceType.Restaurant or PlaceType.Mall or PlaceType.AquaPark ? 25 : 5,
            TripType.Youth or TripType.Friends => place.Type is PlaceType.Activity or PlaceType.AquaPark or PlaceType.Cafe or PlaceType.Beach ? 25 : 8,
            TripType.Relaxation => place.Type is PlaceType.Beach or PlaceType.Cafe or PlaceType.Restaurant ? 25 : 4,
            TripType.Budget => (place.PriceFrom ?? 0) <= 150 ? 25 : 5,
            TripType.Luxury => (place.AverageRating ?? 0) >= 4 ? 25 : 10,
            _ => 10
        };
        var duration = place.DurationHours ?? 2;
        var durationScore = duration <= 4 ? 10 : 3;
        return rating + typeMatch + durationScore;
    }

    private static decimal GetNightPrice(Place place)
    {
        return place.PricePerNight ?? place.PriceFrom ?? place.PriceTo ?? 1200;
    }

    private static decimal EstimateAccommodationFallback(int priceLevel, int peopleCount)
    {
        return Math.Max(700, priceLevel * 450m) * Math.Max(1, Math.Ceiling(peopleCount / 2m));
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

    private static string BuildSummaryV2(bool hasBudget, bool isWithinBudget, decimal remainingBudget, int score)
    {
        if (!hasBudget)
            return score >= 75
                ? "اختيار قوي مبني على التجارب الحقيقية والتقييمات."
                : "اقتراح مبدئي مبني على التجارب المنشورة والتقييمات.";

        if (isWithinBudget && score >= 75)
            return $"مناسبة جدًا، والمتبقي التقريبي {decimal.Round(remainingBudget, 0)} جنيه.";
        if (isWithinBudget)
            return $"داخل الميزانية، والمتبقي التقريبي {decimal.Round(remainingBudget, 0)} جنيه.";
        return $"تتجاوز الميزانية بحوالي {decimal.Round(Math.Abs(remainingBudget), 0)} جنيه.";
    }

}