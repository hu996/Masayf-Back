using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Masayef.Infrastructure.Persistence;

#nullable disable

namespace Masayef.Infrastructure.Migrations;

/// <summary>
/// Repairs databases created before LookupItem.IsSystem was added to the model.
/// The conditional SQL is safe for new databases where the column already exists.
/// </summary>
[DbContext(typeof(ApplicationDbContext))]
[Migration("20260625023000_AddMissingLookupSystemFlags")]
public partial class AddMissingLookupItemSystemFlag : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF COL_LENGTH('dbo.LookupTypes', 'IsSystem') IS NULL
            BEGIN
                ALTER TABLE [dbo].[LookupTypes]
                ADD [IsSystem] bit NOT NULL
                    CONSTRAINT [DF_LookupTypes_IsSystem] DEFAULT CAST(1 AS bit) WITH VALUES;
            END

            IF COL_LENGTH('dbo.LookupItems', 'IsSystem') IS NULL
            BEGIN
                ALTER TABLE [dbo].[LookupItems]
                ADD [IsSystem] bit NOT NULL
                    CONSTRAINT [DF_LookupItems_IsSystem] DEFAULT CAST(1 AS bit) WITH VALUES;
            END
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Deliberately no-op: dropping a production compatibility column can lose data.
    }
}
