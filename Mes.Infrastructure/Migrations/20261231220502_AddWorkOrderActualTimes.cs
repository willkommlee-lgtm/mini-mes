using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mes.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkOrderActualTimes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "completed_at",
                table: "work_orders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "started_at",
                table: "work_orders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "work_orders",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "completed_at", "started_at" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "work_orders",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "completed_at", "started_at" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "work_orders",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "completed_at", "started_at" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "work_orders",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "completed_at", "started_at" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "work_orders",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "completed_at", "started_at" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "work_orders",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "completed_at", "started_at" },
                values: new object[] { null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "completed_at",
                table: "work_orders");

            migrationBuilder.DropColumn(
                name: "started_at",
                table: "work_orders");
        }
    }
}
