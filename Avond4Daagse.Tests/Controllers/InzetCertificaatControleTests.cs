using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class InzetCertificaatControleTests
{
    private static ApplicationDbContext MaakContext()
    {
        var opties = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(opties);
    }

    [Theory]
    [InlineData("Wandelbegeleiding")]
    [InlineData("EHBO")]
    [InlineData("routepost")]
    [InlineData("")]
    public async Task Controleer_GeeftNullAlsCertificaatNietVereistIs(
        string dienstNaam)
    {
        using var context = MaakContext();

        var vrijwilliger = new Vrijwilliger();

        var resultaat = await InzetCertificaatControle.Controleer(
            context,
            vrijwilliger,
            dienstNaam);

        Assert.Null(resultaat);
    }

    [Fact]
    public async Task Controleer_GeeftFoutAlsAccountOntbreekt()
    {
        using var context = MaakContext();

        var vrijwilliger = new Vrijwilliger
        {
            GebruikerId = null
        };

        var resultaat = await InzetCertificaatControle.Controleer(
            context,
            vrijwilliger,
            "Routeposten");

        Assert.Equal(
            "Deze vrijwilliger heeft geen gekoppeld verkeersregelaaraccount.",
            resultaat);
    }

    [Fact]
    public async Task Controleer_GeeftFoutAlsRolOntbreekt()
    {
        using var context = MaakContext();

        var vrijwilliger = new Vrijwilliger
        {
            GebruikerId = 10
        };

        var resultaat = await InzetCertificaatControle.Controleer(
            context,
            vrijwilliger,
            "Routeposten");

        Assert.Equal(
            "Voor deze dienst is de rol Verkeersregelaar vereist.",
            resultaat);
    }

    [Fact]
    public async Task Controleer_GeeftFoutAlsCertificaatOntbreekt()
    {
        using var context = MaakContext();

        var rol = new Rol
        {
            Naam = "Verkeersregelaars"
        };

        context.Rollen.Add(rol);

        context.GebruikerRollen.Add(new GebruikerRol
        {
            GebruikerId = 10,
            Rol = rol
        });

        await context.SaveChangesAsync();

        var vrijwilliger = new Vrijwilliger
        {
            GebruikerId = 10,
            CertificaatBestand = null
        };

        var resultaat = await InzetCertificaatControle.Controleer(
            context,
            vrijwilliger,
            "Routeposten");

        Assert.Equal(
            "Deze verkeersregelaar heeft nog geen certificaat geüpload.",
            resultaat);
    }

    [Fact]
    public async Task Controleer_GeeftFoutAlsCertificaatLeegIs()
    {
        using var context = MaakContext();

        var rol = new Rol
        {
            Naam = "Verkeersregelaars"
        };

        context.Rollen.Add(rol);

        context.GebruikerRollen.Add(new GebruikerRol
        {
            GebruikerId = 10,
            Rol = rol
        });

        await context.SaveChangesAsync();

        var vrijwilliger = new Vrijwilliger
        {
            GebruikerId = 10,
            CertificaatBestand = Array.Empty<byte>()
        };

        var resultaat = await InzetCertificaatControle.Controleer(
            context,
            vrijwilliger,
            "Routeposten");

        Assert.Equal(
            "Deze verkeersregelaar heeft nog geen certificaat geüpload.",
            resultaat);
    }

    [Theory]
    [InlineData("In beoordeling")]
    [InlineData("Afgekeurd")]
    [InlineData("Ontbreekt")]
    public async Task Controleer_GeeftFoutAlsCertificaatNietGoedgekeurdIs(
        string status)
    {
        using var context = MaakContext();

        var rol = new Rol
        {
            Naam = "Verkeersregelaars"
        };

        context.Rollen.Add(rol);

        context.GebruikerRollen.Add(new GebruikerRol
        {
            GebruikerId = 10,
            Rol = rol
        });

        await context.SaveChangesAsync();

        var vrijwilliger = new Vrijwilliger
        {
            GebruikerId = 10,
            CertificaatBestand = new byte[] { 1, 2, 3 },
            CertificaatStatus = status
        };

        var resultaat = await InzetCertificaatControle.Controleer(
            context,
            vrijwilliger,
            "Routeposten");

        Assert.Equal(
            $"Deze verkeersregelaar heeft geen goedgekeurd certificaat. Huidige status: {status}.",
            resultaat);
    }

    [Fact]
    public async Task Controleer_GeeftNullAlsCertificaatGoedgekeurdIs()
    {
        using var context = MaakContext();

        var rol = new Rol
        {
            Naam = "Verkeersregelaars"
        };

        context.Rollen.Add(rol);

        context.GebruikerRollen.Add(new GebruikerRol
        {
            GebruikerId = 10,
            Rol = rol
        });

        await context.SaveChangesAsync();

        var vrijwilliger = new Vrijwilliger
        {
            GebruikerId = 10,
            CertificaatBestand = new byte[] { 1, 2, 3 },
            CertificaatStatus = "Goedgekeurd"
        };

        var resultaat = await InzetCertificaatControle.Controleer(
            context,
            vrijwilliger,
            "Routeposten");

        Assert.Null(resultaat);
    }

    [Theory]
    [InlineData("routeposten")]
    [InlineData("ROUTEPOSTEN")]
    [InlineData("Routeposten")]
    public async Task Controleer_HerkentRoutepostenHoofdletterongevoelig(
        string dienstNaam)
    {
        using var context = MaakContext();

        var vrijwilliger = new Vrijwilliger();

        var resultaat = await InzetCertificaatControle.Controleer(
            context,
            vrijwilliger,
            dienstNaam);

        Assert.NotNull(resultaat);
        Assert.Contains("gekoppeld verkeersregelaaraccount", resultaat);
    }
}