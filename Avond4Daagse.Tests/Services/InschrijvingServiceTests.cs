
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Xunit;
using System.Linq;
using Avond4Daagse.Tests.Helpers;

namespace Avond4Daagse.Tests.Services;

public class InschrijvingServiceTests
{
    private async Task<int> MaakEvenement(
        ApplicationDbContext context,
        bool geopend = true)
    {
        var evenement = new Evenement
        {
            Naam = "Testevenement",
            Beschrijving = "Test",
            Datum = new DateOnly(2027, 5, 28),
            Locatie = "Den Haag",
            InschrijvingGeopend = geopend,
            Publicatiestatus = "ja"
        };

        context.Evenementen.Add(evenement);
        await context.SaveChangesAsync();

        return evenement.EvenementId;
    }

    private CreateInschrijvingDto MaakDto(int evenementId)
    {
        return new CreateInschrijvingDto
        {
            EvenementId = evenementId,
            AantalDeelnemers = 1,
            AfstandKm = 5,

            Contactpersoon = new ContactpersoonDto
            {
                Email = "contact@example.com",
                Telefoonnummer = "0612345678"
            },

            Deelnemers = new List<InschrijvingDeelnemerDto>
            {
                new InschrijvingDeelnemerDto
                {
                    Voornaam = "Test",
                    Achternaam = "Deelnemer",
                    School = "Testschool",
                    Geboortedatum = new DateOnly(2012, 4, 10),
                    HoeveelheidKeer = 2,
                    NeemtBegeleiderMee = false
                }
            }
        };
    }

    [Fact]
    public async Task CreateInschrijving_GeldigeGegevens_SlaatOp()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        int evenementId = await MaakEvenement(context);
        var dto = MaakDto(evenementId);

        var resultaat = await service.CreateInschrijving(dto);

        Assert.True(resultaat.InschrijvingId > 0);
        Assert.Equal("Ingediend", resultaat.Status);
        Assert.Equal(5, resultaat.AfstandKm);
        Assert.Equal(1, resultaat.AantalDeelnemers);
        Assert.Equal(evenementId, resultaat.EvenementId);

        Assert.Equal(
            "contact@example.com",
            resultaat.Contactpersoon.Email
        );

        Assert.Single(resultaat.Deelnemers);
        Assert.Equal(
            "Test",
            resultaat.Deelnemers.First().Persoon.Voornaam
        );

