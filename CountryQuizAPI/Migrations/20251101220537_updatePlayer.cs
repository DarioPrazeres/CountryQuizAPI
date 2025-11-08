using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CountryQuizAPI.Migrations
{
    /// <inheritdoc />
    public partial class updatePlayer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "Players",
                newName: "Password");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Password",
                table: "Players",
                newName: "PasswordHash");
        }
    }
}
