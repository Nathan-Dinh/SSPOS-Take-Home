using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SspQuickBooks.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderIdAndStatusReason : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_WebhookDeliveries",
                table: "WebhookDeliveries");

            migrationBuilder.RenameColumn(
                name: "ReceivedAtUtc",
                table: "WebhookDeliveries",
                newName: "CreatedAtUtc");

            // EF scaffolded this as a rename of CompletedAtUtc; they're unrelated columns.
            migrationBuilder.DropColumn(
                name: "CompletedAtUtc",
                table: "WebhookDeliveries");

            migrationBuilder.AddColumn<string>(
                name: "StatusReason",
                table: "WebhookDeliveries",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "Id",
                table: "WebhookDeliveries",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L)
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<long>(
                name: "OrderId",
                table: "WebhookDeliveries",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Sequence",
                table: "WebhookDeliveries",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_WebhookDeliveries",
                table: "WebhookDeliveries",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_WebhookDeliveries_EventId_Sequence",
                table: "WebhookDeliveries",
                columns: new[] { "EventId", "Sequence" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_WebhookDeliveries",
                table: "WebhookDeliveries");

            migrationBuilder.DropIndex(
                name: "IX_WebhookDeliveries_EventId_Sequence",
                table: "WebhookDeliveries");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "WebhookDeliveries");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "WebhookDeliveries");

            migrationBuilder.DropColumn(
                name: "Sequence",
                table: "WebhookDeliveries");

            migrationBuilder.DropColumn(
                name: "StatusReason",
                table: "WebhookDeliveries");

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAtUtc",
                table: "WebhookDeliveries",
                type: "TEXT",
                nullable: true);

            migrationBuilder.RenameColumn(
                name: "CreatedAtUtc",
                table: "WebhookDeliveries",
                newName: "ReceivedAtUtc");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WebhookDeliveries",
                table: "WebhookDeliveries",
                column: "EventId");
        }
    }
}
