using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Services;
using Avond4Daagse.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class SponsorServiceTests
{
    [Fact]
    public async Task GetAll_LegeDatabase_GeeftLegeLijst()
    {
        using var context = TestDbContextFactory.Create();
        var service = new SponsorService(context);

        var resultaat = await service.GetAllSponsors();

        Assert.Empty(resultaat);
    }

    [Fact]
    public async Task Create_GeldigeSponsor_WordtOpgeslagen()
    {
        using var context = TestDbContextFactory.Create();
        var service = new SponsorService(context);

        var dto = new CreateSponsorDto
        {
            Naam = "Test Sponsor"
        };

        var resultaat = await service.CreateSponsor(dto);

        Assert.True(resultaat.SponsorId > 0);
        Assert.Equal("Test Sponsor", resultaat.Naam);

        context.ChangeTracker.Clear();

        var opgeslagen = await context.Sponsors
            .SingleAsync(s => s.SponsorId == resultaat.SponsorId);

        Assert.Equal("Test Sponsor", opgeslagen.Naam);
    }

    [Fact]
    public async Task GetAll_MeerdereSponsors_GeeftAlleSponsors()
    {
        using var context = TestDbContextFactory.Create();
        var service = new SponsorService(context);

        await service.CreateSponsor(new CreateSponsorDto
        {
            Naam = "Sponsor A"
        });

        await service.CreateSponsor(new CreateSponsorDto
        {
            Naam = "Sponsor B"
        });

        var resultaat = await service.GetAllSponsors();

        Assert.Equal(2, resultaat.Count);
        Assert.Contains(resultaat, s => s.Naam == "Sponsor A");
        Assert.Contains(resultaat, s => s.Naam == "Sponsor B");
    }

    [Fact]
    public async Task GetById_BestaandeSponsor_GeeftJuisteSponsor()
    {
        using var context = TestDbContextFactory.Create();
        var service = new SponsorService(context);

        var sponsor = await service.CreateSponsor(
            new CreateSponsorDto { Naam = "Sponsor A" });

        var resultaat = await service.GetSponsorById(sponsor.SponsorId);

        Assert.Equal(sponsor.SponsorId, resultaat.SponsorId);
        Assert.Equal("Sponsor A", resultaat.Naam);
    }

    [Fact]
    public async Task GetById_OnbekendId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new SponsorService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetSponsorById(999));

        Assert.Equal("Sponsor not found", fout.Message);
    }

    [Fact]
    public async Task Update_BestaandeSponsor_WijzigtNaam()
    {
        using var context = TestDbContextFactory.Create();
        var service = new SponsorService(context);

        var sponsor = await service.CreateSponsor(
            new CreateSponsorDto { Naam = "Oude naam" });

        await service.UpdateSponsor(
            sponsor.SponsorId,
            new UpdateSponsorDto { Naam = "Nieuwe naam" });

        context.ChangeTracker.Clear();

        var opgeslagen = await context.Sponsors
            .SingleAsync(s => s.SponsorId == sponsor.SponsorId);

        Assert.Equal("Nieuwe naam", opgeslagen.Naam);
    }

    [Fact]
    public async Task Update_OnbekendId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new SponsorService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateSponsor(
                999,
                new UpdateSponsorDto { Naam = "Test" }));

        Assert.Equal("Sponsor not found", fout.Message);
    }

    [Fact]
    public async Task Delete_BestaandeSponsor_VerwijdertAlleenDieSponsor()
    {
        using var context = TestDbContextFactory.Create();
        var service = new SponsorService(context);

        var eerste = await service.CreateSponsor(
            new CreateSponsorDto { Naam = "Sponsor A" });

        var tweede = await service.CreateSponsor(
            new CreateSponsorDto { Naam = "Sponsor B" });

        bool resultaat = await service.DeleteSponsor(eerste.SponsorId);

        Assert.True(resultaat);

        context.ChangeTracker.Clear();

        Assert.False(await context.Sponsors
            .AnyAsync(s => s.SponsorId == eerste.SponsorId));

        Assert.True(await context.Sponsors
            .AnyAsync(s => s.SponsorId == tweede.SponsorId));
    }

    [Fact]
    public async Task Delete_OnbekendId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new SponsorService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteSponsor(999));

        Assert.Equal("Sponsor not found", fout.Message);
    }
}