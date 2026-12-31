
using Avond4DaagseBackend.DTOs;
using Xunit;

namespace Avond4Daagse.Tests.DTOs;

public class DtoSecurityTests
{
    [Fact]
    public void GebruikerResponse_BevatGeenWachtwoord()
    {
        var properties = typeof(GebruikerResponse).GetProperties();

        Assert.DoesNotContain(
            properties,
            property =>
                property.Name.Contains(
                    "Wachtwoord",
                    StringComparison.OrdinalIgnoreCase
                )
        );
    }

    [Fact]
    public void GebruikerResponse_BevatGeenPasswordHash()
    {
        var properties = typeof(GebruikerResponse).GetProperties();

        Assert.DoesNotContain(
            properties,
            property =>
                property.Name.Contains(
                    "PasswordHash",
                    StringComparison.OrdinalIgnoreCase
                )
        );
    }

    [Fact]
    public void GebruikerResponse_BevatGebruikersgegevens()
    {
        var response = new GebruikerResponse
        {
            GebruikerId = 1,
            Naam = "Beheerder",
            Email = "beheerder@example.com"
        };

        Assert.Equal(1, response.GebruikerId);
        Assert.Equal("Beheerder", response.Naam);
        Assert.Equal("beheerder@example.com", response.Email);
    }

    [Fact]
    public void InschrijvingResponse_HeeftDeelnemerslijst()
    {
        var response = new InschrijvingResponse();

        Assert.NotNull(response.Deelnemers);
        Assert.Empty(response.Deelnemers);
    }

    [Fact]
    public void DeelnemerResponse_BegeleiderIsOptioneel()
    {
        var response = new DeelnemerResponse();

        Assert.Null(response.Begeleider);
    }

    [Fact]
    public void DeelnemerResponse_KanBegeleiderWeergeven()
    {
        var response = new DeelnemerResponse
        {
            DeelnemerId = 1,
            Voornaam = "Lisa",
            Achternaam = "Jansen",
            Begeleider = new BegeleiderResponse
            {
                Naam = "Jan Jansen",
                Email = "jan@example.com",
                Status = "In afwachting"
            }
        };

        Assert.NotNull(response.Begeleider);
        Assert.Equal("Jan Jansen", response.Begeleider.Naam);
        Assert.Equal("jan@example.com", response.Begeleider.Email);
        Assert.Equal("In afwachting", response.Begeleider.Status);
    }
}
