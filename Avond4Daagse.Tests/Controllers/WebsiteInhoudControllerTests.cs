
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using avond4daagseBackend.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class WebsiteInhoudControllerTests
{
    private static ApplicationDbContext NieuweContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task GetWebsiteInhoud_MaaktStandaardInhoudAanAlsDezeOntbreekt()
    {
        await using var context = NieuweContext();
        var controller = new WebsiteInhoudController(context);

        var resultaat = await controller.GetWebsiteInhoud();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var inhoud = Assert.IsType<WebsiteInhoud>(ok.Value);

        Assert.NotNull(inhoud);
        Assert.NotEqual(0, inhoud.WebsiteInhoudId);
        Assert.Single(context.WebsiteInhouden);
    }

    [Fact]
    public async Task GetWebsiteInhoud_GeeftBestaandeInhoudTerug()
    {
        await using var context = NieuweContext();

        var bestaandeInhoud = new WebsiteInhoud
        {
            HeroTitel = "Testtitel",
            HeroBeschrijving = "Testbeschrijving"
        };

        context.WebsiteInhouden.Add(bestaandeInhoud);
        await context.SaveChangesAsync();

        var controller = new WebsiteInhoudController(context);

        var resultaat = await controller.GetWebsiteInhoud();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var inhoud = Assert.IsType<WebsiteInhoud>(ok.Value);

        Assert.Equal("Testtitel", inhoud.HeroTitel);
        Assert.Equal("Testbeschrijving", inhoud.HeroBeschrijving);
        Assert.Single(context.WebsiteInhouden);
    }

    [Fact]
    public async Task WijzigWebsiteInhoud_MaaktStandaardInhoudAanAlsDezeOntbreekt()
    {
        await using var context = NieuweContext();
        var controller = new WebsiteInhoudController(context);

        var dto = new WebsiteInhoud
        {
            HeroTitel = "Nieuwe titel",
            HeroBeschrijving = "Nieuwe beschrijving",
            FooterSlogan = "Nieuwe slogan"
        };

        var resultaat = await controller.WijzigWebsiteInhoud(dto);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var inhoud = Assert.IsType<WebsiteInhoud>(ok.Value);

        Assert.Equal("Nieuwe titel", inhoud.HeroTitel);
        Assert.Equal("Nieuwe beschrijving", inhoud.HeroBeschrijving);
        Assert.Equal("Nieuwe slogan", inhoud.FooterSlogan);
        Assert.NotEqual(0, inhoud.WebsiteInhoudId);
        Assert.Single(context.WebsiteInhouden);
    }

    [Fact]
    public async Task WijzigWebsiteInhoud_WerktBestaandeInhoudBij()
    {
        await using var context = NieuweContext();

        var bestaandeInhoud = new WebsiteInhoud
        {
            HeroTitel = "Oude titel",
            HeroBeschrijving = "Oude beschrijving",
            FooterSlogan = "Oude slogan"
        };

        context.WebsiteInhouden.Add(bestaandeInhoud);
        await context.SaveChangesAsync();

        int oorspronkelijkId = bestaandeInhoud.WebsiteInhoudId;

        var controller = new WebsiteInhoudController(context);

        var dto = new WebsiteInhoud
        {
            HeroTitel = "Nieuwe titel",
            HeroBeschrijving = "Nieuwe beschrijving",
            FooterSlogan = "Nieuwe slogan"
        };

        var resultaat = await controller.WijzigWebsiteInhoud(dto);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var inhoud = Assert.IsType<WebsiteInhoud>(ok.Value);

        Assert.Equal("Nieuwe titel", inhoud.HeroTitel);
        Assert.Equal("Nieuwe beschrijving", inhoud.HeroBeschrijving);
        Assert.Equal("Nieuwe slogan", inhoud.FooterSlogan);

        Assert.Equal(oorspronkelijkId, inhoud.WebsiteInhoudId);
        Assert.Single(context.WebsiteInhouden);
    }

    [Fact]
    public async Task WijzigWebsiteInhoud_OverschrijftPrimaireSleutelNiet()
    {
        await using var context = NieuweContext();

        var bestaandeInhoud = new WebsiteInhoud
        {
            HeroTitel = "Oud"
        };

        context.WebsiteInhouden.Add(bestaandeInhoud);
        await context.SaveChangesAsync();

        int oorspronkelijkId = bestaandeInhoud.WebsiteInhoudId;

        var controller = new WebsiteInhoudController(context);

        var dto = new WebsiteInhoud
        {
            WebsiteInhoudId = 999,
            HeroTitel = "Nieuw"
        };

        var resultaat = await controller.WijzigWebsiteInhoud(dto);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var inhoud = Assert.IsType<WebsiteInhoud>(ok.Value);

        Assert.Equal(oorspronkelijkId, inhoud.WebsiteInhoudId);
        Assert.NotEqual(999, inhoud.WebsiteInhoudId);
        Assert.Equal("Nieuw", inhoud.HeroTitel);
    }
}
