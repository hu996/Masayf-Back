using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Masayef.Infrastructure.Services;

public class CityService : ICityService
{
    private const string ActiveCitiesCacheKey = "cities:active";
    private readonly IApplicationDbContext db;
    private readonly IMemoryCache cache;
    private readonly IImageStorage imageStorage;
    private readonly ICurrentUserService currentUser;

    public CityService(IApplicationDbContext db, IMemoryCache cache, IImageStorage imageStorage, ICurrentUserService currentUser)
    {
        this.db = db;
        this.cache = cache;
        this.imageStorage = imageStorage;
        this.currentUser = currentUser;
    }

    public async Task<ApiResponse<List<GovernorateDto>>> GetGovernoratesAsync()
    {
        var data = await db.Governorates
            .OrderBy(x => x.Name)
            .Select(x => new GovernorateDto(x.Id, x.Name))
            .ToListAsync();

        return ApiResponse<List<GovernorateDto>>.Ok(data);
    }

    public async Task<ApiResponse<GovernorateDto>> CreateGovernorateAsync(CreateGovernorateRequest request)
    {
        if (await db.Governorates.AnyAsync(x => x.Name == request.Name))
            return ApiResponse<GovernorateDto>.Fail("المحافظة موجودة بالفعل");

        var entity = new Governorate { Name = request.Name.Trim() };
        db.Governorates.Add(entity);
        await db.SaveChangesAsync();

        return ApiResponse<GovernorateDto>.Ok(new(entity.Id, entity.Name));
    }

