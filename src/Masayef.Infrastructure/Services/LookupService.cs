using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Masayef.Infrastructure.Services;

public class LookupService : ILookupService
{
    private const string AllLookupsCacheKey = "lookups:all";
    private readonly IApplicationDbContext db;
    private readonly IMemoryCache cache;

    public LookupService(IApplicationDbContext db, IMemoryCache cache)
    {
        this.db = db;
        this.cache = cache;
    }

    public async Task<ApiResponse<List<LookupTypeDto>>> GetTypesAsync()
    {
        var data = await db.LookupTypes
            .Where(x => x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Code)
            .Select(x => new LookupTypeDto(x.Id, x.Code, x.NameAr, x.NameEn, x.SortOrder))
            .ToListAsync();

        return ApiResponse<List<LookupTypeDto>>.Ok(data, "تم جلب البيانات بنجاح");
    }

    public async Task<ApiResponse<List<LookupItemDto>>> GetByTypeAsync(string typeCode)
    {
        var items = await BuildItemsQuery()
            .Where(x => x.LookupType!.Code == typeCode)
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.NameAr)
            .Select(x => ToDto(x))
            .ToListAsync();

        if (items.Count == 0)
            return ApiResponse<List<LookupItemDto>>.Fail("نوع البيانات غير موجود أو غير مفعل", statusCode: 404);

