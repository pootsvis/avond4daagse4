
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Avond4Daagse.Tests.Integration;

public class PublicInputValidationIntegrationTests
    : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public PublicInputValidationIntegrationTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task BegeleiderBevestigen_LegeToken_Geeft400()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/begeleider/bevestigen",
            new
            {
                token = "",
                bevestigd = true
            }
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    [Fact]
    public async Task BegeleiderBevestigen_AlleenSpatiesAlsToken_Geeft400()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/begeleider/bevestigen",
            new
            {
                token = "   ",
                bevestigd = true
            }
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    [Fact]
    public async Task StripeWebhook_OntbrekendeSignature_Geeft400()
    {
        var response = await _client.PostAsync(
            "/api/Betaling/webhook",
            new StringContent("")
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    [Fact]
    public async Task WachtwoordReset_Aanvragen_LeegEmail_Geeft400()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/WachtwoordReset/aanvragen",
            new
            {
                email = ""
            }
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    [Fact]
    public async Task WachtwoordReset_Aanvragen_TeLangEmail_Geeft400()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/WachtwoordReset/aanvragen",
            new
            {
                email = new string('a', 255)
            }
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    [Fact]
    public async Task WachtwoordReset_Bevestigen_LegeToken_Geeft400()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/WachtwoordReset/bevestigen",
            new
            {
                token = "",
                nieuwWachtwoord = "DitIsEenLangWachtwoord123!",
                bevestigWachtwoord = "DitIsEenLangWachtwoord123!"
            }
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    [Fact]
    public async Task WachtwoordReset_Bevestigen_TeKortWachtwoord_Geeft400()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/WachtwoordReset/bevestigen",
            new
            {
                token = new string('A', 64),
                nieuwWachtwoord = "kort",
                bevestigWachtwoord = "kort"
            }
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    [Fact]
    public async Task WachtwoordReset_Bevestigen_WachtwoordenVerschillen_Geeft400()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/WachtwoordReset/bevestigen",
            new
            {
                token = new string('A', 64),
                nieuwWachtwoord = "DitIsEenLangWachtwoord123!",
                bevestigWachtwoord = "DitIsEenAnderWachtwoord123!"
            }
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Login_OnbekendeGebruiker_Geeft401()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/Auth/login",
            new
            {
                email = "bestaat-niet@example.com",
                wachtwoord = "OnjuistWachtwoord123!"
            }
        );

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode
        );
    }
}
