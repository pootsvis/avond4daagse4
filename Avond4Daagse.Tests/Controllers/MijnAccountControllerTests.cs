
using System.Security.Claims;
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class MijnAccountControllerTests
{
    private readonly PasswordHasher<Gebruiker> passwordHasher = new();

    private ApplicationDbContext NieuweContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private MijnAccountController MaakController(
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

        var services = new ServiceCollection();

        services
            .AddLogging()
            .AddAuthentication(
                CookieAuthenticationDefaults.AuthenticationScheme
            )
            .AddCookie();

        var serviceProvider = services.BuildServiceProvider();

        var httpContext = new DefaultHttpContext
        {
            RequestServices = serviceProvider,
            User = new ClaimsPrincipal(
                new ClaimsIdentity(claims, "Test")
            )
        };

        var controller = new MijnAccountController(
            context,
            passwordHasher
        );

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        return controller;
    }

    private async Task<Gebruiker> VoegGebruikerToe(
        ApplicationDbContext context,
        string wachtwoord = "OudWachtwoord123!"
    )
    {
        var gebruiker = new Gebruiker
        {
            GebruikerId = 1,
            Naam = "Testgebruiker",
            Email = "test@example.com"
        };

        gebruiker.Wachtwoord = passwordHasher.HashPassword(
            gebruiker,
            wachtwoord
        );

        context.Gebruikers.Add(gebruiker);
        await context.SaveChangesAsync();

        return gebruiker;
    }

    private static MijnAccountController.WachtwoordDto GeldigeDto()
    {
        return new MijnAccountController.WachtwoordDto
        {
            HuidigWachtwoord = "OudWachtwoord123!",
            NieuwWachtwoord = "NieuwWachtwoord123!",
            BevestigWachtwoord = "NieuwWachtwoord123!"
        };
    }

    [Fact]
    public async Task WijzigWachtwoord_GeeftUnauthorizedZonderGebruikerClaim()
    {
        await using var context = NieuweContext();
        var controller = MaakController(context, null);

        var resultaat = await controller.WijzigWachtwoord(
            GeldigeDto()
        );

        Assert.IsType<UnauthorizedResult>(resultaat);
    }

    [Theory]
    [InlineData("ongeldig")]
    [InlineData("")]
    public async Task WijzigWachtwoord_GeeftUnauthorizedBijOngeldigeGebruikerClaim(
        string claim)
    {
        await using var context = NieuweContext();
        var controller = MaakController(context, claim);

        var resultaat = await controller.WijzigWachtwoord(
            GeldigeDto()
        );

        Assert.IsType<UnauthorizedResult>(resultaat);
    }

    [Fact]
    public async Task WijzigWachtwoord_GeeftUnauthorizedAlsGebruikerNietBestaat()
    {
        await using var context = NieuweContext();
        var controller = MaakController(context, "999");

        var resultaat = await controller.WijzigWachtwoord(
            GeldigeDto()
        );

        Assert.IsType<UnauthorizedResult>(resultaat);
    }

    [Fact]
    public async Task WijzigWachtwoord_GeeftBadRequestAlsHuidigWachtwoordLeegIs()
    {
        await using var context = NieuweContext();
        await VoegGebruikerToe(context);

        var controller = MaakController(context);
        var dto = GeldigeDto();
        dto.HuidigWachtwoord = "";

        var resultaat = await controller.WijzigWachtwoord(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task WijzigWachtwoord_GeeftBadRequestAlsHuidigWachtwoordOnjuistIs()
    {
        await using var context = NieuweContext();
        await VoegGebruikerToe(context);

        var controller = MaakController(context);
        var dto = GeldigeDto();
        dto.HuidigWachtwoord = "VerkeerdWachtwoord123!";

        var resultaat = await controller.WijzigWachtwoord(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Theory]
    [InlineData("")]
    [InlineData("            ")]
    [InlineData("Kort123!")]
    [InlineData("DitWachtwoordIsVeelTeLangEnBevatMeerDanHonderdachtentwintigTekensOmdatWeDeMaximaleLengteWillenControlerenEnDaaromNogVeelMeerTekstToevoegenAanDitWachtwoordOmDeGrensTeOverschrijden")]
    public async Task WijzigWachtwoord_GeeftBadRequestBijOngeldigeLengte(
        string nieuwWachtwoord)
    {
        await using var context = NieuweContext();
        await VoegGebruikerToe(context);

        var controller = MaakController(context);
        var dto = GeldigeDto();
        dto.NieuwWachtwoord = nieuwWachtwoord;
        dto.BevestigWachtwoord = nieuwWachtwoord;

        var resultaat = await controller.WijzigWachtwoord(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task WijzigWachtwoord_GeeftBadRequestAlsWachtwoordenNietOvereenkomen()
    {
        await using var context = NieuweContext();
        await VoegGebruikerToe(context);

        var controller = MaakController(context);
        var dto = GeldigeDto();
        dto.BevestigWachtwoord = "AnderWachtwoord123!";

        var resultaat = await controller.WijzigWachtwoord(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task WijzigWachtwoord_GeeftBadRequestAlsNieuwWachtwoordHetzelfdeIs()
    {
        await using var context = NieuweContext();
        await VoegGebruikerToe(context);

        var controller = MaakController(context);
        var dto = new MijnAccountController.WachtwoordDto
        {
            HuidigWachtwoord = "OudWachtwoord123!",
            NieuwWachtwoord = "OudWachtwoord123!",
            BevestigWachtwoord = "OudWachtwoord123!"
        };

        var resultaat = await controller.WijzigWachtwoord(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task WijzigWachtwoord_WijzigtWachtwoordSuccesvol()
    {
        await using var context = NieuweContext();
        var gebruiker = await VoegGebruikerToe(context);

        var oudHash = gebruiker.Wachtwoord;
        var controller = MaakController(context);

        var resultaat = await controller.WijzigWachtwoord(
            GeldigeDto()
        );

        Assert.IsType<NoContentResult>(resultaat);

        var bijgewerkt = await context.Gebruikers
            .AsNoTracking()
            .SingleAsync(g => g.GebruikerId == 1);

        Assert.NotEqual(oudHash, bijgewerkt.Wachtwoord);

        Assert.Equal(
            PasswordVerificationResult.Success,
            passwordHasher.VerifyHashedPassword(
                bijgewerkt,
                bijgewerkt.Wachtwoord,
                "NieuwWachtwoord123!"
            )
        );
    }

    [Fact]
    public async Task WijzigWachtwoord_SlaatNieuwWachtwoordOpInDatabase()
    {
        await using var context = NieuweContext();
        await VoegGebruikerToe(context);

        var controller = MaakController(context);

        await controller.WijzigWachtwoord(GeldigeDto());

        context.ChangeTracker.Clear();

        var bijgewerkt = await context.Gebruikers
            .SingleAsync(g => g.GebruikerId == 1);

        Assert.Equal(
            PasswordVerificationResult.Success,
            passwordHasher.VerifyHashedPassword(
                bijgewerkt,
                bijgewerkt.Wachtwoord,
                "NieuwWachtwoord123!"
            )
        );
    }
}
