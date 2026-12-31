
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

[Collection("Wachtwoord reset tests")]
public class WachtwoordResetControllerTests
{
    private sealed class Database : IDisposable
    {
        private readonly SqliteConnection _connection;

        public ApplicationDbContext Context { get; }

        public Database()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new ApplicationDbContext(options);
            Context.Database.EnsureCreated();
        }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }

    private static readonly IConfiguration Config =
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Email:Host"] = "127.0.0.1",
                ["Email:Port"] = "1",
                ["Email:From"] = "test@example.com",
                ["Email:EnableSsl"] = "false",
                ["Email:FrontendUrl"] = "https://test.example.com"
            })
            .Build();

    private static WachtwoordResetController MaakController(
        ApplicationDbContext context)
    {
        var hasher = new PasswordHasher<Gebruiker>();
        var email = new EmailService(Config);

        var logger = LoggerFactory
            .Create(builder => { })
            .CreateLogger<WachtwoordResetController>();

        var controller = new WachtwoordResetController(
            context,
            hasher,
            email,
            Config,
            logger);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        controller.HttpContext.Connection.RemoteIpAddress =
            IPAddress.Parse("127.0.0.1");

        return controller;
    }

    private static Gebruiker MaakGebruiker(
        string email = "test@example.com")
    {
        return new Gebruiker
        {
            Naam = "Testgebruiker",
            Email = email,
            Wachtwoord = "oud-wachtwoord-hash"
        };
    }

    private static string HashToken(string token)
    {
        return Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }

    
    private static void VoegResetTokenToe(
        int gebruikerId,
        string token,
        string oudWachtwoordHash,
        DateTime? verlooptOp = null)
    {
        var type = typeof(WachtwoordResetController);

        var veld = type.GetField(
            "Tokens",
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Static);

        Assert.NotNull(veld);

        var dictionary = veld!.GetValue(null);
        Assert.NotNull(dictionary);

        var tokenType = type.GetNestedType(
            "ResetToken",
            System.Reflection.BindingFlags.NonPublic);

        Assert.NotNull(tokenType);

        var constructor = tokenType!.GetConstructors(
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.Public |
            System.Reflection.BindingFlags.NonPublic)
            .First(c => c.GetParameters().Length == 4);

        var reset = constructor.Invoke(new object[]
        {
            gebruikerId,
            HashToken(token),
            oudWachtwoordHash,
            verlooptOp ?? DateTime.UtcNow.AddMinutes(30)
        });

        // Vervang een eventueel bestaand token van een eerdere test.
        var indexer = dictionary!.GetType().GetProperty("Item");

        Assert.NotNull(indexer);

        indexer!.SetValue(
            dictionary,
            reset,
            new object[] { gebruikerId });
    }


    // AANVRAGEN

    [Fact]
    public async Task AanvragenReset_GeeftBadRequestBijLeegEmailadres()
    {
        using var database = new Database();
        var controller = MaakController(database.Context);

        var resultaat = await controller.AanvragenReset(
            new WachtwoordResetController.AanvraagDto
            {
                Email = " "
            });

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultaat);

        Assert.Equal(
            "Vul een geldig e-mailadres in.",
            badRequest.Value);
    }

    [Fact]
    public async Task AanvragenReset_GeeftBadRequestBijTeLangEmailadres()
    {
        using var database = new Database();
        var controller = MaakController(database.Context);

        var resultaat = await controller.AanvragenReset(
            new WachtwoordResetController.AanvraagDto
            {
                Email = new string('a', 255)
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task AanvragenReset_GeeftAlgemeneMeldingBijOnbekendEmailadres()
    {
        using var database = new Database();
        var controller = MaakController(database.Context);

        var resultaat = await controller.AanvragenReset(
            new WachtwoordResetController.AanvraagDto
            {
                Email = "onbekend@example.com"
            });

        var ok = Assert.IsType<OkObjectResult>(resultaat);

        Assert.Contains(
            "Als dit e-mailadres bij een account hoort",
            ok.Value!.GetType()
                .GetProperty("melding")!
                .GetValue(ok.Value)!.ToString());
    }

    [Fact]
    public async Task AanvragenReset_NormaliseertEmailadres()
    {
        using var database = new Database();

        database.Context.Gebruikers.Add(
            MaakGebruiker("test@example.com"));

        await database.Context.SaveChangesAsync();

        var controller = MaakController(database.Context);

        var resultaat = await controller.AanvragenReset(
            new WachtwoordResetController.AanvraagDto
            {
                Email = "  TEST@EXAMPLE.COM  "
            });

        Assert.IsType<OkObjectResult>(resultaat);
    }

    [Fact]
    public async Task AanvragenReset_GeeftDezelfdeMeldingBijHerhaaldeAanvraag()
    {
        using var database = new Database();

        database.Context.Gebruikers.Add(
            MaakGebruiker("rate-limit@example.com"));

        await database.Context.SaveChangesAsync();

        var controller = MaakController(database.Context);

        var dto = new WachtwoordResetController.AanvraagDto
        {
            Email = "rate-limit@example.com"
        };

        var eerste = await controller.AanvragenReset(dto);
        var tweede = await controller.AanvragenReset(dto);

        Assert.IsType<OkObjectResult>(eerste);
        Assert.IsType<OkObjectResult>(tweede);
    }

    [Fact]
    public async Task AanvragenReset_GeeftOkOokAlsVersturenMislukt()
    {
        using var database = new Database();

        database.Context.Gebruikers.Add(
            MaakGebruiker("smtp-fout@example.com"));

        await database.Context.SaveChangesAsync();

        var controller = MaakController(database.Context);

        var resultaat = await controller.AanvragenReset(
            new WachtwoordResetController.AanvraagDto
            {
                Email = "smtp-fout@example.com"
            });

        Assert.IsType<OkObjectResult>(resultaat);
    }

    // BEVESTIGEN: INVOERCONTROLES

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("123")]
    public async Task BevestigenReset_GeeftBadRequestBijOngeldigToken(
        string token)
    {
        using var database = new Database();
        var controller = MaakController(database.Context);

        var resultaat = await controller.BevestigenReset(
            new WachtwoordResetController.ResetDto
            {
                Token = token,
                NieuwWachtwoord = "NieuwWachtwoord123!",
                BevestigWachtwoord = "NieuwWachtwoord123!"
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task BevestigenReset_GeeftBadRequestBijTeKortWachtwoord()
    {
        using var database = new Database();
        var controller = MaakController(database.Context);

        var resultaat = await controller.BevestigenReset(
            new WachtwoordResetController.ResetDto
            {
                Token = new string('A', 64),
                NieuwWachtwoord = "kort",
                BevestigWachtwoord = "kort"
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task BevestigenReset_GeeftBadRequestBijTeLangWachtwoord()
    {
        using var database = new Database();
        var controller = MaakController(database.Context);

        var wachtwoord = new string('A', 129);

        var resultaat = await controller.BevestigenReset(
            new WachtwoordResetController.ResetDto
            {
                Token = new string('A', 64),
                NieuwWachtwoord = wachtwoord,
                BevestigWachtwoord = wachtwoord
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task BevestigenReset_GeeftBadRequestBijNietOvereenkomendeWachtwoorden()
    {
        using var database = new Database();
        var controller = MaakController(database.Context);

        var resultaat = await controller.BevestigenReset(
            new WachtwoordResetController.ResetDto
            {
                Token = new string('A', 64),
                NieuwWachtwoord = "NieuwWachtwoord123!",
                BevestigWachtwoord = "AnderWachtwoord123!"
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task BevestigenReset_GeeftBadRequestBijOnbekendToken()
    {
        using var database = new Database();
        var controller = MaakController(database.Context);

        var resultaat = await controller.BevestigenReset(
            new WachtwoordResetController.ResetDto
            {
                Token = new string('A', 64),
                NieuwWachtwoord = "NieuwWachtwoord123!",
                BevestigWachtwoord = "NieuwWachtwoord123!"
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    // BEVESTIGEN: GELDIG TOKEN

    [Fact]
    public async Task BevestigenReset_WijzigtWachtwoordBijGeldigToken()
    {
        using var database = new Database();

        var gebruiker = MaakGebruiker("wijzigen@example.com");

        database.Context.Gebruikers.Add(gebruiker);
        await database.Context.SaveChangesAsync();

        var token = Guid.NewGuid().ToString("N").ToUpperInvariant()
            + Guid.NewGuid().ToString("N").ToUpperInvariant();

        var hasher = new PasswordHasher<Gebruiker>();

        VoegResetTokenToe(
            gebruiker.GebruikerId,
            token,
            gebruiker.Wachtwoord);

        var controller = MaakController(database.Context);

        var resultaat = await controller.BevestigenReset(
            new WachtwoordResetController.ResetDto
            {
                Token = token,
                NieuwWachtwoord = "NieuwWachtwoord123!",
                BevestigWachtwoord = "NieuwWachtwoord123!"
            });

        Assert.IsType<OkObjectResult>(resultaat);

        var opgeslagen = await database.Context.Gebruikers
            .AsNoTracking()
            .FirstAsync(g => g.GebruikerId == gebruiker.GebruikerId);

        Assert.NotEqual("oud-wachtwoord-hash", opgeslagen.Wachtwoord);

        Assert.Equal(
            PasswordVerificationResult.Success,
            hasher.VerifyHashedPassword(
                opgeslagen,
                opgeslagen.Wachtwoord,
                "NieuwWachtwoord123!"));
    }

    [Fact]
    public async Task BevestigenReset_VerwijdertTokenNaSuccesvolGebruik()
    {
        using var database = new Database();

        var gebruiker = MaakGebruiker("eenmalig@example.com");

        database.Context.Gebruikers.Add(gebruiker);
        await database.Context.SaveChangesAsync();

        var token = Guid.NewGuid().ToString("N").ToUpperInvariant()
            + Guid.NewGuid().ToString("N").ToUpperInvariant();

        VoegResetTokenToe(
            gebruiker.GebruikerId,
            token,
            gebruiker.Wachtwoord);

        var controller = MaakController(database.Context);

        var dto = new WachtwoordResetController.ResetDto
        {
            Token = token,
            NieuwWachtwoord = "NieuwWachtwoord123!",
            BevestigWachtwoord = "NieuwWachtwoord123!"
        };

        var eerste = await controller.BevestigenReset(dto);
        var tweede = await controller.BevestigenReset(dto);

        Assert.IsType<OkObjectResult>(eerste);
        Assert.IsType<BadRequestObjectResult>(tweede);
    }

    [Fact]
    public async Task BevestigenReset_GeeftBadRequestAlsWachtwoordHashVeranderdIs()
    {
        using var database = new Database();

        var gebruiker = MaakGebruiker("gewijzigd@example.com");

        database.Context.Gebruikers.Add(gebruiker);
        await database.Context.SaveChangesAsync();

        var token = Guid.NewGuid().ToString("N").ToUpperInvariant()
            + Guid.NewGuid().ToString("N").ToUpperInvariant();

        VoegResetTokenToe(
            gebruiker.GebruikerId,
            token,
            "oude-andere-hash");

        var controller = MaakController(database.Context);

        var resultaat = await controller.BevestigenReset(
            new WachtwoordResetController.ResetDto
            {
                Token = token,
                NieuwWachtwoord = "NieuwWachtwoord123!",
                BevestigWachtwoord = "NieuwWachtwoord123!"
            });

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultaat);

        Assert.Equal(
            "Deze resetlink is niet meer geldig.",
            badRequest.Value);
    }

    [Fact]
    public async Task BevestigenReset_GeeftBadRequestAlsGebruikerNietMeerBestaat()
    {
        using var database = new Database();

        var token = Guid.NewGuid().ToString("N").ToUpperInvariant()
            + Guid.NewGuid().ToString("N").ToUpperInvariant();

        VoegResetTokenToe(
            987654,
            token,
            "oude-hash");

        var controller = MaakController(database.Context);

        var resultaat = await controller.BevestigenReset(
            new WachtwoordResetController.ResetDto
            {
                Token = token,
                NieuwWachtwoord = "NieuwWachtwoord123!",
                BevestigWachtwoord = "NieuwWachtwoord123!"
            });

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultaat);

        Assert.Equal(
            "Deze resetlink is niet meer geldig.",
            badRequest.Value);
    }

    [Fact]
    public async Task BevestigenReset_GeeftBadRequestBijVerlopenToken()
    {
        using var database = new Database();

        var gebruiker = MaakGebruiker("verlopen@example.com");

        database.Context.Gebruikers.Add(gebruiker);
        await database.Context.SaveChangesAsync();

        var token = Guid.NewGuid().ToString("N").ToUpperInvariant()
            + Guid.NewGuid().ToString("N").ToUpperInvariant();

        VoegResetTokenToe(
            gebruiker.GebruikerId,
            token,
            gebruiker.Wachtwoord,
            DateTime.UtcNow.AddMinutes(-1));

        var controller = MaakController(database.Context);

        var resultaat = await controller.BevestigenReset(
            new WachtwoordResetController.ResetDto
            {
                Token = token,
                NieuwWachtwoord = "NieuwWachtwoord123!",
                BevestigWachtwoord = "NieuwWachtwoord123!"
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public void ControllerIsToegankelijkZonderInloggen()
    {
        var attribuut = typeof(WachtwoordResetController)
            .GetCustomAttributes(
                typeof(Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute),
                true);

        Assert.NotEmpty(attribuut);
    }
}

[CollectionDefinition("Wachtwoord reset tests", DisableParallelization = true)]
public class WachtwoordResetTestsCollection
{
}
