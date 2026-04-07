using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AparmentProject.Migrations
{
    /// <inheritdoc />
    public partial class AddDuesMonthYear : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DuesMonth",
                table: "Dues",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DuesYear",
                table: "Dues",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DuesMonth",
                table: "Dues");

            migrationBuilder.DropColumn(
                name: "DuesYear",
                table: "Dues");
        }
    }
}
