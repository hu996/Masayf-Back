using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masayef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLookupTypeSystemFlag : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSystem",
                table: "LookupTypes",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSystem",
                table: "LookupTypes");
        }
    }
}
