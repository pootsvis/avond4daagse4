
using System.ComponentModel.DataAnnotations;
using Avond4DaagseBackend.DTOs;
using Xunit;

namespace Avond4Daagse.Tests.DTOs;

public class DtoValidationTests
{
    private static bool IsValid(object dto)
    {
        var results = new List<ValidationResult>();

        return Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true
        );
    }

    // ==========================================
    // CONTACTVRAAG DTO
    // ==========================================

    [Fact]
    public void CreateContactvraag_LegeVelden_IsOngeldig()
    {
        var dto = new CreateContactvraagDto();

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateContactvraag_GeldigeGegevens_IsGeldig()
    {
        var dto = new CreateContactvraagDto
        {
            Voornaam = "Jan",
            Achternaam = "Jansen",
            Email = "jan@example.com",
            Onderwerp = "Vraag over inschrijving",
            Bericht = "Ik heb een vraag over de inschrijving."
        };

        Assert.True(IsValid(dto));
    }

    [Fact]
    public void CreateContactvraag_OngeldigEmailadres_IsOngeldig()
    {
        var dto = new CreateContactvraagDto
        {
            Voornaam = "Jan",
            Achternaam = "Jansen",
            Email = "geen-email",
            Onderwerp = "Vraag",
            Bericht = "Dit is een bericht."
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateContactvraag_TeLangBericht_IsOngeldig()
    {
        var dto = new CreateContactvraagDto
        {
            Voornaam = "Jan",
            Achternaam = "Jansen",
            Email = "jan@example.com",
            Onderwerp = "Vraag",
            Bericht = new string('A', 2001)
        };

        Assert.False(IsValid(dto));
    }

    // ==========================================
    // DEELNEMER DTO
    // ==========================================

    [Fact]
    public void CreateDeelnemer_OntbrekendeNaam_IsOngeldig()
    {
        var dto = new CreateDeelnemerDto
        {
            Voornaam = "",
            Achternaam = "Jansen",
            Deelname = new DeelnameDto
            {
                School = "Basisschool",
                Geboortejaar = 2012,
                HoeveelheidKeer = 1
            }
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateDeelnemer_GeldigeGegevens_IsGeldig()
    {
        var dto = new CreateDeelnemerDto
        {
            Voornaam = "Lisa",
            Achternaam = "Jansen",
            Deelname = new DeelnameDto
            {
                School = "Basisschool",
                Geboortejaar = 2012,
                HoeveelheidKeer = 2
            }
        };

        Assert.True(IsValid(dto));
    }

    [Fact]
    public void DeelnameDto_GeboortejaarBuitenGrenzen_IsOngeldig()
    {
        var dto = new DeelnameDto
        {
            School = "Basisschool",
            Geboortejaar = 2200,
            HoeveelheidKeer = 1
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void DeelnameDto_HoeveelheidKeerNegatief_IsOngeldig()
    {
        var dto = new DeelnameDto
        {
            School = "Basisschool",
            Geboortejaar = 2012,
            HoeveelheidKeer = -1
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void DeelnameDto_HoeveelheidKeerBoven100_IsOngeldig()
    {
        var dto = new DeelnameDto
        {
            School = "Basisschool",
            Geboortejaar = 2012,
            HoeveelheidKeer = 101
        };

        Assert.False(IsValid(dto));
    }

    // ==========================================
    // GEBRUIKER DTO
    // ==========================================

    [Fact]
    public void CreateGebruiker_OngeldigEmailadres_IsOngeldig()
    {
        var dto = new CreateGebruikerDto
        {
            Naam = "Beheerder",
            Email = "geen-email",
            Wachtwoord = "Wachtwoord123"
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateGebruiker_TeKortWachtwoord_IsOngeldig()
    {
        var dto = new CreateGebruikerDto
        {
            Naam = "Beheerder",
            Email = "beheerder@example.com",
            Wachtwoord = "kort"
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateGebruiker_GeldigeGegevens_IsGeldig()
    {
        var dto = new CreateGebruikerDto
        {
            Naam = "Beheerder",
            Email = "beheerder@example.com",
            Wachtwoord = "Wachtwoord123!"
        };

        Assert.True(IsValid(dto));
    }

    // ==========================================
    // ROUTE DTO
    // ==========================================

    [Fact]
    public void CreateRoute_AfstandTeKlein_IsOngeldig()
    {
        var dto = new CreateRouteDto
        {
            Naam = "Korte route",
            Afstand = 0,
            Wandelavond = 1
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateRoute_AfstandTeGroot_IsOngeldig()
    {
        var dto = new CreateRouteDto
        {
            Naam = "Lange route",
            Afstand = 501,
            Wandelavond = 1
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateRoute_OngeldigeWandelavond_IsOngeldig()
    {
        var dto = new CreateRouteDto
        {
            Naam = "Route",
            Afstand = 5,
            Wandelavond = 5
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateRoute_GeldigeGegevens_IsGeldig()
    {
        var dto = new CreateRouteDto
        {
            Naam = "Route 5 km",
            Afstand = 5,
            Wandelavond = 1,
            Startlocatie = "Den Haag"
        };

        Assert.True(IsValid(dto));
    }

    // ==========================================
    // SPONSOR DTO
    // ==========================================

    [Fact]
    public void CreateSponsor_LegeNaam_IsOngeldig()
    {
        var dto = new CreateSponsorDto
        {
            Naam = ""
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateSponsor_GeldigeNaam_IsGeldig()
    {
        var dto = new CreateSponsorDto
        {
            Naam = "Lokale sponsor"
        };

        Assert.True(IsValid(dto));
    }

    // ==========================================
    // TRANSACTIE DTO
    // ==========================================

    [Fact]
    public void CreateTransactie_NegatiefBedrag_IsOngeldig()
    {
        var dto = new CreateTransactieDto
        {
            Type = "Inkomst",
            Bedrag = -10,
            Betaalstatus = "Betaald"
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateTransactie_NulBedrag_IsOngeldig()
    {
        var dto = new CreateTransactieDto
        {
            Type = "Inkomst",
            Bedrag = 0,
            Betaalstatus = "Betaald"
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateTransactie_GeldigBedrag_IsGeldig()
    {
        var dto = new CreateTransactieDto
        {
            Type = "Inkomst",
            Bedrag = 25,
            Betaalstatus = "Betaald"
        };

        Assert.True(IsValid(dto));
    }

    // ==========================================
    // EVENEMENT DTO
    // ==========================================

    [Fact]
    public void CreateEvenement_OntbrekendeNaam_IsOngeldig()
    {
        var dto = new CreateEvenementDto
        {
            Naam = "",
            Locatie = "Den Haag",
            InzetSchema = new InzetSchemaDto(),
            PraktischeInformatie = new PraktischeInformatieDto()
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateEvenement_OntbrekendeInzetSchema_IsOngeldig()
    {
        var dto = new CreateEvenementDto
        {
            Naam = "Avond4Daagse",
            Locatie = "Den Haag",
            InzetSchema = null!,
            PraktischeInformatie = new PraktischeInformatieDto()
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateEvenement_GeldigeGegevens_IsGeldig()
    {
        var dto = new CreateEvenementDto
        {
            Naam = "Avond4Daagse 2027",
            Locatie = "Den Haag",
            InzetSchema = new InzetSchemaDto(),
            PraktischeInformatie = new PraktischeInformatieDto()
        };

        Assert.True(IsValid(dto));
    }

    // ==========================================
    // VRIJWILLIGER DTO
    // ==========================================

    [Fact]
    public void CreateVrijwilliger_OntbrekendeTelefoon_IsOngeldig()
    {
        var dto = new CreateVrijwilligerDto
        {
            Voornaam = "Jan",
            Achternaam = "Jansen",
            Telefoonnummer = ""
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateVrijwilliger_GeldigeGegevens_IsGeldig()
    {
        var dto = new CreateVrijwilligerDto
        {
            Voornaam = "Jan",
            Achternaam = "Jansen",
            Telefoonnummer = "0612345678"
        };

        Assert.True(IsValid(dto));
    }

    // ==========================================
    // WACHTWOORD EN LOGIN DTO
    // ==========================================

    [Fact]
    public void LoginDto_OntbrekendWachtwoord_IsOngeldig()
    {
        var dto = new LoginDto
        {
            Email = "jan@example.com",
            Wachtwoord = ""
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void LoginDto_OngeldigEmailadres_IsOngeldig()
    {
        var dto = new LoginDto
        {
            Email = "geen-email",
            Wachtwoord = "Wachtwoord123!"
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void RegisterDto_TeKortWachtwoord_IsOngeldig()
    {
        var dto = new RegisterDto
        {
            Naam = "Jan",
            Email = "jan@example.com",
            Wachtwoord = "kort"
        };

        Assert.False(IsValid(dto));
    }
}
