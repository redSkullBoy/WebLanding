using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebLanding.Migrations
{
    /// <inheritdoc />
    public partial class MergeWhyTitle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE "SiteSettings"
                SET "WhyTitle" = TRIM(
                    COALESCE(TRIM("WhyTitle"), '')
                    || CASE WHEN COALESCE(TRIM("WhyTitleAccent"), '') <> '' THEN ' ' || TRIM("WhyTitleAccent") ELSE '' END
                )
                WHERE COALESCE(TRIM("WhyTitleAccent"), '') <> '';
                """);

            migrationBuilder.DropColumn(
                name: "WhyTitleAccent",
                table: "SiteSettings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WhyTitleAccent",
                table: "SiteSettings",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }
    }
}
