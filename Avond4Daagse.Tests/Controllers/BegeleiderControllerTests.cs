
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class BegeleiderControllerTests
{
    private sealed class TestDatabase : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        public ApplicationDbContext Context { get; }

        public TestDatabase()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new ApplicationDbContext(options);
            Context.Database.EnsureCreated();
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }

    private static async Task<TestDatabase> NieuweDatabase()
    {
        return await Task.FromResult(new TestDatabase());
    }

    private static async Task<Begeleider> MaakBegeleider(
        ApplicationDbContext context,
        string token = "test-token")
    {
        var deelname = new Deelname
        {
            DeelnameId = 1,
            School = "Testschool",
            Geboortejaar = 2010,
            HoeveelheidKeer = 1,
            NeemtBegeleiderMee = true
        };

        var persoon = new Persoon
        {
            PersoonId = 1,
            Voornaam = "Test",
            Achternaam = "Deelnemer"
        };

        context.Deelnames.Add(deelname);
        context.Personen.Add(persoon);

        await context.SaveChangesAsync();

        var deelnemer = new Deelnemer
        {
            DeelnemerId = persoon.PersoonId,
            Persoon = persoon,
            DeelnameId = deelname.DeelnameId,
            Deelname = deelname
        };

        context.Deelnemers.Add(deelnemer);
        await context.SaveChangesAsync();

        var begeleider = new Begeleider
        {
            DeelnemerId = deelnemer.DeelnemerId,
            Deelnemer = deelnemer,
            Naam = "Test Begeleider",
            Email = "test@example.com",
            Status = "In afwachting",
            BevestigingToken = token
        };

        context.Begeleiders.Add(begeleider);
        await context.SaveChangesAsync();

        return begeleider;
    }

    [Fact]
    public async Task Bevestigen_GeeftBadRequestBijLegeToken()
    {
        await using var database = await NieuweDatabase();
        var controller = new BegeleiderController(database.Context);

        var dto = new BegeleiderKeuzeDto
        {
            Token = "",
            Bevestigd = true
        };

        var resultaat = await controller.Bevestigen(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task Bevestigen_GeeftBadRequestBijAlleenSpaties()
    {
        await using var database = await NieuweDatabase();
        var controller = new BegeleiderController(database.Context);

        var dto = new BegeleiderKeuzeDto
        {
            Token = "   ",
            Bevestigd = true
        };

        var resultaat = await controller.Bevestigen(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task Bevestigen_GeeftNotFoundBijOnbekendeToken()
    {
        await using var database = await NieuweDatabase();
        var controller = new BegeleiderController(database.Context);

        var dto = new BegeleiderKeuzeDto
        {
            Token = "bestaat-niet",
            Bevestigd = true
        };

        var resultaat = await controller.Bevestigen(dto);

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Theory]
    [InlineData(true, "Bevestigd")]
    [InlineData(false, "Geweigerd")]
    public async Task Bevestigen_WerktStatusBijEnVervangtToken(
        bool keuze,
        string verwachteStatus)
    {
        await using var database = await NieuweDatabase();

        var context = database.Context;
        var begeleider = await MaakBegeleider(context);

        var controller = new BegeleiderController(context);

        var dto = new BegeleiderKeuzeDto
        {
            Token = "test-token",
            Bevestigd = keuze
        };

        var resultaat = await controller.Bevestigen(dto);

        Assert.IsType<OkObjectResult>(resultaat);

        var bijgewerkt = await context.Begeleiders
        .AsNoTracking()
        .FirstAsync(b => b.BegeleiderId == begeleider.BegeleiderId);

        Assert.Equal(verwachteStatus, bijgewerkt.Status);
        Assert.NotEqual("test-token", bijgewerkt.BevestigingToken);
        Assert.Equal(64, bijgewerkt.BevestigingToken.Length);
    }

    [Fact]
    public async Task Bevestigen_KanEenTokenNietTweemaalGebruiken()
    {
        await using var database = await NieuweDatabase();

        var context = database.Context;
        await MaakBegeleider(context);

        var controller = new BegeleiderController(context);

        var eersteKeuze = new BegeleiderKeuzeDto
        {
            Token = "test-token",
            Bevestigd = true
        };

        var eersteResultaat = await controller.Bevestigen(eersteKeuze);

        Assert.IsType<OkObjectResult>(eersteResultaat);

        var tweedeKeuze = new BegeleiderKeuzeDto
        {
            Token = "test-token",
            Bevestigd = false
        };

        var tweedeResultaat = await controller.Bevestigen(tweedeKeuze);

        Assert.IsType<NotFoundObjectResult>(tweedeResultaat);
    }
}
