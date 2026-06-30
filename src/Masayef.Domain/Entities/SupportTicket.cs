using Masayef.Domain.Common;
using Masayef.Domain.Enums;

namespace Masayef.Domain.Entities;

public class SupportTicket : BaseEntity
{
    public string TicketNumber { get; set; } = string.Empty;
    public SupportTicketType Type { get; set; }
    public SupportTicketStatus Status { get; set; } = SupportTicketStatus.New;
    public SupportTicketPriority Priority { get; set; } = SupportTicketPriority.Normal;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool IsAnonymous { get; set; }
    public bool AllowContactBack { get; set; } = true;
    public Guid? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public ApplicationUser? AssignedToUser { get; set; }
    public DateTime? FirstResponseAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string? AdminSummary { get; set; }

    public ICollection<SupportTicketAttachment> Attachments { get; set; } = new List<SupportTicketAttachment>();
    public ICollection<SupportTicketReply> Replies { get; set; } = new List<SupportTicketReply>();
}
