using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AparmentProject.Migrations
{
    /// <inheritdoc />
    public partial class FinalRelationFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ResidentId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "Incomes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "Residents",
                keyColumn: "Id",
                keyValue: 1,
                column: "MoveInDate",
                value: new DateTime(2025, 10, 5, 21, 38, 53, 634, DateTimeKind.Local).AddTicks(4368));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "ResidentId",
                value: null);

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Ad", "Email", "KullanıcıAdi", "ResidentId", "Role", "Sifre", "Soyad" },
                values: new object[] { 2, "Ahmet", "ahmet@mail.com", "ahmet123", 1, "Resident", "123", "Örnek" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_ResidentId",
                table: "Users",
                column: "ResidentId",
                unique: true,
                filter: "[ResidentId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Residents_ResidentId",
                table: "Users",
                column: "ResidentId",
                principalTable: "Residents",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Residents_ResidentId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_ResidentId",
                table: "Users");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DropColumn(
                name: "ResidentId",
                table: "Users");

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "Incomes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Residents",
                keyColumn: "Id",
                keyValue: 1,
                column: "MoveInDate",
                value: new DateTime(2025, 10, 4, 1, 57, 48, 318, DateTimeKind.Local).AddTicks(4316));
        }
    }
}
