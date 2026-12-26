using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebLanding.Migrations
{
    /// <inheritdoc />
    public partial class AddSingletonAndFeaturedConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_SiteSettings_Singleton",
                table: "SiteSettings",
                sql: "\"Id\" = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Services_IsFeatured_True",
                table: "Services",
                column: "IsFeatured",
                unique: true,
                filter: "\"IsFeatured\" = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_SiteSettings_Singleton",
                table: "SiteSettings");

            migrationBuilder.DropIndex(
                name: "IX_Services_IsFeatured_True",
                table: "Services");
        }
    }
}
