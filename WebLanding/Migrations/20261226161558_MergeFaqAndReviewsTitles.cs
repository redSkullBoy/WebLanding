using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebLanding.Migrations
{
    /// <inheritdoc />
    public partial class MergeFaqAndReviewsTitles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE "SiteSettings"
                SET "FaqTitle" = TRIM(
                    COALESCE(TRIM("FaqTitle"), '')
                    || CASE WHEN COALESCE(TRIM("FaqTitleMuted"), '') <> '' THEN ' ' || TRIM("FaqTitleMuted") ELSE '' END
                )
                WHERE COALESCE(TRIM("FaqTitleMuted"), '') <> '';

                UPDATE "SiteSettings"
                SET "ReviewsTitle" = TRIM(
                    COALESCE(TRIM("ReviewsTitle"), '')
                    || CASE WHEN COALESCE(TRIM("ReviewsTitleMuted"), '') <> '' THEN ' ' || TRIM("ReviewsTitleMuted") ELSE '' END
                )
                WHERE COALESCE(TRIM("ReviewsTitleMuted"), '') <> '';
                """);

            migrationBuilder.DropColumn(
                name: "FaqTitleMuted",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "ReviewsTitleMuted",
                table: "SiteSettings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FaqTitleMuted",
                table: "SiteSettings",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReviewsTitleMuted",
                table: "SiteSettings",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }
    }
}
