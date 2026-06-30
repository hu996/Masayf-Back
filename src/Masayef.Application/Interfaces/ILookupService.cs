using Masayef.Application.Common;
using Masayef.Application.DTOs;

namespace Masayef.Application.Interfaces;

public interface ILookupService
{
    Task<ApiResponse<List<LookupTypeDto>>> GetTypesAsync();
    Task<ApiResponse<List<LookupItemDto>>> GetByTypeAsync(string typeCode);
    Task<ApiResponse<List<LookupGroupDto>>> GetManyAsync(string typeCodes);
    Task<ApiResponse<List<LookupGroupDto>>> GetAllAsync();
    Task<ApiResponse<PagedResult<LookupTypeGridDto>>> SearchTypesAsync(LookupTypeSearchRequest request);
    Task<ApiResponse<LookupTypeGridDto>> GetTypeAsync(Guid id);
    Task<ApiResponse<LookupTypeGridDto>> CreateTypeAsync(CreateLookupTypeRequest request);
    Task<ApiResponse<LookupTypeGridDto>> UpdateTypeAsync(Guid id, UpdateLookupTypeRequest request);
    Task<ApiResponse<bool>> DeleteTypeAsync(Guid id);
    Task<ApiResponse<PagedResult<LookupItemGridDto>>> SearchItemsAsync(LookupItemSearchRequest request);
    Task<ApiResponse<LookupItemGridDto>> GetItemAsync(Guid id);
    Task<ApiResponse<LookupItemGridDto>> CreateItemAsync(CreateLookupItemRequest request);
    Task<ApiResponse<LookupItemGridDto>> UpdateItemAsync(Guid id, UpdateLookupItemRequest request);
    Task<ApiResponse<bool>> DeleteItemAsync(Guid id);
}
