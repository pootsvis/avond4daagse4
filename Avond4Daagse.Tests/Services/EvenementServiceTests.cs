
using Avond4Daagse.Tests.Helpers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class EvenementServiceTests
{
    private static CreateEvenementDto CreateDto(params int[] sponsorIds) => new()
    {
        Naam = "Avondvierdaagse",
        Beschrijving = "Een wandelevenement",
        Datum = new DateOnly(2027, 5, 28),
        Locatie = "Den Haag",
        InschrijvingGeopend = true,
        Publicatiestatus = "Gepubliceerd",
        InzetSchema = new InzetSchemaDto
        {
            Tijd = new TimeOnly(18, 0),
            Datum = new DateOnly(2027, 5, 28),
            Taak = "Start"
        },
        PraktischeInformatie = new PraktischeInformatieDto
        {
            Bereikbaarheid = "Bus en tram",
            Deelnemersinformatie = "Verzamelen bij de start"
        },
        SponsorIds = sponsorIds.ToList()
    };

    private static UpdateEvenementDto UpdateDto(params int[] sponsorIds) => new()
    {
        Naam = "Nieuw evenement",
        Beschrijving = "Nieuwe beschrijving",
        Datum = new DateOnly(2027, 5, 29),
        Locatie = "Scheveningen",
        InschrijvingGeopend = false,
        Publicatiestatus = "Concept",
        InzetSchema = new InzetSchemaDto
        {
            Tijd = new TimeOnly(19, 0),
            Datum = new DateOnly(2027, 5, 29),
            Taak = "Controle"
        },
        PraktischeInformatie = new PraktischeInformatieDto
        {
            Bereikbaarheid = "Trein",
            Deelnemersinformatie = "Nieuwe informatie"
        },
        SponsorIds = sponsorIds.ToList()
    };

    [Fact]
    public async Task GetAllEvenementen_GeeftAlleEvenementenTerug()
    {
        using var context = TestDbContextFactory.Create();
        context.Evenementen.Add(new Evenement
        {
            Naam = "Test",
            InzetSchema = new InzetSchema(),
            PraktischeInformatie = new PraktischeInformatie()
        });
        await context.SaveChangesAsync();

        var service = new EvenementService(context);

        var resultaat = await service.GetAllEvenementen();

        Assert.Single(resultaat);
        Assert.NotNull(resultaat[0].InzetSchema);
        Assert.NotNull(resultaat[0].PraktischeInformatie);
    }

    [Fact]
    public async Task GetAllEvenementen_GeeftLegeLijstTerug()
    {
        using var context = TestDbContextFactory.Create();
        var service = new EvenementService(context);

        var resultaat = await service.GetAllEvenementen();

        Assert.Empty(resultaat);
    }

    [Fact]
    public async Task GetEvenementById_GeeftEvenementTerug()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = new Evenement
        {
            Naam = "Test",
            InzetSchema = new InzetSchema { Taak = "Start" },
            PraktischeInformatie = new PraktischeInformatie
            {
                Bereikbaarheid = "Bus"
            }
        };
        context.Evenementen.Add(evenement);
        await context.SaveChangesAsync();

        var service = new EvenementService(context);

        var resultaat = await service.GetEvenementById(evenement.EvenementId);

        Assert.Equal("Test", resultaat.Naam);
        Assert.Equal("Start", resultaat.InzetSchema.Taak);
        Assert.Equal("Bus", resultaat.PraktischeInformatie.Bereikbaarheid);
    }

    [Fact]
    public async Task GetEvenementById_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();
        var service = new EvenementService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetEvenementById(999));

        Assert.Equal("Evenement not found", fout.Message);
    }

    [Fact]
    public async Task CreateEvenement_MaaktEvenementZonderSponsors()
    {
        using var context = TestDbContextFactory.Create();
        var service = new EvenementService(context);

        var resultaat = await service.CreateEvenement(CreateDto());

        Assert.Equal("Avondvierdaagse", resultaat.Naam);
        Assert.Equal("Den Haag", resultaat.Locatie);
        Assert.True(resultaat.InschrijvingGeopend);
        Assert.Equal("Start", resultaat.InzetSchema.Taak);
        Assert.Equal("Bus en tram", resultaat.PraktischeInformatie.Bereikbaarheid);
        Assert.Empty(resultaat.EvenementSponsors);
        Assert.Single(context.Evenementen);
        Assert.Single(context.InzetSchemas);
        Assert.Single(context.PraktischeInformaties);
    }

    [Fact]
    public async Task CreateEvenement_MaaktUniekeSponsorKoppelingen()
    {
        using var context = TestDbContextFactory.Create();
        var sponsor1 = new Sponsor { Naam = "Sponsor 1" };
        var sponsor2 = new Sponsor { Naam = "Sponsor 2" };
        context.Sponsors.AddRange(sponsor1, sponsor2);
        await context.SaveChangesAsync();

        var service = new EvenementService(context);

        var resultaat = await service.CreateEvenement(
            CreateDto(sponsor1.SponsorId, sponsor1.SponsorId, sponsor2.SponsorId));

        Assert.Equal(2, resultaat.EvenementSponsors.Count);
        Assert.Equal(2, context.EvenementSponsors.Count());
    }

    [Fact]
    public async Task CreateEvenement_GooitFoutAlsSponsorNietBestaat()
    {
        using var context = TestDbContextFactory.Create();
        var service = new EvenementService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateEvenement(CreateDto(999)));

        Assert.Equal("Sponsor not found", fout.Message);
    }

    [Fact]
    public async Task UpdateEvenement_WerktGegevensBijEnWijzigtSponsors()
    {
        using var context = TestDbContextFactory.Create();

        var sponsor1 = new Sponsor { Naam = "Sponsor 1" };
        var sponsor2 = new Sponsor { Naam = "Sponsor 2" };
        var sponsor3 = new Sponsor { Naam = "Sponsor 3" };
        context.Sponsors.AddRange(sponsor1, sponsor2, sponsor3);
        await context.SaveChangesAsync();

        var evenement = new Evenement
        {
            Naam = "Oud",
            InzetSchema = new InzetSchema { Taak = "Oud" },
            PraktischeInformatie = new PraktischeInformatie(),
            EvenementSponsors = new List<EvenementSponsor>
            {
                new() { SponsorId = sponsor1.SponsorId },
                new() { SponsorId = sponsor2.SponsorId }
            }
        };
        context.Evenementen.Add(evenement);
        await context.SaveChangesAsync();

        var service = new EvenementService(context);

        var resultaat = await service.UpdateEvenement(
            evenement.EvenementId,
            UpdateDto(sponsor2.SponsorId, sponsor3.SponsorId));

        Assert.Equal("Nieuw evenement", resultaat.Naam);
        Assert.Equal("Scheveningen", resultaat.Locatie);
        Assert.Equal("Controle", resultaat.InzetSchema.Taak);
        Assert.Equal("Trein", resultaat.PraktischeInformatie.Bereikbaarheid);
        Assert.Equal(2, resultaat.EvenementSponsors.Count);
        Assert.DoesNotContain(
            resultaat.EvenementSponsors,
            x => x.SponsorId == sponsor1.SponsorId);
        Assert.Contains(
            resultaat.EvenementSponsors,
            x => x.SponsorId == sponsor3.SponsorId);
    }

    [Fact]
    public async Task UpdateEvenement_GooitFoutAlsEvenementNietBestaat()
    {
        using var context = TestDbContextFactory.Create();
        var service = new EvenementService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateEvenement(999, UpdateDto()));

        Assert.Equal("Evenement not found", fout.Message);
    }

    [Fact]
    public async Task UpdateEvenement_GooitFoutAlsSponsorNietBestaat()
    {
        using var context = TestDbContextFactory.Create();

        var evenement = new Evenement
        {
            Naam = "Test",
            InzetSchema = new InzetSchema(),
            PraktischeInformatie = new PraktischeInformatie()
        };
        context.Evenementen.Add(evenement);
        await context.SaveChangesAsync();

        var service = new EvenementService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateEvenement(evenement.EvenementId, UpdateDto(999)));

        Assert.Equal("Sponsor not found", fout.Message);
    }

    [Fact]
    public async Task DeleteEvenement_VerwijdertEvenementEnBijbehorendeGegevens()
    {
        using var context = TestDbContextFactory.Create();

        var evenement = new Evenement
        {
            Naam = "Te verwijderen",
            InzetSchema = new InzetSchema(),
            PraktischeInformatie = new PraktischeInformatie()
        };
        context.Evenementen.Add(evenement);
        await context.SaveChangesAsync();

        var service = new EvenementService(context);

        var resultaat = await service.DeleteEvenement(evenement.EvenementId);

        Assert.True(resultaat);
        Assert.Empty(context.Evenementen);
        Assert.Empty(context.InzetSchemas);
        Assert.Empty(context.PraktischeInformaties);
    }

    [Fact]
    public async Task DeleteEvenement_GooitFoutAlsEvenementNietBestaat()
    {
        using var context = TestDbContextFactory.Create();
        var service = new EvenementService(context);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteEvenement(999));

        Assert.Equal("Evenement not found", fout.Message);
    }
}
