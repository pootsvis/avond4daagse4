using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Services;
using Avond4Daagse.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class RechtServiceTests
{
    [Fact]
    public async Task GetAll_LegeDatabase_GeeftLegeLijst()
    {
        using var context = TestDbContextFactory.Create();
        var service = new RechtService(context);

        var resultaat = await service.GetAllRechten();

        Assert.Empty(resultaat);
    }

    [Fact]
    public async Task Create_GeldigRecht_SlaatRechtOp()
    {
        using var context = TestDbContextFactory.Create();
        var service = new RechtService(context);

        var resultaat = await service.CreateRecht(
            new CreateRechtDto { Naam = "Inschrijvingen bekijken" });

        Assert.True(resultaat.RechtId > 0);

        context.ChangeTracker.Clear();

        var opgeslagen = await context.Rechten.SingleAsync();

        Assert.Equal("Inschrijvingen bekijken", opgeslagen.Naam);
    }

    [Fact]
    public async Task GetAll_MeerdereRechten_GeeftAlleRechten()
    {
        using var context = TestDbContextFactory.Create();
        var service = new RechtService(context);

        await service.CreateRecht(
            new CreateRechtDto { Naam = "Bekijken" });

        await service.CreateRecht(
            new CreateRechtDto { Naam = "Bewerken" });

        var resultaat = await service.GetAllRechten();

        Assert.Equal(2, resultaat.Count);
        Assert.Contains(resultaat, r => r.Naam == "Bekijken");
        Assert.Contains(resultaat, r => r.Naam == "Bewerken");
    }

    [Fact]
    public async Task GetById_BestaandRecht_GeeftJuisteRecht()
    {
        using var context = TestDbContextFactory.Create();
        var service = new RechtService(context);

        var recht = await service.CreateRecht(
            new CreateRechtDto { Naam = "Beheer" });

        var resultaat = await service.GetRechtById(recht.RechtId);

        Assert.Equal(recht.RechtId, resultaat.RechtId);
        Assert.Equal("Beheer", resultaat.Naam);
    }

    [Fact]
    public async Task GetById_OnbekendId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new RechtService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetRechtById(999));

        Assert.Equal("Recht not found", fout.Message);
    }

    [Fact]
    public async Task Update_BestaandRecht_WijzigtNaam()
    {
        using var context = TestDbContextFactory.Create();
        var service = new RechtService(context);

        var recht = await service.CreateRecht(
            new CreateRechtDto { Naam = "Oud recht" });

        await service.UpdateRecht(
            recht.RechtId,
            new UpdateRechtDto { Naam = "Nieuw recht" });

        context.ChangeTracker.Clear();

        var opgeslagen = await context.Rechten
            .SingleAsync(r => r.RechtId == recht.RechtId);

        Assert.Equal("Nieuw recht", opgeslagen.Naam);
    }

    [Fact]
    public async Task Update_OnbekendId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new RechtService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateRecht(
                999,
                new UpdateRechtDto { Naam = "Nieuw recht" }));
    }

    [Fact]
    public async Task Delete_BestaandRecht_VerwijdertRecht()
    {
        using var context = TestDbContextFactory.Create();
        var service = new RechtService(context);

        var recht = await service.CreateRecht(
            new CreateRechtDto { Naam = "Testrecht" });

        bool resultaat = await service.DeleteRecht(recht.RechtId);

        Assert.True(resultaat);

        context.ChangeTracker.Clear();

        Assert.Empty(await context.Rechten.ToListAsync());
    }

    [Fact]
    public async Task Delete_OnbekendId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new RechtService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteRecht(999));

        Assert.Equal("Recht not found", fout.Message);
    }
}