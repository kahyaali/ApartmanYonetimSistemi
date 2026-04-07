using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AparmentProject.Migrations
{
    /// <inheritdoc />
    public partial class add20 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incomes_IncomeCategory_CategoryId",
                table: "Incomes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IncomeCategory",
                table: "IncomeCategory");

            migrationBuilder.RenameTable(
                name: "IncomeCategory",
                newName: "IncomeCategories");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IncomeCategories",
                table: "IncomeCategories",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "Residents",
                keyColumn: "Id",
                keyValue: 1,
                column: "MoveInDate",
                value: new DateTime(2025, 10, 4, 1, 25, 8, 685, DateTimeKind.Local).AddTicks(9530));

            migrationBuilder.AddForeignKey(
                name: "FK_Incomes_IncomeCategories_CategoryId",
                table: "Incomes",
                column: "CategoryId",
                principalTable: "IncomeCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incomes_IncomeCategories_CategoryId",
                table: "Incomes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IncomeCategories",
                table: "IncomeCategories");

            migrationBuilder.RenameTable(
                name: "IncomeCategories",
                newName: "IncomeCategory");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IncomeCategory",
                table: "IncomeCategory",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "Residents",
                keyColumn: "Id",
                keyValue: 1,
                column: "MoveInDate",
                value: new DateTime(2025, 10, 4, 1, 22, 27, 461, DateTimeKind.Local).AddTicks(1141));

            migrationBuilder.AddForeignKey(
                name: "FK_Incomes_IncomeCategory_CategoryId",
                table: "Incomes",
                column: "CategoryId",
                principalTable: "IncomeCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
