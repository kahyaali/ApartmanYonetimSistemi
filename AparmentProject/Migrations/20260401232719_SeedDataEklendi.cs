using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AparmentProject.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Residents",
                columns: new[] { "Id", "ApartmentNumber", "Description", "Email", "FullName", "IsActive", "MoveInDate", "MoveOutDate" },
                values: new object[] { 1, 5, "Örnek sakin kaydı", "ahmet@mail.com", "Ahmet Örnek", true, new DateTime(2025, 10, 2, 2, 27, 18, 723, DateTimeKind.Local).AddTicks(3049), null });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Ad", "Email", "KullanıcıAdi", "Role", "Sifre", "Soyad" },
                values: new object[] { 1, "Deneme", "admin@apartman.com", "admin", "Admin", "123", "Deneme" });

            migrationBuilder.CreateIndex(
                name: "IX_Dues_ResidentId",
                table: "Dues",
                column: "ResidentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Dues_Residents_ResidentId",
                table: "Dues",
                column: "ResidentId",
                principalTable: "Residents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dues_Residents_ResidentId",
                table: "Dues");

            migrationBuilder.DropIndex(
                name: "IX_Dues_ResidentId",
                table: "Dues");

            migrationBuilder.DeleteData(
                table: "Residents",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
