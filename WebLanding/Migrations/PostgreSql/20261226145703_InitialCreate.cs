using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WebLanding.Migrations.PostgreSql
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    SecurityStamp = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    MustChangePassword = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Advantages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(800)", maxLength: 800, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Advantages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Faqs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Question = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Answer = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    IsOpenByDefault = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faqs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GalleryPhotos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ImagePath = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    AltText = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    IsLarge = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GalleryPhotos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeadRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Service = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ExtraInfo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Comment = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeadRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AuthorName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    AuthorInitials = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    AvatarColorClass = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DateText = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Rating = table.Column<int>(type: "integer", nullable: false),
                    Text = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1500)", maxLength: 1500, nullable: false),
                    IsFeatured = table.Column<bool>(type: "boolean", nullable: false),
                    Kicker = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ImagePath = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    ImageAlt = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    ImageCaption = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Fact1Value = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Fact1Label = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Fact2Value = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Fact2Label = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Fact3Value = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Fact3Label = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ActionText = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SiteSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PageTitle = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    MetaDescription = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    BrandName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    BrandAccent = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    BrandShortLetter = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    HeaderBookButtonText = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    CopyrightText = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    HeroEyebrow = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    HeroEyebrowLocation = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    HeroTitle = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    HeroLead = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    HeroPrimaryButtonText = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    HeroCallButtonText = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    HeroNote = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    HeroImagePath = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    HeroImageAlt = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    HeroSideCaption = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RatingBadgeValue = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    RatingBadgeLabel = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ServicesEyebrow = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ServicesToplineNote = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ServicesTitle = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    ServicesSubtitle = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    AboutEyebrow = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AboutToplineNote = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    AboutTitle = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    AboutDescription = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: false),
                    AboutMainImagePath = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    AboutMainImageAlt = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    AboutSmallImagePath = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    AboutSmallImageAlt = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    AboutStampNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    AboutStampLabel = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AboutTagsRaw = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    AboutLinkText = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    GalleryEyebrow = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    GalleryToplineNote = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    GalleryTitle = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    GallerySubtitle = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    WhyEyebrow = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    WhyToplineNote = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    WhyTitle = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    WhyTitleAccent = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    WhySubtitle = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    FaqEyebrow = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    FaqTitle = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    FaqTitleMuted = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    FaqSubtitle = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    FaqButtonText = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ReviewsEyebrow = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ReviewsToplineNote = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ReviewsTitle = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ReviewsTitleMuted = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ReviewsSubtitle = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    RatingScore = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    RatingSummaryText = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RatingSourceText = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ExternalReviewsUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ReviewsBottomNote = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ReviewsBottomLinkText = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    CtaEyebrow = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    CtaTitle = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    CtaDescription = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    CtaButtonText = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CtaOrbitCaption = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    AddressShort = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    MapUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    WorkingHours = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PhoneRaw = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    WebsiteText = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    WebsiteUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ContactBookButtonText = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    ModalKicker = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ModalTitle = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ModalTitleMuted = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ModalDescription = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ExtraFieldLabel = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ExtraFieldPlaceholder = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ModalSuccessTitle = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ModalSuccessMessage = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    TelegramEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    TelegramBotToken = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    TelegramChatId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    VkEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    VkBotToken = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    VkChatId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSettings", x => x.Id);
                    table.CheckConstraint("CK_SiteSettings_Singleton", "\"Id\" = 1");
                });

            migrationBuilder.CreateTable(
                name: "SocialLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NetworkKey = table.Column<string>(type: "text", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Url = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocialLinks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StatItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Value = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ValueSuffix = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Label = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatItems", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdminUsers_Username",
                table: "AdminUsers",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeadRequests_CreatedAtUtc",
                table: "LeadRequests",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_LeadRequests_Status",
                table: "LeadRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Services_IsFeatured_True",
                table: "Services",
                column: "IsFeatured",
                unique: true,
                filter: "\"IsFeatured\" = TRUE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminUsers");

            migrationBuilder.DropTable(
                name: "Advantages");

            migrationBuilder.DropTable(
                name: "Faqs");

            migrationBuilder.DropTable(
                name: "GalleryPhotos");

            migrationBuilder.DropTable(
                name: "LeadRequests");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "SiteSettings");

            migrationBuilder.DropTable(
                name: "SocialLinks");

            migrationBuilder.DropTable(
                name: "StatItems");
        }
    }
}
