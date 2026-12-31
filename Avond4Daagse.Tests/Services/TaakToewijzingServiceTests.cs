
using Avond4Daagse.Tests.Helpers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class TaakToewijzingServiceTests
{
    [Fact]
    public async Task GetAllTaaktoewijzingen_GeeftAlleToewijzingenTerug()
    {
        using var context = TestDbContextFactory.Create();

        var persoon = new Persoon { Voornaam = "Jan", Achternaam = "Jansen" };
        var vrijwilliger = new Vrijwilliger { Persoon = persoon };
        var taak = new Draaiboektaak { Titel = "Verkeersregelaar" };
        context.Vrijwilligers.Add(vrijwilliger);
        context.Draaiboektaken.Add(taak);
        await context.SaveChangesAsync();

        context.Taaktoewijzingen.Add(new Taaktoewijzing
        {
            VrijwilligersId = vrijwilliger.VrijwilligersId,
            TaakId = taak.TaakId
        });
        await context.SaveChangesAsync();

        var resultaat = await new TaakToewijzingService(context)
            .GetAllTaaktoewijzingen();

        Assert.Single(resultaat);
    }

    [Fact]
    public async Task GetAllTaaktoewijzingen_GeeftLegeLijstTerug()
    {
        using var context = TestDbContextFactory.Create();

        var resultaat = await new TaakToewijzingService(context)
            .GetAllTaaktoewijzingen();

        Assert.Empty(resultaat);
    }

    [Fact]
    public async Task GetTaaktoewijzingById_GeeftToewijzingTerug()
    {
        using var context = TestDbContextFactory.Create();
        var persoon = new Persoon { Voornaam = "Jan", Achternaam = "Jansen" };
        var vrijwilliger = new Vrijwilliger { Persoon = persoon };
        var taak = new Draaiboektaak { Titel = "Start" };
        context.AddRange(vrijwilliger, taak);
        await context.SaveChangesAsync();

        var toewijzing = new Taaktoewijzing
        {
            VrijwilligersId = vrijwilliger.VrijwilligersId,
            TaakId = taak.TaakId
        };
        context.Taaktoewijzingen.Add(toewijzing);
        await context.SaveChangesAsync();

        var resultaat = await new TaakToewijzingService(context)
            .GetTaaktoewijzingById(toewijzing.ToewijzingId);

        Assert.Equal(toewijzing.ToewijzingId, resultaat.ToewijzingId);
    }

    [Fact]
    public async Task GetTaaktoewijzingById_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new TaakToewijzingService(context).GetTaaktoewijzingById(999));

        Assert.Equal("Taaktoewijzing not found", fout.Message);
    }

    [Fact]
    public async Task CreateTaaktoewijzing_MaaktToewijzingAan()
    {
        using var context = TestDbContextFactory.Create();
        var vrijwilliger = new Vrijwilliger
        {
            Persoon = new Persoon { Voornaam = "Jan", Achternaam = "Jansen" }
        };
        var taak = new Draaiboektaak { Titel = "Start" };
        context.AddRange(vrijwilliger, taak);
        await context.SaveChangesAsync();

        var resultaat = await new TaakToewijzingService(context)
            .CreateTaaktoewijzing(new CreateTaaktoewijzingDto
            {
                VrijwilligersId = vrijwilliger.VrijwilligersId,
                TaakId = taak.TaakId
            });

        Assert.True(resultaat.ToewijzingId > 0);
        Assert.Equal(vrijwilliger.VrijwilligersId, resultaat.VrijwilligersId);
        Assert.Equal(taak.TaakId, resultaat.TaakId);
        Assert.Single(context.Taaktoewijzingen);
    }

    [Fact]
    public async Task CreateTaaktoewijzing_GooitFoutAlsVrijwilligerNietBestaat()
    {
        using var context = TestDbContextFactory.Create();
        var taak = new Draaiboektaak { Titel = "Start" };
        context.Draaiboektaken.Add(taak);
        await context.SaveChangesAsync();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new TaakToewijzingService(context).CreateTaaktoewijzing(
                new CreateTaaktoewijzingDto
                {
                    VrijwilligersId = 999,
                    TaakId = taak.TaakId
                }));

        Assert.Equal("Vrijwilliger not found", fout.Message);
    }

    [Fact]
    public async Task CreateTaaktoewijzing_GooitFoutAlsTaakNietBestaat()
    {
        using var context = TestDbContextFactory.Create();
        var vrijwilliger = new Vrijwilliger
        {
            Persoon = new Persoon { Voornaam = "Jan", Achternaam = "Jansen" }
        };
        context.Vrijwilligers.Add(vrijwilliger);
        await context.SaveChangesAsync();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new TaakToewijzingService(context).CreateTaaktoewijzing(
                new CreateTaaktoewijzingDto
                {
                    VrijwilligersId = vrijwilliger.VrijwilligersId,
                    TaakId = 999
                }));

        Assert.Equal("Draaiboektaak not found", fout.Message);
    }

    [Fact]
    public async Task DeleteTaaktoewijzing_VerwijdertToewijzing()
    {
        using var context = TestDbContextFactory.Create();
        var vrijwilliger = new Vrijwilliger
        {
            Persoon = new Persoon { Voornaam = "Jan", Achternaam = "Jansen" }
        };
        var taak = new Draaiboektaak { Titel = "Start" };
        context.AddRange(vrijwilliger, taak);
        await context.SaveChangesAsync();

        var toewijzing = new Taaktoewijzing
        {
            VrijwilligersId = vrijwilliger.VrijwilligersId,
            TaakId = taak.TaakId
        };
        context.Taaktoewijzingen.Add(toewijzing);
        await context.SaveChangesAsync();

        await new TaakToewijzingService(context)
            .DeleteTaaktoewijzing(toewijzing.ToewijzingId);

        Assert.Empty(context.Taaktoewijzingen);
    }

    [Fact]
    public async Task DeleteTaaktoewijzing_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new TaakToewijzingService(context).DeleteTaaktoewijzing(999));

        Assert.Equal("Taaktoewijzing not found", fout.Message);
    }
}
