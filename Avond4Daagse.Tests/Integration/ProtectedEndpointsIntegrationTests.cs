
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Avond4Daagse.Tests.Integration;

public class ProtectedEndpointsIntegrationTests
    : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public ProtectedEndpointsIntegrationTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    public static IEnumerable<object[]> Endpoints =>
        new List<object[]>
        {
            // Beschikbaarheid
            new object[] { "GET", "/api/Beschikbaarheid/me" },
            new object[] { "PUT", "/api/Beschikbaarheid/me" },
            new object[] { "PUT", "/api/Beschikbaarheid/koppel/1" },

            // Certificaten
            new object[] { "GET", "/api/Certificaat/me" },
            new object[] { "POST", "/api/Certificaat/me" },
            new object[] { "GET", "/api/Certificaat/me/download" },
            new object[] { "DELETE", "/api/Certificaat/me" },
            new object[] { "GET", "/api/Certificaat" },
            new object[] { "GET", "/api/Certificaat/1/download" },
            new object[] { "PUT", "/api/Certificaat/1/status" },

            // Contactvragen
            new object[] { "GET", "/api/ContactVraag" },
            new object[] { "GET", "/api/ContactVraag/1" },
            new object[] { "PUT", "/api/ContactVraag/1" },
            new object[] { "DELETE", "/api/ContactVraag/1" },

            // Deelnemers
            new object[] { "GET", "/api/Deelnemer" },
            new object[] { "GET", "/api/Deelnemer/1" },
            new object[] { "PUT", "/api/Deelnemer/1" },
            new object[] { "DELETE", "/api/Deelnemer/1" },

            // Docenten
            new object[] { "GET", "/api/Docent/leerlingen" },
            new object[] { "GET", "/api/Docent/inschrijvingen" },
            new object[] { "POST", "/api/Docent" },

            // Draaiboek
            new object[] { "GET", "/api/Draaiboek" },
            new object[] { "GET", "/api/Draaiboek/1" },
            new object[] { "POST", "/api/Draaiboek" },
            new object[] { "PUT", "/api/Draaiboek/1" },
            new object[] { "DELETE", "/api/Draaiboek/1" },

            // Evenementen
            new object[] { "POST", "/api/Evenement" },
            new object[] { "PUT", "/api/Evenement/1" },
            new object[] { "DELETE", "/api/Evenement/1" },

            // Gebruikers
            new object[] { "GET", "/api/Gebruiker" },
            new object[] { "GET", "/api/Gebruiker/1" },
            new object[] { "POST", "/api/Gebruiker" },
            new object[] { "PUT", "/api/Gebruiker/1" },
            new object[] { "DELETE", "/api/Gebruiker/1" },
            new object[] { "GET", "/api/Gebruikersbeheer" },

            // Inschrijvingen
            new object[] { "GET", "/api/Inschrijving" },
            new object[] { "GET", "/api/Inschrijving/1" },
            new object[] { "PUT", "/api/Inschrijving/1" },
            new object[] { "DELETE", "/api/Inschrijving/1" },
            new object[] { "POST", "/api/Inschrijving/email/begeleiders" },
            new object[] { "POST", "/api/Inschrijving/email/contactpersonen" },

            // Inzetschema
            new object[] { "GET", "/api/Inzetschema" },
            new object[] { "GET", "/api/Inzetschema/vrijwilligers" },
            new object[] { "POST", "/api/Inzetschema/test" },
            new object[] { "DELETE", "/api/Inzetschema/test/1" },

            // Account
            new object[] { "PUT", "/api/MijnAccount/wachtwoord" },

            // Diensten
            new object[] { "GET", "/api/MijnDiensten/me" },

            // Taakstatus
            new object[] { "PUT", "/api/MijnTaakStatus/1" },

            // Rechten
            new object[] { "GET", "/api/Recht" },
            new object[] { "GET", "/api/Recht/1" },
            new object[] { "POST", "/api/Recht" },
            new object[] { "PUT", "/api/Recht/1" },
            new object[] { "DELETE", "/api/Recht/1" },

            // Rollen
            new object[] { "GET", "/api/Rol" },
            new object[] { "GET", "/api/Rol/1" },
            new object[] { "POST", "/api/Rol/1/gebruikers/1" },

            // Routes
            new object[] { "POST", "/api/Route" },
            new object[] { "PUT", "/api/Route/1" },
            new object[] { "DELETE", "/api/Route/1" },

            // Sponsors
            new object[] { "POST", "/api/Sponsor" },
            new object[] { "PUT", "/api/Sponsor/1" },
            new object[] { "DELETE", "/api/Sponsor/1" },

            // Taaktoewijzingen
            new object[] { "GET", "/api/Taaktoewijzing" },
            new object[] { "GET", "/api/Taaktoewijzing/1" },
            new object[] { "POST", "/api/Taaktoewijzing" },
            new object[] { "DELETE", "/api/Taaktoewijzing/1" },

            // Transacties
            new object[] { "GET", "/api/Transactie" },
            new object[] { "GET", "/api/Transactie/1" },
            new object[] { "POST", "/api/Transactie" },
            new object[] { "PUT", "/api/Transactie/1" },
            new object[] { "DELETE", "/api/Transactie/1" },

            // Vrijwilligers
            new object[] { "GET", "/api/Vrijwilliger" },
            new object[] { "GET", "/api/Vrijwilliger/1" },
            new object[] { "POST", "/api/Vrijwilliger" },
            new object[] { "PUT", "/api/Vrijwilliger/1" },
            new object[] { "DELETE", "/api/Vrijwilliger/1" },

            // Authenticatie
            new object[] { "GET", "/api/Auth/me" },
            new object[] { "POST", "/api/Auth/logout" }
        };

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task BeveiligdEndpoint_ZonderLogin_Geeft401(
        string methode,
        string url)
    {
        using var request = new HttpRequestMessage(
            new HttpMethod(methode),
            url
        );

        using var response = await _client.SendAsync(request);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode
        );
    }
}
