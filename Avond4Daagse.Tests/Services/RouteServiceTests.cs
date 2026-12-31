
using Avond4Daagse.Tests.Helpers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class RouteServiceTests
{
    private static CreateRouteDto CreateDto(int evenementId, double[][]? punten = null)
        => new()
        {
            Naam = "Route 5 km",
            Afstand = 5,
            Starttijd = new TimeOnly(18, 0),
            Controlepost = "Post 1",
            EvenementId = evenementId,
            Wandelavond = 1,
            Startlocatie = "Den Haag",
            GpxPunten = punten ?? new[] { new[] { 52.1, 4.3 }, new[] { 52.2, 4.4 } }
        };

    private static UpdateRouteDto UpdateDto(double[][]? punten = null)
        => new()
        {
            Naam = "Nieuwe route",
            Afstand = 10,
            Starttijd = new TimeOnly(19, 0),
            Controlepost = "Post 2",
            Wandelavond = 2,
            Startlocatie = "Scheveningen",
            GpxPunten = punten
        };

    private static async Task<Evenement> AddEvenement(
        Avond4DaagseBackend.Data.ApplicationDbContext context)
    {
        var evenement = new Evenement
        {
            Naam = "Avondvierdaagse",
            InzetSchema = new InzetSchema(),
            PraktischeInformatie = new PraktischeInformatie()
        };
        context.Evenementen.Add(evenement);
        await context.SaveChangesAsync();
        return evenement;
    }

    [Fact]
    public async Task GetAllRoutes_GeeftAlleRoutesTerug()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);
        context.Routes.Add(new Route
        {
            Naam = "Route",
            EvenementId = evenement.EvenementId
        });
        await context.SaveChangesAsync();

        var resultaat = await new RouteService(context).GetAllRoutes();

        Assert.Single(resultaat);
        Assert.NotNull(resultaat[0].Evenement);
    }

    [Fact]
    public async Task GetAllRoutes_GeeftLegeLijstTerug()
    {
        using var context = TestDbContextFactory.Create();

        var resultaat = await new RouteService(context).GetAllRoutes();

        Assert.Empty(resultaat);
    }

    [Fact]
    public async Task GetRouteById_GeeftRouteTerug()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);
        var route = new Route
        {
            Naam = "Route 1",
            EvenementId = evenement.EvenementId
        };
        context.Routes.Add(route);
        await context.SaveChangesAsync();

        var resultaat = await new RouteService(context)
            .GetRouteById(route.RouteId);

        Assert.Equal("Route 1", resultaat.Naam);
        Assert.NotNull(resultaat.Evenement);
    }

    [Fact]
    public async Task GetRouteById_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new RouteService(context).GetRouteById(999));

        Assert.Equal("Route not found", fout.Message);
    }

    [Fact]
    public async Task CreateRoute_MaaktRouteMetGpxPunten()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);

        var resultaat = await new RouteService(context)
            .CreateRoute(CreateDto(evenement.EvenementId));

        Assert.Equal("Route 5 km", resultaat.Naam);
        Assert.Equal(5, resultaat.Afstand);
        Assert.Equal(1, resultaat.Wandelavond);
        Assert.Equal("Den Haag", resultaat.Startlocatie);
        Assert.Contains("52.1", resultaat.GpxPuntenJson);
    }

    [Fact]
    public async Task CreateRoute_MaaktRouteMetLegeGpxPunten()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);

        var resultaat = await new RouteService(context)
            .CreateRoute(CreateDto(evenement.EvenementId, Array.Empty<double[]>()));

        Assert.Equal("[]", resultaat.GpxPuntenJson);
    }

    [Fact]
    public async Task CreateRoute_GooitFoutAlsEvenementNietBestaat()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new RouteService(context).CreateRoute(CreateDto(999)));

        Assert.Equal("Evenement not found", fout.Message);
    }

    [Fact]
    public async Task CreateRoute_GooitFoutAlsGpxNullIs()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);
        var dto = CreateDto(evenement.EvenementId);
        dto.GpxPunten = null!;

        await Assert.ThrowsAsync<ArgumentException>(
            () => new RouteService(context).CreateRoute(dto));
    }

    [Fact]
    public async Task CreateRoute_GooitFoutBijEenGpxPunt()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);

        await Assert.ThrowsAsync<ArgumentException>(
            () => new RouteService(context).CreateRoute(
                CreateDto(evenement.EvenementId, new[] { new[] { 52.1, 4.3 } })));
    }

    [Fact]
    public async Task CreateRoute_GooitFoutBijMeerDan5000Punten()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);
        var punten = Enumerable.Range(0, 5001)
            .Select(_ => new[] { 52.1, 4.3 })
            .ToArray();

        await Assert.ThrowsAsync<ArgumentException>(
            () => new RouteService(context).CreateRoute(
                CreateDto(evenement.EvenementId, punten)));
    }

    [Fact]
    public async Task CreateRoute_GooitFoutBijNullPunt()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);
        double[][] punten = { new[] { 52.1, 4.3 }, null! };

        await Assert.ThrowsAsync<ArgumentException>(
            () => new RouteService(context).CreateRoute(
                CreateDto(evenement.EvenementId, punten)));
    }

    [Fact]
    public async Task CreateRoute_GooitFoutBijPuntMetVerkeerdAantalCoordinaten()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);

        await Assert.ThrowsAsync<ArgumentException>(
            () => new RouteService(context).CreateRoute(
                CreateDto(evenement.EvenementId, new[] { new[] { 52.1 } })));
    }

    [Theory]
    [InlineData(double.NaN, 4.3)]
    [InlineData(double.PositiveInfinity, 4.3)]
    [InlineData(double.NegativeInfinity, 4.3)]
    [InlineData(52.1, double.NaN)]
    [InlineData(52.1, double.PositiveInfinity)]
    [InlineData(52.1, double.NegativeInfinity)]
    [InlineData(91, 4.3)]
    [InlineData(-91, 4.3)]
    [InlineData(52.1, 181)]
    [InlineData(52.1, -181)]
    public async Task CreateRoute_GooitFoutBijOngeldigeCoordinaten(
        double latitude,
        double longitude)
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);

        await Assert.ThrowsAsync<ArgumentException>(
            () => new RouteService(context).CreateRoute(
                CreateDto(evenement.EvenementId,
                    new[] { new[] { latitude, longitude }, new[] { 52.2, 4.4 } })));
    }

    [Fact]
    public async Task UpdateRoute_WerktRouteEnGpxBij()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);
        var route = new Route
        {
            Naam = "Oud",
            Afstand = 5,
            EvenementId = evenement.EvenementId,
            GpxPuntenJson = "[]"
        };
        context.Routes.Add(route);
        await context.SaveChangesAsync();

        var resultaat = await new RouteService(context).UpdateRoute(
            route.RouteId,
            UpdateDto(new[] { new[] { 52.1, 4.3 }, new[] { 52.2, 4.4 } }));

        Assert.Equal("Nieuwe route", resultaat.Naam);
        Assert.Equal(10, resultaat.Afstand);
        Assert.Equal(2, resultaat.Wandelavond);
        Assert.Equal("Scheveningen", resultaat.Startlocatie);
        Assert.Contains("52.1", resultaat.GpxPuntenJson);
    }

    [Fact]
    public async Task UpdateRoute_BehoudtGpxVeldenAlsGpxNietIsMeegestuurd()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);
        var route = new Route
        {
            Naam = "Oud",
            EvenementId = evenement.EvenementId,
            Wandelavond = 1,
            Startlocatie = "Oude locatie",
            GpxPuntenJson = "[[52.1,4.3],[52.2,4.4]]"
        };
        context.Routes.Add(route);
        await context.SaveChangesAsync();

        var resultaat = await new RouteService(context)
            .UpdateRoute(route.RouteId, UpdateDto());

        Assert.Equal("Nieuwe route", resultaat.Naam);
        Assert.Equal(1, resultaat.Wandelavond);
        Assert.Equal("Oude locatie", resultaat.Startlocatie);
        Assert.Equal("[[52.1,4.3],[52.2,4.4]]", resultaat.GpxPuntenJson);
    }

    [Fact]
    public async Task UpdateRoute_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new RouteService(context).UpdateRoute(999, UpdateDto()));

        Assert.Equal("Route not found", fout.Message);
    }

    [Fact]
    public async Task UpdateRoute_GooitFoutBijOngeldigeGpx()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);
        var route = new Route
        {
            Naam = "Oud",
            EvenementId = evenement.EvenementId
        };
        context.Routes.Add(route);
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<ArgumentException>(
            () => new RouteService(context).UpdateRoute(
                route.RouteId,
                UpdateDto(new[] { new[] { 100.0, 4.3 }, new[] { 52.2, 4.4 } })));
    }

    [Fact]
    public async Task DeleteRoute_VerwijdertRoute()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = await AddEvenement(context);
        var route = new Route
        {
            Naam = "Te verwijderen",
            EvenementId = evenement.EvenementId
        };
        context.Routes.Add(route);
        await context.SaveChangesAsync();

        var resultaat = await new RouteService(context).DeleteRoute(route.RouteId);

        Assert.True(resultaat);
        Assert.Empty(context.Routes);
    }

    [Fact]
    public async Task DeleteRoute_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new RouteService(context).DeleteRoute(999));

        Assert.Equal("Route not found", fout.Message);
    }
}
