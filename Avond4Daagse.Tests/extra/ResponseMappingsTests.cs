using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Models;
using Xunit;
using RouteModel = Avond4DaagseBackend.Models.Route;

namespace Avond4Daagse.Tests.Expanded;

public class ResponseMappingsTests
{
    [Fact]
    public void Evenement_ToResponse_MaptVeldenEnNullGenesteObjecten()
    {
        var response = new Evenement
        {
            EvenementId = 5,
            Naam = "Avond4Daagse",
            Beschrijving = "Wandelweek",
            Datum = new DateOnly(2027, 5, 28),
            Locatie = "Den Haag",
            InschrijvingGeopend = true,
            Publicatiestatus = "ja"
        }.ToResponse();

        Assert.Equal(5, response.EvenementId);
        Assert.Equal("Avond4Daagse", response.Naam);
        Assert.Equal("Wandelweek", response.Beschrijving);
        Assert.Equal(new DateOnly(2027, 5, 28), response.Datum);
        Assert.Equal("Den Haag", response.Locatie);
        Assert.True(response.InschrijvingGeopend);
        Assert.Equal("ja", response.Publicatiestatus);
        Assert.NotNull(response.InzetSchema);
        Assert.NotNull(response.PraktischeInformatie);
        Assert.Empty(response.SponsorIds);
    }

    [Fact]
    public void Evenement_ToResponse_MaptInzetSchemaPraktischeInfoEnSponsors()
    {
        var evenement = new Evenement
        {
            InzetSchema = new InzetSchema { Tijd = new TimeOnly(18, 30), Datum = new DateOnly(2027, 5, 28), Taak = "Start" },
            PraktischeInformatie = new PraktischeInformatie { Bereikbaarheid = "Bus", Deelnemersinformatie = "Aanmelden" },
            EvenementSponsors = new List<EvenementSponsor> { new() { SponsorId = 12 } }
        };

        var response = evenement.ToResponse();
        Assert.Equal("Start", response.InzetSchema.Taak);
        Assert.Equal("Bus", response.PraktischeInformatie.Bereikbaarheid);
        Assert.Equal("Aanmelden", response.PraktischeInformatie.Deelnemersinformatie);
        Assert.Equal(new[] { 12 }, response.SponsorIds);
    }

    [Theory]
    [InlineData("", 0)]
    [InlineData("   ", 0)]
    public void Route_ToResponse_LegeOfOngeldigeGpxWordtLegeLijst(string json, int expectedCount)
    {
        var response = new RouteModel { GpxPuntenJson = json }.ToResponse();
        Assert.Equal(expectedCount, response.GpxPunten.Length);
    }

    [Fact]
    public void Route_ToResponse_OngeldigeJsonGeeftJsonException()
    {
        var route = new RouteModel { GpxPuntenJson = "not-json" };
        Assert.Throws<System.Text.Json.JsonException>(() => route.ToResponse());
    }

    [Fact]
    public void Route_ToResponse_DeserialiseertGpxEnEventNaam()
    {
        var response = new RouteModel
        {
            RouteId = 3,
            Naam = "5 km",
            Afstand = 5,
            Evenement = new Evenement { Naam = "Avond4Daagse" },
            GpxPuntenJson = "[[1.5,2.5],[3.5,4.5]]"
        }.ToResponse();

        Assert.Equal(3, response.RouteId);
        Assert.Equal("5 km", response.Naam);
        Assert.Equal(5, response.Afstand);
        Assert.Equal("Avond4Daagse", response.EvenementNaam);
        Assert.Equal(2, response.GpxPunten.Length);
        Assert.Equal(1.5, response.GpxPunten[0][0]);
    }

    [Fact]
    public void Route_ToResponse_OntbrekendEvenementGeeftLegeNaam()
    {
        var response = new RouteModel { Evenement = null! }.ToResponse();
        Assert.Equal(string.Empty, response.EvenementNaam);
    }

    [Fact]
    public void Sponsor_ToResponse_MaptVelden()
    {
        var response = new Sponsor { SponsorId = 2, Naam = "Sponsor" }.ToResponse();
        Assert.Equal(2, response.SponsorId);
        Assert.Equal("Sponsor", response.Naam);
    }

    [Fact]
    public void Inschrijving_ToResponse_MaptContactpersoonEnDeelnemers()
    {
        var inschrijving = new Inschrijving
        {
            InschrijvingId = 8,
            Status = "Betaald",
            AantalDeelnemers = 1,
            Contactpersoon = new Contactpersoon { Email = "ouder@example.com", Telefoonnummer = "0612345678" },
            Deelnemers = new List<Deelnemer>
            {
                new()
                {
                    DeelnemerId = 9,
                    Persoon = new Persoon { Voornaam = "Lisa", Achternaam = "Jansen" },
                    Deelname = new Deelname { School = "School", Geboortejaar = 2015, HoeveelheidKeer = 2 }
                }
            }
        };

        var response = inschrijving.ToResponse();
        Assert.Equal(8, response.InschrijvingId);
        Assert.Equal("Betaald", response.Status);
        Assert.Equal("ouder@example.com", response.Contactpersoon!.Email);
        Assert.Equal("0612345678", response.Contactpersoon.Telefoonnummer);
        Assert.Single(response.Deelnemers);
        Assert.Equal("Lisa", response.Deelnemers[0].Voornaam);
    }

    [Fact]
    public void Inschrijving_ToResponse_OntbrekendeContactpersoonBlijftNull()
    {
        var response = new Inschrijving { Contactpersoon = null! }.ToResponse();
        Assert.Null(response.Contactpersoon);
    }

