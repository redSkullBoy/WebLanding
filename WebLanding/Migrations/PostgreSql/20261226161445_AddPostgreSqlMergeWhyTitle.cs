using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebLanding.Migrations.PostgreSql
{
    /// <inheritdoc />
    public partial class AddPostgreSqlMergeWhyTitle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WhyTitle",
                table: "SiteSettings",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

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
            migrationBuilder.AlterColumn<string>(
                name: "WhyTitle",
                table: "SiteSettings",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500);

            migrationBuilder.AddColumn<string>(
                name: "WhyTitleAccent",
                table: "SiteSettings",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }
    }
}
