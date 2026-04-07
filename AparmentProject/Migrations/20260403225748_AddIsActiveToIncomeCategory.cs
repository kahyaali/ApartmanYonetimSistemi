using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AparmentProject.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveToIncomeCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "IncomeCategories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Residents",
                keyColumn: "Id",
                keyValue: 1,
                column: "MoveInDate",
                value: new DateTime(2025, 10, 4, 1, 57, 48, 318, DateTimeKind.Local).AddTicks(4316));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "IncomeCategories");

            migrationBuilder.UpdateData(
                table: "Residents",
                keyColumn: "Id",
                keyValue: 1,
                column: "MoveInDate",
                value: new DateTime(2025, 10, 4, 1, 52, 55, 878, DateTimeKind.Local).AddTicks(559));
        }
    }
}