        return ApiResponse<List<LookupItemDto>>.Ok(items, "تم جلب البيانات بنجاح");
    }

    public async Task<ApiResponse<List<LookupGroupDto>>> GetManyAsync(string typeCodes)
    {
        var codes = typeCodes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var groups = await GetGroupsAsync(codes);
        return ApiResponse<List<LookupGroupDto>>.Ok(groups, "تم جلب البيانات بنجاح");
    }

    public async Task<ApiResponse<List<LookupGroupDto>>> GetAllAsync()
    {
        var data = await cache.GetOrCreateAsync(AllLookupsCacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
            return await GetGroupsAsync(null);
        });

        return ApiResponse<List<LookupGroupDto>>.Ok(data ?? new List<LookupGroupDto>(), "تم جلب البيانات بنجاح");
    }

    public async Task<ApiResponse<PagedResult<LookupTypeGridDto>>> SearchTypesAsync(LookupTypeSearchRequest request)
    {
        var query = db.LookupTypes.AsQueryable();
        if (request.IsActive.HasValue) query = query.Where(x => x.IsActive == request.IsActive.Value);
        if (request.IsSystem.HasValue) query = query.Where(x => x.IsSystem == request.IsSystem.Value);
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(x => x.Code.Contains(term) || x.NameAr.Contains(term) || (x.NameEn != null && x.NameEn.Contains(term)));
        }

        query = request.SortBy?.ToLowerInvariant() switch
        {
            "code" => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.Code) : query.OrderBy(x => x.Code),
            "name" => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.NameAr) : query.OrderBy(x => x.NameAr),
            "sortorder" => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.SortOrder) : query.OrderBy(x => x.SortOrder),
            _ => query.OrderBy(x => x.SortOrder).ThenBy(x => x.Code)
        };

        var total = await query.CountAsync();
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new LookupTypeGridDto(x.Id, x.Code, x.NameAr, x.NameEn, x.SortOrder, x.IsActive, x.IsSystem, x.Items.Count(item => !item.IsDeleted)))
            .ToListAsync();

        return ApiResponse<PagedResult<LookupTypeGridDto>>.Ok(new PagedResult<LookupTypeGridDto>
        {
            Items = items,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = total
        });
    }

    public async Task<ApiResponse<LookupTypeGridDto>> GetTypeAsync(Guid id)
    {
        var entity = await db.LookupTypes
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        return entity is null
            ? ApiResponse<LookupTypeGridDto>.Fail("نوع البيانات غير موجود", statusCode: 404)
            : ApiResponse<LookupTypeGridDto>.Ok(ToTypeGridDto(entity));
    }

    public async Task<ApiResponse<LookupTypeGridDto>> CreateTypeAsync(CreateLookupTypeRequest request)
    {
        var code = NormalizeCode(request.Code);
        if (string.IsNullOrWhiteSpace(code))
            return ApiResponse<LookupTypeGridDto>.Fail("الكود مطلوب");

        if (await db.LookupTypes.AnyAsync(x => x.Code == code && !x.IsDeleted))
            return ApiResponse<LookupTypeGridDto>.Fail("نوع البيانات موجود بالفعل");

        var entity = new LookupType
        {
            Code = code,
            NameAr = request.NameAr.Trim(),
            NameEn = request.NameEn?.Trim(),
            SortOrder = request.SortOrder,
            IsActive = request.IsActive,
            IsSystem = false
        };

        db.LookupTypes.Add(entity);
        await db.SaveChangesAsync();
        InvalidateCache();
        return ApiResponse<LookupTypeGridDto>.Ok(ToTypeGridDto(entity), "تم إنشاء نوع البيانات", 201);
    }

    public async Task<ApiResponse<LookupTypeGridDto>> UpdateTypeAsync(Guid id, UpdateLookupTypeRequest request)
    {
        var entity = await db.LookupTypes.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (entity is null)
            return ApiResponse<LookupTypeGridDto>.Fail("نوع البيانات غير موجود", statusCode: 404);
        if (entity.IsSystem)
            return ApiResponse<LookupTypeGridDto>.Fail("لا يمكن تعديل الأنواع الأساسية");

        var code = NormalizeCode(request.Code);
        if (string.IsNullOrWhiteSpace(code))
            return ApiResponse<LookupTypeGridDto>.Fail("الكود مطلوب");

        var duplicate = await db.LookupTypes.AnyAsync(x => x.Id != id && x.Code == code && !x.IsDeleted);
        if (duplicate)
            return ApiResponse<LookupTypeGridDto>.Fail("الكود مستخدم بالفعل");

        entity.Code = code;
        entity.NameAr = request.NameAr.Trim();
        entity.NameEn = request.NameEn?.Trim();
        entity.SortOrder = request.SortOrder;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync();
        InvalidateCache();
        return ApiResponse<LookupTypeGridDto>.Ok(ToTypeGridDto(entity), "تم تحديث نوع البيانات");
    }

    public async Task<ApiResponse<bool>> DeleteTypeAsync(Guid id)
    {
        var entity = await db.LookupTypes.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (entity is null)
            return ApiResponse<bool>.Fail("نوع البيانات غير موجود", statusCode: 404);
        if (entity.IsSystem)
            return ApiResponse<bool>.Fail("لا يمكن حذف الأنواع الأساسية");
        if (entity.Items.Any(x => !x.IsDeleted))
            return ApiResponse<bool>.Fail("احذف العناصر المرتبطة أولاً");

        entity.IsDeleted = true;
        entity.IsActive = false;
        foreach (var item in entity.Items)
        {
            item.IsDeleted = true;
            item.IsActive = false;
        }

        await db.SaveChangesAsync();
        InvalidateCache();
        return ApiResponse<bool>.Ok(true, "تم حذف نوع البيانات");
    }

    public async Task<ApiResponse<PagedResult<LookupItemGridDto>>> SearchItemsAsync(LookupItemSearchRequest request)
    {
        var query = db.LookupItems.Include(x => x.LookupType).Where(x => !x.IsDeleted && !x.LookupType!.IsDeleted);
        if (request.LookupTypeId.HasValue) query = query.Where(x => x.LookupTypeId == request.LookupTypeId.Value);
        if (!string.IsNullOrWhiteSpace(request.LookupTypeCode)) query = query.Where(x => x.LookupType!.Code == request.LookupTypeCode);
        if (request.IsActive.HasValue) query = query.Where(x => x.IsActive == request.IsActive.Value);
        if (request.IsSystem.HasValue) query = query.Where(x => x.IsSystem == request.IsSystem.Value);
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(x => x.Code.Contains(term) || x.NameAr.Contains(term) || (x.NameEn != null && x.NameEn.Contains(term)) || x.LookupType!.NameAr.Contains(term) || x.LookupType!.Code.Contains(term));
        }

        query = request.SortBy?.ToLowerInvariant() switch
        {
            "code" => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.Code) : query.OrderBy(x => x.Code),
            "name" => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.NameAr) : query.OrderBy(x => x.NameAr),
            "sortorder" => request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase) ? query.OrderByDescending(x => x.SortOrder) : query.OrderBy(x => x.SortOrder),
            _ => query.OrderBy(x => x.LookupType!.SortOrder).ThenBy(x => x.SortOrder).ThenBy(x => x.Code)
        };

        var total = await query.CountAsync();
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new LookupItemGridDto(x.Id, x.LookupTypeId, x.LookupType!.Code, x.LookupType!.NameAr, x.Code, x.NumericValue, x.NameAr, x.NameEn, x.DescriptionAr, x.DescriptionEn, x.Icon, x.Color, x.SortOrder, x.IsActive, x.IsSystem, x.IsAccommodationType, x.IsAttractionType))
            .ToListAsync();

        return ApiResponse<PagedResult<LookupItemGridDto>>.Ok(new PagedResult<LookupItemGridDto>
        {
            Items = items,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = total
        });
    }

    public async Task<ApiResponse<LookupItemGridDto>> GetItemAsync(Guid id)
    {
        var entity = await db.LookupItems.Include(x => x.LookupType).FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && !x.LookupType!.IsDeleted);
        return entity is null
            ? ApiResponse<LookupItemGridDto>.Fail("عنصر البيانات غير موجود", statusCode: 404)
            : ApiResponse<LookupItemGridDto>.Ok(ToItemGridDto(entity));
    }

    public async Task<ApiResponse<LookupItemGridDto>> CreateItemAsync(CreateLookupItemRequest request)
    {
        var lookupType = await db.LookupTypes.FirstOrDefaultAsync(x => x.Id == request.LookupTypeId && !x.IsDeleted);
        if (lookupType is null)
            return ApiResponse<LookupItemGridDto>.Fail("نوع البيانات غير موجود", statusCode: 404);

        var code = NormalizeCode(request.Code);
        if (string.IsNullOrWhiteSpace(code))
            return ApiResponse<LookupItemGridDto>.Fail("الكود مطلوب");

        if (await db.LookupItems.AnyAsync(x => x.LookupTypeId == request.LookupTypeId && x.Code == code && !x.IsDeleted))
            return ApiResponse<LookupItemGridDto>.Fail("العنصر موجود بالفعل");

        var entity = new LookupItem
        {
            LookupTypeId = request.LookupTypeId,
            LookupType = lookupType,
            Code = code,
            NumericValue = request.NumericValue,
            NameAr = request.NameAr.Trim(),
            NameEn = request.NameEn?.Trim(),
            DescriptionAr = request.DescriptionAr?.Trim(),
            DescriptionEn = request.DescriptionEn?.Trim(),
            Icon = request.Icon?.Trim(),
            Color = request.Color?.Trim(),
            SortOrder = request.SortOrder,
            IsActive = request.IsActive,
            IsAccommodationType = request.IsAccommodationType,
            IsAttractionType = request.IsAttractionType,
            IsSystem = request.IsSystem
        };

        db.LookupItems.Add(entity);
        await db.SaveChangesAsync();
        InvalidateCache();
        return ApiResponse<LookupItemGridDto>.Ok(ToItemGridDto(entity), "تم إنشاء العنصر", 201);
    }

    public async Task<ApiResponse<LookupItemGridDto>> UpdateItemAsync(Guid id, UpdateLookupItemRequest request)
    {
        var entity = await db.LookupItems.Include(x => x.LookupType).FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (entity is null)
            return ApiResponse<LookupItemGridDto>.Fail("عنصر البيانات غير موجود", statusCode: 404);
        if (entity.IsSystem)
            return ApiResponse<LookupItemGridDto>.Fail("لا يمكن تعديل العناصر الأساسية");
        if (entity.LookupType is null || entity.LookupType.IsDeleted)
            return ApiResponse<LookupItemGridDto>.Fail("نوع البيانات غير موجود", statusCode: 404);

        var lookupType = await db.LookupTypes.FirstOrDefaultAsync(x => x.Id == request.LookupTypeId && !x.IsDeleted);
        if (lookupType is null)
            return ApiResponse<LookupItemGridDto>.Fail("نوع البيانات غير موجود", statusCode: 404);

        var code = NormalizeCode(request.Code);
        if (string.IsNullOrWhiteSpace(code))
            return ApiResponse<LookupItemGridDto>.Fail("الكود مطلوب");

        if (await db.LookupItems.AnyAsync(x => x.Id != id && x.LookupTypeId == request.LookupTypeId && x.Code == code && !x.IsDeleted))
            return ApiResponse<LookupItemGridDto>.Fail("الكود مستخدم بالفعل");

        entity.LookupTypeId = request.LookupTypeId;
        entity.LookupType = lookupType;
        entity.Code = code;
        entity.NumericValue = request.NumericValue;
        entity.NameAr = request.NameAr.Trim();
        entity.NameEn = request.NameEn?.Trim();
        entity.DescriptionAr = request.DescriptionAr?.Trim();
        entity.DescriptionEn = request.DescriptionEn?.Trim();
        entity.Icon = request.Icon?.Trim();
        entity.Color = request.Color?.Trim();
        entity.SortOrder = request.SortOrder;
        entity.IsActive = request.IsActive;
        entity.IsAccommodationType = request.IsAccommodationType;
        entity.IsAttractionType = request.IsAttractionType;
        await db.SaveChangesAsync();
        InvalidateCache();
        return ApiResponse<LookupItemGridDto>.Ok(ToItemGridDto(entity), "تم تحديث العنصر");
    }

    public async Task<ApiResponse<bool>> DeleteItemAsync(Guid id)
    {
        var entity = await db.LookupItems.Include(x => x.LookupType).FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (entity is null)
            return ApiResponse<bool>.Fail("عنصر البيانات غير موجود", statusCode: 404);
        if (entity.IsSystem)
            return ApiResponse<bool>.Fail("لا يمكن حذف العناصر الأساسية");

        entity.IsDeleted = true;
        entity.IsActive = false;
        await db.SaveChangesAsync();
        InvalidateCache();
        return ApiResponse<bool>.Ok(true, "تم حذف العنصر");
    }

    private IQueryable<Domain.Entities.LookupItem> BuildItemsQuery()
    {
        return db.LookupItems
            .Include(x => x.LookupType)
            .Where(x => x.IsActive && !x.IsDeleted && x.LookupType!.IsActive && !x.LookupType.IsDeleted);
    }

    private async Task<List<LookupGroupDto>> GetGroupsAsync(HashSet<string>? codes)
    {
        var query = db.LookupTypes
            .Include(x => x.Items)
            .Where(x => x.IsActive && !x.IsDeleted);

        if (codes is not null && codes.Count > 0)
            query = query.Where(x => codes.Contains(x.Code));

        var types = await query.OrderBy(x => x.SortOrder).ThenBy(x => x.Code).ToListAsync();
        return types.Select(type => new LookupGroupDto(
            type.Code,
            type.NameAr,
            type.NameEn,
            type.Items
                .Where(item => item.IsActive)
                .OrderBy(item => item.SortOrder)
                .ThenBy(item => item.NameAr)
                .Select(item => new LookupItemDto(item.Id, type.Code, item.Code, item.NumericValue, item.NameAr, item.NameEn, item.DescriptionAr, item.DescriptionEn, item.Icon, item.Color, item.SortOrder))
                .ToList()))
            .ToList();
    }

    private static LookupItemDto ToDto(Domain.Entities.LookupItem item)
    {
        return new(item.Id, item.LookupType!.Code, item.Code, item.NumericValue, item.NameAr, item.NameEn, item.DescriptionAr, item.DescriptionEn, item.Icon, item.Color, item.SortOrder);
    }

    private static LookupTypeGridDto ToTypeGridDto(LookupType entity)
    {
        return new(entity.Id, entity.Code, entity.NameAr, entity.NameEn, entity.SortOrder, entity.IsActive, entity.IsSystem, entity.Items.Count(item => !item.IsDeleted));
    }

    private static LookupItemGridDto ToItemGridDto(LookupItem entity)
    {
        return new(entity.Id, entity.LookupTypeId, entity.LookupType!.Code, entity.LookupType.NameAr, entity.Code, entity.NumericValue, entity.NameAr, entity.NameEn, entity.DescriptionAr, entity.DescriptionEn, entity.Icon, entity.Color, entity.SortOrder, entity.IsActive, entity.IsSystem, entity.IsAccommodationType, entity.IsAttractionType);
    }

    private static string NormalizeCode(string? code) => code?.Trim() ?? string.Empty;

    private void InvalidateCache()
    {
        if (cache is MemoryCache memoryCache)
            memoryCache.Compact(0.1);
    }
}
