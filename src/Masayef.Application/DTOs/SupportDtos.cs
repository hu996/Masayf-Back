using Masayef.Application.Common;
using Masayef.Domain.Enums;

namespace Masayef.Application.DTOs;

public record SupportTicketAttachmentDto(Guid Id, string FileName, string ContentType, long FileSize, string FilePath);
public record SupportTicketReplyDto(Guid Id, string Message, bool IsInternalNote, DateTime CreatedAt, string? CreatedByName);
public record SupportTicketListDto(
    Guid Id,
    string TicketNumber,
    SupportTicketType Type,
    SupportTicketStatus Status,
    SupportTicketPriority Priority,
    string Subject,
    string? Category,
    string? FullName,
    string? Email,
    string? Phone,
    bool IsAnonymous,
    bool AllowContactBack,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string? AssignedToName,
    int AttachmentsCount,
    int RepliesCount);

public record SupportTicketDetailsDto(
    Guid Id,
    string TicketNumber,
    SupportTicketType Type,
    SupportTicketStatus Status,
    SupportTicketPriority Priority,
    string Subject,
    string Message,
    string? Category,
    string? FullName,
    string? Email,
    string? Phone,
    bool IsAnonymous,
    bool AllowContactBack,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? FirstResponseAt,
    DateTime? ResolvedAt,
    string? AssignedToName,
    string? AdminSummary,
    IReadOnlyList<SupportTicketAttachmentDto> Attachments,
    IReadOnlyList<SupportTicketReplyDto> Replies);

public record CreateSupportTicketRequest(
    SupportTicketType Type,
    string Subject,
    string Message,
    string? Category,
    string? FullName,
    string? Email,
    string? Phone,
    SupportTicketPriority Priority = SupportTicketPriority.Normal,
    bool AllowContactBack = true,
    bool IsAnonymous = false);

public record CreateSupportTicketResponse(
    Guid Id,
    string TicketNumber,
    SupportTicketStatus Status,
    DateTime CreatedAt);

public class SupportTicketSearchRequest : PaginationRequest
{
    public SupportTicketType? Type { get; set; }
    public SupportTicketStatus? Status { get; set; }
    public SupportTicketPriority? Priority { get; set; }
    public string? Query { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public record UpdateSupportTicketStatusRequest(SupportTicketStatus Status, string? AdminSummary = null);
public record UpdateSupportTicketAssignmentRequest(Guid? AssignedToUserId);
public record ReplyToSupportTicketRequest(string Message, bool IsInternalNote = false);
public record SupportStatsDto(int NewTickets, int InProgressTickets, int ResolvedTickets, int RejectedTickets, int ClosedTickets, int TotalTickets);
