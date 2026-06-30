using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masayef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLookupPlaceTypeClassification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAccommodationType",
                table: "LookupItems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsAttractionType",
                table: "LookupItems",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAccommodationType",
                table: "LookupItems");

            migrationBuilder.DropColumn(
                name: "IsAttractionType",
                table: "LookupItems");
        }
    }
}
