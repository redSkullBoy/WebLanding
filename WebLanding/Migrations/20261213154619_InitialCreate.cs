using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebLanding.Migrations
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
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Username = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    SecurityStamp = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Advantages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 800, nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Advantages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Faqs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Question = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    Answer = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    IsOpenByDefault = table.Column<bool>(type: "INTEGER", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faqs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GalleryPhotos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ImagePath = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    AltText = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    IsLarge = table.Column<bool>(type: "INTEGER", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GalleryPhotos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeadRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Service = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    ExtraInfo = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Comment = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeadRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AuthorName = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    AuthorInitials = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    AvatarColorClass = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DateText = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Rating = table.Column<int>(type: "INTEGER", nullable: false),
                    Text = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1500, nullable: false),
                    IsFeatured = table.Column<bool>(type: "INTEGER", nullable: false),
                    Kicker = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    ImagePath = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    ImageAlt = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    ImageCaption = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Fact1Value = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Fact1Label = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Fact2Value = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Fact2Label = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Fact3Value = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Fact3Label = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    ActionText = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SiteSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PageTitle = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    MetaDescription = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    BrandName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    BrandAccent = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    BrandShortLetter = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    HeaderBookButtonText = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    CopyrightText = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    HeroEyebrow = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    HeroEyebrowLocation = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    HeroTitle = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    HeroLead = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    HeroPrimaryButtonText = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    HeroCallButtonText = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    HeroNote = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    HeroImagePath = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    HeroImageAlt = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    HeroSideCaption = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    RatingBadgeValue = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    RatingBadgeLabel = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ServicesEyebrow = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ServicesToplineNote = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ServicesTitle = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    ServicesSubtitle = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    AboutEyebrow = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    AboutToplineNote = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    AboutTitle = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    AboutDescription = table.Column<string>(type: "TEXT", maxLength: 3000, nullable: false),
                    AboutMainImagePath = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    AboutMainImageAlt = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    AboutSmallImagePath = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    AboutSmallImageAlt = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    AboutStampNumber = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    AboutStampLabel = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    AboutTagsRaw = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    AboutLinkText = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    GalleryEyebrow = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    GalleryToplineNote = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    GalleryTitle = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    GallerySubtitle = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    WhyEyebrow = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    WhyToplineNote = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    WhyTitle = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    WhyTitleAccent = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    WhySubtitle = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    FaqEyebrow = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    FaqTitle = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    FaqTitleMuted = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    FaqSubtitle = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    FaqButtonText = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ReviewsEyebrow = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ReviewsToplineNote = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ReviewsTitle = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ReviewsTitleMuted = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ReviewsSubtitle = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    RatingScore = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    RatingSummaryText = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    RatingSourceText = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    ExternalReviewsUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    ReviewsBottomNote = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ReviewsBottomLinkText = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    CtaEyebrow = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    CtaTitle = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    CtaDescription = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    CtaButtonText = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CtaOrbitCaption = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    AddressShort = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    MapUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    WorkingHours = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PhoneRaw = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    WebsiteText = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    WebsiteUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    ContactBookButtonText = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    ModalKicker = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    ModalTitle = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ModalTitleMuted = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ModalDescription = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    ExtraFieldLabel = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ExtraFieldPlaceholder = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    ModalSuccessTitle = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    ModalSuccessMessage = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    TelegramEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    TelegramBotToken = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true),
                    TelegramChatId = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    VkEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    VkBotToken = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    VkChatId = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SocialLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NetworkKey = table.Column<string>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Url = table.Column<string>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocialLinks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StatItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Value = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ValueSuffix = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Label = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false)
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
