using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AparmentProject.Migrations
{
    /// <inheritdoc />
    public partial class add10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Block",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Floor",
                table: "Residents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Residents",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Block", "Floor", "MoveInDate", "PhoneNumber" },
                values: new object[] { "A Blok", 1, new DateTime(2025, 10, 3, 17, 16, 23, 223, DateTimeKind.Local).AddTicks(646), "05000000000" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Block",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "Floor",
                table: "Residents");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Residents",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "MoveInDate", "PhoneNumber" },
                values: new object[] { new DateTime(2025, 10, 3, 15, 11, 44, 50, DateTimeKind.Local).AddTicks(7190), "05466873990" });
        }
    }
}
