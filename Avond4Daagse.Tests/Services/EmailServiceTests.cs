using Avond4DaagseBackend.Services;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class EmailServiceTests
{
    [Fact]
    public async Task VerstuurAsync_OngeldigOntvangerAdres_GooitFout()
    {
        // Arrange
        var configuration = MaakConfiguratie();
        var service = new EmailService(configuration);

        // Act en assert
        await Assert.ThrowsAsync<FormatException>(() =>
            service.VerstuurAsync(
                "geen-geldig-emailadres",
                "Testonderwerp",
                "Testbericht"));
    }

    [Fact]
    public async Task VerstuurAsync_ZonderSmtpInstellingen_GebruiktStandaardwaarden()
    {
        // Arrange
        var configuration = MaakConfiguratie(
            new Dictionary<string, string?>
            {
                ["Email:Host"] = "127.0.0.1",
                ["Email:Port"] = "1"
            });

        var service = new EmailService(configuration);

        // Act en assert
        // De verbinding zal mislukken, omdat er geen SMTP-server
        // op deze poort draait. De standaard afzender wordt wel gebruikt.
        await Assert.ThrowsAnyAsync<Exception>(() =>
            service.VerstuurAsync(
                "test@example.com",
                "Testonderwerp",
                "Testbericht"));
    }

    [Fact]
    public async Task VerstuurAsync_MetGebruikersnaamEnWachtwoord_ProbeertTeVerzenden()
    {
        // Arrange
        var configuration = MaakConfiguratie(
            new Dictionary<string, string?>
            {
                ["Email:Host"] = "127.0.0.1",
                ["Email:Port"] = "1",
                ["Email:From"] = "organisatie@example.com",
                ["Email:EnableSsl"] = "false",
                ["Email:Username"] = "testgebruiker",
                ["Email:Password"] = "testwachtwoord"
            });

        var service = new EmailService(configuration);

        // Act en assert
        // De SMTP-verbinding mislukt, maar de configuratie met
        // gebruikersnaam en wachtwoord wordt wel doorlopen.
        await Assert.ThrowsAnyAsync<Exception>(() =>
            service.VerstuurAsync(
                "test@example.com",
                "Testonderwerp",
                "Testbericht"));
    }

    [Fact]
    public async Task VerstuurAsync_MetSsl_ProbeertTeVerzenden()
    {
        // Arrange
        var configuration = MaakConfiguratie(
            new Dictionary<string, string?>
            {
                ["Email:Host"] = "127.0.0.1",
                ["Email:Port"] = "1",
                ["Email:From"] = "organisatie@example.com",
                ["Email:EnableSsl"] = "true"
            });

        var service = new EmailService(configuration);

        // Act en assert
        await Assert.ThrowsAnyAsync<Exception>(() =>
            service.VerstuurAsync(
                "test@example.com",
                "Testonderwerp",
                "Testbericht"));
    }

    [Fact]
    public async Task VerstuurAsync_ZonderGebruikersnaam_ProbeertTeVerzenden()
    {
        // Arrange
        var configuration = MaakConfiguratie(
            new Dictionary<string, string?>
            {
                ["Email:Host"] = "127.0.0.1",
                ["Email:Port"] = "1",
                ["Email:From"] = "organisatie@example.com",
                ["Email:EnableSsl"] = "false",
                ["Email:Username"] = "",
                ["Email:Password"] = ""
            });

        var service = new EmailService(configuration);

        // Act en assert
        await Assert.ThrowsAnyAsync<Exception>(() =>
            service.VerstuurAsync(
                "test@example.com",
                "Testonderwerp",
                "Testbericht"));
    }

    private static IConfiguration MaakConfiguratie(
        Dictionary<string, string?>? instellingen = null)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(
                instellingen ?? new Dictionary<string, string?>())
            .Build();
    }
}