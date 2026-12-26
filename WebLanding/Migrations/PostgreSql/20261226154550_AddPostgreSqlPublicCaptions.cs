using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebLanding.Migrations.PostgreSql
{
    /// <inheritdoc />
    public partial class AddPostgreSqlPublicCaptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContactAddressLabel",
                table: "SiteSettings",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactCommunicationLabel",
                table: "SiteSettings",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactWorkingHoursLabel",
                table: "SiteSettings",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DeveloperCreditText",
                table: "SiteSettings",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DeveloperCreditUrl",
                table: "SiteSettings",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrivacyLinkText",
                table: "SiteSettings",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContactAddressLabel",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "ContactCommunicationLabel",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "ContactWorkingHoursLabel",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "DeveloperCreditText",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "DeveloperCreditUrl",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "PrivacyLinkText",
                table: "SiteSettings");
        }
    }
}