    public async Task<ApiResponse<List<CityDto>>> GetCitiesAsync()
    {
        var data = await cache.GetOrCreateAsync(ActiveCitiesCacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15);
            return await BuildCitiesQuery()
                .OrderBy(x => x.Name)
                .Select(x => new CityDto(
                    x.Id,
                    x.Name,
                    x.Governorate!.Name,
                    x.Description,
                    x.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).Select(i => i.ImageUrl).FirstOrDefault() ?? x.MainImageUrl,
                    x.CrowdLevel,
                    x.PriceLevel))
                .ToListAsync();
        });

        return ApiResponse<List<CityDto>>.Ok(data ?? new List<CityDto>());
    }

    public async Task<ApiResponse<PagedResult<CityDto>>> SearchCitiesAsync(PaginationRequest request)
    {
        var query = BuildCitiesQuery();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(x => x.Name.Contains(term) || x.Description.Contains(term) || x.Governorate!.Name.Contains(term));
        }

        query = request.SortBy?.ToLowerInvariant() switch
        {
            "pricelevel" => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.PriceLevel) : query.OrderBy(x => x.PriceLevel),
            "crowdlevel" => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.CrowdLevel) : query.OrderBy(x => x.CrowdLevel),
            _ => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.Name) : query.OrderBy(x => x.Name)
        };

        var total = await query.CountAsync();
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new CityDto(
                x.Id,
                x.Name,
                x.Governorate!.Name,
                x.Description,
                x.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).Select(i => i.ImageUrl).FirstOrDefault() ?? x.MainImageUrl,
                x.CrowdLevel,
                x.PriceLevel))
            .ToListAsync();

        return ApiResponse<PagedResult<CityDto>>.Ok(new PagedResult<CityDto>
        {
            Items = items,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = total
        });
    }

    public async Task<ApiResponse<CityDto>> GetCityByIdAsync(Guid id)
    {
        var city = await db.Cities
            .Include(x => x.Governorate)
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (city is null)
            return ApiResponse<CityDto>.Fail("المدينة غير موجودة", statusCode: 404);

        return ApiResponse<CityDto>.Ok(new(city.Id, city.Name, city.Governorate!.Name, city.Description, GetCityMainImageUrl(city), city.CrowdLevel, city.PriceLevel));
    }

    public async Task<ApiResponse<CityDto>> CreateCityAsync(CreateCityRequest request)
    {
        var governorate = await db.Governorates.FindAsync(request.GovernorateId);
        if (governorate is null)
            return ApiResponse<CityDto>.Fail("المحافظة غير موجودة", statusCode: 404);

        var entity = new City
        {
            GovernorateId = request.GovernorateId,
            Name = request.Name.Trim(),
            Description = request.Description,
            MainImageUrl = request.MainImageUrl,
            SuitableForFamilies = request.SuitableForFamilies,
            SuitableForYouth = request.SuitableForYouth,
            SuitableForKids = request.SuitableForKids,
            CrowdLevel = request.CrowdLevel,
            PriceLevel = request.PriceLevel
        };

        db.Cities.Add(entity);
        await db.SaveChangesAsync();
        cache.Remove(ActiveCitiesCacheKey);

        return ApiResponse<CityDto>.Ok(new(entity.Id, entity.Name, governorate.Name, entity.Description, GetCityMainImageUrl(entity), entity.CrowdLevel, entity.PriceLevel));
    }

    public async Task<ApiResponse<CityDto>> CreateCityWithImagesAsync(
        Guid governorateId,
        string name,
        string description,
        bool suitableForFamilies,
        bool suitableForYouth,
        bool suitableForKids,
        int crowdLevel,
        int priceLevel,
        IReadOnlyList<ImageUploadFile> images,
        int? mainImageIndex = null)
    {
        var governorate = await db.Governorates.FindAsync(governorateId);
        if (governorate is null)
            return ApiResponse<CityDto>.Fail("المحافظة غير موجودة", statusCode: 404);

        if (images.Count < 1)
            return ApiResponse<CityDto>.Fail("يجب رفع صورة واحدة على الأقل", statusCode: 400);

        if (images.Count > 10)
            return ApiResponse<CityDto>.Fail("يمكن رفع 10 صور كحد أقصى", statusCode: 400);

        if (images.Any(x => x.Length is <= 0 or > 5 * 1024 * 1024))
            return ApiResponse<CityDto>.Fail("كل صورة يجب ألا تتجاوز 5 MB", statusCode: 400);

        if (mainImageIndex.HasValue && (mainImageIndex < 0 || mainImageIndex >= images.Count))
            return ApiResponse<CityDto>.Fail("صورة الغلاف خارج نطاق الصور المرفوعة", statusCode: 400);

        var entity = new City
        {
            GovernorateId = governorateId,
            Name = name.Trim(),
            Description = description,
            SuitableForFamilies = suitableForFamilies,
            SuitableForYouth = suitableForYouth,
            SuitableForKids = suitableForKids,
            CrowdLevel = crowdLevel,
            PriceLevel = priceLevel,
            IsActive = true
        };

        db.Cities.Add(entity);
        await db.SaveChangesAsync();

        var savedUrls = new List<string>();
        var primaryUrl = string.Empty;
        try
        {
            for (var index = 0; index < images.Count; index++)
            {
                var file = images[index];
                var url = await imageStorage.SaveAsync(file.Content, file.FileName, file.ContentType);
                savedUrls.Add(url);
                if (string.IsNullOrWhiteSpace(primaryUrl) || mainImageIndex == index)
                    primaryUrl = url;

                var cityImage = new CityImage
                {
                    CityId = entity.Id,
                    ImageUrl = url,
                    Caption = index == 0 ? name.Trim() : $"{name.Trim()} - {index + 1}",
                    IsMain = mainImageIndex == index || (!mainImageIndex.HasValue && index == 0),
                    SortOrder = index,
                    UploadedByUserId = currentUser.UserId
                };

                db.CityImages.Add(cityImage);
            }

            entity.MainImageUrl = primaryUrl;
            await db.SaveChangesAsync();
            cache.Remove(ActiveCitiesCacheKey);

            var result = await BuildCityDtoAsync(entity.Id);
            return result.Success
                ? ApiResponse<CityDto>.Ok(result.Data!, "تم إنشاء المدينة ورفع الصور", 201)
                : ApiResponse<CityDto>.Fail(result.Message, result.Errors, result.StatusCode);
        }
        catch (InvalidOperationException exception)
        {
            foreach (var url in savedUrls)
                await imageStorage.DeleteAsync(url);

            return ApiResponse<CityDto>.Fail(exception.Message, statusCode: 400);
        }
        catch
        {
            foreach (var url in savedUrls)
                await imageStorage.DeleteAsync(url);

            throw;
        }
    }

    public async Task<ApiResponse<CityDetailsDto>> GetCityDetailsAsync(Guid id)
    {
        var city = await db.Cities
            .Include(x => x.Governorate)
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (city is null || !city.IsActive)
            return ApiResponse<CityDetailsDto>.Fail("المدينة غير موجودة", statusCode: 404);

        var images = city.Images
            .OrderByDescending(x => x.IsMain)
            .ThenBy(x => x.SortOrder)
            .ThenBy(x => x.CreatedAt)
            .Select(x => new CityImageDto(x.Id, x.ImageUrl, x.Caption, x.IsMain, x.SortOrder))
            .ToList();

        return ApiResponse<CityDetailsDto>.Ok(new CityDetailsDto(
            city.Id,
            city.Name,
            city.Governorate!.Name,
            city.Description,
            GetCityMainImageUrl(city),
            city.CrowdLevel,
            city.PriceLevel,
            city.SuitableForFamilies,
            city.SuitableForYouth,
            city.SuitableForKids,
            city.IsActive,
            images));
    }

    public async Task<ApiResponse<List<CityAreaDto>>> GetAreasByCityAsync(Guid cityId)
    {
        var data = await db.CityAreas
            .Where(x => x.CityId == cityId)
            .OrderBy(x => x.Name)
            .Select(x => new CityAreaDto(x.Id, x.CityId, x.Name, x.Description, x.NearBeach, x.CrowdLevel, x.AvgAccommodationPrice))
            .ToListAsync();

        return ApiResponse<List<CityAreaDto>>.Ok(data);
    }

    public async Task<ApiResponse<CityAreaDto>> CreateAreaAsync(CreateCityAreaRequest request)
    {
        if (!await db.Cities.AnyAsync(x => x.Id == request.CityId))
            return ApiResponse<CityAreaDto>.Fail("المدينة غير موجودة", statusCode: 404);

        var entity = new CityArea
        {
            CityId = request.CityId,
            Name = request.Name.Trim(),
            Description = request.Description,
            NearBeach = request.NearBeach,
            CrowdLevel = request.CrowdLevel,
            AvgAccommodationPrice = request.AvgAccommodationPrice
        };

        db.CityAreas.Add(entity);
        await db.SaveChangesAsync();

        return ApiResponse<CityAreaDto>.Ok(new(entity.Id, entity.CityId, entity.Name, entity.Description, entity.NearBeach, entity.CrowdLevel, entity.AvgAccommodationPrice));
    }

    private IQueryable<City> BuildCitiesQuery()
    {
        return db.Cities
            .Include(x => x.Governorate)
            .Where(x => x.IsActive);
    }

    private async Task<ApiResponse<CityDto>> BuildCityDtoAsync(Guid cityId)
    {
        var city = await db.Cities.Include(x => x.Governorate).Include(x => x.Images).FirstOrDefaultAsync(x => x.Id == cityId);
        if (city is null)
            return ApiResponse<CityDto>.Fail("المدينة غير موجودة", statusCode: 404);

        return ApiResponse<CityDto>.Ok(new CityDto(city.Id, city.Name, city.Governorate!.Name, city.Description, GetCityMainImageUrl(city), city.CrowdLevel, city.PriceLevel));
    }

    private string? GetCityMainImageUrl(City city)
    {
        if (city.Images is { Count: > 0 })
        {
            var main = city.Images.FirstOrDefault(x => x.IsMain) ?? city.Images.OrderBy(x => x.SortOrder).FirstOrDefault();
            if (main is not null)
                return main.ImageUrl;
        }

        return city.MainImageUrl;
    }
}
