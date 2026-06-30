using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Domain.Enums;
namespace Masayef.Application.Interfaces;
public interface ITripExperienceService
{
    Task<ApiResponse<TripExperienceDto>> CreateAsync(CreateTripExperienceRequest request);
    Task<ApiResponse<List<TripExperienceDto>>> GetAsync(Guid? cityId, ModerationStatus? status);
    Task<ApiResponse<PagedResult<TripExperienceDto>>> SearchAsync(TripExperienceSearchRequest request);
    Task<ApiResponse<TripExperienceDetailsDto>> GetDetailsAsync(Guid id);
    Task<ApiResponse<List<TripExperienceDto>>> GetPendingAsync();
    Task<ApiResponse<bool>> ApproveAsync(Guid id);
    Task<ApiResponse<bool>> RejectAsync(Guid id, string reason);
    Task<ApiResponse<List<UploadedImageDto>>> AddPhotosAsync(Guid id, IReadOnlyList<ImageUploadFile> files, int? coverImageIndex, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<TripExperiencePhotoDto>>> GetPhotosAsync(Guid experienceId, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> UpdatePhotoAsync(Guid experienceId, Guid photoId, UpdateTripExperiencePhotoRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> ReorderPhotosAsync(Guid experienceId, IReadOnlyList<Guid> photoIds, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeletePhotoAsync(Guid experienceId, Guid photoId, CancellationToken cancellationToken = default);
    Task<ApiResponse<SmartExperienceDto>> CreateDraftAsync(SaveExperienceDraftRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<SmartExperienceDto>> UpdateDraftAsync(Guid id, SaveExperienceDraftRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<SmartExperienceDto>> SubmitForReviewAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ApiResponse<SmartExperienceDto>> GetMyExperienceAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<SmartExperienceDto>>> GetMyExperiencesAsync(CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteDraftAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ApiResponse<SmartExperienceDto>> GetPublishedExperienceAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ApiResponse<SmartExperienceDto>> GetForReviewAsync(Guid id, CancellationToken cancellationToken = default);
}
