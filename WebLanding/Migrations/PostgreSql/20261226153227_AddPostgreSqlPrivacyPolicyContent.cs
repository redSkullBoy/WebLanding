using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebLanding.Migrations.PostgreSql
{
    /// <inheritdoc />
    public partial class AddPostgreSqlPrivacyPolicyContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PrivacyPolicyHtml",
                table: "SiteSettings",
                type: "character varying(20000)",
                maxLength: 20000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrivacyPolicyTitle",
                table: "SiteSettings",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrivacyPolicyHtml",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "PrivacyPolicyTitle",
                table: "SiteSettings");
        }
    }
}
