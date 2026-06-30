using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Domain.Enums;
namespace Masayef.Application.Interfaces;
public interface IPlaceService
{
    Task<ApiResponse<List<PlaceDto>>> GetPlacesAsync(Guid? cityId, PlaceType? type, ModerationStatus? status);
    Task<ApiResponse<PagedResult<PlaceSearchResultDto>>> SearchAsync(PlaceSearchRequest request, bool accommodationTypesOnly = false, bool attractionTypesOnly = false);
    Task<ApiResponse<PlaceDetailsDto>> GetDetailsAsync(Guid id, bool accommodationTypesOnly = false, bool attractionTypesOnly = false);
    Task<ApiResponse<PlaceDto>> CreatePlaceAsync(CreatePlaceRequest request);
    Task<ApiResponse<bool>> ApproveAsync(Guid id);
    Task<ApiResponse<bool>> RejectAsync(Guid id, string reason);
    Task<ApiResponse<List<UploadedImageDto>>> AddImagesAsync(Guid id, IReadOnlyList<ImageUploadFile> files, int? mainImageIndex, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<PlaceImageDto>>> GetImagesAsync(Guid placeId, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> UpdateImageAsync(Guid placeId, Guid imageId, UpdatePlaceImageRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> ReorderImagesAsync(Guid placeId, IReadOnlyList<Guid> imageIds, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteImageAsync(Guid placeId, Guid imageId, CancellationToken cancellationToken = default);
    Task<ApiResponse<PlaceReviewDto>> AddOrUpdateReviewAsync(Guid placeId, CreatePlaceReviewRequest request);
    Task<ApiResponse<List<PlaceReviewDto>>> GetReviewsAsync(Guid placeId);
    Task<ApiResponse<bool>> ModerateReviewAsync(Guid reviewId, bool approve);
}
