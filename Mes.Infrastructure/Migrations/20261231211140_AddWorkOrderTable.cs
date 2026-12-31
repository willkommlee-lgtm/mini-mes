using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mes.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkOrderTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "work_orders",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    work_order_no = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    item_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    planned_qty = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    equipment_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    planned_start_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    planned_end_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_work_orders", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "work_orders",
                columns: new[] { "id", "created_at", "created_by", "equipment_code", "is_deleted", "item_code", "planned_end_at", "planned_qty", "planned_start_at", "priority", "status", "updated_at", "updated_by", "work_order_no" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "seed", "MX-01", false, "CMP-A100", new DateTime(2026, 12, 2, 14, 0, 0, 0, DateTimeKind.Utc), 1200.000m, new DateTime(2026, 12, 2, 6, 0, 0, 0, DateTimeKind.Utc), 10, "Completed", null, null, "WO-2026-0001" },
                    { 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "seed", "MX-02", false, "CMP-A100", new DateTime(2026, 12, 7, 14, 0, 0, 0, DateTimeKind.Utc), 800.500m, new DateTime(2026, 12, 7, 6, 0, 0, 0, DateTimeKind.Utc), 50, "InProgress", null, null, "WO-2026-0002" },
                    { 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "seed", "MX-01", false, "CMP-B200", new DateTime(2026, 12, 8, 18, 0, 0, 0, DateTimeKind.Utc), 1500.000m, new DateTime(2026, 12, 8, 6, 0, 0, 0, DateTimeKind.Utc), 100, "Released", null, null, "WO-2026-0003" },
                    { 4, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "seed", "MX-02", false, "CMP-B200", new DateTime(2026, 12, 9, 12, 0, 0, 0, DateTimeKind.Utc), 650.250m, new DateTime(2026, 12, 9, 6, 0, 0, 0, DateTimeKind.Utc), 100, "Released", null, null, "WO-2026-0004" },
                    { 5, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "seed", null, false, "CMP-A100", null, 1000.000m, null, 200, "Draft", null, null, "WO-2026-0005" },
                    { 6, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "seed", null, false, "CMP-B200", null, 900.000m, null, 100, "Draft", null, null, "WO-2026-0006" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_work_orders_work_order_no",
                table: "work_orders",
                column: "work_order_no",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "work_orders");
        }
    }
}
