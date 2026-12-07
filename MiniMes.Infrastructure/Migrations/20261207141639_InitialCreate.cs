using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniMes.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WorkOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ItemCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PlannedQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    EquipmentCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    PlannedStartAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PlannedEndAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrders", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "WorkOrders",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "EquipmentCode", "IsDeleted", "ItemCode", "PlannedEndAt", "PlannedQty", "PlannedStartAt", "Priority", "Status", "UpdatedAt", "UpdatedBy", "WorkOrderNo" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "seed", "MX-01", false, "CMP-A100", new DateTime(2026, 12, 2, 14, 0, 0, 0, DateTimeKind.Utc), 1200.000m, new DateTime(2026, 12, 2, 6, 0, 0, 0, DateTimeKind.Utc), 10, "Completed", null, null, "WO-2026-0001" },
                    { 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "seed", "MX-02", false, "CMP-A100", new DateTime(2026, 12, 7, 14, 0, 0, 0, DateTimeKind.Utc), 800.500m, new DateTime(2026, 12, 7, 6, 0, 0, 0, DateTimeKind.Utc), 50, "InProgress", null, null, "WO-2026-0002" },
                    { 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "seed", "MX-01", false, "CMP-B200", new DateTime(2026, 12, 8, 18, 0, 0, 0, DateTimeKind.Utc), 1500.000m, new DateTime(2026, 12, 8, 6, 0, 0, 0, DateTimeKind.Utc), 100, "Released", null, null, "WO-2026-0003" },
                    { 4, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "seed", "MX-02", false, "CMP-B200", new DateTime(2026, 12, 9, 12, 0, 0, 0, DateTimeKind.Utc), 650.250m, new DateTime(2026, 12, 9, 6, 0, 0, 0, DateTimeKind.Utc), 100, "Released", null, null, "WO-2026-0004" },
                    { 5, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "seed", null, false, "CMP-A100", null, 1000.000m, null, 200, "Draft", null, null, "WO-2026-0005" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_WorkOrderNo",
                table: "WorkOrders",
                column: "WorkOrderNo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkOrders");
        }
    }
}
