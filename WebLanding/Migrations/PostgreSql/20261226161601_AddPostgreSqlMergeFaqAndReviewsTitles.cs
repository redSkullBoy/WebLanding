using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebLanding.Migrations.PostgreSql
{
    /// <inheritdoc />
    public partial class AddPostgreSqlMergeFaqAndReviewsTitles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ReviewsTitle",
                table: "SiteSettings",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "FaqTitle",
                table: "SiteSettings",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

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
            migrationBuilder.AlterColumn<string>(
                name: "ReviewsTitle",
                table: "SiteSettings",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "FaqTitle",
                table: "SiteSettings",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500);

            migrationBuilder.AddColumn<string>(
                name: "FaqTitleMuted",
                table: "SiteSettings",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReviewsTitleMuted",
                table: "SiteSettings",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }
    }
}
