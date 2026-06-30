using Masayef.Api.Authorization;
using Masayef.Application.Common;
using Masayef.Application.DTOs.Admin;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Masayef.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = "AdminPermission:admin.places.view")]
[Route("api/Admin/Places")]
public class AdminPlacesController : ControllerBase
{
    private readonly IApplicationDbContext db;
    private readonly IPlaceService placeService;

    public AdminPlacesController(IApplicationDbContext db, IPlaceService placeService)
    {
        this.db = db;
        this.placeService = placeService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] Guid? cityId, [FromQuery] PlaceType? type)
    {
        var query = db.Places.Include(x => x.City).Include(x => x.Area).AsQueryable();
        if (cityId.HasValue) query = query.Where(x => x.CityId == cityId);
        if (type.HasValue) query = query.Where(x => x.Type == type);
        var data = await query.OrderBy(x => x.Name).Select(x => new PlaceDto(x.Id, x.CityId, x.City!.Name, x.AreaId, x.Area != null ? x.Area.Name : null, x.Name, x.Type, x.Description, x.PriceFrom, x.PriceTo, x.IsVerified, x.Status)).ToListAsync();
        return Ok(ApiResponse<List<PlaceDto>>.Ok(data));
    }

    [AdminPermissionAuthorize("admin.places.create")]
    [HttpPost]
    public async Task<IActionResult> Create(CreatePlaceRequest request)
    {
        if (!await db.Cities.AnyAsync(x => x.Id == request.CityId))
            return Ok(ApiResponse<bool>.Fail("المدينة غير موجودة", statusCode: 404));

        var entity = new Place { CityId = request.CityId, AreaId = request.AreaId, Name = request.Name, Type = request.Type, Description = request.Description, Address = request.Address, Latitude = request.Latitude, Longitude = request.Longitude, PriceFrom = request.PriceFrom, PriceTo = request.PriceTo, IsActive = true, IsVerified = true, Status = ModerationStatus.Approved };
        db.Places.Add(entity);
        await db.SaveChangesAsync();
        return Ok(ApiResponse<Guid>.Ok(entity.Id, "تم إضافة المكان"));
    }

    [AdminPermissionAuthorize("admin.places.edit")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdatePlaceRequest request)
    {
        var entity = await db.Places.FindAsync(id);
        if (entity is null)
            return Ok(ApiResponse<bool>.Fail("المكان غير موجود", statusCode: 404));

        entity.CityId = request.CityId;
        entity.AreaId = request.AreaId;
        entity.Name = request.Name;
        entity.Type = request.Type;
        entity.Description = request.Description;
        entity.Address = request.Address;
        entity.Latitude = request.Latitude;
        entity.Longitude = request.Longitude;
        entity.PriceFrom = request.PriceFrom;
        entity.PriceTo = request.PriceTo;
        entity.PricePerNight = request.PricePerNight;
        entity.Capacity = request.Capacity;
        entity.AverageRating = request.AverageRating;
        entity.DurationHours = request.DurationHours;
        entity.Category = request.Category;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync();
        return Ok(ApiResponse<bool>.Ok(true, "تم تحديث المكان"));
    }

    [AdminPermissionAuthorize("admin.places.manageImages")]
    [HttpPost("{id:guid}/Images")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(52_428_800)]
    public async Task<IActionResult> AddImages(Guid id, [FromForm] List<IFormFile> files, [FromForm] int? mainImageIndex, CancellationToken cancellationToken)
    {
        var streams = files.Select(x => x.OpenReadStream()).ToList();
        try
        {
            var uploads = files.Select((file, index) => new ImageUploadFile(streams[index], file.FileName, file.ContentType, file.Length)).ToList();
            return Ok(await placeService.AddImagesAsync(id, uploads, mainImageIndex, cancellationToken));
        }
        finally { foreach (var stream in streams) await stream.DisposeAsync(); }
    }

    [AdminPermissionAuthorize("admin.places.manageImages")]
    [HttpGet("{id:guid}/Images")]
    public async Task<IActionResult> GetImages(Guid id, CancellationToken cancellationToken)
        => Ok(await placeService.GetImagesAsync(id, cancellationToken));

    [AdminPermissionAuthorize("admin.places.manageImages")]
    [HttpPut("{placeId:guid}/Images/{imageId:guid}")]
    public async Task<IActionResult> UpdateImage(Guid placeId, Guid imageId, UpdatePlaceImageRequest request, CancellationToken cancellationToken)
        => Ok(await placeService.UpdateImageAsync(placeId, imageId, request, cancellationToken));

    [AdminPermissionAuthorize("admin.places.manageImages")]
    [HttpPut("{placeId:guid}/Images/Reorder")]
    public async Task<IActionResult> ReorderImages(Guid placeId, ImageOrderRequest request, CancellationToken cancellationToken)
        => Ok(await placeService.ReorderImagesAsync(placeId, request.ImageIds, cancellationToken));

    [AdminPermissionAuthorize("admin.places.manageImages")]
    [HttpDelete("{placeId:guid}/Images/{imageId:guid}")]
    public async Task<IActionResult> DeleteImage(Guid placeId, Guid imageId, CancellationToken cancellationToken) => Ok(await placeService.DeleteImageAsync(placeId, imageId, cancellationToken));

    [AdminPermissionAuthorize("admin.places.delete")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var entity = await db.Places.FindAsync(id);
        if (entity is null)
            return Ok(ApiResponse<bool>.Fail("المكان غير موجود", statusCode: 404));

        entity.IsActive = false;
        await db.SaveChangesAsync();
        return Ok(ApiResponse<bool>.Ok(true, "تم إيقاف المكان"));
    }
}
