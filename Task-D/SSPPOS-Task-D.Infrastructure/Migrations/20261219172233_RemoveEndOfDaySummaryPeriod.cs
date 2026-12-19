using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SSPPOS_Task_D.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveEndOfDaySummaryPeriod : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PeriodEndUtc",
                table: "EndOfDaySummaries");

            migrationBuilder.DropColumn(
                name: "PeriodStartUtc",
                table: "EndOfDaySummaries");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PeriodEndUtc",
                table: "EndOfDaySummaries",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "PeriodStartUtc",
                table: "EndOfDaySummaries",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
