using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Services.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ImportHistoricalSales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SourceKey",
                table: "Sales",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImportKey",
                table: "Sale_Items",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sales_SourceKey",
                table: "Sales",
                column: "SourceKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sale_Items_ImportKey",
                table: "Sale_Items",
                column: "ImportKey",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sales_SourceKey",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Sale_Items_ImportKey",
                table: "Sale_Items");

            migrationBuilder.DropColumn(
                name: "SourceKey",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "ImportKey",
                table: "Sale_Items");
        }
    }
}
