using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Services;
using Avond4Daagse.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class DraaiboektaakServiceTests
{
    private static CreateDraaiboektaakDto MaakDto()
    {
        return new CreateDraaiboektaakDto
        {
            Titel = "Startlocatie voorbereiden",
            Beschrijving = "Materialen klaarzetten",
            Datum = new DateOnly(2027, 5, 28),
            Categorie = "Organisatie",
            Status = "Open",
            Verantwoordelijke = "Voorzitter",
            GebruikerIds = new List<int>()
        };
    }

    [Fact]
    public async Task GetAll_LegeDatabase_GeeftLegeLijst()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DraaiboektaakService(context);

        Assert.Empty(await service.GetAllDraaiboektaken());
    }

    [Fact]
    public async Task Create_GeldigeTaak_WordtOpgeslagen()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DraaiboektaakService(context);

        var resultaat = await service.CreateDraaiboektaak(MaakDto());

        Assert.True(resultaat.TaakId > 0);

        context.ChangeTracker.Clear();

        var opgeslagen = await context.Draaiboektaken.SingleAsync();

        Assert.Equal("Startlocatie voorbereiden", opgeslagen.Titel);
        Assert.Equal("Materialen klaarzetten", opgeslagen.Beschrijving);
        Assert.Equal("Open", opgeslagen.Status);
        Assert.Equal(new DateOnly(2027, 5, 28), opgeslagen.Datum);
    }

    [Fact]
    public async Task Create_OnbekendeGebruiker_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DraaiboektaakService(context);

        var dto = MaakDto();
        dto.GebruikerIds.Add(999);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateDraaiboektaak(dto));

        Assert.Equal("Gebruiker not found", fout.Message);
        Assert.Empty(context.Draaiboektaken);
    }

    [Fact]
    public async Task GetById_BestaandeTaak_GeeftJuisteTaak()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DraaiboektaakService(context);

        var taak = await service.CreateDraaiboektaak(MaakDto());

        var resultaat = await service.GetDraaiboektaakById(taak.TaakId);

        Assert.Equal(taak.TaakId, resultaat.TaakId);
        Assert.Equal("Startlocatie voorbereiden", resultaat.Titel);
    }

    [Fact]
    public async Task GetById_OnbekendeTaak_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DraaiboektaakService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetDraaiboektaakById(999));

        Assert.Equal("Draaiboektaak not found", fout.Message);
    }

    [Fact]
    public async Task GetAll_MeerdereTaken_GeeftAlleTaken()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DraaiboektaakService(context);

        await service.CreateDraaiboektaak(MaakDto());

        var tweede = MaakDto();
        tweede.Titel = "Route controleren";

        await service.CreateDraaiboektaak(tweede);

        var resultaat = await service.GetAllDraaiboektaken();

        Assert.Equal(2, resultaat.Count);
        Assert.Contains(resultaat, t => t.Titel == "Route controleren");
    }

    [Fact]
    public async Task Update_BestaandeTaak_WijzigtGegevens()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DraaiboektaakService(context);

        var taak = await service.CreateDraaiboektaak(MaakDto());

        var dto = new UpdateDraaiboektaakDto
        {
            Titel = "Nieuwe titel",
            Beschrijving = "Nieuwe beschrijving",
            Datum = new DateOnly(2027, 5, 29),
            Categorie = "Planning",
            Status = "Afgerond",
            Verantwoordelijke = "Organisatie"
        };

        await service.UpdateDraaiboektaak(taak.TaakId, dto);

        context.ChangeTracker.Clear();

        var opgeslagen = await context.Draaiboektaken
            .SingleAsync(t => t.TaakId == taak.TaakId);

        Assert.Equal("Nieuwe titel", opgeslagen.Titel);
        Assert.Equal("Nieuwe beschrijving", opgeslagen.Beschrijving);
        Assert.Equal("Afgerond", opgeslagen.Status);
        Assert.Equal("Planning", opgeslagen.Categorie);
    }

    [Fact]
    public async Task Update_OnbekendeTaak_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DraaiboektaakService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateDraaiboektaak(
                999,
                new UpdateDraaiboektaakDto { Titel = "Test" }));
    }

    [Fact]
    public async Task Update_OnbekendeGebruiker_BewaartOudeGegevens()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DraaiboektaakService(context);

        var taak = await service.CreateDraaiboektaak(MaakDto());

        var dto = new UpdateDraaiboektaakDto
        {
            Titel = "Mag niet worden opgeslagen",
            GebruikerIds = new List<int> { 999 }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateDraaiboektaak(taak.TaakId, dto));

        context.ChangeTracker.Clear();

        var opgeslagen = await context.Draaiboektaken.SingleAsync();

        Assert.Equal("Startlocatie voorbereiden", opgeslagen.Titel);
    }

    [Fact]
    public async Task Delete_BestaandeTaak_VerwijdertTaak()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DraaiboektaakService(context);

        var taak = await service.CreateDraaiboektaak(MaakDto());

        bool resultaat = await service.DeleteDraaiboektaak(taak.TaakId);

        Assert.True(resultaat);
        Assert.Empty(await context.Draaiboektaken.ToListAsync());
    }

    [Fact]
    public async Task Delete_OnbekendeTaak_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new DraaiboektaakService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteDraaiboektaak(999));

        Assert.Equal("Draaiboektaak not found", fout.Message);
    }
}