
using Avond4Daagse.Tests.Helpers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class VrijwilligerServiceTests
{
    [Fact]
    public async Task GetAllVrijwilligers_GeeftAlleVrijwilligersTerug()
    {
        using var context = TestDbContextFactory.Create();
        context.Vrijwilligers.Add(new Vrijwilliger
        {
            Persoon = new Persoon
            {
                Voornaam = "Jan",
                Achternaam = "Jansen"
            },
            Telefoonnummer = "0612345678"
        });
        await context.SaveChangesAsync();

        var resultaat = await new VrijwilligerService(context).GetAllVrijwilligers();

        Assert.Single(resultaat);
        Assert.Equal("Jan", resultaat[0].Persoon.Voornaam);
    }

    [Fact]
    public async Task GetAllVrijwilligers_GeeftLegeLijstTerug()
    {
        using var context = TestDbContextFactory.Create();

        var resultaat = await new VrijwilligerService(context).GetAllVrijwilligers();

        Assert.Empty(resultaat);
    }

    [Fact]
    public async Task GetVrijwilligerById_GeeftVrijwilligerTerug()
    {
        using var context = TestDbContextFactory.Create();
        var vrijwilliger = new Vrijwilliger
        {
            Persoon = new Persoon
            {
                Voornaam = "Lisa",
                Achternaam = "Bakker"
            },
            Telefoonnummer = "0612345678"
        };
        context.Vrijwilligers.Add(vrijwilliger);
        await context.SaveChangesAsync();

        var resultaat = await new VrijwilligerService(context)
            .GetVrijwilligerById(vrijwilliger.VrijwilligersId);

        Assert.Equal("Lisa", resultaat.Persoon.Voornaam);
        Assert.Equal("Bakker", resultaat.Persoon.Achternaam);
    }

    [Fact]
    public async Task GetVrijwilligerById_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new VrijwilligerService(context).GetVrijwilligerById(999));

        Assert.Equal("Vrijwilliger not found", fout.Message);
    }

    [Fact]
    public async Task CreateVrijwilliger_MaaktVrijwilligerEnPersoonAan()
    {
        using var context = TestDbContextFactory.Create();

        var resultaat = await new VrijwilligerService(context)
            .CreateVrijwilliger(new CreateVrijwilligerDto
            {
                Voornaam = "Emma",
                Achternaam = "Visser",
                Beschikbaarheid = "Maandag",
                Telefoonnummer = "0612345678",
                Voorkeursrol = "Verkeersregelaar"
            });

        Assert.Equal("Emma", resultaat.Persoon.Voornaam);
        Assert.Equal("Visser", resultaat.Persoon.Achternaam);
        Assert.Equal("Maandag", resultaat.Beschikbaarheid);
        Assert.Equal("0612345678", resultaat.Telefoonnummer);
        Assert.Equal("Verkeersregelaar", resultaat.Voorkeursrol);
        Assert.Single(context.Vrijwilligers);
        Assert.Single(context.Personen);
    }

    [Fact]
    public async Task UpdateVrijwilliger_WerktGegevensBij()
    {
        using var context = TestDbContextFactory.Create();
        var vrijwilliger = new Vrijwilliger
        {
            Persoon = new Persoon
            {
                Voornaam = "Emma",
                Achternaam = "Visser"
            },
            Beschikbaarheid = "Oud",
            Telefoonnummer = "0600000000",
            Voorkeursrol = "Oud",
            Status = "In afwachting",
            Inzetting = "Geen"
        };
        context.Vrijwilligers.Add(vrijwilliger);
        await context.SaveChangesAsync();

        var resultaat = await new VrijwilligerService(context).UpdateVrijwilliger(
            vrijwilliger.VrijwilligersId,
            new UpdateVrijwilligerDto
            {
                Beschikbaarheid = "Zaterdag",
                Telefoonnummer = "0611111111",
                Voorkeursrol = "EHBO",
                Status = "Bevestigd",
                Inzetting = "Route 1"
            });

        Assert.Equal("Zaterdag", resultaat.Beschikbaarheid);
        Assert.Equal("0611111111", resultaat.Telefoonnummer);
        Assert.Equal("EHBO", resultaat.Voorkeursrol);
        Assert.Equal("Bevestigd", resultaat.Status);
        Assert.Equal("Route 1", resultaat.Inzetting);
    }

    [Fact]
    public async Task UpdateVrijwilliger_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new VrijwilligerService(context).UpdateVrijwilliger(
                999,
                new UpdateVrijwilligerDto
                {
                    Telefoonnummer = "0612345678"
                }));

        Assert.Equal("Vrijwilliger not found", fout.Message);
    }

    [Fact]
    public async Task DeleteVrijwilliger_VerwijdertVrijwilliger()
    {
        using var context = TestDbContextFactory.Create();
        var vrijwilliger = new Vrijwilliger
        {
            Persoon = new Persoon
            {
                Voornaam = "Jan",
                Achternaam = "Jansen"
            }
        };
        context.Vrijwilligers.Add(vrijwilliger);
        await context.SaveChangesAsync();

        var resultaat = await new VrijwilligerService(context)
            .DeleteVrijwilliger(vrijwilliger.VrijwilligersId);

        Assert.True(resultaat);
        Assert.Empty(context.Vrijwilligers);
    }

    [Fact]
    public async Task DeleteVrijwilliger_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new VrijwilligerService(context).DeleteVrijwilliger(999));

        Assert.Equal("Vrijwilliger not found", fout.Message);
    }
}
