
using Avond4DaagseBackend.Models;

namespace Avond4DaagseBackend.Services;

public static class WebsiteInhoudDefaults
{
    public static WebsiteInhoud MaakStandaardInhoud()
    {
        return new WebsiteInhoud
        {
            // Homepage
            HeroTitel = "Vier avonden. Duizend herinneringen.",
            HeroBeschrijving = "Samen op pad, nieuwe herinneringen maken en genieten van vier bijzondere wandelavonden. Beleef de Avond4daagse met vrienden, familie en buurtgenoten.",
            ProgrammaTitel = "Vier avonden. Eén bijzonder avontuur.",
            ProgrammaBeschrijving = "Bekijk welke wandelavond eraan komt en volg het programma. Zodra de organisatie de planning bevestigt, verschijnen de juiste datums en routegegevens.",
            PlanningOpmerking = "De definitieve planning wordt nog bekendgemaakt.",
            ProgrammaDisclaimer = "De route- en datumgegevens zijn nog niet definitief. De organisatie maakt de officiële planning bekend.",
            InschrijvenBeschrijving = "Ontdek hoe deelname werkt en bekijk de inschrijfpagina voor het evenement.",
            PraktischeInfoBeschrijving = "Lees wat je mee moet nemen, hoe je je voorbereidt en bekijk de veelgestelde vragen.",
            ContactBeschrijving = "Een vraag over het evenement, vrijwilligerswerk of sponsoring? Hier vind je meer informatie.",
            AfsluitingLabel = "SAMEN OP PAD",
            AfsluitingTitel = "De mooiste herinneringen maak je samen.",
            AfsluitingBeschrijving = "Vier avonden vol beweging, gezelligheid en bijzondere momenten. Ontdek de Avond4daagse en maak je klaar voor 2027.",

            // Routes
            RoutesHeroLabel = "ONTDEK DE WANDELING",
            RoutesHeroTitel = "Elke avond een nieuw avontuur.",
            RoutesHeroBeschrijving = "Vier avonden samen op pad. Ontdek de afstanden en verken de omgeving op een echte interactieve kaart.",
            RoutesVoorlopigLabel = "Voorlopige routeinformatie",
            RoutesVoorlopigTekst = "De organisatie moet de officiële routes en evenementdatums nog bevestigen. Testroutes zijn geen officiële wandelroutes.",
            RoutesWerkwijzeLabel = "ZO WERKT HET",
            RoutesWerkwijzeTitel = "Goed voorbereid op pad.",
            RoutesKiesAfstandTitel = "Kies je afstand",
            RoutesKiesAfstandTekst = "Bekijk welke wandelafstand het beste bij je past.",
            RoutesBekijkRouteTitel = "Bekijk de route",
            RoutesBekijkRouteTekst = "Zodra de routes bekend zijn, verschijnen de officiële routekaarten hier.",
            RoutesWandelSamenTitel = "Wandel samen",
            RoutesWandelSamenTekst = "Neem je wandelschoenen en water mee en geniet van vier gezellige avonden.",

            // Praktische informatie
            PraktischHeroLabel = "ALLES OP EEN RIJTJE",
            PraktischHeroTitel = "Goed voorbereid. Zorgeloos genieten.",
            PraktischHeroBeschrijving = "Van wandelschoenen tot starttijden. Hier vind je de belangrijkste informatie voor een fijne Avond4daagse.",
            PraktischOverzichtLabel = "IN ÉÉN OOGOPSLAG",
            PraktischOverzichtTitel = "Dit moet je weten.",
            PraktischOverzichtTekst = "Onderstaande evenementgegevens zijn afkomstig uit de projectmock-up en moeten nog definitief worden bevestigd.",
            PraktischVoorbereidingLabel = "VOORBEREIDING",
            PraktischVoorbereidingTitel = "Klaar voor de eerste stap?",
            PraktischVoorbereidingBeschrijving = "Met een paar eenvoudige dingen maak je de wandeling voor jezelf en je groep een stuk prettiger.",
            Voorbereiding1Titel = "Goede schoenen",
            Voorbereiding1Tekst = "Loop op comfortabele schoenen die je gewend bent.",
            Voorbereiding2Titel = "Genoeg drinken",
            Voorbereiding2Tekst = "Neem een gevulde bidon mee.",
            Voorbereiding3Titel = "Passende kleding",
            Voorbereiding3Tekst = "Houd rekening met het weer.",
            Voorbereiding4Titel = "Op tijd aanwezig",
            Voorbereiding4Tekst = "Controleer vooraf de definitieve startinformatie.",
            VeelgesteldeVragenLabel = "VEELGESTELDE VRAGEN",
            VeelgesteldeVragenTitel = "Heb je nog vragen?",
            PraktischHulpLabel = "HULP NODIG?",
            PraktischHulpTitel = "We helpen je graag verder.",
            PraktischHulpTekst = "Staat jouw vraag hier niet tussen? Via de contactpagina kun je alvast het contactformulier bekijken.",

            // Contact
            ContactHeroLabel = "WE HOREN GRAAG VAN JE",
            ContactHeroTitel = "Een vraag? Laat van je horen.",
            ContactHeroBeschrijving = "Heb je een vraag over deelname, een wandelroute of sponsoring? Hier vind je de juiste plek om contact op te nemen.",
            ContactOrganisatieLabel = "CONTACT & ORGANISATIE",
            ContactOrganisatieTitel = "Samen maken we het mogelijk.",
            ContactOrganisatieBeschrijving = "De Avond4daagse brengt deelnemers, vrijwilligers en lokale partners samen.",
            ContactDeelnameTitel = "Vragen over deelname",
            ContactDeelnameTekst = "Bekijk eerst de praktische informatie of stuur je vraag via het formulier.",
            ContactSamenwerkenTitel = "Samenwerken?",
            ContactSamenwerkenTekst = "Ook bedrijven en lokale organisaties kunnen interesse tonen in sponsoring.",
            ContactFormulierLabel = "STUUR EEN VRAAG",
            ContactFormulierTitel = "Waarmee kunnen we helpen?",
            ContactFormulierBeschrijving = "Vul je gegevens en bericht in.",
            ContactFormulierOpslagTekst = "Na verzending wordt je vraag opgeslagen in het systeem, zodat de organisatie deze kan bekijken.",
            ContactAfsluitingLabel = "VIER AVONDEN SAMEN",
            ContactAfsluitingTitel = "Iedereen draagt een steentje bij.",
            ContactAfsluitingTekst = "Deelnemers, ouders, vrijwilligers en sponsoren maken samen de sfeer van de Avond4daagse.",

            // Sponsoren
            SponsorHeroLabel = "SAMEN MAKEN WE HET MOGELIJK",
            SponsorHeroTitel = "Achter elke mooie herinnering staan betrokken partners.",
            SponsorHeroBeschrijving = "Een geslaagde Avond4daagse maken we samen. Lokale bedrijven, organisaties en vrijwilligers dragen bij aan vier bijzondere wandelavonden.",
            SponsorDatabaseLabel = "MET DANK AAN",
            SponsorDatabaseTitel = "Onze partners van 2026.",
            SponsorDatabaseTekst = "Deze organisaties hebben de Avond4daagse in Lansingerland in 2026 ondersteund. Samen maakten zij het evenement mogelijk.",
            SponsorDankLabel = "MET DANK AAN",
            SponsorDankTitel = "Onze partners.",
            SponsorDankTekst = "Samen maakten zij het evenement mogelijk.",
            SponsorBronTekst = "Sponsorenoverzicht van de editie 2026. Partners voor 2027 worden na bevestiging bijgewerkt.",
            SponsorSamenwerkenLabel = "SAMENWERKEN IN 2027",
            SponsorSamenwerkenTitel = "Samen maken we het verschil.",
            SponsorSamenwerkenTekst = "Sponsoren helpen de Avond4daagse mogelijk te maken. Van materialen tot ondersteuning onderweg: iedere bijdrage telt.",
            SponsorSamenwerkenExtraTekst = "Interesse om sponsor te worden? Stuur ons een bericht via het contactformulier.",

            // Inschrijven
            InschrijfHeroLabel = "DOE MEE IN 2027",
            InschrijfHeroTitel = "Jouw avontuur begint hier.",
            InschrijfHeroBeschrijving = "Vier avonden wandelen, lachen en herinneringen maken. Bereid je inschrijving voor in een paar stappen.",
            InschrijfFormulierLabel = "INSCHRIJVING",
            InschrijfFormulierTitel = "Wie loopt er mee?",
            InschrijfFormulierBeschrijving = "Vul de gegevens van de deelnemers in. Je kunt meerdere deelnemers toevoegen. Geef per deelnemer aan of er een begeleider meeloopt.",
            InschrijfMeldingTitel = "Inschrijving voorbereiden",
            InschrijfMeldingTekst = "Je gegevens worden pas opgeslagen wanneer je de inschrijving op de controlepagina bevestigt. Er wordt nog niet betaald.",
            InschrijfWistJeDatTitel = "Wist je dat?",
            InschrijfWistJeDatTekst = "De Avond4daagse draait om samen bewegen en plezier maken. Het gaat niet om wie als eerste bij de finish is.",
            InschrijfAfsluitingLabel = "SAMEN WANDELEN",
            InschrijfAfsluitingTitel = "Vier avonden vol mooie momenten.",
            InschrijfAfsluitingTekst = "Van de eerste stappen tot de feestelijke finish: iedereen wandelt op zijn eigen tempo.",

            // Footer
            FooterSlogan = "Vier avonden. Duizend herinneringen."
        };
    }
}
