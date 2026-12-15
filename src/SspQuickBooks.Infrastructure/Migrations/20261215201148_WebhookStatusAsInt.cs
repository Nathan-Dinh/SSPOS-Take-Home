using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SspQuickBooks.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class WebhookStatusAsInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE "WebhookDeliveries" SET "Status" = CASE "Status"
                    WHEN 'Processing' THEN '0'
                    WHEN 'Processed' THEN '1'
                    WHEN 'Failed' THEN '2'
                    ELSE "Status" END;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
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
                name: "Status",
                table: "WebhookDeliveries",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.Sql("""
                UPDATE "WebhookDeliveries" SET "Status" = CASE "Status"
                    WHEN '0' THEN 'Processing'
                    WHEN '1' THEN 'Processed'
                    WHEN '2' THEN 'Failed'
                    ELSE "Status" END;
                """);
        }
    }
}
