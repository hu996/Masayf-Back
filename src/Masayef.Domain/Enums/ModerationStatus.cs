namespace Masayef.Domain.Enums;
public enum ModerationStatus
{
    Draft = 0,
    Pending = 1,
    PendingReview = Pending,
    Approved = 2,
    Published = Approved,
    Rejected = 3,
    Flagged = 4
}
