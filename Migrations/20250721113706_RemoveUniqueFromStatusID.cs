using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestDotnetAPI.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUniqueFromStatusID : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_statusID",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_statusID",
                table: "Users",
                column: "statusID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_statusID",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_statusID",
                table: "Users",
                column: "statusID",
                unique: true);
        }
    }
}