        Assert.Equal(
            2,
            resultaat.Deelnemers.First().Deelname.HoeveelheidKeer
        );
    }

    [Fact]
    public async Task CreateInschrijving_MetBegeleider_SlaatBegeleiderOp()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        int evenementId = await MaakEvenement(context);
        var dto = MaakDto(evenementId);

        dto.Deelnemers[0].NeemtBegeleiderMee = true;
        dto.Deelnemers[0].BegeleiderNaam = "Test Begeleider";
        dto.Deelnemers[0].BegeleiderEmail = "begeleider@example.com";

        var resultaat = await service.CreateInschrijving(dto);

        var begeleider = resultaat.Deelnemers.First().Begeleider;

        Assert.NotNull(begeleider);
        Assert.Equal("Test Begeleider", begeleider.Naam);
        Assert.Equal("begeleider@example.com", begeleider.Email);
        Assert.Equal("In afwachting", begeleider.Status);
        Assert.False(string.IsNullOrWhiteSpace(begeleider.BevestigingToken));
    }

    [Fact]
    public async Task CreateInschrijving_ZonderBegeleider_GeenBegeleider()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        int evenementId = await MaakEvenement(context);
        var dto = MaakDto(evenementId);

        var resultaat = await service.CreateInschrijving(dto);

        Assert.Null(resultaat.Deelnemers.First().Begeleider);
    }

    [Fact]
    public async Task CreateInschrijving_OngeldigeBegeleider_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        int evenementId = await MaakEvenement(context);
        var dto = MaakDto(evenementId);

        dto.Deelnemers[0].NeemtBegeleiderMee = true;
        dto.Deelnemers[0].BegeleiderNaam = "Test";
        dto.Deelnemers[0].BegeleiderEmail = "geen-geldig-email";

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateInschrijving(dto)
        );

        Assert.Empty(context.Inschrijvingen);
    }

    [Fact]
    public async Task CreateInschrijving_VerkeerdAantal_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        int evenementId = await MaakEvenement(context);
        var dto = MaakDto(evenementId);

        dto.AantalDeelnemers = 2;

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateInschrijving(dto)
        );
    }

    [Fact]
    public async Task CreateInschrijving_GeenDeelnemers_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        int evenementId = await MaakEvenement(context);
        var dto = MaakDto(evenementId);

        dto.Deelnemers.Clear();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateInschrijving(dto)
        );
    }

    [Fact]
    public async Task CreateInschrijving_OngeldigeAfstand_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        int evenementId = await MaakEvenement(context);
        var dto = MaakDto(evenementId);

        dto.AfstandKm = 7;

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateInschrijving(dto)
        );
    }

    [Fact]
    public async Task CreateInschrijving_GeslotenEvenement_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        int evenementId = await MaakEvenement(context, false);
        var dto = MaakDto(evenementId);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateInschrijving(dto)
        );
    }

    [Fact]
    public async Task CreateInschrijving_OnbekendEvenement_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        var dto = MaakDto(999);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateInschrijving(dto)
        );
    }

    [Fact]
    public async Task GetAllInschrijvingen_GeeftAlleInschrijvingen()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        int evenementId = await MaakEvenement(context);

        await service.CreateInschrijving(MaakDto(evenementId));
        await service.CreateInschrijving(MaakDto(evenementId));

        var resultaat = await service.GetAllInschrijvingen();

        Assert.Equal(2, resultaat.Count);
    }

    [Fact]
    public async Task GetInschrijvingById_GeeftJuisteInschrijving()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        int evenementId = await MaakEvenement(context);

        var aangemaakt = await service.CreateInschrijving(
            MaakDto(evenementId)
        );

        var resultaat = await service.GetInschrijvingById(
            aangemaakt.InschrijvingId
        );

        Assert.Equal(aangemaakt.InschrijvingId, resultaat.InschrijvingId);
        Assert.Single(resultaat.Deelnemers);
    }

    [Fact]
    public async Task GetInschrijvingById_OnbekendId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetInschrijvingById(999)
        );
    }

    [Fact]
    public async Task UpdateInschrijving_PastGegevensAan()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        int evenementId = await MaakEvenement(context);

        var aangemaakt = await service.CreateInschrijving(
            MaakDto(evenementId)
        );

        var dto = new UpdateInschrijvingDto
        {
            Status = "Bevestigd",
            AantalDeelnemers = 1
        };

        var resultaat = await service.UpdateInschrijving(
            aangemaakt.InschrijvingId,
            dto
        );

        Assert.Equal("Bevestigd", resultaat.Status);
        Assert.Equal(1, resultaat.AantalDeelnemers);
    }

    [Fact]
    public async Task UpdateInschrijving_OnbekendId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        var dto = new UpdateInschrijvingDto
        {
            Status = "Bevestigd",
            AantalDeelnemers = 1
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateInschrijving(999, dto)
        );
    }

    [Fact]
    public async Task DeleteInschrijving_VerwijdertInschrijving()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        int evenementId = await MaakEvenement(context);

        var aangemaakt = await service.CreateInschrijving(
            MaakDto(evenementId)
        );

        await service.DeleteInschrijving(aangemaakt.InschrijvingId);

        Assert.Empty(context.Inschrijvingen);
    }

    [Fact]
    public async Task DeleteInschrijving_OnbekendId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new InschrijvingService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteInschrijving(999)
        );
    }
}
