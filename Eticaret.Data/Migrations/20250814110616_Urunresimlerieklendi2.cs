using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eticaret.Data.Migrations
{
    /// <inheritdoc />
    public partial class Urunresimlerieklendi2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UrunResim_Products_ProductId",
                table: "UrunResim");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UrunResim",
                table: "UrunResim");

            migrationBuilder.RenameTable(
                name: "UrunResim",
                newName: "ProductImages");

            migrationBuilder.RenameIndex(
                name: "IX_UrunResim_ProductId",
                table: "ProductImages",
                newName: "IX_ProductImages_ProductId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductImages",
                table: "ProductImages",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreateDate",
                value: new DateTime(2025, 8, 14, 14, 6, 15, 376, DateTimeKind.Local).AddTicks(8596));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreateDate",
                value: new DateTime(2025, 8, 14, 14, 6, 15, 378, DateTimeKind.Local).AddTicks(1754));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreateDate",
                value: new DateTime(2025, 8, 14, 14, 6, 15, 378, DateTimeKind.Local).AddTicks(2594));

            migrationBuilder.AddForeignKey(
                name: "FK_ProductImages_Products_ProductId",
                table: "ProductImages",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductImages_Products_ProductId",
                table: "ProductImages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductImages",
                table: "ProductImages");

            migrationBuilder.RenameTable(
                name: "ProductImages",
                newName: "UrunResim");

            migrationBuilder.RenameIndex(
                name: "IX_ProductImages_ProductId",
                table: "UrunResim",
                newName: "IX_UrunResim_ProductId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UrunResim",
                table: "UrunResim",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreateDate",
                value: new DateTime(2025, 8, 14, 14, 1, 41, 726, DateTimeKind.Local).AddTicks(7636));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreateDate",
                value: new DateTime(2025, 8, 14, 14, 1, 41, 728, DateTimeKind.Local).AddTicks(106));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreateDate",
                value: new DateTime(2025, 8, 14, 14, 1, 41, 728, DateTimeKind.Local).AddTicks(912));

            migrationBuilder.AddForeignKey(
                name: "FK_UrunResim_Products_ProductId",
                table: "UrunResim",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id");
        }
    }
}
