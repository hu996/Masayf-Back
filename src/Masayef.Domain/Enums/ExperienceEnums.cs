namespace Masayef.Domain.Enums;

public enum CostAccuracyType { Exact = 1, Approximate = 2, Range = 3 }
public enum CostRange { Under500 = 1, From500To1000 = 2, From1000To2000 = 3, From2000To5000 = 4, Over5000 = 5 }

public enum ExperienceTransportationType
{
    PrivateCar = 1,
    FriendCar = 2,
    PublicTransportation = 3,
    Bus = 4,
    Train = 5,
    Flight = 6,
    TourismCompany = 7,
    None = 8
}

public enum ExperienceAccommodationType
{
    OwnedApartmentOrChalet = 1,
    FriendApartmentOrChalet = 2,
    RentalApartment = 3,
    RentalChalet = 4,
    Hotel = 5,
    Hostel = 6,
    Camp = 7,
    DayTrip = 8,
    TourismCompany = 9
}

public enum ExperienceFoodType
{
    HomeCooking = 1,
    RestaurantsOnly = 2,
    Mixed = 3,
    HotelIncluded = 4,
    TourismCompanyIncluded = 5,
    NoFoodCost = 6
}

public enum ExperienceActivityType
{
    Beach = 1,
    Boat = 2,
    Safari = 3,
    AmusementPark = 4,
    RestaurantOrCafe = 5,
    TouristAttraction = 6,
    DivingOrSnorkeling = 7,
    Other = 8
}

public enum ExperienceOtherCostType
{
    Gifts = 1,
    Shopping = 2,
    Outings = 3,
    Emergency = 4,
    Parking = 5,
    BeachEquipment = 6,
    Children = 7,
    Other = 8
}
