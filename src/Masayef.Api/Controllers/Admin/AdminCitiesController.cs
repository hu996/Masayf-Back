using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.DTOs.Admin;
using Masayef.Application.Interfaces;
using Masayef.Api.Authorization;
using Masayef.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Masayef.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = "AdminPermission:admin.cities.view")]
[Route("api/Admin/Cities")]
public class AdminCitiesController : ControllerBase
{
    private const string ActiveCitiesCacheKey = "cities:active";

    private readonly IApplicationDbContext db;
    private readonly IMemoryCache cache;
    private readonly ICityService cityService;

    public AdminCitiesController(IApplicationDbContext db, IMemoryCache cache, ICityService cityService)
    {
        this.db = db;
        this.cache = cache;
        this.cityService = cityService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
        => Ok(await cityService.GetCitiesAsync());

    [AdminPermissionAuthorize("admin.cities.create")]
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] CreateCityMultipartRequest request)
    {
        if (request.Photos is null || request.Photos.Count == 0)
            return Ok(ApiResponse<CityDto>.Fail("يجب رفع صورة واحدة على الأقل", statusCode: 400));

        var uploads = request.Photos
            .Select(file => new ImageUploadFile(file.OpenReadStream(), file.FileName, file.ContentType ?? "application/octet-stream", file.Length))
            .ToList();

        return Ok(await cityService.CreateCityWithImagesAsync(
            request.GovernorateId,
            request.Name,
            request.Description,
            request.SuitableForFamilies,
            request.SuitableForYouth,
            request.SuitableForKids,
            request.CrowdLevel,
            request.PriceLevel,
            uploads,
            request.MainImageIndex));
    }

    [AdminPermissionAuthorize("admin.cities.edit")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateCityRequest request)
    {
        var entity = await db.Cities.FindAsync(id);
        if (entity is null)
            return Ok(ApiResponse<bool>.Fail("City not found", statusCode: 404));

        entity.Name = request.Name;
        entity.Description = request.Description;
        entity.MainImageUrl = request.MainImageUrl;
        entity.SuitableForFamilies = request.SuitableForFamilies;
        entity.SuitableForYouth = request.SuitableForYouth;
        entity.SuitableForKids = request.SuitableForKids;
        entity.CrowdLevel = request.CrowdLevel;
        entity.PriceLevel = request.PriceLevel;
        entity.IsActive = request.IsActive;

        await db.SaveChangesAsync();
        cache.Remove(ActiveCitiesCacheKey);
        return Ok(ApiResponse<bool>.Ok(true, "City updated"));
    }

    [AdminPermissionAuthorize("admin.cities.delete")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var entity = await db.Cities.FindAsync(id);
        if (entity is null)
            return Ok(ApiResponse<bool>.Fail("City not found", statusCode: 404));

        entity.IsActive = false;
        await db.SaveChangesAsync();
        cache.Remove(ActiveCitiesCacheKey);
        return Ok(ApiResponse<bool>.Ok(true, "City deactivated"));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(await cityService.GetCityDetailsAsync(id));
}

public sealed record CreateCityMultipartRequest(
    Guid GovernorateId,
    string Name,
    string Description,
    bool SuitableForFamilies,
    bool SuitableForYouth,
    bool SuitableForKids,
    int CrowdLevel,
    int PriceLevel,
    int? MainImageIndex,
    List<IFormFile> Photos);
