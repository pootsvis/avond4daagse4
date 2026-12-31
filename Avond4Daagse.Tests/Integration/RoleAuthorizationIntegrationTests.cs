
using System.Security.Claims;
using System.Text.Encodings.Web;
using Avond4Daagse.Tests.Integration;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;
using Microsoft.Extensions.Logging;

namespace Avond4Daagse.Tests.Integration;

// Testfactory waarmee we zelf een gebruikersrol kunnen instellen.
public class RoleAuthorizationApiFactory : ApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.ConfigureTestServices(services =>
        {
            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = "TestRole";
                    options.DefaultChallengeScheme = "TestRole";
                    options.DefaultForbidScheme = "TestRole";
                })
                .AddScheme<AuthenticationSchemeOptions, HeaderRoleAuthenticationHandler>(
                    "TestRole",
                    options => { }
                );
        });
    }
}

// Leest de testrol uit de HTTP-header X-Test-Role.
public class HeaderRoleAuthenticationHandler
    : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public HeaderRoleAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder
    ) : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("X-Test-Role", out var roleHeader))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        string role = roleHeader.ToString();

        if (string.IsNullOrWhiteSpace(role))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, "testgebruiker"),
            new Claim(ClaimTypes.Role, role)
        };

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);

        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}

public class RoleAuthorizationIntegrationTests
    : IClassFixture<RoleAuthorizationApiFactory>
{
    private readonly HttpClient _client;

    public RoleAuthorizationIntegrationTests(
        RoleAuthorizationApiFactory factory
    )
    {
        _client = factory.CreateClient();
    }

    private async Task<HttpResponseMessage> GetAsRole(
        string url,
        string role
    )
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("X-Test-Role", role);

        return await _client.SendAsync(request);
    }

    // ==========================================
    // JUISTE ROLLEN KRIJGEN TOEGANG
    // ==========================================

    [Theory]
    [InlineData("/api/Inschrijving", "Voorzitter")]
    [InlineData("/api/Transactie", "Penningmeester")]
    [InlineData("/api/ContactVraag", "Secretaris")]
    [InlineData("/api/Gebruiker", "Voorzitter")]
    [InlineData("/api/Draaiboek", "Vrijwilliger")]
    [InlineData("/api/Taaktoewijzing", "Secretaris")]
    [InlineData("/api/Inzetschema", "Vrijwilliger")]
    public async Task JuisteRol_KrijgtToegangTotOverzicht(
        string url,
        string role
    )
    {
        var response = await GetAsRole(url, role);

        Assert.Equal(
            System.Net.HttpStatusCode.OK,
            response.StatusCode
        );
    }

    // ==========================================
    // VERKEERDE ROLLEN KRIJGEN GEEN TOEGANG
    // ==========================================

    [Theory]
    [InlineData("/api/Inschrijving", "Gast")]
    [InlineData("/api/Transactie", "Voorzitter")]
    [InlineData("/api/ContactVraag", "Voorzitter")]
    [InlineData("/api/Gebruiker", "Secretaris")]
    [InlineData("/api/Draaiboek", "Gast")]
    [InlineData("/api/Taaktoewijzing", "Gast")]
    [InlineData("/api/Inzetschema", "Gast")]
    public async Task VerkeerdeRol_Krijgt403(
        string url,
        string role
    )
    {
        var response = await GetAsRole(url, role);

        Assert.Equal(
            System.Net.HttpStatusCode.Forbidden,
            response.StatusCode
        );
    }

    // ==========================================
    // NIET INGelogDE GEBRUIKER
    // ==========================================

    [Fact]
    public async Task AnoniemeGebruiker_Krijgt401BijBeschermdEndpoint()
    {
        var response = await _client.GetAsync("/api/Inschrijving");

        Assert.Equal(
            System.Net.HttpStatusCode.Unauthorized,
            response.StatusCode
        );
    }

    // ==========================================
    // DETAILPAGINA'S MET ONBEKEND ID
    // ==========================================

    [Theory]
    [InlineData("/api/Inschrijving/999999", "Voorzitter")]
    [InlineData("/api/Transactie/999999", "Penningmeester")]
    [InlineData("/api/ContactVraag/999999", "Secretaris")]
    [InlineData("/api/Draaiboek/999999", "Vrijwilliger")]
    [InlineData("/api/Taaktoewijzing/999999", "Secretaris")]
    public async Task OnbekendId_Geeft404(
        string url,
        string role
    )
    {
        var response = await GetAsRole(url, role);

        Assert.Equal(
            System.Net.HttpStatusCode.NotFound,
            response.StatusCode
        );
    }

    // ==========================================
    // PUBLIEKE PAGINA'S
    // ==========================================

    [Fact]
    public async Task Evenementenlijst_IsPubliekToegankelijk()
    {
        var response = await _client.GetAsync("/api/Evenement");

        Assert.Equal(
            System.Net.HttpStatusCode.OK,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Routenlijst_IsPubliekToegankelijk()
    {
        var response = await _client.GetAsync("/api/Route");

        Assert.Equal(
            System.Net.HttpStatusCode.OK,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Sponsorlijst_IsPubliekToegankelijk()
    {
        var response = await _client.GetAsync("/api/Sponsor");

        Assert.Equal(
            System.Net.HttpStatusCode.OK,
            response.StatusCode
        );
    }
}
