
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class VeelgesteldeVraagControllerTests
{
    private static ApplicationDbContext MaakContext()
    {
        var opties = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(opties);
    }

    private static VeelgesteldeVraagController MaakController(
        ApplicationDbContext context)
    {
        return new VeelgesteldeVraagController(context);
    }

    private static VeelgesteldeVraag MaakVraag(
        string vraag = "Wanneer is het evenement?",
        string antwoord = "In juni.",
        int volgorde = 1)
    {
        return new VeelgesteldeVraag
        {
            Vraag = vraag,
            Antwoord = antwoord,
            Volgorde = volgorde
        };
    }

    [Fact]
    public async Task GetVeelgesteldeVragen_GeeftLegeLijstAlsErGeenVragenZijn()
    {
        using var context = MaakContext();
        var controller = MaakController(context);

        var resultaat = await controller.GetVeelgesteldeVragen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var vragen = Assert.IsType<List<VeelgesteldeVraag>>(ok.Value);

        Assert.Empty(vragen);
    }

    [Fact]
    public async Task GetVeelgesteldeVragen_GeeftAlleVragenTerug()
    {
        using var context = MaakContext();

        context.VeelgesteldeVragen.AddRange(
            MaakVraag("Vraag 1", "Antwoord 1", 1),
            MaakVraag("Vraag 2", "Antwoord 2", 2)
        );

        await context.SaveChangesAsync();

        var controller = MaakController(context);

        var resultaat = await controller.GetVeelgesteldeVragen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var vragen = Assert.IsType<List<VeelgesteldeVraag>>(ok.Value);

        Assert.Equal(2, vragen.Count);
    }

    [Fact]
    public async Task GetVeelgesteldeVragen_SorteertOpVolgorde()
    {
        using var context = MaakContext();

        context.VeelgesteldeVragen.AddRange(
            MaakVraag("Derde", "Antwoord", 3),
            MaakVraag("Eerste", "Antwoord", 1),
            MaakVraag("Tweede", "Antwoord", 2)
        );

        await context.SaveChangesAsync();

        var controller = MaakController(context);

        var resultaat = await controller.GetVeelgesteldeVragen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var vragen = Assert.IsType<List<VeelgesteldeVraag>>(ok.Value);

        Assert.Equal(
            new[] { "Eerste", "Tweede", "Derde" },
            vragen.Select(v => v.Vraag).ToArray()
        );
    }

    [Fact]
    public async Task GetVeelgesteldeVragen_SorteertBijGelijkeVolgordeOpId()
    {
        using var context = MaakContext();

        context.VeelgesteldeVragen.AddRange(
            MaakVraag("Vraag A", "Antwoord", 1),
            MaakVraag("Vraag B", "Antwoord", 1)
        );

        await context.SaveChangesAsync();

        var verwacht = await context.VeelgesteldeVragen
            .OrderBy(v => v.VeelgesteldeVraagId)
            .Select(v => v.Vraag)
            .ToListAsync();

        var controller = MaakController(context);

        var resultaat = await controller.GetVeelgesteldeVragen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var vragen = Assert.IsType<List<VeelgesteldeVraag>>(ok.Value);

        Assert.Equal(
            verwacht,
            vragen.Select(v => v.Vraag).ToList()
        );
    }

    [Fact]
    public async Task InitialiseerVeelgesteldeVragen_VoegtVijfVragenToe()
    {
        using var context = MaakContext();
        var controller = MaakController(context);

        var resultaat =
            await controller.InitialiseerVeelgesteldeVragen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var vragen = Assert.IsType<List<VeelgesteldeVraag>>(ok.Value);

        Assert.Equal(5, vragen.Count);
        Assert.Equal(5, await context.VeelgesteldeVragen.CountAsync());
    }

    [Fact]
    public async Task InitialiseerVeelgesteldeVragen_GeeftVijfVerschillendeVolgordes()
    {
        using var context = MaakContext();
        var controller = MaakController(context);

        await controller.InitialiseerVeelgesteldeVragen();

        var volgordes = await context.VeelgesteldeVragen
            .OrderBy(v => v.Volgorde)
            .Select(v => v.Volgorde)
            .ToListAsync();

        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, volgordes);
    }

    [Fact]
    public async Task InitialiseerVeelgesteldeVragen_VoegtGeenDubbeleVragenToe()
    {
        using var context = MaakContext();
        var controller = MaakController(context);

        await controller.InitialiseerVeelgesteldeVragen();

        var eersteAantal =
            await context.VeelgesteldeVragen.CountAsync();

        await controller.InitialiseerVeelgesteldeVragen();

        var tweedeAantal =
            await context.VeelgesteldeVragen.CountAsync();

        Assert.Equal(5, eersteAantal);
        Assert.Equal(5, tweedeAantal);
    }

    [Fact]
    public async Task InitialiseerVeelgesteldeVragen_GeeftBestaandeVragenTerug()
    {
        using var context = MaakContext();

        context.VeelgesteldeVragen.Add(
            MaakVraag("Eigen vraag", "Eigen antwoord", 10)
        );

        await context.SaveChangesAsync();

        var controller = MaakController(context);

        var resultaat =
            await controller.InitialiseerVeelgesteldeVragen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var vragen = Assert.IsType<List<VeelgesteldeVraag>>(ok.Value);

        Assert.Single(vragen);
        Assert.Equal("Eigen vraag", vragen[0].Vraag);
        Assert.Equal("Eigen antwoord", vragen[0].Antwoord);
    }

    [Fact]
    public async Task VoegVraagToe_MaaktVraagAan()
    {
        using var context = MaakContext();
        var controller = MaakController(context);

        var resultaat = await controller.VoegVraagToe(
            MaakVraag("  Nieuwe vraag  ", "  Nieuw antwoord  ", 4)
        );

        var created = Assert.IsType<CreatedAtActionResult>(
            resultaat.Result
        );

        var vraag = Assert.IsType<VeelgesteldeVraag>(created.Value);

        Assert.Equal("Nieuwe vraag", vraag.Vraag);
        Assert.Equal("Nieuw antwoord", vraag.Antwoord);
        Assert.Equal(4, vraag.Volgorde);

        Assert.Equal(1, await context.VeelgesteldeVragen.CountAsync());
    }

    [Fact]
    public async Task VoegVraagToe_GeeftBadRequestBijLegeVraag()
    {
        using var context = MaakContext();
        var controller = MaakController(context);

        var resultaat = await controller.VoegVraagToe(
            MaakVraag(" ", "Antwoord")
        );

        var badRequest = Assert.IsType<BadRequestObjectResult>(
            resultaat.Result
        );

        Assert.Equal(
            "Vul zowel de vraag als het antwoord in.",
            badRequest.Value
        );

        Assert.Empty(await context.VeelgesteldeVragen.ToListAsync());
    }

    [Fact]
    public async Task VoegVraagToe_GeeftBadRequestBijLeegAntwoord()
    {
        using var context = MaakContext();
        var controller = MaakController(context);

        var resultaat = await controller.VoegVraagToe(
            MaakVraag("Vraag", " ")
        );

        Assert.IsType<BadRequestObjectResult>(resultaat.Result);
        Assert.Empty(await context.VeelgesteldeVragen.ToListAsync());
    }

    [Fact]
    public async Task WijzigVraag_GeeftNotFoundAlsVraagNietBestaat()
    {
        using var context = MaakContext();
        var controller = MaakController(context);

        var resultaat = await controller.WijzigVraag(
            999,
            MaakVraag()
        );

        var notFound = Assert.IsType<NotFoundObjectResult>(
            resultaat.Result
        );

        Assert.Equal(
            "Veelgestelde vraag niet gevonden.",
            notFound.Value
        );
    }

    [Fact]
    public async Task WijzigVraag_GeeftBadRequestBijLegeVraag()
    {
        using var context = MaakContext();

        var vraag = MaakVraag();
        context.VeelgesteldeVragen.Add(vraag);
        await context.SaveChangesAsync();

        var controller = MaakController(context);

        var resultaat = await controller.WijzigVraag(
            vraag.VeelgesteldeVraagId,
            MaakVraag(" ", "Nieuw antwoord")
        );

        Assert.IsType<BadRequestObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task WijzigVraag_GeeftBadRequestBijLeegAntwoord()
    {
        using var context = MaakContext();

        var vraag = MaakVraag();
        context.VeelgesteldeVragen.Add(vraag);
        await context.SaveChangesAsync();

        var controller = MaakController(context);

        var resultaat = await controller.WijzigVraag(
            vraag.VeelgesteldeVraagId,
            MaakVraag("Nieuwe vraag", " ")
        );

        Assert.IsType<BadRequestObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task WijzigVraag_PastVraagAanEnSlaatWijzigingOp()
    {
        using var context = MaakContext();

        var vraag = MaakVraag();
        context.VeelgesteldeVragen.Add(vraag);
        await context.SaveChangesAsync();

        var controller = MaakController(context);

        var resultaat = await controller.WijzigVraag(
            vraag.VeelgesteldeVraagId,
            MaakVraag("  Gewijzigde vraag  ", "  Gewijzigd antwoord  ", 8)
        );

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var gewijzigd = Assert.IsType<VeelgesteldeVraag>(ok.Value);

        Assert.Equal("Gewijzigde vraag", gewijzigd.Vraag);
        Assert.Equal("Gewijzigd antwoord", gewijzigd.Antwoord);
        Assert.Equal(8, gewijzigd.Volgorde);

        var opgeslagen = await context.VeelgesteldeVragen
            .FindAsync(vraag.VeelgesteldeVraagId);

        Assert.NotNull(opgeslagen);
        Assert.Equal("Gewijzigde vraag", opgeslagen.Vraag);
    }

    [Fact]
    public async Task VerwijderVraag_GeeftNotFoundAlsVraagNietBestaat()
    {
        using var context = MaakContext();
        var controller = MaakController(context);

        var resultaat = await controller.VerwijderVraag(999);

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task VerwijderVraag_VerwijdertBestaandeVraag()
    {
        using var context = MaakContext();

        var vraag = MaakVraag();
        context.VeelgesteldeVragen.Add(vraag);
        await context.SaveChangesAsync();

        var controller = MaakController(context);

        var resultaat = await controller.VerwijderVraag(
            vraag.VeelgesteldeVraagId
        );

        Assert.IsType<NoContentResult>(resultaat);
        Assert.Empty(await context.VeelgesteldeVragen.ToListAsync());
    }

    [Fact]
    public void GetVeelgesteldeVragen_IsToegankelijkZonderInloggen()
    {
        var methode = typeof(VeelgesteldeVraagController)
            .GetMethod(nameof(
                VeelgesteldeVraagController.GetVeelgesteldeVragen
            ));

        Assert.NotNull(methode);
        Assert.NotNull(
            Attribute.GetCustomAttribute(
                methode!,
                typeof(AllowAnonymousAttribute)
            )
        );
    }

    [Theory]
    [InlineData(nameof(VeelgesteldeVraagController.InitialiseerVeelgesteldeVragen))]
    [InlineData(nameof(VeelgesteldeVraagController.VoegVraagToe))]
    [InlineData(nameof(VeelgesteldeVraagController.WijzigVraag))]
    [InlineData(nameof(VeelgesteldeVraagController.VerwijderVraag))]
    public void BeheerActiesZijnAlleenVoorzitter(
        string methodeNaam)
    {
        var methode = typeof(VeelgesteldeVraagController)
            .GetMethod(methodeNaam);

        Assert.NotNull(methode);

        var autorisatie = Attribute.GetCustomAttribute(
            methode!,
            typeof(AuthorizeAttribute)
        ) as AuthorizeAttribute;

        Assert.NotNull(autorisatie);
        Assert.Equal("Voorzitter", autorisatie!.Roles);
    }
}
