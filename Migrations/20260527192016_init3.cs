using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dewi.Migrations
{
    /// <inheritdoc />
    public partial class init3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Positions_PositionId",
                table: "Employees");

            migrationBuilder.RenameColumn(
                name: "PositionId",
                table: "Employees",
                newName: "PositionID");

            migrationBuilder.RenameIndex(
                name: "IX_Employees_PositionId",
                table: "Employees",
                newName: "IX_Employees_PositionID");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Positions_PositionID",
                table: "Employees",
                column: "PositionID",
                principalTable: "Positions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Positions_PositionID",
                table: "Employees");

            migrationBuilder.RenameColumn(
                name: "PositionID",
                table: "Employees",
                newName: "PositionId");

            migrationBuilder.RenameIndex(
                name: "IX_Employees_PositionID",
                table: "Employees",
                newName: "IX_Employees_PositionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Positions_PositionId",
                table: "Employees",
                column: "PositionId",
                principalTable: "Positions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
