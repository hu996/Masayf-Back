using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masayef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SmartConditionalExperienceForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "YouthFriendly",
                table: "TripRatings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "BestThing",
                table: "TripExperiences",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostAccuracyType",
                table: "TripExperiences",
                type: "int",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.AddColumn<decimal>(
                name: "CostDifference",
                table: "TripExperiences",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "HasPaidActivities",
                table: "TripExperiences",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "NightsCount",
                table: "TripExperiences",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "RecommendToOthers",
                table: "TripExperiences",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalAccommodationCost",
                table: "TripExperiences",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalActivitiesCost",
                table: "TripExperiences",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalFoodCost",
                table: "TripExperiences",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalOtherCost",
                table: "TripExperiences",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalTransportationCost",
                table: "TripExperiences",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "TripMonth",
                table: "TripExperiences",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TripYear",
                table: "TripExperiences",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "UserReportedTotalCost",
                table: "TripExperiences",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "WorstThing",
                table: "TripExperiences",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AreaName",
                table: "TripAccommodations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CleaningFees",
                table: "TripAccommodations",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ContributionCost",
                table: "TripAccommodations",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostRange",
                table: "TripAccommodations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IncludesBreakfast",
                table: "TripAccommodations",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproximate",
                table: "TripAccommodations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PeopleCount",
                table: "TripAccommodations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PlaceName",
                table: "TripAccommodations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ServiceCost",
                table: "TripAccommodations",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "UtilitiesCost",
                table: "TripAccommodations",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ExperienceActivities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripExperienceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActivityName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActivityType = table.Column<int>(type: "int", nullable: false),
                    PricePerPerson = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PeopleCount = table.Column<int>(type: "int", nullable: false),
                    TimesCount = table.Column<int>(type: "int", nullable: false),
                    TotalCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsApproximate = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperienceActivities_TripExperiences_TripExperienceId",
                        column: x => x.TripExperienceId,
                        principalTable: "TripExperiences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExperienceFoods",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripExperienceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FoodType = table.Column<int>(type: "int", nullable: false),
                    AverageCostPerDay = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    DaysCount = table.Column<int>(type: "int", nullable: true),
                    PeopleCount = table.Column<int>(type: "int", nullable: true),
                    ExtraFoodCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    TotalCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CostRange = table.Column<int>(type: "int", nullable: true),
                    IsApproximate = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceFoods", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperienceFoods_TripExperiences_TripExperienceId",
                        column: x => x.TripExperienceId,
                        principalTable: "TripExperiences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExperienceOtherCosts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripExperienceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CostName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CostType = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsApproximate = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceOtherCosts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperienceOtherCosts_TripExperiences_TripExperienceId",
                        column: x => x.TripExperienceId,
                        principalTable: "TripExperiences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExperienceTransportations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripExperienceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransportationType = table.Column<int>(type: "int", nullable: false),
                    FromLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PricePerPerson = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    PeopleCount = table.Column<int>(type: "int", nullable: true),
                    IsRoundTrip = table.Column<bool>(type: "bit", nullable: true),
                    FuelCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    TollCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    ParkingCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    RoadExtraCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    ContributionCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    TotalCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CostRange = table.Column<int>(type: "int", nullable: true),
                    IsApproximate = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceTransportations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperienceTransportations_TripExperiences_TripExperienceId",
                        column: x => x.TripExperienceId,
                        principalTable: "TripExperiences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceActivities_TripExperienceId",
                table: "ExperienceActivities",
                column: "TripExperienceId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceFoods_TripExperienceId",
                table: "ExperienceFoods",
                column: "TripExperienceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceOtherCosts_TripExperienceId",
                table: "ExperienceOtherCosts",
                column: "TripExperienceId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceTransportations_TripExperienceId",
                table: "ExperienceTransportations",
                column: "TripExperienceId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExperienceActivities");

            migrationBuilder.DropTable(
                name: "ExperienceFoods");

            migrationBuilder.DropTable(
                name: "ExperienceOtherCosts");

            migrationBuilder.DropTable(
                name: "ExperienceTransportations");

            migrationBuilder.DropColumn(
                name: "YouthFriendly",
                table: "TripRatings");

            migrationBuilder.DropColumn(
                name: "BestThing",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "CostAccuracyType",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "CostDifference",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "HasPaidActivities",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "NightsCount",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "RecommendToOthers",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "TotalAccommodationCost",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "TotalActivitiesCost",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "TotalFoodCost",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "TotalOtherCost",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "TotalTransportationCost",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "TripMonth",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "TripYear",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "UserReportedTotalCost",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "WorstThing",
                table: "TripExperiences");

            migrationBuilder.DropColumn(
                name: "AreaName",
                table: "TripAccommodations");

            migrationBuilder.DropColumn(
                name: "CleaningFees",
                table: "TripAccommodations");

            migrationBuilder.DropColumn(
                name: "ContributionCost",
                table: "TripAccommodations");

            migrationBuilder.DropColumn(
                name: "CostRange",
                table: "TripAccommodations");

            migrationBuilder.DropColumn(
                name: "IncludesBreakfast",
                table: "TripAccommodations");

            migrationBuilder.DropColumn(
                name: "IsApproximate",
                table: "TripAccommodations");

            migrationBuilder.DropColumn(
                name: "PeopleCount",
                table: "TripAccommodations");

            migrationBuilder.DropColumn(
                name: "PlaceName",
                table: "TripAccommodations");

            migrationBuilder.DropColumn(
                name: "ServiceCost",
                table: "TripAccommodations");

            migrationBuilder.DropColumn(
                name: "UtilitiesCost",
                table: "TripAccommodations");
        }
    }
}
