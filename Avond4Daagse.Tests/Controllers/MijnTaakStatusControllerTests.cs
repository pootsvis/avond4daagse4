
using System.Security.Claims;
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class MijnTaakStatusControllerTests
{
    private static ApplicationDbContext NieuweContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private static MijnTaakStatusController MaakController(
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

        var controller = new MijnTaakStatusController(context);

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

    private static async Task<Draaiboektaak> VoegTaakToe(
        ApplicationDbContext context,
        int gebruikerId = 1)
    {
        var taak = new Draaiboektaak
        {
            Titel = "Testtaak",
            Beschrijving = "Testbeschrijving",
            Datum = new DateOnly(2027, 6, 1),
            Categorie = "Overig",
            Status = "Open",
            Verantwoordelijke = "Test"
        };

        context.Draaiboektaken.Add(taak);
        await context.SaveChangesAsync();

        context.GebruikerDraaiboektaken.Add(
            new GebruikerDraaiboektaak
            {
                GebruikerId = gebruikerId,
                TaakId = taak.TaakId
            }
        );

        await context.SaveChangesAsync();

        return taak;
    }

    [Fact]
    public async Task WijzigStatus_GeeftUnauthorizedZonderGebruikerClaim()
    {
        await using var context = NieuweContext();
        var controller = MaakController(context, null);

        var resultaat = await controller.WijzigStatus(
            1,
            new MijnTaakStatusController.StatusDto
            {
                Status = "Bezig"
            }
        );

        Assert.IsType<UnauthorizedResult>(resultaat);
    }

    [Theory]
    [InlineData("ongeldig")]
    [InlineData("")]
    public async Task WijzigStatus_GeeftUnauthorizedBijOngeldigeGebruikerId(
        string gebruikerId)
    {
        await using var context = NieuweContext();
        var controller = MaakController(context, gebruikerId);

        var resultaat = await controller.WijzigStatus(
            1,
            new MijnTaakStatusController.StatusDto
            {
                Status = "Bezig"
            }
        );

        Assert.IsType<UnauthorizedResult>(resultaat);
    }

    [Theory]
    [InlineData("Ongeldig")]
    [InlineData("")]
    [InlineData("Afgerond")]
    [InlineData("Gereed ")]
    [InlineData("bezig")]
    public async Task WijzigStatus_GeeftBadRequestBijOngeldigeStatus(
        string status)
    {
        await using var context = NieuweContext();
        var controller = MaakController(context);

        var resultaat = await controller.WijzigStatus(
            1,
            new MijnTaakStatusController.StatusDto
            {
                Status = status
            }
        );

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task WijzigStatus_GeeftNotFoundAlsTaakNietBestaat()
    {
        await using var context = NieuweContext();
        var controller = MaakController(context);

        var resultaat = await controller.WijzigStatus(
            999,
            new MijnTaakStatusController.StatusDto
            {
                Status = "Bezig"
            }
        );

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat);

        Assert.Equal("Taak niet gevonden.", notFound.Value);
    }

    [Fact]
    public async Task WijzigStatus_GeeftForbidAlsTaakNietVanGebruikerIs()
    {
        await using var context = NieuweContext();

        await VoegTaakToe(context, 2);

        var controller = MaakController(context, "1");

        var resultaat = await controller.WijzigStatus(
            1,
            new MijnTaakStatusController.StatusDto
            {
                Status = "Bezig"
            }
        );

        Assert.IsType<ForbidResult>(resultaat);
    }

    [Fact]
    public async Task WijzigStatus_GeeftConflictBijMeerdereGebruikers()
    {
        await using var context = NieuweContext();

        var taak = await VoegTaakToe(context, 1);

        context.GebruikerDraaiboektaken.Add(
            new GebruikerDraaiboektaak
            {
                GebruikerId = 2,
                TaakId = taak.TaakId
            }
        );

        await context.SaveChangesAsync();

        var controller = MaakController(context, "1");

        var resultaat = await controller.WijzigStatus(
            taak.TaakId,
            new MijnTaakStatusController.StatusDto
            {
                Status = "Bezig"
            }
        );

        Assert.IsType<ConflictObjectResult>(resultaat);
    }

    [Fact]
    public async Task WijzigStatus_GeeftConflictBijTaakMetVrijwilligerstoewijzing()
    {
        await using var context = NieuweContext();

        var taak = await VoegTaakToe(context);

        context.Taaktoewijzingen.Add(new Taaktoewijzing
        {
            TaakId = taak.TaakId,
            VrijwilligersId = 1
        });

        await context.SaveChangesAsync();

        var controller = MaakController(context);

        var resultaat = await controller.WijzigStatus(
            taak.TaakId,
            new MijnTaakStatusController.StatusDto
            {
                Status = "Bezig"
            }
        );

        Assert.IsType<ConflictObjectResult>(resultaat);
    }

    [Theory]
    [InlineData("Open")]
    [InlineData("Bezig")]
    [InlineData("Gereed")]
    public async Task WijzigStatus_WijzigtStatusSuccesvol(
        string nieuweStatus)
    {
        await using var context = NieuweContext();

        var taak = await VoegTaakToe(context);

        var controller = MaakController(context);

        var resultaat = await controller.WijzigStatus(
            taak.TaakId,
            new MijnTaakStatusController.StatusDto
            {
                Status = nieuweStatus
            }
        );

        var ok = Assert.IsType<OkObjectResult>(resultaat);

        Assert.Equal(
            taak.TaakId,
            ok.Value!.GetType()
                .GetProperty("taakId")!
                .GetValue(ok.Value)
        );

        Assert.Equal(
            nieuweStatus,
            ok.Value.GetType()
                .GetProperty("status")!
                .GetValue(ok.Value)
        );

        var opgeslagen = await context.Draaiboektaken
            .AsNoTracking()
            .SingleAsync(t => t.TaakId == taak.TaakId);

        Assert.Equal(nieuweStatus, opgeslagen.Status);
    }

    [Fact]
    public async Task WijzigStatus_SlaatStatusOpInDatabase()
    {
        await using var context = NieuweContext();

        var taak = await VoegTaakToe(context);
        var controller = MaakController(context);

        await controller.WijzigStatus(
            taak.TaakId,
            new MijnTaakStatusController.StatusDto
            {
                Status = "Gereed"
            }
        );

        context.ChangeTracker.Clear();

        var opgeslagen = await context.Draaiboektaken
            .SingleAsync(t => t.TaakId == taak.TaakId);

        Assert.Equal("Gereed", opgeslagen.Status);
    }

    [Fact]
    public void Controller_HeeftDeVerwachteAutorisatierollen()
    {
        var attribuut = typeof(MijnTaakStatusController)
            .GetCustomAttributes(
                typeof(Microsoft.AspNetCore.Authorization.AuthorizeAttribute),
                true
            )
            .Cast<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>()
            .Single();

        Assert.Equal(
            "Voorzitter,Secretaris,Penningmeester,Vrijwilliger,Verkeersregelaars",
            attribuut.Roles
        );
    }
}
