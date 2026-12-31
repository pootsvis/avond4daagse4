
using System.Net;
using Xunit;

namespace Avond4Daagse.Tests.Integration;

public class PublicEndpointsIntegrationTests
    : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public PublicEndpointsIntegrationTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("/api/Evenement")]
    [InlineData("/api/Route")]
    [InlineData("/api/Sponsor")]
    public async Task OpenbaarOverzicht_ZonderLogin_Geeft200(
        string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );
    }

    [Theory]
    [InlineData("/api/Evenement/999999")]
    [InlineData("/api/Route/999999")]
    [InlineData("/api/Sponsor/999999")]
    [InlineData("/api/WebsiteInhoud/999999")]
    public async Task OpenbaarDetail_OnbekendId_Geeft404(
        string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode
        );
    }
}
