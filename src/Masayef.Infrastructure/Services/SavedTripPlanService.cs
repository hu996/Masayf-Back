using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Infrastructure.Services;

public class SavedTripPlanService : ISavedTripPlanService
{
    private readonly IApplicationDbContext db;
    private readonly ICurrentUserService currentUser;

    public SavedTripPlanService(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        this.db = db;
        this.currentUser = currentUser;
    }

    public async Task<ApiResponse<SavedTripPlanDto>> SaveAsync(SaveTripPlanRequest request)
    {
        if (currentUser.UserId is null && string.IsNullOrWhiteSpace(request.ClientId))
            return ApiResponse<SavedTripPlanDto>.Fail("الحفظ يتطلب تسجيل الدخول أو إرسال clientId.");

        if (!await db.TripPlans.AnyAsync(x => x.Id == request.TripPlanId))
            return ApiResponse<SavedTripPlanDto>.Fail("الخطة غير موجودة", statusCode: 404);

        var entity = new SavedTripPlan
        {
            UserId = currentUser.UserId,
            ClientId = currentUser.UserId is null ? request.ClientId : null,
            TripPlanId = request.TripPlanId,
            PlanSnapshotJson = request.PlanSnapshotJson
        };

        db.SavedTripPlans.Add(entity);
        await db.SaveChangesAsync();
        return ApiResponse<SavedTripPlanDto>.Ok(ToDto(entity), "تم حفظ الخطة بنجاح");
    }

    public async Task<ApiResponse<List<SavedTripPlanDto>>> GetAsync(string? clientId)
    {
        var query = BuildOwnerQuery(clientId);
        var data = await query.OrderByDescending(x => x.CreatedAt).Select(x => ToDto(x)).ToListAsync();
        return ApiResponse<List<SavedTripPlanDto>>.Ok(data);
    }

    public async Task<ApiResponse<SavedTripPlanDto>> GetByIdAsync(Guid id, string? clientId)
    {
        var entity = await BuildOwnerQuery(clientId).FirstOrDefaultAsync(x => x.Id == id);
        return entity is null
            ? ApiResponse<SavedTripPlanDto>.Fail("الخطة المحفوظة غير موجودة", statusCode: 404)
            : ApiResponse<SavedTripPlanDto>.Ok(ToDto(entity));
    }

    public async Task<ApiResponse<bool>> DeleteAsync(Guid id, string? clientId)
    {
        var entity = await BuildOwnerQuery(clientId).FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
            return ApiResponse<bool>.Fail("الخطة المحفوظة غير موجودة", statusCode: 404);

        db.SavedTripPlans.Remove(entity);
        await db.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "تم حذف الخطة");
    }

    private IQueryable<SavedTripPlan> BuildOwnerQuery(string? clientId)
    {
        if (currentUser.UserId.HasValue)
            return db.SavedTripPlans.Where(x => x.UserId == currentUser.UserId.Value);

        if (!string.IsNullOrWhiteSpace(clientId))
            return db.SavedTripPlans.Where(x => x.ClientId == clientId);

        return db.SavedTripPlans.Where(x => false);
    }

    private static SavedTripPlanDto ToDto(SavedTripPlan entity)
    {
        return new(entity.Id, entity.TripPlanId, entity.PlanSnapshotJson, entity.CreatedAt);
    }
}
