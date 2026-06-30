using Masayef.Application.Common;
using Masayef.Application.DTOs;

namespace Masayef.Application.Interfaces;

public interface ISupportTicketService
{
    Task<ApiResponse<CreateSupportTicketResponse>> CreateAsync(CreateSupportTicketRequest request, IReadOnlyList<UploadedFileInput> attachments, CancellationToken cancellationToken = default);
    Task<ApiResponse<PagedResult<SupportTicketListDto>>> GetAsync(SupportTicketSearchRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<SupportTicketDetailsDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> UpdateStatusAsync(Guid id, UpdateSupportTicketStatusRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> AssignAsync(Guid id, UpdateSupportTicketAssignmentRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<SupportTicketReplyDto>> ReplyAsync(Guid id, ReplyToSupportTicketRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ApiResponse<SupportStatsDto>> GetStatsAsync(CancellationToken cancellationToken = default);
}
