
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Integration;

public class ApiIntegrationTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;
    private readonly ApiFactory _factory;

    public ApiIntegrationTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetInschrijvingen_ZonderInloggen_Geeft401()
    {
        var response = await _client.GetAsync("/api/Inschrijving");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetInschrijving_ZonderInloggen_Geeft401()
    {
        var response = await _client.GetAsync("/api/Inschrijving/1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetMijnAccount_ZonderInloggen_Geeft401()
    {
        var response = await _client.GetAsync("/api/Auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateInschrijving_OngeldigEmail_Geeft400()
    {
        await SeedEvenementAsync();

        var aanvraag = MaakAanvraag(
            "dit-is-geen-email",
            false
        );

        var response = await _client.PostAsJsonAsync(
            "/api/Inschrijving",
            aanvraag
        );

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateInschrijving_ZonderBegeleider_Geeft201()
    {
        await SeedEvenementAsync();

        var aanvraag = MaakAanvraag(
            "deelnemer@test.nl",
            false
        );

        var response = await _client.PostAsJsonAsync(
            "/api/Inschrijving",
            aanvraag
        );

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var resultaat =
            await response.Content.ReadFromJsonAsync<JsonElement>();

        var deelnemers = resultaat.GetProperty("deelnemers");

        Assert.Equal(1, deelnemers.GetArrayLength());

        var deelnemer = deelnemers[0];

        Assert.Equal(
            "Test",
            deelnemer.GetProperty("voornaam").GetString()
        );

        Assert.Equal(
            JsonValueKind.Null,
            deelnemer.GetProperty("begeleider").ValueKind
        );
    }

    [Fact]
    public async Task CreateInschrijving_MetBegeleider_SlaatBegeleiderOp()
    {
        await SeedEvenementAsync();

        var aanvraag = MaakAanvraag(
            "deelnemer@test.nl",
            true
        );

        var response = await _client.PostAsJsonAsync(
            "/api/Inschrijving",
            aanvraag
        );

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var resultaat =
            await response.Content.ReadFromJsonAsync<JsonElement>();

        var deelnemer = resultaat.GetProperty("deelnemers")[0];
        var begeleider = deelnemer.GetProperty("begeleider");

        Assert.Equal(
            "Jan Begeleider",
            begeleider.GetProperty("naam").GetString()
        );

        Assert.Equal(
            "begeleider@test.nl",
            begeleider.GetProperty("email").GetString()
        );

        Assert.Equal(
            "In afwachting",
            begeleider.GetProperty("status").GetString()
        );
    }

    private static object MaakAanvraag(
        string email,
        bool neemtBegeleiderMee)
    {
        return new
        {
            evenementId = 1,
            aantalDeelnemers = 1,
            afstandKm = 5,

            contactpersoon = new
            {
                email = email,
                telefoonnummer = "0612345678"
            },

            deelnemers = new[]
            {
                new
                {
                    voornaam = "Test",
                    achternaam = "Deelnemer",
                    school = "Testschool",
                    geboortedatum = "2015-01-01",
                    hoeveelheidKeer = 1,

                    neemtBegeleiderMee = neemtBegeleiderMee,

                    begeleiderNaam = neemtBegeleiderMee
                        ? "Jan Begeleider"
                        : null,

                    begeleiderEmail = neemtBegeleiderMee
                        ? "begeleider@test.nl"
                        : null
                }
            }
        };
    }

    private async Task SeedEvenementAsync()
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        if (await context.Evenementen.AnyAsync(e => e.EvenementId == 1))
        {
            return;
        }

        var evenement = new Evenement
        {
            Naam = "Testevenement",
            Beschrijving = "Test",
            Datum = new DateOnly(2027, 5, 28),
            Locatie = "Den Haag",
            InschrijvingGeopend = true,
            Publicatiestatus = "ja",

            InzetSchema = new InzetSchema
            {
                Tijd = new TimeOnly(18, 0),
                Datum = new DateOnly(2027, 5, 28),
                Taak = "Test"
            },

            PraktischeInformatie = new PraktischeInformatie
            {
                Bereikbaarheid = "Test",
                Deelnemersinformatie = "Test"
            }
        };

        context.Evenementen.Add(evenement);

        await context.SaveChangesAsync();
    }
}
