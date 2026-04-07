using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AparmentProject.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedPasswords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Residents",
                keyColumn: "Id",
                keyValue: 1,
                column: "MoveInDate",
                value: new DateTime(2023, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Sifre",
                value: "$2a$11$vI8pQ7F6Z.K1.Y/jUoNqBe1vO.qQZ.uW7vWpZ9Z9Z9Z9Z9Z9Z9Z9Z");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Sifre",
                value: "$2a$11$vI8pQ7F6Z.K1.Y/jUoNqBe1vO.qQZ.uW7vWpZ9Z9Z9Z9Z9Z9Z9Z9Z");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                column: "Sifre",
                value: "123");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Sifre",
                value: "123");
        }
    }
}