    [Fact]
    public void Transactie_ToResponse_MaptBetalingEnNullBetaling()
    {
        var withPayment = new Transactie
        {
            TransactieId = 4,
            Bedrag = 12.50m,
            Betaling = new Betaling { Bedrag = 12.50m, Betaaldatum = new DateOnly(2027, 5, 1), Status = "Betaald" }
        }.ToResponse();
        var withoutPayment = new Transactie { Betaling = null }.ToResponse();

        Assert.Equal(4, withPayment.TransactieId);
        Assert.Equal(12.50m, withPayment.Betaling!.Bedrag);
        Assert.Equal("Betaald", withPayment.Betaling.Status);
        Assert.Null(withoutPayment.Betaling);
    }

    [Fact]
    public void Contactvraag_ToResponse_MaptAlleVelden()
    {
        var response = new Contactvraag
        {
            ContactvraagId = 1, Voornaam = "A", Achternaam = "B", Email = "a@b.nl",
            Onderwerp = "Vraag", Bericht = "Tekst", Datum = new DateOnly(2027, 1, 1),
            Status = "Nieuw", Conceptreactie = "Antwoord", GebruikerId = 3
        }.ToResponse();

        Assert.Equal(1, response.ContactvraagId);
        Assert.Equal("a@b.nl", response.Email);
        Assert.Equal("Antwoord", response.Conceptreactie);
        Assert.Equal(3, response.GebruikerId);
    }

    [Fact]
    public void Gebruiker_ToResponse_MaptGeenWachtwoord()
    {
        var response = new Gebruiker { GebruikerId = 2, Naam = "Admin", Email = "admin@example.com", Wachtwoord = "secret" }.ToResponse();
        Assert.Equal(2, response.GebruikerId);
        Assert.Equal("Admin", response.Naam);
        Assert.Equal("admin@example.com", response.Email);
        Assert.DoesNotContain("Wachtwoord", typeof(GebruikerResponse).GetProperties().Select(p => p.Name));
    }

    [Fact]
    public void Vrijwilliger_ToResponse_HandeltOntbrekendePersoonAf()
    {
        var response = new Vrijwilliger { VrijwilligersId = 3, Persoon = null! }.ToResponse();
        Assert.Equal(3, response.VrijwilligersId);
        Assert.Equal(string.Empty, response.Voornaam);
        Assert.Equal(string.Empty, response.Achternaam);
    }

    [Fact]
    public void Vrijwilliger_ToResponse_MaptPersoonsgegevens()
    {
        var response = new Vrijwilliger
        {
            Persoon = new Persoon { Voornaam = "Jan", Achternaam = "Jansen" },
            Status = "Actief", Telefoonnummer = "0612345678"
        }.ToResponse();
        Assert.Equal("Jan", response.Voornaam);
        Assert.Equal("Jansen", response.Achternaam);
        Assert.Equal("Actief", response.Status);
    }

    [Fact]
    public void Rol_ToResponse_MaptRechtIds()
    {
        var response = new Rol
        {
            RolId = 1,
            Naam = "Voorzitter",
            RolRechten = new List<RolRecht> { new() { RechtId = 2 }, new() { RechtId = 3 } }
        }.ToResponse();
        Assert.Equal(new[] { 2, 3 }, response.RechtIds);
    }

    [Fact]
    public void Recht_ToResponse_MaptVelden()
    {
        var response = new Recht { RechtId = 4, Naam = "Bewerken" }.ToResponse();
        Assert.Equal(4, response.RechtId);
        Assert.Equal("Bewerken", response.Naam);
    }

    [Fact]
    public void Taaktoewijzing_ToResponse_MaptVelden()
    {
        var response = new Taaktoewijzing { ToewijzingId = 1, VrijwilligersId = 2, TaakId = 3 }.ToResponse();
        Assert.Equal(1, response.ToewijzingId);
        Assert.Equal(2, response.VrijwilligersId);
        Assert.Equal(3, response.TaakId);
    }

    [Fact]
    public void Draaiboektaak_ToResponse_MaptGebruikerIds()
    {
        var response = new Draaiboektaak
        {
            TaakId = 7,
            Titel = "Verkeersplan",
            GebruikerDraaiboektaken = new List<GebruikerDraaiboektaak>
            {
                new() { GebruikerId = 11 }, new() { GebruikerId = 12 }
            }
        }.ToResponse();
        Assert.Equal(7, response.TaakId);
        Assert.Equal("Verkeersplan", response.Titel);
        Assert.Equal(new[] { 11, 12 }, response.GebruikerIds);
    }

    [Fact]
    public void Deelnemer_ToResponse_MaptNullEnGevuldeRelaties()
    {
        var empty = new Deelnemer { Persoon = null!, Deelname = null! }.ToResponse();
        Assert.Null(empty.Begeleider);
        Assert.Equal(string.Empty, empty.Voornaam);
        Assert.NotNull(empty.Deelname);

        var filled = new Deelnemer
        {
            DeelnemerId = 4,
            Persoon = new Persoon { Voornaam = "Lisa", Achternaam = "Jansen" },
            Deelname = new Deelname { School = "School", Geboortejaar = 2015, HoeveelheidKeer = 3, NeemtBegeleiderMee = true },
            Begeleider = new Begeleider { Naam = "Ouder", Email = "ouder@example.com", Status = "Bevestigd" }
        }.ToResponse();

        Assert.Equal(4, filled.DeelnemerId);
        Assert.Equal("Lisa", filled.Voornaam);
        Assert.Equal("Jansen", filled.Achternaam);
        Assert.Equal("Ouder", filled.Begeleider!.Naam);
        Assert.Equal("Bevestigd", filled.Begeleider.Status);
        Assert.Equal(3, filled.Deelname.HoeveelheidKeer);
        Assert.True(filled.Deelname.NeemtBegeleiderMee);
    }
}
