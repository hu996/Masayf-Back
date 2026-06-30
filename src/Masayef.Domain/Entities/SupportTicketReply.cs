using Masayef.Domain.Common;

namespace Masayef.Domain.Entities;

public class SupportTicketReply : BaseEntity
{
    public Guid SupportTicketId { get; set; }
    public SupportTicket? SupportTicket { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public ApplicationUser? CreatedByUser { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsInternalNote { get; set; }
}
