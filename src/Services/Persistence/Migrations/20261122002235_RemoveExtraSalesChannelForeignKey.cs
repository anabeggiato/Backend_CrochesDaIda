using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Services.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveExtraSalesChannelForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sales_sales_channel_SalesChannelId1",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Sales_SalesChannelId1",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "SalesChannelId1",
                table: "Sales");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SalesChannelId1",
                table: "Sales",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sales_SalesChannelId1",
                table: "Sales",
                column: "SalesChannelId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_sales_channel_SalesChannelId1",
                table: "Sales",
                column: "SalesChannelId1",
                principalTable: "sales_channel",
                principalColumn: "Id");
        }
    }
}
