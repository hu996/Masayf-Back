using Masayef.Api.Authorization;
using Masayef.Application.Common;
using Masayef.Application.DTOs.Admin;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = "AdminPermission:admin.priceProfiles.view")]
[Route("api/Admin/PriceProfiles")]
public class AdminPriceProfilesController : ControllerBase
{
    private readonly IApplicationDbContext db;

    public AdminPriceProfilesController(IApplicationDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] Guid? cityId)
    {
        var query = db.FoodCostProfiles.Include(x => x.City).AsQueryable();
        if (cityId.HasValue) query = query.Where(x => x.CityId == cityId);
        var data = await query.Select(x => new { x.Id, x.CityId, CityName = x.City!.Name, x.Level, x.CostPerPersonPerDay, x.Notes }).ToListAsync();
        return Ok(ApiResponse<object>.Ok(data));
    }

    [AdminPermissionAuthorize("admin.priceProfiles.manage")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateFoodCostProfileRequest request)
    {
        if (!await db.Cities.AnyAsync(x => x.Id == request.CityId))
            return Ok(ApiResponse<bool>.Fail("المدينة غير موجودة", statusCode: 404));

        var entity = new FoodCostProfile { CityId = request.CityId, Level = request.Level, CostPerPersonPerDay = request.CostPerPersonPerDay, Notes = request.Notes };
        db.FoodCostProfiles.Add(entity);
        await db.SaveChangesAsync();
        return Ok(ApiResponse<Guid>.Ok(entity.Id, "تم إضافة ملف السعر"));
    }

    [AdminPermissionAuthorize("admin.priceProfiles.manage")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateFoodCostProfileRequest request)
    {
        var entity = await db.FoodCostProfiles.FindAsync(id);
        if (entity is null)
            return Ok(ApiResponse<bool>.Fail("ملف السعر غير موجود", statusCode: 404));

        entity.Level = request.Level;
        entity.CostPerPersonPerDay = request.CostPerPersonPerDay;
        entity.Notes = request.Notes;
        await db.SaveChangesAsync();
        return Ok(ApiResponse<bool>.Ok(true, "تم تحديث ملف السعر"));
    }
}
