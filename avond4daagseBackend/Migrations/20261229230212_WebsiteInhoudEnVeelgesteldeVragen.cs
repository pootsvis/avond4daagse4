using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace avond4daagseBackend.Migrations
{
    /// <inheritdoc />
    public partial class WebsiteInhoudEnVeelgesteldeVragen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VeelgesteldeVragen",
                columns: table => new
                {
                    VeelgesteldeVraagId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EvenementId = table.Column<int>(type: "integer", nullable: false),
                    Vraag = table.Column<string>(type: "text", nullable: false),
                    Antwoord = table.Column<string>(type: "text", nullable: false),
                    Volgorde = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VeelgesteldeVragen", x => x.VeelgesteldeVraagId);
                    table.ForeignKey(
                        name: "FK_VeelgesteldeVragen_Evenementen_EvenementId",
                        column: x => x.EvenementId,
                        principalTable: "Evenementen",
                        principalColumn: "EvenementId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WebsiteInhouden",
                columns: table => new
                {
                    WebsiteInhoudId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EvenementId = table.Column<int>(type: "integer", nullable: false),
                    HeroTitel = table.Column<string>(type: "text", nullable: false),
                    HeroBeschrijving = table.Column<string>(type: "text", nullable: false),
                    ProgrammaTitel = table.Column<string>(type: "text", nullable: false),
                    ProgrammaBeschrijving = table.Column<string>(type: "text", nullable: false),
                    PlanningOpmerking = table.Column<string>(type: "text", nullable: false),
                    ProgrammaDisclaimer = table.Column<string>(type: "text", nullable: false),
                    InschrijvenBeschrijving = table.Column<string>(type: "text", nullable: false),
                    PraktischeInfoBeschrijving = table.Column<string>(type: "text", nullable: false),
                    ContactBeschrijving = table.Column<string>(type: "text", nullable: false),
                    AfsluitingLabel = table.Column<string>(type: "text", nullable: false),
                    AfsluitingTitel = table.Column<string>(type: "text", nullable: false),
                    AfsluitingBeschrijving = table.Column<string>(type: "text", nullable: false),
                    RoutesHeroLabel = table.Column<string>(type: "text", nullable: false),
                    RoutesHeroTitel = table.Column<string>(type: "text", nullable: false),
                    RoutesHeroBeschrijving = table.Column<string>(type: "text", nullable: false),
                    RoutesVoorlopigLabel = table.Column<string>(type: "text", nullable: false),
                    RoutesVoorlopigTekst = table.Column<string>(type: "text", nullable: false),
                    RoutesWerkwijzeLabel = table.Column<string>(type: "text", nullable: false),
                    RoutesWerkwijzeTitel = table.Column<string>(type: "text", nullable: false),
                    RoutesKiesAfstandTitel = table.Column<string>(type: "text", nullable: false),
                    RoutesKiesAfstandTekst = table.Column<string>(type: "text", nullable: false),
                    RoutesBekijkRouteTitel = table.Column<string>(type: "text", nullable: false),
                    RoutesBekijkRouteTekst = table.Column<string>(type: "text", nullable: false),
                    RoutesWandelSamenTitel = table.Column<string>(type: "text", nullable: false),
                    RoutesWandelSamenTekst = table.Column<string>(type: "text", nullable: false),
                    PraktischHeroLabel = table.Column<string>(type: "text", nullable: false),
                    PraktischHeroTitel = table.Column<string>(type: "text", nullable: false),
                    PraktischHeroBeschrijving = table.Column<string>(type: "text", nullable: false),
                    PraktischOverzichtLabel = table.Column<string>(type: "text", nullable: false),
                    PraktischOverzichtTitel = table.Column<string>(type: "text", nullable: false),
                    PraktischOverzichtTekst = table.Column<string>(type: "text", nullable: false),
                    PraktischVoorbereidingLabel = table.Column<string>(type: "text", nullable: false),
                    PraktischVoorbereidingTitel = table.Column<string>(type: "text", nullable: false),
                    PraktischVoorbereidingBeschrijving = table.Column<string>(type: "text", nullable: false),
                    Voorbereiding1Titel = table.Column<string>(type: "text", nullable: false),
                    Voorbereiding1Tekst = table.Column<string>(type: "text", nullable: false),
                    Voorbereiding2Titel = table.Column<string>(type: "text", nullable: false),
                    Voorbereiding2Tekst = table.Column<string>(type: "text", nullable: false),
                    Voorbereiding3Titel = table.Column<string>(type: "text", nullable: false),
                    Voorbereiding3Tekst = table.Column<string>(type: "text", nullable: false),
                    Voorbereiding4Titel = table.Column<string>(type: "text", nullable: false),
                    Voorbereiding4Tekst = table.Column<string>(type: "text", nullable: false),
                    VeelgesteldeVragenLabel = table.Column<string>(type: "text", nullable: false),
                    VeelgesteldeVragenTitel = table.Column<string>(type: "text", nullable: false),
                    PraktischHulpLabel = table.Column<string>(type: "text", nullable: false),
                    PraktischHulpTitel = table.Column<string>(type: "text", nullable: false),
                    PraktischHulpTekst = table.Column<string>(type: "text", nullable: false),
                    ContactHeroLabel = table.Column<string>(type: "text", nullable: false),
                    ContactHeroTitel = table.Column<string>(type: "text", nullable: false),
                    ContactHeroBeschrijving = table.Column<string>(type: "text", nullable: false),
                    ContactOrganisatieLabel = table.Column<string>(type: "text", nullable: false),
                    ContactOrganisatieTitel = table.Column<string>(type: "text", nullable: false),
                    ContactOrganisatieBeschrijving = table.Column<string>(type: "text", nullable: false),
                    ContactDeelnameTitel = table.Column<string>(type: "text", nullable: false),
                    ContactDeelnameTekst = table.Column<string>(type: "text", nullable: false),
                    ContactSamenwerkenTitel = table.Column<string>(type: "text", nullable: false),
                    ContactSamenwerkenTekst = table.Column<string>(type: "text", nullable: false),
                    ContactFormulierLabel = table.Column<string>(type: "text", nullable: false),
                    ContactFormulierTitel = table.Column<string>(type: "text", nullable: false),
                    ContactFormulierBeschrijving = table.Column<string>(type: "text", nullable: false),
                    ContactFormulierOpslagTekst = table.Column<string>(type: "text", nullable: false),
                    ContactAfsluitingLabel = table.Column<string>(type: "text", nullable: false),
                    ContactAfsluitingTitel = table.Column<string>(type: "text", nullable: false),
                    ContactAfsluitingTekst = table.Column<string>(type: "text", nullable: false),
                    SponsorHeroLabel = table.Column<string>(type: "text", nullable: false),
                    SponsorHeroTitel = table.Column<string>(type: "text", nullable: false),
                    SponsorHeroBeschrijving = table.Column<string>(type: "text", nullable: false),
                    SponsorDatabaseLabel = table.Column<string>(type: "text", nullable: false),
                    SponsorDatabaseTitel = table.Column<string>(type: "text", nullable: false),
                    SponsorDatabaseTekst = table.Column<string>(type: "text", nullable: false),
                    SponsorDankLabel = table.Column<string>(type: "text", nullable: false),
                    SponsorDankTitel = table.Column<string>(type: "text", nullable: false),
                    SponsorDankTekst = table.Column<string>(type: "text", nullable: false),
                    SponsorBronTekst = table.Column<string>(type: "text", nullable: false),
                    SponsorSamenwerkenLabel = table.Column<string>(type: "text", nullable: false),
                    SponsorSamenwerkenTitel = table.Column<string>(type: "text", nullable: false),
                    SponsorSamenwerkenTekst = table.Column<string>(type: "text", nullable: false),
                    SponsorSamenwerkenExtraTekst = table.Column<string>(type: "text", nullable: false),
                    InschrijfHeroLabel = table.Column<string>(type: "text", nullable: false),
                    InschrijfHeroTitel = table.Column<string>(type: "text", nullable: false),
                    InschrijfHeroBeschrijving = table.Column<string>(type: "text", nullable: false),
                    InschrijfFormulierLabel = table.Column<string>(type: "text", nullable: false),
                    InschrijfFormulierTitel = table.Column<string>(type: "text", nullable: false),
                    InschrijfFormulierBeschrijving = table.Column<string>(type: "text", nullable: false),
                    InschrijfMeldingTitel = table.Column<string>(type: "text", nullable: false),
                    InschrijfMeldingTekst = table.Column<string>(type: "text", nullable: false),
                    InschrijfWistJeDatTitel = table.Column<string>(type: "text", nullable: false),
                    InschrijfWistJeDatTekst = table.Column<string>(type: "text", nullable: false),
                    InschrijfAfsluitingLabel = table.Column<string>(type: "text", nullable: false),
                    InschrijfAfsluitingTitel = table.Column<string>(type: "text", nullable: false),
                    InschrijfAfsluitingTekst = table.Column<string>(type: "text", nullable: false),
                    FooterSlogan = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebsiteInhouden", x => x.WebsiteInhoudId);
                    table.ForeignKey(
                        name: "FK_WebsiteInhouden_Evenementen_EvenementId",
                        column: x => x.EvenementId,
                        principalTable: "Evenementen",
                        principalColumn: "EvenementId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VeelgesteldeVragen_EvenementId",
                table: "VeelgesteldeVragen",
                column: "EvenementId");

            migrationBuilder.CreateIndex(
                name: "IX_WebsiteInhouden_EvenementId",
                table: "WebsiteInhouden",
                column: "EvenementId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VeelgesteldeVragen");

            migrationBuilder.DropTable(
                name: "WebsiteInhouden");
        }
    }
}
