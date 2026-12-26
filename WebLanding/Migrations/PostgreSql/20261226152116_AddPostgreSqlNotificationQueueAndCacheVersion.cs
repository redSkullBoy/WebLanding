using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebLanding.Migrations.PostgreSql
{
    /// <inheritdoc />
    public partial class AddPostgreSqlNotificationQueueAndCacheVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CacheVersion",
                table: "SiteSettings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<int>(
                name: "NotificationAttempts",
                table: "LeadRequests",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "NotificationLockedUntilUtc",
                table: "LeadRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NotificationNextAttemptAtUtc",
                table: "LeadRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NotificationProcessedAtUtc",
                table: "LeadRequests",
                type: "timestamp with time zone",
                nullable: true);

            // Старые заявки не должны повторно отправляться после перехода на БД-очередь.
            migrationBuilder.Sql("""
                UPDATE "LeadRequests"
                SET "NotificationProcessedAtUtc" = "CreatedAtUtc"
                WHERE "NotificationProcessedAtUtc" IS NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_LeadRequests_NotificationProcessedAtUtc",
                table: "LeadRequests",
                column: "NotificationProcessedAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LeadRequests_NotificationProcessedAtUtc",
                table: "LeadRequests");

            migrationBuilder.DropColumn(
                name: "CacheVersion",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "NotificationAttempts",
                table: "LeadRequests");

            migrationBuilder.DropColumn(
                name: "NotificationLockedUntilUtc",
                table: "LeadRequests");

            migrationBuilder.DropColumn(
                name: "NotificationNextAttemptAtUtc",
                table: "LeadRequests");

            migrationBuilder.DropColumn(
                name: "NotificationProcessedAtUtc",
                table: "LeadRequests");
        }
    }
}
