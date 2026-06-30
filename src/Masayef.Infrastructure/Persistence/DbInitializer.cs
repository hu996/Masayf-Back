using Masayef.Domain.Entities;
using Masayef.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Masayef.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext db, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager)
    {
        await db.Database.MigrateAsync();
        await EnsureImageMetadataColumnsAsync(db);
        await EnsureCityImagesTableAsync(db);

        await SeedRolesAndAdminAsync(userManager, roleManager);
        await SeedAdminPermissionsAsync(db);
        await SeedLookupsAsync(db);
        await SeedAppSettingsAsync(db);
        await SeedTravelDataAsync(db);
    }

    private static async Task SeedLookupsAsync(ApplicationDbContext db)
    {
        await EnsureLookupTypeAsync(db, "TripType", "أنواع الرحلات", "Trip Types", 1, new[]
        {
            Item("Family", 1, "عائلية", "Family", "رحلة مناسبة للعائلات", "users", "#0EA5E9", 1),
            Item("Youth", 5, "شبابية", "Youth", "رحلة نشيطة للشباب", "zap", "#F97316", 2),
            Item("Relaxation", 6, "استرخاء", "Relaxation", "رحلة هادئة", "waves", "#14B8A6", 3),
            Item("Budget", 7, "اقتصادية", "Budget", "أفضل قيمة بأقل تكلفة", "wallet", "#22C55E", 4),
            Item("Luxury", 8, "فاخرة", "Luxury", "خيارات أعلى راحة", "gem", "#A855F7", 5),
            Item("Adventure", null, "مغامرة", "Adventure", "أنشطة وتجارب مختلفة", "mountain", "#EF4444", 6),
            Item("Romantic", null, "رومانسية", "Romantic", "رحلة لشخصين", "heart", "#EC4899", 7),
            Item("Friends", 2, "أصدقاء", "Friends", "رحلة مناسبة للأصدقاء", "users-round", "#6366F1", 8),
            Item("Couple", 3, "زوجين", "Couple", "رحلة لشخصين", "heart", "#EC4899", 9),
            Item("Solo", 4, "فردية", "Solo", "رحلة لشخص واحد", "user", "#0D9488", 10),
            Item("CompanyOrGroup", 9, "شركة أو جروب", "Company or group", "رحلة جماعية", "users-round", "#7C3AED", 11)
        });

        await EnsureLookupTypeAsync(db, "AccommodationType", "أنواع الإقامة", "Accommodation Types", 2, new[]
        {
            Item("Hotel", 1, "فندق", "Hotel", null, "building", "#2563EB", 1),
            Item("Chalet", 2, "شاليه", "Chalet", null, "home", "#0D9488", 2),
            Item("Apartment", 3, "شقة", "Apartment", null, "building-2", "#16A34A", 3),
            Item("Villa", 4, "فيلا", "Villa", null, "landmark", "#7C3AED", 4),
            Item("Hostel", null, "هوستل", "Hostel", null, "bed", "#EA580C", 5),
            Item("Resort", null, "منتجع", "Resort", null, "palmtree", "#0891B2", 6),
            Item("Camp", null, "مخيم", "Camp", null, "tent", "#65A30D", 7)
        });

        await EnsureLookupTypeAsync(db, "TransportType", "أنواع المواصلات", "Transport Types", 3, new[]
        {
            Item("Bus", 2, "أتوبيس", "Bus", null, "bus", "#0EA5E9", 1),
            Item("Car", 1, "سيارة", "Car", null, "car", "#22C55E", 2),
            Item("Train", 3, "قطار", "Train", null, "train", "#F59E0B", 3),
            Item("PrivateTransportation", 6, "مواصلات خاصة", "Private Transportation", null, "car-front", "#8B5CF6", 4),
            Item("Plane", 5, "طائرة", "Plane", null, "plane", "#0284C7", 5),
            Item("Boat", null, "مركب", "Boat", null, "ship", "#06B6D4", 6)
        });

        await EnsureLookupTypeAsync(db, "ActivityCategory", "تصنيفات الأنشطة", "Activity Categories", 4, new[]
        {
            Item("Beach", null, "شاطئ", "Beach", null, "waves", "#0EA5E9", 1),
            Item("AquaPark", null, "أكوا بارك", "Aqua Park", null, "droplets", "#06B6D4", 2),
            Item("Historical", null, "تاريخي", "Historical", null, "landmark", "#A16207", 3),
            Item("Nature", null, "طبيعة", "Nature", null, "leaf", "#16A34A", 4),
            Item("Adventure", null, "مغامرة", "Adventure", null, "mountain", "#DC2626", 5),
            Item("Shopping", null, "تسوق", "Shopping", null, "shopping-bag", "#9333EA", 6),
            Item("Food", null, "طعام", "Food", null, "utensils", "#EA580C", 7),
            Item("Nightlife", null, "سهر", "Nightlife", null, "moon", "#4F46E5", 8),
            Item("Family", null, "عائلي", "Family", null, "users", "#0891B2", 9),
            Item("Kids", null, "أطفال", "Kids", null, "baby", "#EC4899", 10),
            Item("Relaxation", null, "استرخاء", "Relaxation", null, "coffee", "#14B8A6", 11),
            Item("Museum", null, "متحف", "Museum", null, "museum", "#64748B", 12),
            Item("BoatTrip", null, "رحلة بحرية", "Boat Trip", null, "ship", "#0284C7", 13)
        });

        await EnsureLookupTypeAsync(db, "PlaceType", "أنواع الأماكن", "Place Types", 5, new[]
        {
            Item("Accommodation", 11, "إقامة", "Accommodation", null, "bed", "#2563EB", 1, isAccommodationType: true),
            Item("Hotel", 6, "فندق", "Hotel", null, "building", "#2563EB", 2, isAccommodationType: true),
            Item("Chalet", 8, "شاليه", "Chalet", null, "home", "#0D9488", 3, isAccommodationType: true),
            Item("Apartment", 7, "شقة", "Apartment", null, "building-2", "#16A34A", 4, isAccommodationType: true),
            Item("Villa", 16, "فيلا", "Villa", null, "landmark", "#7C3AED", 5, isAccommodationType: true),
            Item("Attraction", 12, "معلم/نشاط", "Attraction", null, "map-pin", "#16A34A", 6, isAttractionType: true),
            Item("Restaurant", 2, "مطعم", "Restaurant", null, "utensils", "#EA580C", 7, isAttractionType: true),
            Item("Cafe", 3, "كافيه", "Cafe", null, "coffee", "#A16207", 8, isAttractionType: true),
            Item("Beach", 1, "شاطئ", "Beach", null, "waves", "#0EA5E9", 9, isAttractionType: true),
            Item("AquaPark", 13, "أكوا بارك", "Aqua Park", null, "droplets", "#06B6D4", 10, isAttractionType: true),
            Item("Mall", 14, "مول", "Mall", null, "shopping-bag", "#9333EA", 11, isAttractionType: true),
            Item("Museum", 15, "متحف", "Museum", null, "landmark", "#64748B", 12, isAttractionType: true),
            Item("Activity", 5, "نشاط", "Activity", null, "sparkles", "#F97316", 13, isAttractionType: true),
            Item("Landmark", null, "معلم", "Landmark", null, "map", "#0F766E", 14, isAttractionType: true),
            Item("Park", 9, "حديقة", "Park", null, "trees", "#16A34A", 15, isAttractionType: true),
            Item("Market", 4, "سوق", "Market", null, "store", "#9333EA", 16, isAttractionType: true)
        });

        await EnsureLookupTypeAsync(db, "FoodLevel", "مستويات الأكل", "Food Levels", 6, new[]
        {
            Item("Economic", null, "اقتصادي", "Economic", null, "wallet", "#22C55E", 1),
            Item("Standard", null, "متوسط", "Standard", null, "utensils", "#0EA5E9", 2),
            Item("Comfortable", null, "مريح", "Comfortable", null, "chef-hat", "#8B5CF6", 3),
            Item("Luxury", null, "فاخر", "Luxury", null, "gem", "#A855F7", 4)
        });

        await EnsureLookupTypeAsync(db, "ExpenseCategory", "أنواع المصروفات", "Expense Categories", 7, new[]
        {
            Item("Accommodation", 1, "إقامة", "Accommodation", null, "bed", "#2563EB", 1),
            Item("Transportation", 3, "مواصلات", "Transportation", null, "bus", "#0EA5E9", 2),
            Item("Food", 2, "أكل", "Food", null, "utensils", "#EA580C", 3),
            Item("Activities", 5, "أنشطة", "Activities", null, "sparkles", "#F97316", 4),
            Item("Shopping", 6, "تسوق", "Shopping", null, "shopping-bag", "#9333EA", 5),
            Item("Emergency", 8, "طوارئ", "Emergency", null, "triangle-alert", "#EF4444", 6),
            Item("Other", 7, "أخرى", "Other", null, "circle-ellipsis", "#64748B", 7)
        });

        await EnsureLookupTypeAsync(db, "BudgetLevel", "مستوى الميزانية", "Budget Levels", 8, new[]
        {
            Item("Low", null, "منخفضة", "Low", null, "wallet", "#22C55E", 1),
            Item("Medium", null, "متوسطة", "Medium", null, "badge-dollar-sign", "#0EA5E9", 2),
            Item("High", null, "مرتفعة", "High", null, "banknote", "#F59E0B", 3),
            Item("Luxury", null, "فاخرة", "Luxury", null, "gem", "#A855F7", 4)
        });

        await EnsureLookupTypeAsync(db, "CrowdLevel", "مستوى الزحام", "Crowd Levels", 9, new[]
        {
            Item("Quiet", 1, "هادئ", "Quiet", null, "volume-1", "#22C55E", 1),
            Item("Medium", 3, "متوسط", "Medium", null, "users", "#F59E0B", 2),
            Item("Crowded", 5, "زحمة", "Crowded", null, "users-round", "#EF4444", 3)
        });

        await EnsureLookupTypeAsync(db, "PriceLevel", "مستوى الأسعار", "Price Levels", 10, new[]
        {
            Item("Economic", 1, "اقتصادي", "Economic", null, "wallet", "#22C55E", 1),
            Item("Medium", 3, "متوسط", "Medium", null, "badge-dollar-sign", "#0EA5E9", 2),
            Item("Expensive", 4, "غالي", "Expensive", null, "banknote", "#F59E0B", 3),
            Item("Luxury", 5, "فاخر", "Luxury", null, "gem", "#A855F7", 4)
        });

        await EnsureLookupTypeAsync(db, "ModerationStatus", "حالات المراجعة", "Moderation Statuses", 11, new[]
        {
            Item("Draft", 0, "مسودة", "Draft", null, "file-pen-line", "#64748B", 0),
            Item("Pending", 1, "قيد المراجعة", "Pending", null, "clock", "#F59E0B", 1),
            Item("Approved", 2, "مقبول", "Approved", null, "check", "#22C55E", 2),
            Item("Rejected", 3, "مرفوض", "Rejected", null, "x", "#EF4444", 3),
            Item("Hidden", null, "مخفي", "Hidden", null, "eye-off", "#64748B", 4)
        });

        await EnsureLookupTypeAsync(db, "ScenarioType", "أنواع السيناريوهات", "Scenario Types", 12, new[]
        {
            Item("Economic", 1, "اقتصادي", "Economic", null, "wallet", "#22C55E", 1),
            Item("Standard", 2, "متوسط", "Standard", null, "scale", "#0EA5E9", 2),
            Item("Comfortable", 3, "مريح", "Comfortable", null, "sofa", "#8B5CF6", 3)
        });

        await EnsureLookupTypeAsync(db, "SortOption", "خيارات الترتيب", "Sort Options", 13, new[]
        {
            Item("BestFit", null, "الأفضل مناسبة", "Best Fit", null, "sparkles", "#0EA5E9", 1),
            Item("LowestCost", null, "الأقل تكلفة", "Lowest Cost", null, "arrow-down", "#22C55E", 2),
            Item("HighestRating", null, "الأعلى تقييما", "Highest Rating", null, "star", "#F59E0B", 3),
            Item("MostExperiences", null, "الأكثر تجارب", "Most Experiences", null, "message-square", "#8B5CF6", 4),
            Item("HighestRemainingBudget", null, "أعلى مبلغ متبقي", "Highest Remaining Budget", null, "wallet", "#16A34A", 5)
        });

        await EnsureLookupTypeAsync(db, "ExperienceTransportationType", "وسائل مواصلات التجربة", "Experience Transportation Types", 14, new[]
        {
            Item("PrivateCar", 1, "عربية خاصة", "Private car", null, "car", "#2563EB", 1),
            Item("FriendCar", 2, "عربية مع حد معرفة", "Friend's car", null, "car-front", "#0D9488", 2),
            Item("PublicTransportation", 3, "مواصلات عامة", "Public transportation", null, "bus-front", "#16A34A", 3),
            Item("Bus", 4, "أتوبيس", "Bus", null, "bus", "#16A34A", 4),
            Item("Train", 5, "قطار", "Train", null, "train-front", "#EA580C", 5),
            Item("Flight", 6, "طيران", "Flight", null, "plane", "#0EA5E9", 6),
            Item("TourismCompany", 7, "شركة سياحة", "Tourism company", null, "briefcase", "#7C3AED", 7),
            Item("None", 8, "لم أستخدم مواصلات", "No transportation", null, "map-pin", "#64748B", 8)
        });

        await EnsureLookupTypeAsync(db, "ExperienceAccommodationType", "أنواع سكن التجربة", "Experience Accommodation Types", 15, new[]
        {
            Item("OwnedApartmentOrChalet", 1, "شقة أو شاليه ملك", "Owned apartment or chalet", null, "house", "#2563EB", 1),
            Item("FriendApartmentOrChalet", 2, "شقة أو شاليه عند حد معرفة", "Friend's apartment or chalet", null, "handshake", "#0D9488", 2),
            Item("RentalApartment", 3, "شقة إيجار", "Rental apartment", null, "building-2", "#16A34A", 3),
            Item("RentalChalet", 4, "شاليه إيجار", "Rental chalet", null, "home", "#16A34A", 4),
            Item("Hotel", 5, "فندق", "Hotel", null, "hotel", "#7C3AED", 5),
            Item("Hostel", 6, "هوستل", "Hostel", null, "bed", "#EA580C", 6),
            Item("Camp", 7, "معسكر", "Camp", null, "tent-tree", "#A16207", 7),
            Item("DayTrip", 8, "رحلة يوم واحد بدون مبيت", "Day trip", null, "sun", "#F59E0B", 8),
            Item("TourismCompany", 9, "تابع لشركة سياحة", "Tourism company", null, "briefcase", "#7C3AED", 9)
        });

        await EnsureLookupTypeAsync(db, "ExperienceFoodType", "طرق الأكل في التجربة", "Experience Food Types", 16, new[]
        {
            Item("HomeCooking", 1, "طبخنا في السكن", "Home cooking", null, "cooking-pot", "#16A34A", 1),
            Item("RestaurantsOnly", 2, "مطاعم فقط", "Restaurants only", null, "utensils", "#EA580C", 2),
            Item("Mixed", 3, "طبخ ومطاعم", "Mixed", null, "chef-hat", "#0EA5E9", 3),
            Item("HotelIncluded", 4, "شامل في الفندق", "Included in hotel", null, "hotel", "#7C3AED", 4),
            Item("TourismCompanyIncluded", 5, "شامل في شركة السياحة", "Included by tourism company", null, "briefcase", "#7C3AED", 5),
            Item("NoFoodCost", 6, "لم أصرف على أكل", "No food cost", null, "circle-slash", "#64748B", 6)
        });

        await EnsureLookupTypeAsync(db, "ExperienceActivityType", "أنواع أنشطة التجربة", "Experience Activity Types", 17, new[]
        {
            Item("Beach", 1, "شاطئ", "Beach", null, "waves", "#0EA5E9", 1),
            Item("Boat", 2, "مركب", "Boat", null, "ship", "#2563EB", 2),
            Item("Safari", 3, "سفاري", "Safari", null, "mountain", "#A16207", 3),
            Item("AmusementPark", 4, "ملاهي", "Amusement park", null, "ferris-wheel", "#7C3AED", 4),
            Item("RestaurantOrCafe", 5, "مطعم أو كافيه", "Restaurant or cafe", null, "coffee", "#EA580C", 5),
            Item("TouristAttraction", 6, "مكان سياحي", "Tourist attraction", null, "landmark", "#16A34A", 6),
            Item("DivingOrSnorkeling", 7, "غطس أو سنوركلينج", "Diving or snorkeling", null, "waves", "#06B6D4", 7),
            Item("Other", 8, "أخرى", "Other", null, "circle-ellipsis", "#64748B", 8)
        });

        await EnsureLookupTypeAsync(db, "ExperienceOtherCostType", "أنواع المصاريف الأخرى", "Experience Other Cost Types", 18, new[]
        {
            Item("Gifts", 1, "هدايا", "Gifts", null, "gift", "#7C3AED", 1),
            Item("Shopping", 2, "تسوق", "Shopping", null, "shopping-bag", "#9333EA", 2),
            Item("Outings", 3, "خروجات", "Outings", null, "party-popper", "#EA580C", 3),
            Item("Emergency", 4, "طوارئ", "Emergency", null, "triangle-alert", "#EF4444", 4),
            Item("Parking", 5, "ركنة", "Parking", null, "circle-parking", "#2563EB", 5),
            Item("BeachEquipment", 6, "شمسية أو كراسي بحر", "Beach equipment", null, "umbrella", "#0EA5E9", 6),
            Item("Children", 7, "مصاريف أطفال", "Children expenses", null, "baby", "#16A34A", 7),
            Item("Other", 8, "مصاريف أخرى", "Other", null, "circle-ellipsis", "#64748B", 8)
        });

        await EnsureLookupTypeAsync(db, "CostRange", "نطاقات التكلفة", "Cost Ranges", 19, new[]
        {
            Item("Under500", 1, "أقل من 500 جنيه", "Under EGP 500", null, "wallet", "#22C55E", 1),
            Item("From500To1000", 2, "من 500 إلى 1000 جنيه", "EGP 500 to 1,000", null, "wallet", "#16A34A", 2),
            Item("From1000To2000", 3, "من 1000 إلى 2000 جنيه", "EGP 1,000 to 2,000", null, "banknote", "#0EA5E9", 3),
            Item("From2000To5000", 4, "من 2000 إلى 5000 جنيه", "EGP 2,000 to 5,000", null, "banknote", "#F59E0B", 4),
            Item("Over5000", 5, "أكثر من 5000 جنيه", "Over EGP 5,000", null, "badge-dollar-sign", "#EF4444", 5)
        });

        await EnsureLookupTypeAsync(db, "CostAccuracyType", "دقة التكلفة", "Cost Accuracy Types", 20, new[]
        {
            Item("Exact", 1, "دقيق", "Exact", null, "badge-check", "#16A34A", 1),
            Item("Approximate", 2, "تقريبي", "Approximate", null, "circle-equal", "#F59E0B", 2),
            Item("Range", 3, "لا أتذكر بالضبط", "Range", null, "between-horizontal-start", "#64748B", 3)
        });

        await db.SaveChangesAsync();
    }

    private static async Task SeedRolesAndAdminAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager)
    {
        foreach (var role in new[] { "Admin", "Manager", "Lawyer", "Secretary", "HR", "User", "Moderator", "Owner", "ContentManager" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }

        const string adminEmail = "admin@masayef.local";
        var admin = await userManager.FindByEmailAsync(adminEmail);

        if (admin is null)
        {
            admin = new ApplicationUser
            {
                FullName = "Masayef Admin",
                Email = adminEmail,
                UserName = adminEmail,
                EmailConfirmed = true,
                PhoneNumber = "01000000000"
            };

            await userManager.CreateAsync(admin, "Admin@123456");
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }

    private static async Task SeedAdminPermissionsAsync(ApplicationDbContext db)
    {
        var seeds = new[]
        {
            new PermissionSeed("admin.dashboard.view", "عرض لوحة التحكم", "Dashboard overview", "AdminDashboard", "Overview", "Dashboard", 1, true),

            new PermissionSeed("admin.cities.view", "عرض المدن", "View cities", "AdminCities", "Get", "Location", 10, true),
            new PermissionSeed("admin.cities.create", "إضافة مدينة", "Create city", "AdminCities", "Create", "Location", 20, false),
            new PermissionSeed("admin.cities.edit", "تعديل مدينة", "Edit city", "AdminCities", "Update", "Location", 30, false),
            new PermissionSeed("admin.cities.delete", "حذف مدينة", "Delete city", "AdminCities", "Delete", "Location", 40, false),

            new PermissionSeed("admin.lookups.view", "عرض اللوكابس", "View lookups", "AdminLookups", "SearchTypes", "Lookups", 10, true),
            new PermissionSeed("admin.lookups.create", "إضافة lookup", "Create lookup", "AdminLookups", "CreateType", "Lookups", 20, false),
            new PermissionSeed("admin.lookups.edit", "تعديل lookup", "Edit lookup", "AdminLookups", "UpdateType", "Lookups", 30, false),
            new PermissionSeed("admin.lookups.delete", "حذف lookup", "Delete lookup", "AdminLookups", "DeleteType", "Lookups", 40, false),

            new PermissionSeed("admin.experiences.view", "عرض التجارب", "View experiences", "AdminExperiences", "Pending", "Moderation", 10, true),
            new PermissionSeed("admin.experiences.approve", "الموافقة على التجارب", "Approve experiences", "AdminExperiences", "Approve", "Moderation", 20, false),
            new PermissionSeed("admin.experiences.reject", "رفض التجارب", "Reject experiences", "AdminExperiences", "Reject", "Moderation", 30, false),
            new PermissionSeed("admin.experiences.manage", "إدارة التجارب", "Manage experiences", "AdminExperiences", "Details", "Moderation", 40, false),

            new PermissionSeed("admin.places.view", "عرض الأماكن", "View places", "AdminPlaces", "Get", "Content", 10, true),
            new PermissionSeed("admin.places.create", "إضافة مكان", "Create place", "AdminPlaces", "Create", "Content", 20, false),
            new PermissionSeed("admin.places.edit", "تعديل مكان", "Edit place", "AdminPlaces", "Update", "Content", 30, false),
            new PermissionSeed("admin.places.manageImages", "إدارة صور الأماكن", "Manage place images", "AdminPlaces", "AddImages", "Content", 40, false),
            new PermissionSeed("admin.places.delete", "حذف مكان", "Delete place", "AdminPlaces", "Delete", "Content", 50, false),
            new PermissionSeed("admin.places.moderate", "مراجعة الأماكن", "Moderate places", "AdminPlaces", "Moderate", "Content", 60, false),

            new PermissionSeed("admin.users.view", "عرض مستخدمي الإدارة", "View admin users", "AdminUsers", "Get", "Administration", 10, true),
            new PermissionSeed("admin.users.create", "إضافة مستخدم إدارة", "Create admin user", "AdminUsers", "Create", "Administration", 20, false),
            new PermissionSeed("admin.users.edit", "تعديل مستخدم إدارة", "Edit admin user", "AdminUsers", "Update", "Administration", 30, false),
            new PermissionSeed("admin.users.managePermissions", "إدارة الصلاحيات", "Manage permissions", "AdminPermissions", "Catalog", "Administration", 40, false),

            new PermissionSeed("admin.roles.view", "عرض الأنواع", "View roles", "AdminRoles", "Get", "Administration", 10, true),
            new PermissionSeed("admin.roles.create", "إضافة نوع مستخدم", "Create role", "AdminRoles", "Create", "Administration", 20, false),
            new PermissionSeed("admin.roles.edit", "تعديل نوع مستخدم", "Edit role", "AdminRoles", "Update", "Administration", 30, false),
            new PermissionSeed("admin.roles.delete", "حذف نوع مستخدم", "Delete role", "AdminRoles", "Delete", "Administration", 40, false),
            new PermissionSeed("admin.roles.managePermissions", "إدارة صلاحيات النوع", "Manage role permissions", "AdminRoles", "GetPermissions", "Administration", 50, false),

            new PermissionSeed("admin.settings.view", "عرض الإعدادات", "View settings", "AdminSettings", "Get", "System", 10, true),
            new PermissionSeed("admin.settings.manage", "إدارة الإعدادات", "Manage settings", "AdminSettings", "Create", "System", 20, false),

            new PermissionSeed("admin.priceProfiles.view", "عرض ملفات تكلفة الأكل", "View food profiles", "AdminPriceProfiles", "Get", "System", 10, true),
            new PermissionSeed("admin.priceProfiles.manage", "إدارة ملفات تكلفة الأكل", "Manage food profiles", "AdminPriceProfiles", "Create", "System", 20, false)
        };

        foreach (var seed in seeds)
        {
            var permission = await db.SystemPermissions.FirstOrDefaultAsync(x => x.Code == seed.Code);
            if (permission is null)
            {
                permission = new SystemPermission { Id = Guid.NewGuid(), Code = seed.Code };
                db.SystemPermissions.Add(permission);
            }

            permission.NameAr = seed.NameAr;
            permission.NameEn = seed.NameEn;
            permission.Controller = seed.Controller;
            permission.Action = seed.Action;
            permission.MenuGroup = seed.MenuGroup;
            permission.SortOrder = seed.SortOrder;
            permission.IsMenuItem = seed.IsMenuItem;
            permission.IsActive = true;
        }

        await db.SaveChangesAsync();

        var adminPermissions = await db.SystemPermissions.AsNoTracking().Where(x => x.IsActive).Select(x => x.Id).ToListAsync();
        await SyncRolePermissionsAsync(db, "Admin", adminPermissions);
        await SyncRolePermissionsAsync(db, "Manager", await db.SystemPermissions.Where(x =>
            x.Code != "admin.roles.managePermissions" &&
            x.Code != "admin.users.managePermissions" &&
            x.Code != "admin.settings.manage").Select(x => x.Id).ToListAsync());

        var lawyerCodes = new[] { "admin.dashboard.view", "admin.experiences.view", "admin.experiences.manage", "admin.places.view" };
        await SyncRolePermissionsAsync(db, "Lawyer", await db.SystemPermissions.Where(x => lawyerCodes.Contains(x.Code)).Select(x => x.Id).ToListAsync());

        var secretaryCodes = new[] { "admin.dashboard.view", "admin.cities.view", "admin.lookups.view", "admin.users.view", "admin.places.view" };
        await SyncRolePermissionsAsync(db, "Secretary", await db.SystemPermissions.Where(x => secretaryCodes.Contains(x.Code)).Select(x => x.Id).ToListAsync());

        var hrCodes = new[] { "admin.dashboard.view", "admin.users.view", "admin.users.edit" };
        await SyncRolePermissionsAsync(db, "HR", await db.SystemPermissions.Where(x => hrCodes.Contains(x.Code)).Select(x => x.Id).ToListAsync());
    }

    private static async Task SyncRolePermissionsAsync(ApplicationDbContext db, string roleName, IReadOnlyCollection<Guid> permissionIds)
    {
        var existing = await db.RolePermissions.Where(x => x.RoleName == roleName).ToListAsync();
        if (existing.Count > 0)
            db.RolePermissions.RemoveRange(existing);

        foreach (var permissionId in permissionIds.Distinct())
        {
            db.RolePermissions.Add(new RolePermission
            {
                RoleName = roleName,
                SystemPermissionId = permissionId
            });
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedTravelDataAsync(ApplicationDbContext db)
    {
        var governorates = new Dictionary<string, Governorate>();

        foreach (var name in new[] { "القاهرة", "الإسكندرية", "مطروح", "دمياط", "البحر الأحمر", "جنوب سيناء", "السويس" })
        {
            var governorate = await db.Governorates.FirstOrDefaultAsync(x => x.Name == name);

            if (governorate is null)
            {
                governorate = new Governorate { Name = name };
                db.Governorates.Add(governorate);
            }

            governorates[name] = governorate;
        }

        await db.SaveChangesAsync();

        var citySeeds = new[]
        {
            new CitySeed("الإسكندرية", "الإسكندرية", "مدينة ساحلية كلاسيكية مناسبة للعائلات والرحلات الاقتصادية.", 3, 3, true, true, true),
            new CitySeed("الساحل الشمالي", "مطروح", "شواطئ واسعة وإقامات متنوعة بين الشاليهات والقرى السياحية.", 3, 4, true, true, true),
            new CitySeed("مرسى مطروح", "مطروح", "مياه هادئة وشواطئ مشهورة وتكلفة متوسطة.", 2, 3, true, true, true),
            new CitySeed("رأس البر", "دمياط", "مصيف عائلي هادئ عند التقاء النيل بالبحر.", 2, 2, true, false, true),
            new CitySeed("الغردقة", "البحر الأحمر", "أنشطة بحرية وشعاب مرجانية وإقامات لكل الميزانيات.", 3, 4, true, true, true),
            new CitySeed("شرم الشيخ", "جنوب سيناء", "منتجعات وأنشطة بحرية وتجربة مريحة وفاخرة.", 3, 5, true, true, true),
            new CitySeed("دهب", "جنوب سيناء", "رحلات شبابية واسترخاء وغوص بتكلفة مرنة.", 2, 3, false, true, false),
            new CitySeed("العين السخنة", "السويس", "وجهة قريبة من القاهرة لعطلات قصيرة.", 2, 4, true, true, true)
        };

        foreach (var seed in citySeeds)
        {
            var governorate = governorates[seed.GovernorateName];

            var city = await db.Cities.FirstOrDefaultAsync(x => x.Name == seed.Name && x.GovernorateId == governorate.Id);

            var imageUrl = BuildTestImageUrl($"city-{seed.Name}");
            if (city is null)
            {
                city = new City
                {
                    GovernorateId = governorate.Id,
                    Name = seed.Name,
                    Description = seed.Description,
                    MainImageUrl = imageUrl,
                    CrowdLevel = seed.CrowdLevel,
                    PriceLevel = seed.PriceLevel,
                    SuitableForFamilies = seed.Families,
                    SuitableForYouth = seed.Youth,
                    SuitableForKids = seed.Kids,
                    IsActive = true
                };

                db.Cities.Add(city);
            }
            else if (string.IsNullOrWhiteSpace(city.MainImageUrl) || city.MainImageUrl.Contains("example.com", StringComparison.OrdinalIgnoreCase))
            {
                city.MainImageUrl = imageUrl;
            }

            if (!await db.CityImages.AnyAsync(x => x.CityId == city.Id))
            {
                var seedImages = BuildTestImageSet($"city-{seed.Name}");
                for (var index = 0; index < seedImages.Count; index++)
                {
                    db.CityImages.Add(new CityImage
                    {
                        CityId = city.Id,
                        ImageUrl = seedImages[index],
                        Caption = index == 0 ? seed.Name : $"{seed.Name} - {index + 1}",
                        IsMain = index == 0,
                        SortOrder = index
                    });
                }

                city.MainImageUrl = seedImages.FirstOrDefault();
            }
        }

        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var cairo = governorates["القاهرة"];
        var cities = await db.Cities
            .AsNoTracking()
            .ToDictionaryAsync(x => x.Name);

        foreach (var city in citySeeds.Select(x => cities[x.Name]))
        {
            await EnsureAreaAsync(db, city, "وسط المدينة", "منطقة مناسبة للتنقل والخدمات.", false, 3, 1200);
            await EnsureAreaAsync(db, city, "قريب من البحر", "منطقة مفضلة للإقامة والتمشية.", true, 3, 1800);

            await EnsureFoodAsync(db, city, "Economy", 250);
            await EnsureFoodAsync(db, city, "Standard", 400);
            await EnsureFoodAsync(db, city, "Comfort", 650);

            await EnsureRouteAsync(db, cairo.Id, city.Id, TransportType.Bus, 180, 350, 4);
            await EnsureRouteAsync(db, cairo.Id, city.Id, TransportType.Car, 450, 900, 3);
            await EnsureRouteAsync(db, cairo.Id, city.Id, TransportType.PrivateTransportation, 900, 1800, 3);
        }

        await db.SaveChangesAsync();

        foreach (var city in citySeeds.Select(x => cities[x.Name]))
        {
            var areas = await db.CityAreas
                .Where(x => x.CityId == city.Id)
                .OrderByDescending(x => x.NearBeach)
                .ToListAsync();

            var seaArea = areas.FirstOrDefault(x => x.NearBeach)?.Id;
            var centerArea = areas.FirstOrDefault(x => !x.NearBeach)?.Id;

            await EnsurePlaceAsync(db, city, seaArea, $"{city.Name} فندق العائلة", PlaceType.Hotel, "إقامة مناسبة للعائلات وقريبة من الخدمات.", 1800, 3200, 4, 4.2m, 0, "Hotel", 1800);
            await EnsurePlaceAsync(db, city, seaArea, $"{city.Name} شاليه البحر", PlaceType.Chalet, "شاليه قريب من البحر ومناسب للمجموعات.", 1400, 2600, 6, 4.0m, 0, "Chalet", 1400);
            await EnsurePlaceAsync(db, city, centerArea, $"{city.Name} شقة اقتصادية", PlaceType.Apartment, "اختيار اقتصادي عملي للإقامة.", 800, 1500, 5, 3.7m, 0, "Apartment", 800);
            await EnsurePlaceAsync(db, city, seaArea, $"{city.Name} فيلا مريحة", PlaceType.Villa, "إقامة واسعة ومريحة للرحلات الأعلى ميزانية.", 3500, 6500, 8, 4.6m, 0, "Villa", 3500);

            await EnsurePlaceAsync(db, city, seaArea, $"شاطئ {city.Name} الرئيسي", PlaceType.Beach, "شاطئ مناسب للسباحة والتمشية.", 80, 150, null, 4.3m, 3, "Beach", null);
            await EnsurePlaceAsync(db, city, centerArea, $"مطعم سمك {city.Name}", PlaceType.Restaurant, "مطعم مأكولات بحرية متوسط التكلفة.", 250, 500, null, 4.1m, 2, "Restaurant", null);
            await EnsurePlaceAsync(db, city, centerArea, $"كافيه كورنيش {city.Name}", PlaceType.Cafe, "جلسة هادئة مناسبة للاسترخاء.", 120, 250, null, 4.0m, 1.5m, "Cafe", null);
            await EnsurePlaceAsync(db, city, centerArea, $"مول {city.Name}", PlaceType.Mall, "تسوق ومطاعم وأنشطة خفيفة.", 0, 250, null, 3.9m, 3, "Mall", null);
            await EnsurePlaceAsync(db, city, seaArea, $"أكوا بارك {city.Name}", PlaceType.AquaPark, "نشاط مناسب للعائلات والشباب.", 350, 650, null, 4.4m, 5, "AquaPark", null);
            await EnsurePlaceAsync(db, city, seaArea, $"نشاط بحري {city.Name}", PlaceType.Activity, "رحلة بحرية أو سنوركلينج حسب المدينة.", 450, 900, null, 4.5m, 4, "Activity", null);
        }

        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        foreach (var city in citySeeds.Select(x => cities[x.Name]))
        {
            await EnsureCityPlaceImagesAsync(db, city);
        }

        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
    }

    private static async Task SeedAppSettingsAsync(ApplicationDbContext db)
    {
        await EnsureSettingAsync(db, "Homepage.FeaturedCitiesCount", "6", "Homepage", "Number of featured cities on the landing page", false);
        await EnsureSettingAsync(db, "Homepage.RecentExperiencesCount", "6", "Homepage", "Number of recent experiences on the landing page", false);
        await EnsureSettingAsync(db, "Dashboard.DefaultPeriod", "month", "Dashboard", "Default analytics period", false);
        await EnsureSettingAsync(db, "Moderation.AutoPublishPlaces", "false", "Moderation", "Whether places are published automatically", false);
        await db.SaveChangesAsync();
    }

    private static async Task EnsureSettingAsync(ApplicationDbContext db, string key, string? value, string? group, string? description, bool isPublic)
    {
        try
        {
            if (await db.AppSettings.AnyAsync(x => x.Key == key))
                return;

            db.AppSettings.Add(new AppSetting
            {
                Key = key,
                Value = value,
                Group = group,
                Description = description,
                IsPublic = isPublic
            });
        }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 208)
        {
            // The table is not available yet in the current database.
            // Skip seeding so startup does not crash; the migration will create it on the next update.
        }
    }

    private static async Task EnsureImageMetadataColumnsAsync(ApplicationDbContext db)
    {
        await db.Database.ExecuteSqlRawAsync("""
IF COL_LENGTH('dbo.PlaceImages', 'Caption') IS NULL ALTER TABLE [dbo].[PlaceImages] ADD [Caption] nvarchar(500) NULL;
IF COL_LENGTH('dbo.PlaceImages', 'SortOrder') IS NULL ALTER TABLE [dbo].[PlaceImages] ADD [SortOrder] int NOT NULL CONSTRAINT [DF_PlaceImages_SortOrder] DEFAULT(0);
IF COL_LENGTH('dbo.PlaceImages', 'UploadedByUserId') IS NULL ALTER TABLE [dbo].[PlaceImages] ADD [UploadedByUserId] uniqueidentifier NULL;
IF COL_LENGTH('dbo.TripExperiencePhotos', 'Caption') IS NULL ALTER TABLE [dbo].[TripExperiencePhotos] ADD [Caption] nvarchar(500) NULL;
IF COL_LENGTH('dbo.TripExperiencePhotos', 'SortOrder') IS NULL ALTER TABLE [dbo].[TripExperiencePhotos] ADD [SortOrder] int NOT NULL CONSTRAINT [DF_TripExperiencePhotos_SortOrder] DEFAULT(0);
IF COL_LENGTH('dbo.TripExperiencePhotos', 'UploadedByUserId') IS NULL ALTER TABLE [dbo].[TripExperiencePhotos] ADD [UploadedByUserId] uniqueidentifier NULL;
""");
    }

    private static async Task EnsureCityImagesTableAsync(ApplicationDbContext db)
    {
        await db.Database.ExecuteSqlRawAsync("""
IF OBJECT_ID('dbo.CityImages', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CityImages](
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_CityImages_Id] DEFAULT NEWID(),
        [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_CityImages_CreatedAt] DEFAULT GETUTCDATE(),
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL CONSTRAINT [DF_CityImages_IsDeleted] DEFAULT(0),
        [CityId] uniqueidentifier NOT NULL,
        [ImageUrl] nvarchar(1000) NOT NULL,
        [Caption] nvarchar(500) NULL,
        [IsMain] bit NOT NULL CONSTRAINT [DF_CityImages_IsMain] DEFAULT(0),
        [SortOrder] int NOT NULL CONSTRAINT [DF_CityImages_SortOrder] DEFAULT(0),
        [UploadedByUserId] uniqueidentifier NULL,
        CONSTRAINT [PK_CityImages] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_CityImages_Cities_CityId] FOREIGN KEY([CityId]) REFERENCES [dbo].[Cities] ([Id]) ON DELETE CASCADE
    );

    CREATE UNIQUE INDEX [IX_CityImages_CityId_IsMain] ON [dbo].[CityImages] ([CityId], [IsMain]) WHERE [IsMain] = 1;
    CREATE INDEX [IX_CityImages_CityId_SortOrder] ON [dbo].[CityImages] ([CityId], [SortOrder]);
END
""");
    }

    private static async Task EnsureAreaAsync(ApplicationDbContext db, City city, string name, string description, bool nearBeach, int crowdLevel, decimal avgPrice)
    {
        if (await db.CityAreas.AnyAsync(x => x.CityId == city.Id && x.Name == name))
        {
            return;
        }

        db.CityAreas.Add(new CityArea
        {
            CityId = city.Id,
            Name = name,
            Description = description,
            NearBeach = nearBeach,
            CrowdLevel = crowdLevel,
            AvgAccommodationPrice = avgPrice
        });
    }

    private static async Task EnsureLookupTypeAsync(
       ApplicationDbContext db,
       string code,
       string nameAr,
       string? nameEn,
       int sortOrder,
       IEnumerable<LookupSeedItem> items)
    {
        var lookupTypeId = await db.LookupTypes
            .AsNoTracking()
            .Where(x => x.Code == code)
            .Select(x => x.Id)
            .FirstOrDefaultAsync();

        if (lookupTypeId == Guid.Empty)
        {
            var lookupType = new LookupType
            {
                Id = Guid.NewGuid(),
                Code = code,
                NameAr = nameAr,
                NameEn = nameEn,
                SortOrder = sortOrder,
                IsActive = true,
                IsSystem = true
            };

            db.LookupTypes.Add(lookupType);
            lookupTypeId = lookupType.Id;
        }

        var existingItemCodes = await db.LookupItems
            .AsNoTracking()
            .Where(x => x.LookupTypeId == lookupTypeId)
            .Select(x => x.Code)
            .ToListAsync();

        foreach (var item in items)
        {
            if (existingItemCodes.Contains(item.Code))
            {
                continue;
            }

            db.LookupItems.Add(new LookupItem
            {
                Id = Guid.NewGuid(),
                LookupTypeId = lookupTypeId,
                Code = item.Code,
                NumericValue = item.NumericValue,
                NameAr = item.NameAr,
                NameEn = item.NameEn,
                DescriptionAr = item.DescriptionAr,
                Icon = item.Icon,
                Color = item.Color,
                IsAccommodationType = item.IsAccommodationType,
                IsAttractionType = item.IsAttractionType,
                SortOrder = item.SortOrder,
                IsActive = true,
                IsSystem = true
            });
        }
    }
    private static LookupSeedItem Item(string code, int? numericValue, string nameAr, string? nameEn, string? descriptionAr, string? icon, string? color, int sortOrder, bool isAccommodationType = false, bool isAttractionType = false)
    {
        return new LookupSeedItem(code, numericValue, nameAr, nameEn, descriptionAr, icon, color, sortOrder, isAccommodationType, isAttractionType);
    }

    private static async Task EnsureFoodAsync(ApplicationDbContext db, City city, string level, decimal cost)
    {
        if (await db.FoodCostProfiles.AnyAsync(x => x.CityId == city.Id && x.Level == level))
        {
            return;
        }

        db.FoodCostProfiles.Add(new FoodCostProfile
        {
            CityId = city.Id,
            Level = level,
            CostPerPersonPerDay = cost,
            Notes = "بيانات تجريبية قابلة للتحديث"
        });
    }

    private static async Task EnsureRouteAsync(ApplicationDbContext db, Guid fromGovernorateId, Guid toCityId, TransportType type, decimal minCost, decimal maxCost, decimal hours)
    {
        if (await db.TransportRoutes.AnyAsync(x => x.FromGovernorateId == fromGovernorateId && x.ToCityId == toCityId && x.TransportType == type))
        {
            return;
        }

        db.TransportRoutes.Add(new TransportRoute
        {
            FromGovernorateId = fromGovernorateId,
            ToCityId = toCityId,
            TransportType = type,
            MinCost = minCost,
            MaxCost = maxCost,
            DurationHours = hours,
            Notes = "بيانات تجريبية من القاهرة",
            IsActive = true
        });
    }

    private static async Task EnsurePlaceAsync(
        ApplicationDbContext db,
        City city,
        Guid? areaId,
        string name,
        PlaceType type,
        string description,
        decimal priceFrom,
        decimal priceTo,
        int? capacity,
        decimal rating,
        decimal durationHours,
        string category,
        decimal? pricePerNight)
    {
        if (await db.Places.AnyAsync(x => x.CityId == city.Id && x.Name == name && x.Type == type))
        {
            return;
        }

        db.Places.Add(new Place
        {
            CityId = city.Id,
            AreaId = areaId,
            Name = name,
            Type = type,
            Description = description,
            Address = city.Name,
            PriceFrom = priceFrom,
            PriceTo = priceTo,
            PricePerNight = pricePerNight,
            Capacity = capacity,
            AverageRating = rating,
            DurationHours = durationHours == 0 ? null : durationHours,
            Category = category,
            IsVerified = true,
            Status = ModerationStatus.Approved,
            IsActive = true
        });
    }

    private static async Task EnsureCityPlaceImagesAsync(ApplicationDbContext db, City city)
    {
        var places = await db.Places
            .AsNoTracking()
            .Where(x => x.CityId == city.Id)
            .Select(x => new { x.Id, x.Name })
            .ToListAsync();

        foreach (var place in places)
        {
            var hasImages = await db.PlaceImages.AnyAsync(x => x.PlaceId == place.Id && !string.IsNullOrWhiteSpace(x.ImageUrl));
            if (hasImages)
                continue;

            var baseSeed = BuildSlug($"{city.Name}-{place.Name}");
            var images = BuildTestImageSet(baseSeed);
            for (var index = 0; index < images.Count; index++)
            {
                db.PlaceImages.Add(new PlaceImage
                {
                    PlaceId = place.Id,
                    ImageUrl = images[index],
                    Caption = index == 0 ? place.Name : $"{place.Name} - {index + 1}",
                    IsMain = index == 0,
                    SortOrder = index
                });
            }
        }
    }

    private static string BuildTestImageUrl(string seed)
    {
        return $"https://picsum.photos/seed/{Uri.EscapeDataString(seed)}/1200/800";
    }

    private static List<string> BuildTestImageSet(string seed)
    {
        return new List<string>
        {
            BuildTestImageUrl($"{seed}-1"),
            BuildTestImageUrl($"{seed}-2"),
            BuildTestImageUrl($"{seed}-3")
        };
    }

    private static string BuildSlug(string value)
    {
        var slug = value.Trim().ToLowerInvariant();
        slug = new string(slug.Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray());
        while (slug.Contains("--"))
            slug = slug.Replace("--", "-");
        return slug.Trim('-');
    }

    private sealed record PermissionSeed(string Code, string NameAr, string? NameEn, string Controller, string Action, string? MenuGroup, int SortOrder, bool IsMenuItem);
    private sealed record CitySeed(string Name, string GovernorateName, string Description, int CrowdLevel, int PriceLevel, bool Families, bool Youth, bool Kids);

    private sealed record LookupSeedItem(string Code, int? NumericValue, string NameAr, string? NameEn, string? DescriptionAr, string? Icon, string? Color, int SortOrder, bool IsAccommodationType, bool IsAttractionType);
}
