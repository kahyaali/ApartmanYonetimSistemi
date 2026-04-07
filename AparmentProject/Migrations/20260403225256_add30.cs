using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AparmentProject.Migrations
{
    /// <inheritdoc />
    public partial class add30 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Residents",
                keyColumn: "Id",
                keyValue: 1,
                column: "MoveInDate",
                value: new DateTime(2025, 10, 4, 1, 52, 55, 878, DateTimeKind.Local).AddTicks(559));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Residents",
                keyColumn: "Id",
                keyValue: 1,
                column: "MoveInDate",
                value: new DateTime(2025, 10, 4, 1, 26, 19, 980, DateTimeKind.Local).AddTicks(6371));
        }
    }
}
