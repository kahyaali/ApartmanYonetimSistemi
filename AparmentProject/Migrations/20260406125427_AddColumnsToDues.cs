using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AparmentProject.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnsToDues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "RemainingDebt",
                table: "Dues",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Dues",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RemainingDebt",
                table: "Dues");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Dues");
        }
    }
}
