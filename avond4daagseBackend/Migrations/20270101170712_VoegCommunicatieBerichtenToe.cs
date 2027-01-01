using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace avond4daagseBackend.Migrations
{
    /// <inheritdoc />
    public partial class VoegCommunicatieBerichtenToe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CommunicatieBerichten",
                columns: table => new
                {
                    CommunicatieBerichtId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Onderwerp = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    AantalInschrijvingen = table.Column<int>(type: "integer", nullable: false),
                    AantalOntvangers = table.Column<int>(type: "integer", nullable: false),
                    Verzonden = table.Column<int>(type: "integer", nullable: false),
                    Mislukt = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    VerstuurdOp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommunicatieBerichten", x => x.CommunicatieBerichtId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CommunicatieBerichten");
        }
    }
}
