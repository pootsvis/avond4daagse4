
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Services;
using Xunit;
using Avond4Daagse.Tests.Helpers;

namespace Avond4Daagse.Tests.Services;

public class ContactvraagServiceTests
{
    private CreateContactvraagDto MaakContactvraagDto()
    {
        return new CreateContactvraagDto
        {
            Voornaam = "Test",
            Achternaam = "Persoon",
            Email = "test@example.com",
            Onderwerp = "Inschrijving",
            Bericht = "Ik heb een vraag over de wandeling."
        };
    }

    [Fact]
    public async Task CreateContactvraag_SlaatContactvraagOp()
    {
        using var context = TestDbContextFactory.Create();
        var service = new ContactvraagService(context);

        var dto = MaakContactvraagDto();

        var resultaat = await service.CreateContactvraag(dto);

        Assert.True(resultaat.ContactvraagId > 0);
        Assert.Equal(dto.Voornaam, resultaat.Voornaam);
        Assert.Equal(dto.Achternaam, resultaat.Achternaam);
        Assert.Equal(dto.Email, resultaat.Email);
        Assert.Equal(dto.Onderwerp, resultaat.Onderwerp);
        Assert.Equal(dto.Bericht, resultaat.Bericht);
        Assert.Equal("Nieuw", resultaat.Status);
        Assert.Equal(DateOnly.FromDateTime(DateTime.Now), resultaat.Datum);

        Assert.NotNull(resultaat.Persoon);
        Assert.Equal(dto.Voornaam, resultaat.Persoon.Voornaam);
    }

    [Fact]
    public async Task GetAllContactvragen_GeeftAlleContactvragen()
    {
        using var context = TestDbContextFactory.Create();
        var service = new ContactvraagService(context);

        await service.CreateContactvraag(MaakContactvraagDto());
        await service.CreateContactvraag(MaakContactvraagDto());

        var resultaat = await service.GetAllContactvragen();

        Assert.Equal(2, resultaat.Count);
    }

    [Fact]
    public async Task GetContactvraagById_GeeftJuisteContactvraag()
    {
        using var context = TestDbContextFactory.Create();
        var service = new ContactvraagService(context);

        var aangemaakt = await service.CreateContactvraag(
            MaakContactvraagDto()
        );

        var resultaat = await service.GetContactvraagById(
            aangemaakt.ContactvraagId
        );

        Assert.Equal(aangemaakt.ContactvraagId, resultaat.ContactvraagId);
        Assert.Equal("test@example.com", resultaat.Email);
    }

    [Fact]
    public async Task GetContactvraagById_OnbekendId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new ContactvraagService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetContactvraagById(999)
        );
    }

    [Fact]
    public async Task UpdateContactvraag_PastStatusEnConceptreactieAan()
    {
        using var context = TestDbContextFactory.Create();
        var service = new ContactvraagService(context);

        var aangemaakt = await service.CreateContactvraag(
            MaakContactvraagDto()
        );

        var dto = new UpdateContactvraagDto
        {
            Status = "Behandeld",
            Conceptreactie = "Bedankt voor uw bericht."
        };

        var resultaat = await service.UpdateContactvraag(
            aangemaakt.ContactvraagId,
            dto
        );

        Assert.Equal("Behandeld", resultaat.Status);
        Assert.Equal("Bedankt voor uw bericht.", resultaat.Conceptreactie);
    }

    [Fact]
    public async Task UpdateContactvraag_OnbekendId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new ContactvraagService(context);

        var dto = new UpdateContactvraagDto
        {
            Status = "Behandeld"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateContactvraag(999, dto)
        );
    }

    [Fact]
    public async Task DeleteContactvraag_VerwijdertContactvraag()
    {
        using var context = TestDbContextFactory.Create();
        var service = new ContactvraagService(context);

        var aangemaakt = await service.CreateContactvraag(
            MaakContactvraagDto()
        );

        bool resultaat = await service.DeleteContactvraag(
            aangemaakt.ContactvraagId
        );

        Assert.True(resultaat);
        Assert.Empty(context.Contactvragen);
    }

    [Fact]
    public async Task DeleteContactvraag_OnbekendId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = new ContactvraagService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteContactvraag(999)
        );
    }
}
