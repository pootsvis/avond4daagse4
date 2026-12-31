
using System.Security.Claims;
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class MijnDienstenControllerTests
{
    private static ApplicationDbContext NieuweContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private static MijnDienstenController MaakController(
        ApplicationDbContext context,
        string? gebruikerId = "1")
    {
        var claims = new List<Claim>();

        if (gebruikerId != null)
        {
            claims.Add(new Claim(
                ClaimTypes.NameIdentifier,
                gebruikerId
            ));
        }

        var controller = new MijnDienstenController(context);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(
                    new ClaimsIdentity(claims, "Test")
                )
            }
        };

        return controller;
    }

    private static async Task VoegVrijwilligerToe(
        ApplicationDbContext context,
        int vrijwilligerId = 1,
        int gebruikerId = 1)
    {
        context.Vrijwilligers.Add(new Vrijwilliger
        {
            VrijwilligersId = vrijwilligerId,
            GebruikerId = gebruikerId
        });

        await context.SaveChangesAsync();
    }

    private static async Task VoegDienstToe(
        ApplicationDbContext context,
        int vrijwilligerId,
        string categorie)
    {
        var taak = new Draaiboektaak
        {
            Titel = "Testdienst",
            Beschrijving = "Testbeschrijving",
            Datum = new DateOnly(2027, 6, 1),
            Categorie = categorie,
            Status = "Open",
            Verantwoordelijke = "Test"
        };

        context.Draaiboektaken.Add(taak);
        await context.SaveChangesAsync();

        context.Taaktoewijzingen.Add(new Taaktoewijzing
        {
            TaakId = taak.TaakId,
            VrijwilligersId = vrijwilligerId
        });

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetMijnDiensten_GeeftUnauthorizedZonderGebruikerClaim()
    {
        await using var context = NieuweContext();
        var controller = MaakController(context, null);

        var resultaat = await controller.GetMijnDiensten();

        Assert.IsType<UnauthorizedResult>(resultaat);
    }

    [Theory]
    [InlineData("ongeldig")]
    [InlineData("")]
    public async Task GetMijnDiensten_GeeftUnauthorizedBijOngeldigeGebruikerId(
        string gebruikerId)
    {
        await using var context = NieuweContext();
        var controller = MaakController(context, gebruikerId);

        var resultaat = await controller.GetMijnDiensten();

        Assert.IsType<UnauthorizedResult>(resultaat);
    }

    [Fact]
    public async Task GetMijnDiensten_GeeftNotFoundAlsGeenVrijwilligerGekoppeldIs()
    {
        await using var context = NieuweContext();
        var controller = MaakController(context);

        var resultaat = await controller.GetMijnDiensten();

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat);

        Assert.Equal(
            "Geen vrijwilliger gekoppeld aan dit account.",
            notFound.Value
        );
    }

    [Fact]
    public async Task GetMijnDiensten_GeeftLegeLijstAlsGeenDienstenBestaan()
    {
        await using var context = NieuweContext();
        await VoegVrijwilligerToe(context);

        var controller = MaakController(context);

        var resultaat = await controller.GetMijnDiensten();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var diensten = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        Assert.Empty(diensten);
    }

    [Fact]
    public async Task GetMijnDiensten_GeeftAlleenEigenDienstenTerug()
    {
        await using var context = NieuweContext();

        await VoegVrijwilligerToe(context, 1, 1);
        await VoegVrijwilligerToe(context, 2, 2);

        await VoegDienstToe(context, 1, "Inzet:0-1");
        await VoegDienstToe(context, 2, "Inzet:0-2");

        var controller = MaakController(context, "1");

        var resultaat = await controller.GetMijnDiensten();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var diensten = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        var dienst = Assert.Single(diensten);

        Assert.Equal(
            "0-1",
            dienst.GetType().GetProperty("key")!.GetValue(dienst)
        );
    }

    [Fact]
    public async Task GetMijnDiensten_GeeftJuisteDienstgegevensTerug()
    {
        await using var context = NieuweContext();

        await VoegVrijwilligerToe(context);
        await VoegDienstToe(context, 1, "Inzet:0-1");

        var controller = MaakController(context);

        var resultaat = await controller.GetMijnDiensten();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var dienst = Assert.Single(
            Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value)
        );

        var type = dienst.GetType();

        Assert.Equal(
            "0-1",
            type.GetProperty("key")!.GetValue(dienst)
        );

        Assert.Equal(
            "Ingepland",
            type.GetProperty("status")!.GetValue(dienst)
        );

        Assert.Equal(
            "Nog niet bevestigd",
            type.GetProperty("locatie")!.GetValue(dienst)
        );

        Assert.NotNull(type.GetProperty("naam")!.GetValue(dienst));
        Assert.NotNull(type.GetProperty("tijd")!.GetValue(dienst));
        Assert.NotNull(type.GetProperty("avond")!.GetValue(dienst));
    }

    [Fact]
    public async Task GetMijnDiensten_NeemtAlleenInzetCategorieenMee()
    {
        await using var context = NieuweContext();

        await VoegVrijwilligerToe(context);

        await VoegDienstToe(context, 1, "Inzet:0-1");
        await VoegDienstToe(context, 1, "Overige taak");

        var controller = MaakController(context);

        var resultaat = await controller.GetMijnDiensten();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var diensten = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        Assert.Single(diensten);
    }

    [Fact]
    public async Task GetMijnDiensten_SorteertDienstenOpAvondEnTijd()
    {
        await using var context = NieuweContext();

        await VoegVrijwilligerToe(context);

        await VoegDienstToe(context, 1, "Inzet:1-1");
        await VoegDienstToe(context, 1, "Inzet:0-2");
        await VoegDienstToe(context, 1, "Inzet:0-1");

        var controller = MaakController(context);

        var resultaat = await controller.GetMijnDiensten();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var diensten = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value)
            .ToList();

        var sleutels = diensten
            .Select(d => d.GetType().GetProperty("key")!.GetValue(d))
            .Cast<string>()
            .ToList();

        Assert.Equal(
            new[] { "0-1", "1-1", "0-2" },
            sleutels
        );
    }

    [Fact]
    public void Controller_IsAlleenToegankelijkVoorVrijwilligerEnVerkeersregelaars()
    {
        var attribuut = typeof(MijnDienstenController)
            .GetCustomAttributes(
                typeof(Microsoft.AspNetCore.Authorization.AuthorizeAttribute),
                true
            )
            .Cast<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>()
            .Single();

        Assert.Equal(
            "Vrijwilliger,Verkeersregelaars",
            attribuut.Roles
        );
    }
}
