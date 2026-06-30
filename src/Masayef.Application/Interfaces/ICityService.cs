using Masayef.Application.Common;
using Masayef.Application.DTOs;
namespace Masayef.Application.Interfaces;
public interface ICityService
{
    Task<ApiResponse<List<GovernorateDto>>> GetGovernoratesAsync();
    Task<ApiResponse<GovernorateDto>> CreateGovernorateAsync(CreateGovernorateRequest request);
    Task<ApiResponse<List<CityDto>>> GetCitiesAsync();
    Task<ApiResponse<PagedResult<CityDto>>> SearchCitiesAsync(PaginationRequest request);
    Task<ApiResponse<CityDto>> GetCityByIdAsync(Guid id);
    Task<ApiResponse<CityDto>> CreateCityAsync(CreateCityRequest request);
    Task<ApiResponse<CityDto>> CreateCityWithImagesAsync(
        Guid governorateId,
        string name,
        string description,
        bool suitableForFamilies,
        bool suitableForYouth,
        bool suitableForKids,
        int crowdLevel,
        int priceLevel,
        IReadOnlyList<ImageUploadFile> images,
        int? mainImageIndex = null);
    Task<ApiResponse<CityDetailsDto>> GetCityDetailsAsync(Guid id);
    Task<ApiResponse<List<CityAreaDto>>> GetAreasByCityAsync(Guid cityId);
    Task<ApiResponse<CityAreaDto>> CreateAreaAsync(CreateCityAreaRequest request);
}
