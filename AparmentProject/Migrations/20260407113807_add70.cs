using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AparmentProject.Migrations
{
    /// <inheritdoc />
    public partial class add70 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ResidentId",
                table: "Tickets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_ResidentId",
                table: "Tickets",
                column: "ResidentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Residents_ResidentId",
                table: "Tickets",
                column: "ResidentId",
                principalTable: "Residents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Residents_ResidentId",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_ResidentId",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "ResidentId",
                table: "Tickets");
        }
    }
}
