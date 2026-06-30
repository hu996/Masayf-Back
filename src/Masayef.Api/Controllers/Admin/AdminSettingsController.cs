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
[Authorize(Policy = "AdminPermission:admin.settings.view")]
[Route("api/Admin/Settings")]
public class AdminSettingsController : ControllerBase
{
    private readonly IApplicationDbContext db;

    public AdminSettingsController(IApplicationDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? group, CancellationToken cancellationToken)
    {
        var query = db.AppSettings.AsQueryable();
        if (!string.IsNullOrWhiteSpace(group))
            query = query.Where(x => x.Group == group);

        var items = await query
            .OrderBy(x => x.Group)
            .ThenBy(x => x.Key)
            .Select(x => new AppSettingDto(x.Id, x.Key, x.Value, x.Group, x.Description, x.IsPublic, x.CreatedAt, x.UpdatedAt))
            .ToListAsync(cancellationToken);

        return Ok(ApiResponse<List<AppSettingDto>>.Ok(items));
    }

    [AdminPermissionAuthorize("admin.settings.manage")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateAppSettingRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Key))
            return Ok(ApiResponse<AppSettingDto>.Fail("المفتاح مطلوب", statusCode: 400));

        var key = request.Key.Trim();
        if (await db.AppSettings.AnyAsync(x => x.Key == key, cancellationToken))
            return Ok(ApiResponse<AppSettingDto>.Fail("هذا المفتاح موجود بالفعل"));

        var entity = new AppSetting
        {
            Key = key,
            Value = request.Value,
            Group = request.Group?.Trim(),
            Description = request.Description?.Trim(),
            IsPublic = request.IsPublic
        };

        db.AppSettings.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(ApiResponse<AppSettingDto>.Ok(ToDto(entity), "تمت إضافة الإعداد", 201));
    }

    [AdminPermissionAuthorize("admin.settings.manage")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateAppSettingRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.AppSettings.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
            return Ok(ApiResponse<AppSettingDto>.Fail("الإعداد غير موجود", statusCode: 404));

        var key = request.Key.Trim();
        if (await db.AppSettings.AnyAsync(x => x.Id != id && x.Key == key, cancellationToken))
            return Ok(ApiResponse<AppSettingDto>.Fail("هذا المفتاح موجود بالفعل"));

        entity.Key = key;
        entity.Value = request.Value;
        entity.Group = request.Group?.Trim();
        entity.Description = request.Description?.Trim();
        entity.IsPublic = request.IsPublic;
        await db.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<AppSettingDto>.Ok(ToDto(entity), "تم تحديث الإعداد"));
    }

    [AdminPermissionAuthorize("admin.settings.manage")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var entity = await db.AppSettings.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
            return Ok(ApiResponse<bool>.Fail("الإعداد غير موجود", statusCode: 404));

        db.AppSettings.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(ApiResponse<bool>.Ok(true, "تم حذف الإعداد"));
    }

    private static AppSettingDto ToDto(AppSetting entity)
        => new(entity.Id, entity.Key, entity.Value, entity.Group, entity.Description, entity.IsPublic, entity.CreatedAt, entity.UpdatedAt);
}
