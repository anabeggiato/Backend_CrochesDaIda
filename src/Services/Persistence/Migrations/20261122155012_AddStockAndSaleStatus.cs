using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Services.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddStockAndSaleStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE \"Sales\" ALTER COLUMN \"SaleDate\" TYPE timestamp with time zone USING \"SaleDate\" AT TIME ZONE 'UTC';");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Sales",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Completed");

            migrationBuilder.AddColumn<int>(
                name: "StockQuantity",
                table: "Products",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "StockQuantity",
                table: "Products");

            migrationBuilder.Sql("ALTER TABLE \"Sales\" ALTER COLUMN \"SaleDate\" TYPE timestamp without time zone USING \"SaleDate\" AT TIME ZONE 'UTC';");
        }
    }
}
