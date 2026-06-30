using Masayef.Domain.Common;
using Masayef.Domain.Enums;
namespace Masayef.Domain.Entities;
public class TripExpenseItem : BaseEntity
{
    public Guid TripExperienceId { get; set; }
    public TripExperience? TripExperience { get; set; }
    public ExpenseCategory Category { get; set; }
    public decimal Amount { get; set; }
    public string? Note { get; set; }
}
