using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SspQuickBooks.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class WebhookEventTypeAsInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rows with event types that have no WebhookEventType value were never handled and cannot be mapped.
            migrationBuilder.Sql("""
                DELETE FROM "WebhookDeliveries"
                WHERE "EventType" NOT IN ('installation.created', 'installation.removed');
                """);

            migrationBuilder.Sql("""
                UPDATE "WebhookDeliveries" SET "EventType" = CASE "EventType"
                    WHEN 'installation.created' THEN '0'
                    WHEN 'installation.removed' THEN '1'
                    END;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "EventType",
                table: "WebhookDeliveries",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "EventType",
                table: "WebhookDeliveries",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.Sql("""
                UPDATE "WebhookDeliveries" SET "EventType" = CASE "EventType"
                    WHEN '0' THEN 'installation.created'
                    WHEN '1' THEN 'installation.removed'
                    ELSE "EventType" END;
                """);
        }
    }
}
