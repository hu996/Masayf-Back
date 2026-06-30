using Masayef.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masayef.Infrastructure.Migrations;

/// <summary>
/// Repairs databases where the historical search-consent migration was not registered.
/// </summary>
[DbContext(typeof(ApplicationDbContext))]
[Migration("20260625024000_AddMissingTripExperienceSearchConsent")]
public partial class AddMissingTripExperienceSearchConsent : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF COL_LENGTH('dbo.TripExperiences', 'AllowUseInSearch') IS NULL
            BEGIN
                ALTER TABLE [dbo].[TripExperiences]
                ADD [AllowUseInSearch] bit NOT NULL
                    CONSTRAINT [DF_TripExperiences_AllowUseInSearch] DEFAULT CAST(1 AS bit) WITH VALUES;
            END
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Preserve historical consent values when rolling back application code.
    }
}
