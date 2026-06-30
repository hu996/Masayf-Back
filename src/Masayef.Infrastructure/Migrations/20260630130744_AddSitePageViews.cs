using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masayef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSitePageViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SitePageViews",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VisitorKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PageKey = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PageTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Path = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Referrer = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SitePageViews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SitePageViews_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SitePageViews_PageKey_CreatedAt",
                table: "SitePageViews",
                columns: new[] { "PageKey", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SitePageViews_UserId",
                table: "SitePageViews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SitePageViews_VisitorKey_CreatedAt",
                table: "SitePageViews",
                columns: new[] { "VisitorKey", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SitePageViews");
        }
    }
}
