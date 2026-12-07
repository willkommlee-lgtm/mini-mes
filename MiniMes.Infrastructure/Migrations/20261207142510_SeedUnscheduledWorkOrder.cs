using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniMes.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedUnscheduledWorkOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "WorkOrders",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "EquipmentCode", "IsDeleted", "ItemCode", "PlannedEndAt", "PlannedQty", "PlannedStartAt", "Priority", "Status", "UpdatedAt", "UpdatedBy", "WorkOrderNo" },
                values: new object[] { 6, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "seed", null, false, "CMP-B200", null, 900.000m, null, 100, "Draft", null, null, "WO-2026-0006" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "WorkOrders",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
