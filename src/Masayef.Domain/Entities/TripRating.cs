using Masayef.Domain.Common;
namespace Masayef.Domain.Entities;
public class TripRating : BaseEntity
{
    public Guid TripExperienceId { get; set; }
    public TripExperience? TripExperience { get; set; }
    public int SeaCleanliness { get; set; }
    public int Prices { get; set; }
    public int CrowdLevel { get; set; }
    public int Safety { get; set; }
    public int Transportation { get; set; }
    public int FamilyFriendly { get; set; }
    public int KidsFriendly { get; set; }
    public int ValueForMoney { get; set; }
    public bool Recommend { get; set; }
    public int YouthFriendly { get; set; }
}
