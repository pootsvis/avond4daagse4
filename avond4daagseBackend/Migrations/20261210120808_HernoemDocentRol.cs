using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace avond4daagseBackend.Migrations
{
    /// <inheritdoc />
    public partial class HernoemDocentRol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Rollen",
                keyColumn: "RolId",
                keyValue: 8,
                column: "Naam",
                value: "Docent");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Rollen",
                keyColumn: "RolId",
                keyValue: 8,
                column: "Naam",
                value: "docent");
        }
    }
}
