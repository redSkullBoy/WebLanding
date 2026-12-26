using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebLanding.Migrations
{
    /// <inheritdoc />
    public partial class RemoveWebsiteFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WebsiteText",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "WebsiteUrl",
                table: "SiteSettings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WebsiteText",
                table: "SiteSettings",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WebsiteUrl",
                table: "SiteSettings",
                type: "TEXT",
                maxLength: 500,
                nullable: false,
                defaultValue: "");
        }
    }
}
