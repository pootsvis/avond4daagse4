
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Avond4Daagse.Tests.Integration;

public class AdditionalPublicEndpointsIntegrationTests
    : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public AdditionalPublicEndpointsIntegrationTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    // ==========================================
    // WEBSITE-INHOUD
    // ==========================================

    [Fact]
    public async Task WebsiteInhoud_OnbekendEvenement_Geeft404()
    {
        var response = await _client.GetAsync(
            "/api/WebsiteInhoud/999999"
        );

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode
        );
    }

    // ==========================================
    // STRIPE CHECKOUT
    // ==========================================

    [Fact]
    public async Task StripeCheckout_OngeldigInschrijvingId_Geeft400()
    {
        var aanvraag = new
        {
            inschrijvingId = 0
        };

        var response = await _client.PostAsJsonAsync(
            "/api/Betaling/stripe-checkout",
            aanvraag
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    [Fact]
    public async Task StripeCheckout_OnbekendeInschrijving_Geeft404()
    {
        var aanvraag = new
        {
            inschrijvingId = 999999
        };

        var response = await _client.PostAsJsonAsync(
            "/api/Betaling/stripe-checkout",
            aanvraag
        );

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode
        );
    }

    [Fact]
    public async Task StripeAnnuleren_OntbrekendeGegevens_Geeft400()
    {
        var response = await _client.PostAsync(
            "/api/Betaling/annuleren?inschrijvingId=0&sessionId=",
            null
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    // ==========================================
    // WACHTWOORD RESET
    // ==========================================

    [Fact]
    public async Task WachtwoordReset_OnbekendToken_Geeft400()
    {
        var aanvraag = new
        {
            token = new string('A', 64),
            nieuwWachtwoord = "NieuwWachtwoord123!",
            bevestigWachtwoord = "NieuwWachtwoord123!"
        };

        var response = await _client.PostAsJsonAsync(
            "/api/WachtwoordReset/bevestigen",
            aanvraag
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    [Fact]
    public async Task WachtwoordReset_NietOvereenkomendeWachtwoorden_Geeft400()
    {
        var aanvraag = new
        {
            token = new string('A', 64),
            nieuwWachtwoord = "NieuwWachtwoord123!",
            bevestigWachtwoord = "AnderWachtwoord123!"
        };

        var response = await _client.PostAsJsonAsync(
            "/api/WachtwoordReset/bevestigen",
            aanvraag
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    [Fact]
    public async Task WachtwoordReset_OnbekendEmailadres_Geeft200()
    {
        var aanvraag = new
        {
            email = $"onbekend-{Guid.NewGuid():N}@example.com"
        };

        var response = await _client.PostAsJsonAsync(
            "/api/WachtwoordReset/aanvragen",
            aanvraag
        );

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );
    }
}
