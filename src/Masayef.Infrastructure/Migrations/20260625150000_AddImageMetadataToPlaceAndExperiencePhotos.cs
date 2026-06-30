using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masayef.Infrastructure.Migrations
{
    public partial class AddImageMetadataToPlaceAndExperiencePhotos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Caption",
                table: "PlaceImages",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "PlaceImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "UploadedByUserId",
                table: "PlaceImages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Caption",
                table: "TripExperiencePhotos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "TripExperiencePhotos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "UploadedByUserId",
                table: "TripExperiencePhotos",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlaceImages_PlaceId_SortOrder",
                table: "PlaceImages",
                columns: new[] { "PlaceId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_TripExperiencePhotos_TripExperienceId_SortOrder",
                table: "TripExperiencePhotos",
                columns: new[] { "TripExperienceId", "SortOrder" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PlaceImages_PlaceId_SortOrder",
                table: "PlaceImages");

            migrationBuilder.DropIndex(
                name: "IX_TripExperiencePhotos_TripExperienceId_SortOrder",
                table: "TripExperiencePhotos");

            migrationBuilder.DropColumn(
                name: "Caption",
                table: "PlaceImages");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "PlaceImages");

            migrationBuilder.DropColumn(
                name: "UploadedByUserId",
                table: "PlaceImages");

            migrationBuilder.DropColumn(
                name: "Caption",
                table: "TripExperiencePhotos");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "TripExperiencePhotos");

            migrationBuilder.DropColumn(
                name: "UploadedByUserId",
                table: "TripExperiencePhotos");
        }
    }
}
