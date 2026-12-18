using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModularMonolith.Shared.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261218010225_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "catalog_products",
            columns: table => new
            {
                id = table.Column<Guid>(type: "TEXT", nullable: false),
                name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                sku = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                price = table.Column<decimal>(type: "TEXT", nullable: false),
                is_active = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_catalog_products", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ordering_orders",
            columns: table => new
            {
                id = table.Column<Guid>(type: "TEXT", nullable: false),
                customer_email = table.Column<string>(type: "TEXT", maxLength: 320, nullable: false),
                status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                placed_at_utc = table.Column<DateTime>(type: "TEXT", nullable: false),
                cancelled_at_utc = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ordering_orders", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ordering_order_lines",
            columns: table => new
            {
                id = table.Column<Guid>(type: "TEXT", nullable: false),
                product_id = table.Column<Guid>(type: "TEXT", nullable: false),
                product_name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                unit_price = table.Column<decimal>(type: "TEXT", nullable: false),
                quantity = table.Column<int>(type: "INTEGER", nullable: false),
                order_id = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ordering_order_lines", x => x.id);
                table.ForeignKey(
                    name: "FK_ordering_order_lines_ordering_orders_order_id",
                    column: x => x.order_id,
                    principalTable: "ordering_orders",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_catalog_products_sku",
            table: "catalog_products",
            column: "sku",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ordering_order_lines_order_id",
            table: "ordering_order_lines",
            column: "order_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "catalog_products");

        migrationBuilder.DropTable(
            name: "ordering_order_lines");

        migrationBuilder.DropTable(
            name: "ordering_orders");
    }
}
