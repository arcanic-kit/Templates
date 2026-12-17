using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VerticalSlice.WebApi.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261217041125_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "orders",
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
                table.PrimaryKey("PK_orders", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "products",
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
                table.PrimaryKey("PK_products", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "order_lines",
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
                table.PrimaryKey("PK_order_lines", x => x.id);
                table.ForeignKey(
                    name: "FK_order_lines_orders_order_id",
                    column: x => x.order_id,
                    principalTable: "orders",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_order_lines_order_id",
            table: "order_lines",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_products_sku",
            table: "products",
            column: "sku",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "order_lines");

        migrationBuilder.DropTable(
            name: "products");

        migrationBuilder.DropTable(
            name: "orders");
    }
}
