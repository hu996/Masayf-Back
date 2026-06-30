namespace Masayef.Domain.Enums;

public enum SupportTicketType
{
    Complaint = 1,
    TechnicalIssue = 2,
    Suggestion = 3,
    Inquiry = 4,
    Other = 5
}

public enum SupportTicketStatus
{
    New = 1,
    InProgress = 2,
    Resolved = 3,
    Closed = 4,
    Rejected = 5
}

public enum SupportTicketPriority
{
    Low = 1,
    Normal = 2,
    High = 3,
    Urgent = 4
}
