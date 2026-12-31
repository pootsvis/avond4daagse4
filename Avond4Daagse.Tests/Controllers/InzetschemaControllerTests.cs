
using System.Security.Claims;
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class InzetschemaControllerTests
{
    private sealed class TestDatabase : IAsyncDisposable
    {
        private readonly SqliteConnection connection;

        public ApplicationDbContext Context { get; }

        public TestDatabase()
        {
            connection = new SqliteConnection("Data Source=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            Context = new ApplicationDbContext(options);
            Context.Database.EnsureCreated();
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await connection.DisposeAsync();
        }
    }

    private static InzetschemaController MaakController(
        ApplicationDbContext context,
        bool voorzitter = false)
    {
        var controller = new InzetschemaController(context);

        var claims = new List<Claim>();

        if (voorzitter)
        {
            claims.Add(new Claim(ClaimTypes.Role, "Voorzitter"));
        }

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

    private static async Task<Vrijwilliger> VoegVrijwilligerToe(
        ApplicationDbContext context,
        int id,
        string voornaam = "Test",
        string achternaam = "Vrijwilliger",
        string beschikbaarheidJson = "")
    {
        var persoon = new Persoon
        {
            PersoonId = id,
            Voornaam = voornaam,
            Achternaam = achternaam
        };

        var vrijwilliger = new Vrijwilliger
        {
            VrijwilligersId = id,
            Persoon = persoon,
            BeschikbaarheidJson = beschikbaarheidJson,
            Beschikbaarheid = "Beschikbaar",
            Voorkeursrol = "Algemeen",
            Status = "Actief"
        };

        context.Vrijwilligers.Add(vrijwilliger);
        await context.SaveChangesAsync();

        return vrijwilliger;
    }

    private static async Task<Draaiboektaak> VoegDienstToe(
        ApplicationDbContext context,
        string categorie,
        params int[] vrijwilligersIds)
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

        foreach (var id in vrijwilligersIds)
        {
            taak.Taaktoewijzingen.Add(new Taaktoewijzing
            {
                VrijwilligersId = id
            });
        }

        context.Draaiboektaken.Add(taak);
        await context.SaveChangesAsync();

        return taak;
    }

    private static async Task KoppelVerkeersregelaarAccount(
        ApplicationDbContext context,
        Vrijwilliger vrijwilliger,
        int gebruikerId = 10)
    {
        var rol = await context.Rollen
            .FirstAsync(r => r.Naam == "Verkeersregelaars");

        var gebruiker = new Gebruiker
        {
            GebruikerId = gebruikerId,
            Naam = "Testaccount",
            Email = $"test{gebruikerId}@example.com"
        };

        context.Gebruikers.Add(gebruiker);

        context.GebruikerRollen.Add(new GebruikerRol
        {
            Gebruiker = gebruiker,
            Rol = rol
        });

        vrijwilliger.GebruikerId = gebruikerId;
        vrijwilliger.Gebruiker = gebruiker;
        vrijwilliger.CertificaatBestand = new byte[] { 1, 2, 3 };
        vrijwilliger.CertificaatStatus = "Goedgekeurd";

        await context.SaveChangesAsync();
    }

    // GET INZETSCHEMA

    [Fact]
    public async Task GetInzetschema_GeeftTwintigDienstenTerug()
    {
        await using var database = new TestDatabase();
        var controller = MaakController(database.Context);

        var resultaat = await controller.GetInzetschema();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var diensten = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        Assert.Equal(20, diensten.Count());
    }

    [Fact]
    public async Task GetInzetschema_GeeftBezettingEnOpenPlekkenTerug()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(database.Context, 1);
        await VoegDienstToe(database.Context, "Inzet:0-1", 1);

        var controller = MaakController(database.Context);

        var resultaat = await controller.GetInzetschema();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var diensten = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        var dienst = diensten.Single(d =>
            (string)d.GetType().GetProperty("key")!.GetValue(d)! == "0-1"
        );

        Assert.Equal(
            1,
            dienst.GetType().GetProperty("bezet")!.GetValue(dienst)
        );

        Assert.Equal(
            5,
            dienst.GetType().GetProperty("open")!.GetValue(dienst)
        );
    }

    [Fact]
    public async Task GetInzetschema_ToontVrijwilligersAlleenAanVoorzitter()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(database.Context, 1);
        await VoegDienstToe(database.Context, "Inzet:0-1", 1);

        var controller = MaakController(
            database.Context,
            voorzitter: true
        );

        var resultaat = await controller.GetInzetschema();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var diensten = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        var dienst = diensten.Single(d =>
            (string)d.GetType().GetProperty("key")!.GetValue(d)! == "0-1"
        );

        var vrijwilligers = dienst.GetType()
            .GetProperty("vrijwilligers")!
            .GetValue(dienst);

        Assert.NotNull(vrijwilligers);
        Assert.Single((IEnumerable<object>)vrijwilligers!);
    }

    [Fact]
    public async Task GetInzetschema_VerbergtVrijwilligersVoorAndereRollen()
    {
        await using var database = new TestDatabase();

        var controller = MaakController(database.Context);

        var resultaat = await controller.GetInzetschema();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var diensten = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        var dienst = diensten.First();

        Assert.Null(
            dienst.GetType()
                .GetProperty("vrijwilligers")!
                .GetValue(dienst)
        );
    }

    // GET VRIJWILLIGERS

    [Fact]
    public async Task GetVrijwilligers_GeeftAlleVrijwilligersTerug()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(database.Context, 1, "Anna", "Jansen");
        await VoegVrijwilligerToe(database.Context, 2, "Piet", "Bakker");

        var controller = MaakController(database.Context);

        var resultaat = await controller.GetVrijwilligers();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var vrijwilligers = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        Assert.Equal(2, vrijwilligers.Count());
    }

    [Fact]
    public async Task GetVrijwilligers_GeeftNaamEnVoorkeursrolTerug()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(database.Context, 1, "Anna", "Jansen");

        var controller = MaakController(database.Context);

        var resultaat = await controller.GetVrijwilligers();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var vrijwilliger = Assert.Single(
            Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value)
        );

        var type = vrijwilliger.GetType();

        Assert.Equal(
            "Anna Jansen",
            type.GetProperty("naam")!.GetValue(vrijwilliger)
        );

        Assert.Equal(
            "Algemeen",
            type.GetProperty("rol")!.GetValue(vrijwilliger)
        );

        Assert.False(
            (bool)type.GetProperty("gekoppeldAccount")!
                .GetValue(vrijwilliger)!
        );
    }

    [Fact]
    public async Task GetVrijwilligers_GeeftLegeLijstTerugAlsErGeenVrijwilligersZijn()
    {
        await using var database = new TestDatabase();
        var controller = MaakController(database.Context);

        var resultaat = await controller.GetVrijwilligers();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var vrijwilligers = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        Assert.Empty(vrijwilligers);
    }

    [Fact]
    public async Task GetVrijwilligers_ToontGekoppeldAccount()
    {
        await using var database = new TestDatabase();

        var vrijwilliger = await VoegVrijwilligerToe(
            database.Context,
            1
        );

        await KoppelVerkeersregelaarAccount(
            database.Context,
            vrijwilliger
        );

        var controller = MaakController(database.Context);

        var resultaat = await controller.GetVrijwilligers();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var item = Assert.Single(
            Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value)
        );

        Assert.True(
            (bool)item.GetType()
                .GetProperty("gekoppeldAccount")!
                .GetValue(item)!
        );
    }

    // TOEWIJZEN

    [Fact]
    public async Task Toewijzen_GeeftNotFoundBijOnbekendeDienst()
    {
        await using var database = new TestDatabase();
        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "onbekend",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 1
            }
        );

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task Toewijzen_GeeftNotFoundBijOnbekendeVrijwilliger()
    {
        await using var database = new TestDatabase();
        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "0-1",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 999
            }
        );

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task Toewijzen_MaaktNieuweDienstEnToewijzingAan()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(database.Context, 1);

        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "0-1",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 1
            }
        );

        Assert.IsType<NoContentResult>(resultaat);

        var taak = await database.Context.Draaiboektaken
            .Include(t => t.Taaktoewijzingen)
            .SingleAsync(t => t.Categorie == "Inzet:0-1");

        Assert.Single(taak.Taaktoewijzingen);
        Assert.Equal(new DateOnly(2027, 6, 1), taak.Datum);
        Assert.Equal("Open", taak.Status);
    }

    [Fact]
    public async Task Toewijzen_GeeftConflictAlsVrijwilligerAlIsToegewezen()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(database.Context, 1);
        await VoegDienstToe(database.Context, "Inzet:0-1", 1);

        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "0-1",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 1
            }
        );

        Assert.IsType<ConflictObjectResult>(resultaat);
    }

    [Fact]
    public async Task Toewijzen_GeeftConflictAlsVrijwilligerNietBeschikbaarIs()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(
            database.Context,
            1,
            beschikbaarheidJson: """{"Avonden":{"1":"niet"}}"""
        );

        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "0-1",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 1
            }
        );

        Assert.IsType<ConflictObjectResult>(resultaat);
    }

    [Fact]
    public async Task Toewijzen_GeeftConflictBijOngeldigeBeschikbaarheidsJson()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(
            database.Context,
            1,
            beschikbaarheidJson: "{ongeldige json"
        );

        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "0-1",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 1
            }
        );

        Assert.IsType<ConflictObjectResult>(resultaat);
    }

    [Fact]
    public async Task Toewijzen_GeeftConflictBijOverlappendeDienst()
    {
        await using var database = new TestDatabase();

        var vrijwilliger = await VoegVrijwilligerToe(
            database.Context,
            1
        );

        await KoppelVerkeersregelaarAccount(
            database.Context,
            vrijwilliger
        );

        await VoegDienstToe(
            database.Context,
            "Inzet:1-1",
            1
        );

        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "2-1",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 1
            }
        );

        Assert.IsType<ConflictObjectResult>(resultaat);
    }

    [Fact]
    public async Task Toewijzen_GeeftConflictVoorRoutepostenZonderAccount()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(database.Context, 1);

        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "2-1",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 1
            }
        );

        Assert.IsType<ConflictObjectResult>(resultaat);
    }

    [Fact]
    public async Task Toewijzen_GeeftConflictAlsDienstVolledigBezetIs()
    {
        await using var database = new TestDatabase();

        for (int i = 1; i <= 7; i++)
        {
            await VoegVrijwilligerToe(database.Context, i);
        }

        await VoegDienstToe(
            database.Context,
            "Inzet:0-1",
            1, 2, 3, 4, 5, 6
        );

        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "0-1",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 7
            }
        );

        Assert.IsType<ConflictObjectResult>(resultaat);
    }

    [Fact]
    public async Task Toewijzen_AccepteertBeschikbaarheidMetKleineLetters()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(
            database.Context,
            1,
            beschikbaarheidJson: """{"avonden":{"1":"ja"}}"""
        );

        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "0-1",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 1
            }
        );

        Assert.IsType<NoContentResult>(resultaat);
    }

    [Fact]
    public async Task Toewijzen_AccepteertBeschikbaarheidZonderAvonden()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(
            database.Context,
            1,
            beschikbaarheidJson: """{"opmerking":"beschikbaar"}"""
        );

        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "0-1",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 1
            }
        );

        Assert.IsType<NoContentResult>(resultaat);
    }

    [Fact]
    public async Task Toewijzen_AccepteertNietOverlappendeDienst()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(database.Context, 1);

        await VoegDienstToe(
            database.Context,
            "Inzet:1-1",
            1
        );

        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "0-1",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 1
            }
        );

        Assert.IsType<NoContentResult>(resultaat);
    }

    [Fact]
    public async Task Toewijzen_KoppeltGebruikerAanNieuweDraaiboektaak()
    {
        await using var database = new TestDatabase();

        var vrijwilliger = await VoegVrijwilligerToe(
            database.Context,
            1
        );

        await KoppelVerkeersregelaarAccount(
            database.Context,
            vrijwilliger
        );

        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "2-1",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 1
            }
        );

        Assert.IsType<NoContentResult>(resultaat);

        var taak = await database.Context.Draaiboektaken
            .Include(t => t.GebruikerDraaiboektaken)
            .SingleAsync(t => t.Categorie == "Inzet:2-1");

        Assert.Contains(
            taak.GebruikerDraaiboektaken,
            g => g.GebruikerId == 10
        );
    }

    [Fact]
    public async Task Toewijzen_MaaktGeenDubbeleGebruikerTaakAan()
    {
        await using var database = new TestDatabase();

        var vrijwilliger = await VoegVrijwilligerToe(
            database.Context,
            1
        );

        await KoppelVerkeersregelaarAccount(
            database.Context,
            vrijwilliger
        );

        var taak = await VoegDienstToe(
            database.Context,
            "Inzet:2-1"
        );

        database.Context.GebruikerDraaiboektaken.Add(
            new GebruikerDraaiboektaak
            {
                GebruikerId = 10,
                TaakId = taak.TaakId
            }
        );

        await database.Context.SaveChangesAsync();

        var controller = MaakController(database.Context);

        var resultaat = await controller.Toewijzen(
            "2-1",
            new InzetschemaController.ToewijzingDto
            {
                VrijwilligersId = 1
            }
        );

        Assert.IsType<NoContentResult>(resultaat);

        var aantal = await database.Context.GebruikerDraaiboektaken
            .CountAsync(g => g.GebruikerId == 10);

        Assert.Equal(1, aantal);
    }

    // VERWIJDEREN

    [Fact]
    public async Task VerwijderToewijzing_GeeftNotFoundBijOnbekendeDienst()
    {
        await using var database = new TestDatabase();
        var controller = MaakController(database.Context);

        var resultaat = await controller.VerwijderToewijzing(
            "onbekend",
            1
        );

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task VerwijderToewijzing_GeeftNotFoundAlsDienstNietBestaat()
    {
        await using var database = new TestDatabase();
        var controller = MaakController(database.Context);

        var resultaat = await controller.VerwijderToewijzing(
            "0-1",
            1
        );

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task VerwijderToewijzing_GeeftNotFoundAlsVrijwilligerNietToegewezenIs()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(database.Context, 1);
        await VoegVrijwilligerToe(database.Context, 2);
        await VoegDienstToe(database.Context, "Inzet:0-1", 1);

        var controller = MaakController(database.Context);

        var resultaat = await controller.VerwijderToewijzing(
            "0-1",
            2
        );

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task VerwijderToewijzing_VerwijdertToewijzing()
    {
        await using var database = new TestDatabase();

        await VoegVrijwilligerToe(database.Context, 1);
        await VoegDienstToe(database.Context, "Inzet:0-1", 1);

        var controller = MaakController(database.Context);

        var resultaat = await controller.VerwijderToewijzing(
            "0-1",
            1
        );

        Assert.IsType<NoContentResult>(resultaat);

        var taak = await database.Context.Draaiboektaken
            .Include(t => t.Taaktoewijzingen)
            .SingleAsync(t => t.Categorie == "Inzet:0-1");

        Assert.Empty(taak.Taaktoewijzingen);
    }

    [Fact]
    public async Task VerwijderToewijzing_VerwijdertOokGebruikerDraaiboektaak()
    {
        await using var database = new TestDatabase();

        var vrijwilliger = await VoegVrijwilligerToe(
            database.Context,
            1
        );

        await KoppelVerkeersregelaarAccount(
            database.Context,
            vrijwilliger
        );

        var taak = await VoegDienstToe(
            database.Context,
            "Inzet:0-1",
            1
        );

        database.Context.GebruikerDraaiboektaken.Add(
            new GebruikerDraaiboektaak
            {
                GebruikerId = 10,
                TaakId = taak.TaakId
            }
        );

        await database.Context.SaveChangesAsync();

        var controller = MaakController(database.Context);

        var resultaat = await controller.VerwijderToewijzing(
            "0-1",
            1
        );

        Assert.IsType<NoContentResult>(resultaat);

        Assert.False(
            await database.Context.GebruikerDraaiboektaken
                .AnyAsync(g => g.GebruikerId == 10)
        );
    }

    [Fact]
    public async Task VerwijderToewijzing_BehoudtGebruikerstaakAlsDezeNietBestaat()
    {
        await using var database = new TestDatabase();

        var vrijwilliger = await VoegVrijwilligerToe(
            database.Context,
            1
        );

        await KoppelVerkeersregelaarAccount(
            database.Context,
            vrijwilliger
        );

        await VoegDienstToe(
            database.Context,
            "Inzet:0-1",
            1
        );

        var controller = MaakController(database.Context);

        var resultaat = await controller.VerwijderToewijzing(
            "0-1",
            1
        );

        Assert.IsType<NoContentResult>(resultaat);
    }
}
