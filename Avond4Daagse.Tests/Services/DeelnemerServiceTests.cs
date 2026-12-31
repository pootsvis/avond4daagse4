
using Avond4Daagse.Tests.Helpers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class DeelnemerServiceTests
{
    [Fact]
    public async Task GetAllDeelnemers_GeeftAlleDeelnemersTerug()
    {
        using var context = TestDbContextFactory.Create();

        context.Deelnemers.Add(new Deelnemer
        {
            Persoon = new Persoon { Voornaam = "Jan", Achternaam = "Jansen" },
            Deelname = new Deelname { School = "School A" }
        });

        await context.SaveChangesAsync();

        var service = new DeelnemerService(context);

        var resultaat = await service.GetAllDeelnemers();

        Assert.Single(resultaat);
        Assert.Equal("Jan", resultaat[0].Persoon.Voornaam);
        Assert.Equal("School A", resultaat[0].Deelname.School);
    }

    [Fact]
    public async Task GetAllDeelnemers_GeeftLegeLijstTerugAlsErGeenDeelnemersZijn()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DeelnemerService(context);

        var resultaat = await service.GetAllDeelnemers();

        Assert.Empty(resultaat);
    }

    [Fact]
    public async Task GetDeelnemerById_GeeftDeelnemerTerug()
    {
        using var context = TestDbContextFactory.Create();

        var deelnemer = new Deelnemer
        {
            Persoon = new Persoon { Voornaam = "Lisa", Achternaam = "Bakker" },
            Deelname = new Deelname { School = "School B" }
        };

        context.Deelnemers.Add(deelnemer);
        await context.SaveChangesAsync();

        var service = new DeelnemerService(context);

        var resultaat = await service.GetDeelnemerById(deelnemer.DeelnemerId);

        Assert.Equal("Lisa", resultaat.Persoon.Voornaam);
        Assert.Equal("Bakker", resultaat.Persoon.Achternaam);
        Assert.Equal("School B", resultaat.Deelname.School);
    }

    [Fact]
    public async Task GetDeelnemerById_GooitFoutAlsDeelnemerNietBestaat()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DeelnemerService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetDeelnemerById(999));

        Assert.Equal("Deelnemer not found", fout.Message);
    }

    [Fact]
    public async Task CreateDeelnemer_MaaktDeelnemerEnGerelateerdeGegevensAan()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DeelnemerService(context);

        var dto = new CreateDeelnemerDto
        {
            Voornaam = "Emma",
            Achternaam = "Visser",
            Deelname = new DeelnameDto
            {
                School = "Basisschool",
                Geboortejaar = 2015,
                HoeveelheidKeer = 2,
                NeemtBegeleiderMee = true
            }
        };

        var resultaat = await service.CreateDeelnemer(dto);

        Assert.True(resultaat.DeelnemerId > 0);
        Assert.Equal("Emma", resultaat.Persoon.Voornaam);
        Assert.Equal("Visser", resultaat.Persoon.Achternaam);
        Assert.Equal("Basisschool", resultaat.Deelname.School);
        Assert.Equal(2015, resultaat.Deelname.Geboortejaar);
        Assert.Equal(2, resultaat.Deelname.HoeveelheidKeer);
        Assert.True(resultaat.Deelname.NeemtBegeleiderMee);

        Assert.Equal(1, context.Deelnemers.Count());
        Assert.Equal(1, context.Personen.Count());
        Assert.Equal(1, context.Deelnames.Count());
    }

    [Fact]
    public async Task UpdateDeelnemer_WerktAlleGegevensBij()
    {
        using var context = TestDbContextFactory.Create();

        var deelnemer = new Deelnemer
        {
            Persoon = new Persoon
            {
                Voornaam = "Oude",
                Achternaam = "Naam"
            },
            Deelname = new Deelname
            {
                School = "Oude school",
                Geboortejaar = 2014,
                HoeveelheidKeer = 1,
                NeemtBegeleiderMee = false
            }
        };

        context.Deelnemers.Add(deelnemer);
        await context.SaveChangesAsync();

        var service = new DeelnemerService(context);

        var dto = new UpdateDeelnemerDto
        {
            Voornaam = "Nieuwe",
            Achternaam = "Achternaam",
            Deelname = new DeelnameDto
            {
                School = "Nieuwe school",
                Geboortejaar = 2012,
                HoeveelheidKeer = 4,
                NeemtBegeleiderMee = true
            }
        };

        var resultaat = await service.UpdateDeelnemer(deelnemer.DeelnemerId, dto);

        Assert.Equal("Nieuwe", resultaat.Persoon.Voornaam);
        Assert.Equal("Achternaam", resultaat.Persoon.Achternaam);
        Assert.Equal("Nieuwe school", resultaat.Deelname.School);
        Assert.Equal(2012, resultaat.Deelname.Geboortejaar);
        Assert.Equal(4, resultaat.Deelname.HoeveelheidKeer);
        Assert.True(resultaat.Deelname.NeemtBegeleiderMee);
    }

    [Fact]
    public async Task UpdateDeelnemer_GooitFoutAlsDeelnemerNietBestaat()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DeelnemerService(context);

        var dto = new UpdateDeelnemerDto
        {
            Voornaam = "Test",
            Achternaam = "Gebruiker",
            Deelname = new DeelnameDto
            {
                School = "School",
                Geboortejaar = 2010,
                HoeveelheidKeer = 0,
                NeemtBegeleiderMee = false
            }
        };

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateDeelnemer(999, dto));

        Assert.Equal("Deelnemer not found", fout.Message);
    }

    [Fact]
    public async Task DeleteDeelnemer_VerwijdertDeelnemer()
    {
        using var context = TestDbContextFactory.Create();

        var deelnemer = new Deelnemer
        {
            Persoon = new Persoon { Voornaam = "Piet", Achternaam = "Jansen" },
            Deelname = new Deelname { School = "School"}
        };

        context.Deelnemers.Add(deelnemer);
        await context.SaveChangesAsync();

        var service = new DeelnemerService(context);

        var resultaat = await service.DeleteDeelnemer(deelnemer.DeelnemerId);

        Assert.True(resultaat);
        Assert.Empty(context.Deelnemers);
    }

    [Fact]
    public async Task DeleteDeelnemer_GooitFoutAlsDeelnemerNietBestaat()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DeelnemerService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteDeelnemer(999));

        Assert.Equal("Deelnemer not found", fout.Message);
    }
}
