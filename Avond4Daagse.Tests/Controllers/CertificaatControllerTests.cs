using System.Security.Claims;
using System.Text;
using Avond4Daagse.Tests.Helpers;
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class CertificaatControllerTests
{
    [Fact]
    public async Task GetMijnCertificaat_GeenVrijwilliger_GeeftNotFound()
    {
        using var context = TestDbContextFactory.Create();
        var controller = MaakController(context, 99);

        var resultaat = await controller.GetMijnCertificaat();

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task GetMijnCertificaat_VrijwilligerZonderCertificaat_GeeftMetadata()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, 10);

        var controller = MaakController(context, 10);

        var resultaat = await controller.GetMijnCertificaat();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        Assert.NotNull(ok.Value);

        var type = ok.Value!.GetType();

        Assert.Equal(1, type.GetProperty("vrijwilligersId")!.GetValue(ok.Value));
        Assert.Equal("Ontbreekt", type.GetProperty("status")!.GetValue(ok.Value));
        Assert.False((bool)type.GetProperty("aanwezig")!.GetValue(ok.Value)!);
    }

    [Fact]
    public async Task GetMijnCertificaat_VrijwilligerMetCertificaat_GeeftMetadata()
    {
        using var context = TestDbContextFactory.Create();

        await VoegVrijwilligerToe(
            context,
            1,
            10,
            Encoding.UTF8.GetBytes("%PDF-test"),
            "certificaat.pdf",
            "Goedgekeurd"
        );

        var controller = MaakController(context, 10);

        var resultaat = await controller.GetMijnCertificaat();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        Assert.NotNull(ok.Value);

        var type = ok.Value!.GetType();

        Assert.Equal("certificaat.pdf", type.GetProperty("bestandsnaam")!.GetValue(ok.Value));
        Assert.Equal("Goedgekeurd", type.GetProperty("status")!.GetValue(ok.Value));
        Assert.True((bool)type.GetProperty("aanwezig")!.GetValue(ok.Value)!);
    }

    [Fact]
    public async Task Upload_GeenVrijwilliger_GeeftNotFound()
    {
        using var context = TestDbContextFactory.Create();
        var controller = MaakController(context, 99);

        var resultaat = await controller.Upload(MaakPdf());

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task Upload_BestandNull_GeeftBadRequest()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, 10);

        var controller = MaakController(context, 10);

        var resultaat = await controller.Upload(null!);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task Upload_BestandTeKlein_GeeftBadRequest()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, 10);

        var controller = MaakController(context, 10);

        var bestand = MaakBestand("test.pdf", new byte[] { 1, 2, 3, 4 });

        var resultaat = await controller.Upload(bestand);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task Upload_BestandTeGroot_GeeftBadRequest()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, 10);

        var controller = MaakController(context, 10);

        var inhoud = new byte[5 * 1024 * 1024 + 1];
        var bestand = MaakBestand("test.pdf", inhoud);

        var resultaat = await controller.Upload(bestand);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task Upload_VerkeerdeExtensie_GeeftBadRequest()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, 10);

        var controller = MaakController(context, 10);

        var bestand = MaakBestand(
            "test.txt",
            Encoding.UTF8.GetBytes("%PDF-test")
        );

        var resultaat = await controller.Upload(bestand);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task Upload_OngeldigePdfSignatuur_GeeftBadRequest()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, 10);

        var controller = MaakController(context, 10);

        var bestand = MaakBestand(
            "test.pdf",
            Encoding.UTF8.GetBytes("GEEN PDF")
        );

        var resultaat = await controller.Upload(bestand);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task Upload_GeldigePdf_SlaatBestandOp()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, 10);

        var controller = MaakController(context, 10);

        var inhoud = Encoding.UTF8.GetBytes("%PDF-1.4 testbestand");
        var bestand = MaakBestand("mijn-certificaat.pdf", inhoud);

        var resultaat = await controller.Upload(bestand);

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        Assert.NotNull(ok.Value);

        var opgeslagen = await context.Vrijwilligers
            .FirstAsync(v => v.VrijwilligersId == 1);

        Assert.Equal(inhoud, opgeslagen.CertificaatBestand);
        Assert.Equal("mijn-certificaat.pdf", opgeslagen.CertificaatNaam);
        Assert.Equal("In beoordeling", opgeslagen.CertificaatStatus);
        Assert.NotNull(opgeslagen.CertificaatUploadDatum);
    }

    [Fact]
    public async Task DownloadMijnCertificaat_GeenVrijwilliger_GeeftNotFound()
    {
        using var context = TestDbContextFactory.Create();
        var controller = MaakController(context, 99);

        var resultaat = await controller.DownloadMijnCertificaat();

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task DownloadMijnCertificaat_GeenBestand_GeeftNotFound()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, 10);

        var controller = MaakController(context, 10);

        var resultaat = await controller.DownloadMijnCertificaat();

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task DownloadMijnCertificaat_BestandAanwezig_GeeftFileResult()
    {
        using var context = TestDbContextFactory.Create();

        var inhoud = Encoding.UTF8.GetBytes("%PDF-test");

        await VoegVrijwilligerToe(
            context,
            1,
            10,
            inhoud,
            "certificaat.pdf"
        );

        var controller = MaakController(context, 10);

        var resultaat = await controller.DownloadMijnCertificaat();

        var bestand = Assert.IsType<FileContentResult>(resultaat);

        Assert.Equal(inhoud, bestand.FileContents);
        Assert.Equal("application/octet-stream", bestand.ContentType);
        Assert.Equal("certificaat.pdf", bestand.FileDownloadName);
        Assert.Equal("no-store", controller.Response.Headers["Cache-Control"]);
    }

    [Fact]
    public async Task GetCertificaten_GeeftCertificatenEnGekoppeldeVerkeersregelaars()
    {
        using var context = TestDbContextFactory.Create();

        await VoegVrijwilligerToe(
            context,
            1,
            null,
            Encoding.UTF8.GetBytes("%PDF-test"),
            "aanwezig.pdf"
        );

        await VoegVrijwilligerToe(context, 2, null);

        await VoegVrijwilligerMetVerkeersregelaarRolToe(
            context,
            3,
            30
        );

        await VoegVrijwilligerToe(context, 4, 40);

        var controller = MaakController(context, 500, "Voorzitter");

        var resultaat = await controller.GetCertificaten();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var lijst = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        Assert.Equal(2, lijst.Count());
    }

    [Fact]
    public async Task Download_VrijwilligerBestaatNiet_GeeftNotFound()
    {
        using var context = TestDbContextFactory.Create();
        var controller = MaakController(context, 500, "Voorzitter");

        var resultaat = await controller.Download(999);

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task Download_GeenCertificaat_GeeftNotFound()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, null);

        var controller = MaakController(context, 500, "Voorzitter");

        var resultaat = await controller.Download(1);

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task Download_CertificaatAanwezig_GeeftFileResult()
    {
        using var context = TestDbContextFactory.Create();

        var inhoud = Encoding.UTF8.GetBytes("%PDF-test");

        await VoegVrijwilligerToe(
            context,
            1,
            null,
            inhoud,
            "voorzitter-download.pdf"
        );

        var controller = MaakController(context, 500, "Voorzitter");

        var resultaat = await controller.Download(1);

        var bestand = Assert.IsType<FileContentResult>(resultaat);

        Assert.Equal(inhoud, bestand.FileContents);
        Assert.Equal("voorzitter-download.pdf", bestand.FileDownloadName);
        Assert.Equal("no-store", controller.Response.Headers["Cache-Control"]);
    }

    [Fact]
    public async Task Download_BestandsnaamOntbreekt_GebruiktStandaardnaam()
    {
        using var context = TestDbContextFactory.Create();

        await VoegVrijwilligerToe(
            context,
            1,
            null,
            Encoding.UTF8.GetBytes("%PDF-test"),
            null
        );

        var controller = MaakController(context, 500, "Voorzitter");

        var resultaat = await controller.Download(1);

        var bestand = Assert.IsType<FileContentResult>(resultaat);

        Assert.Equal("certificaat.pdf", bestand.FileDownloadName);
    }

    [Fact]
    public async Task Beoordelen_OngeldigeStatus_GeeftBadRequest()
    {
        using var context = TestDbContextFactory.Create();
        var controller = MaakController(context, 500, "Voorzitter");

        var resultaat = await controller.Beoordelen(
            1,
            new CertificaatController.BeoordelingDto
            {
                Status = "In behandeling"
            }
        );

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task Beoordelen_GeenCertificaat_GeeftNotFound()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, null);

        var controller = MaakController(context, 500, "Voorzitter");

        var resultaat = await controller.Beoordelen(
            1,
            new CertificaatController.BeoordelingDto
            {
                Status = "Goedgekeurd"
            }
        );

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task Beoordelen_VrijwilligerBestaatNiet_GeeftNotFound()
    {
        using var context = TestDbContextFactory.Create();
        var controller = MaakController(context, 500, "Voorzitter");

        var resultaat = await controller.Beoordelen(
            999,
            new CertificaatController.BeoordelingDto
            {
                Status = "Goedgekeurd"
            }
        );

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Theory]
    [InlineData("Goedgekeurd")]
    [InlineData("Afgekeurd")]
    public async Task Beoordelen_GeldigeStatus_SlaatStatusOp(string status)
    {
        using var context = TestDbContextFactory.Create();

        await VoegVrijwilligerToe(
            context,
            1,
            null,
            Encoding.UTF8.GetBytes("%PDF-test"),
            "certificaat.pdf"
        );

        var controller = MaakController(context, 500, "Voorzitter");

        var resultaat = await controller.Beoordelen(
            1,
            new CertificaatController.BeoordelingDto
            {
                Status = status
            }
        );

        Assert.IsType<OkObjectResult>(resultaat);

        var opgeslagen = await context.Vrijwilligers.FindAsync(1);

        Assert.Equal(status, opgeslagen!.CertificaatStatus);
    }

    [Fact]
    public async Task VerwijderMijnCertificaat_GeenVrijwilliger_GeeftNotFound()
    {
        using var context = TestDbContextFactory.Create();
        var controller = MaakController(context, 99);

        var resultaat = await controller.VerwijderMijnCertificaat();

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task VerwijderMijnCertificaat_CertificaatAanwezig_VerwijdertGegevens()
    {
        using var context = TestDbContextFactory.Create();

        await VoegVrijwilligerToe(
            context,
            1,
            10,
            Encoding.UTF8.GetBytes("%PDF-test"),
            "certificaat.pdf",
            "Goedgekeurd"
        );

        var controller = MaakController(context, 10);

        var resultaat = await controller.VerwijderMijnCertificaat();

        Assert.IsType<NoContentResult>(resultaat);

        var opgeslagen = await context.Vrijwilligers.FindAsync(1);

        Assert.Null(opgeslagen!.CertificaatBestand);
        Assert.Null(opgeslagen.CertificaatNaam);
        Assert.Null(opgeslagen.CertificaatUploadDatum);
        Assert.Equal("Ontbreekt", opgeslagen.CertificaatStatus);
    }

    private static async Task VoegVrijwilligerToe(
        ApplicationDbContext context,
        int vrijwilligerId,
        int? gebruikerId,
        byte[]? bestand = null,
        string? bestandsnaam = null,
        string status = "Ontbreekt"
    )
    {
        var persoon = new Persoon
        {
            PersoonId = vrijwilligerId,
            Voornaam = "Test",
            Achternaam = "Vrijwilliger"
        };

        var vrijwilliger = new Vrijwilliger
        {
            VrijwilligersId = vrijwilligerId,
            Persoon = persoon,
            GebruikerId = gebruikerId,
            CertificaatBestand = bestand,
            CertificaatNaam = bestandsnaam,
            CertificaatUploadDatum = bestand == null
                ? null
                : DateTime.UtcNow,
            CertificaatStatus = status
        };

        context.Personen.Add(persoon);
        context.Vrijwilligers.Add(vrijwilliger);

        await context.SaveChangesAsync();
    }

    private static async Task VoegVrijwilligerMetVerkeersregelaarRolToe(
        ApplicationDbContext context,
        int vrijwilligerId,
        int gebruikerId
    )
    {
        var persoon = new Persoon
        {
            PersoonId = vrijwilligerId,
            Voornaam = "Verkeers",
            Achternaam = "Regelaar"
        };

        var gebruiker = new Gebruiker
        {
            GebruikerId = gebruikerId,
            Naam = "Verkeersregelaar",
            Email = "verkeersregelaar@test.nl",
            Wachtwoord = "hash"
        };

        var rol = new Rol
        {
            RolId = 300,
            Naam = "Verkeersregelaars"
        };

        var vrijwilliger = new Vrijwilliger
        {
            VrijwilligersId = vrijwilligerId,
            Persoon = persoon,
            GebruikerId = gebruikerId
        };

        var gebruikerRol = new GebruikerRol
        {
            Gebruiker = gebruiker,
            Rol = rol
        };

        context.Personen.Add(persoon);
        context.Gebruikers.Add(gebruiker);
        context.Rollen.Add(rol);
        context.Vrijwilligers.Add(vrijwilliger);
        context.GebruikerRollen.Add(gebruikerRol);

        await context.SaveChangesAsync();
    }

    private static IFormFile MaakPdf()
    {
        return MaakBestand(
            "test.pdf",
            Encoding.UTF8.GetBytes("%PDF-1.4 test")
        );
    }

    private static IFormFile MaakBestand(
        string bestandsnaam,
        byte[] inhoud
    )
    {
        var stream = new MemoryStream(inhoud);

        return new FormFile(
            stream,
            0,
            stream.Length,
            "bestand",
            bestandsnaam
        );
    }

    private static CertificaatController MaakController(
        ApplicationDbContext context,
        int gebruikerId,
        string rol = "Verkeersregelaars"
    )
    {
        var controller = new CertificaatController(context);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, gebruikerId.ToString()),
            new(ClaimTypes.Role, rol)
        };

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
}