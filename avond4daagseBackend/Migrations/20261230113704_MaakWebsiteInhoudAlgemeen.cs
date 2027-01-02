using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace avond4daagseBackend.Migrations
{
    /// <inheritdoc />
    public partial class MaakWebsiteInhoudAlgemeen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VeelgesteldeVragen_Evenementen_EvenementId",
                table: "VeelgesteldeVragen");

            migrationBuilder.DropForeignKey(
                name: "FK_WebsiteInhouden_Evenementen_EvenementId",
                table: "WebsiteInhouden");

            migrationBuilder.DropIndex(
                name: "IX_WebsiteInhouden_EvenementId",
                table: "WebsiteInhouden");

            migrationBuilder.DropIndex(
                name: "IX_VeelgesteldeVragen_EvenementId",
                table: "VeelgesteldeVragen");

            migrationBuilder.DropColumn(
                name: "EvenementId",
                table: "WebsiteInhouden");

            migrationBuilder.DropColumn(
                name: "EvenementId",
                table: "VeelgesteldeVragen");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EvenementId",
                table: "WebsiteInhouden",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EvenementId",
                table: "VeelgesteldeVragen",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_WebsiteInhouden_EvenementId",
                table: "WebsiteInhouden",
                column: "EvenementId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VeelgesteldeVragen_EvenementId",
                table: "VeelgesteldeVragen",
                column: "EvenementId");

            migrationBuilder.AddForeignKey(
                name: "FK_VeelgesteldeVragen_Evenementen_EvenementId",
                table: "VeelgesteldeVragen",
                column: "EvenementId",
                principalTable: "Evenementen",
                principalColumn: "EvenementId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WebsiteInhouden_Evenementen_EvenementId",
                table: "WebsiteInhouden",
                column: "EvenementId",
                principalTable: "Evenementen",
                principalColumn: "EvenementId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
