
using Avond4Daagse.Tests.Helpers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class TransactieServiceTests
{
    private static CreateTransactieDto CreateDto(int? inschrijvingId = null, BetalingDto? betaling = null)
        => new()
        {
            Type = "Inkomst",
            Datum = new DateOnly(2027, 5, 28),
            Bedrag = 25,
            Omschrijving = "Inschrijving",
            Categorie = "Deelnemers",
            Rekening = "Bank",
            Betaalstatus = "Open",
            Factuur = "FACT-001",
            InschrijvingId = inschrijvingId,
            Betaling = betaling
        };

    private static UpdateTransactieDto UpdateDto(BetalingDto? betaling = null)
        => new()
        {
            Type = "Uitgave",
            Datum = new DateOnly(2027, 5, 29),
            Bedrag = 40,
            Omschrijving = "Bijgewerkt",
            Categorie = "Materiaal",
            Rekening = "Kas",
            Betaalstatus = "Betaald",
            Factuur = "FACT-002",
            Betaling = betaling
        };

    [Fact]
    public async Task GetAllTransacties_GeeftAlleTransactiesTerug()
    {
        using var context = TestDbContextFactory.Create();
        context.Transacties.Add(new Transactie { Type = "Inkomst" });
        await context.SaveChangesAsync();

        var resultaat = await new TransactieService(context).GetAllTransacties();

        Assert.Single(resultaat);
    }

    [Fact]
    public async Task GetAllTransacties_GeeftLegeLijstTerug()
    {
        using var context = TestDbContextFactory.Create();

        var resultaat = await new TransactieService(context).GetAllTransacties();

        Assert.Empty(resultaat);
    }

    [Fact]
    public async Task GetTransactieById_GeeftTransactieTerug()
    {
        using var context = TestDbContextFactory.Create();
        var transactie = new Transactie
        {
            Type = "Inkomst",
            Betaling = new Betaling
            {
                Bedrag = 25,
                Status = "Geslaagd"
            }
        };
        context.Transacties.Add(transactie);
        await context.SaveChangesAsync();

        var resultaat = await new TransactieService(context)
            .GetTransactieById(transactie.TransactieId);

        Assert.Equal("Inkomst", resultaat.Type);
        Assert.NotNull(resultaat.Betaling);
        Assert.Equal(25, resultaat.Betaling.Bedrag);
    }

    [Fact]
    public async Task GetTransactieById_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new TransactieService(context).GetTransactieById(999));

        Assert.Equal("Transactie not found", fout.Message);
    }

    [Fact]
    public async Task CreateTransactie_MaaktTransactieZonderInschrijvingEnBetaling()
    {
        using var context = TestDbContextFactory.Create();

        var resultaat = await new TransactieService(context)
            .CreateTransactie(CreateDto());

        Assert.Equal("Inkomst", resultaat.Type);
        Assert.Equal(25, resultaat.Bedrag);
        Assert.Null(resultaat.InschrijvingId);
        Assert.Null(resultaat.Betaling);
        Assert.Single(context.Transacties);
    }

    [Fact]
    public async Task CreateTransactie_MaaktTransactieMetBetaling()
    {
        using var context = TestDbContextFactory.Create();

        var resultaat = await new TransactieService(context).CreateTransactie(
            CreateDto(
                betaling: new BetalingDto
                {
                    Bedrag = 25,
                    Betaaldatum = new DateOnly(2027, 5, 28),
                    Status = "Geslaagd"
                }));

        Assert.NotNull(resultaat.Betaling);
        Assert.Equal(25, resultaat.Betaling.Bedrag);
        Assert.Equal("Geslaagd", resultaat.Betaling.Status);
        Assert.Single(context.Betalingen);
    }

    [Fact]
    public async Task CreateTransactie_KoppeltBestaandeInschrijving()
    {
        using var context = TestDbContextFactory.Create();
        var evenement = new Evenement
        {
            Naam = "Test",
            InzetSchema = new InzetSchema(),
            PraktischeInformatie = new PraktischeInformatie()
        };
        var contactpersoon = new Contactpersoon { Email = "test@test.nl" };
        context.AddRange(evenement, contactpersoon);
        await context.SaveChangesAsync();

        var inschrijving = new Inschrijving
        {
            EvenementId = evenement.EvenementId,
            ContactpersoonId = contactpersoon.ContactpersoonId,
            Status = "Open"
        };
        context.Inschrijvingen.Add(inschrijving);
        await context.SaveChangesAsync();

        var resultaat = await new TransactieService(context)
            .CreateTransactie(CreateDto(inschrijving.InschrijvingId));

        Assert.Equal(inschrijving.InschrijvingId, resultaat.InschrijvingId);
    }

    [Fact]
    public async Task CreateTransactie_GooitFoutAlsInschrijvingNietBestaat()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new TransactieService(context).CreateTransactie(CreateDto(999)));

        Assert.Equal("Inschrijving not found", fout.Message);
    }

    [Fact]
    public async Task UpdateTransactie_WerktTransactieBijZonderBetaling()
    {
        using var context = TestDbContextFactory.Create();
        var transactie = new Transactie { Type = "Oud", Bedrag = 10 };
        context.Transacties.Add(transactie);
        await context.SaveChangesAsync();

        var resultaat = await new TransactieService(context)
            .UpdateTransactie(transactie.TransactieId, UpdateDto());

        Assert.Equal("Uitgave", resultaat.Type);
        Assert.Equal(40, resultaat.Bedrag);
        Assert.Equal("Bijgewerkt", resultaat.Omschrijving);
        Assert.Null(resultaat.Betaling);
    }

    [Fact]
    public async Task UpdateTransactie_MaaktBetalingAanAlsDezeNogNietBestaat()
    {
        using var context = TestDbContextFactory.Create();
        var transactie = new Transactie { Type = "Oud" };
        context.Transacties.Add(transactie);
        await context.SaveChangesAsync();

        var resultaat = await new TransactieService(context).UpdateTransactie(
            transactie.TransactieId,
            UpdateDto(new BetalingDto
            {
                Bedrag = 40,
                Betaaldatum = new DateOnly(2027, 5, 29),
                Status = "Geslaagd"
            }));

        Assert.NotNull(resultaat.Betaling);
        Assert.Equal(40, resultaat.Betaling.Bedrag);
        Assert.Equal("Geslaagd", resultaat.Betaling.Status);
        Assert.Single(context.Betalingen);
    }

    [Fact]
    public async Task UpdateTransactie_WerktBestaandeBetalingBij()
    {
        using var context = TestDbContextFactory.Create();
        var transactie = new Transactie
        {
            Type = "Oud",
            Betaling = new Betaling
            {
                Bedrag = 10,
                Status = "Open"
            }
        };
        context.Transacties.Add(transactie);
        await context.SaveChangesAsync();

        var resultaat = await new TransactieService(context).UpdateTransactie(
            transactie.TransactieId,
            UpdateDto(new BetalingDto
            {
                Bedrag = 40,
                Betaaldatum = new DateOnly(2027, 5, 29),
                Status = "Geslaagd"
            }));

        Assert.Equal(40, resultaat.Betaling!.Bedrag);
        Assert.Equal("Geslaagd", resultaat.Betaling.Status);
        Assert.Single(context.Betalingen);
    }

    [Fact]
    public async Task UpdateTransactie_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new TransactieService(context).UpdateTransactie(999, UpdateDto()));

        Assert.Equal("Transactie not found", fout.Message);
    }

    [Fact]
    public async Task DeleteTransactie_VerwijdertTransactie()
    {
        using var context = TestDbContextFactory.Create();
        var transactie = new Transactie { Type = "Inkomst" };
        context.Transacties.Add(transactie);
        await context.SaveChangesAsync();

        var resultaat = await new TransactieService(context)
            .DeleteTransactie(transactie.TransactieId);

        Assert.True(resultaat);
        Assert.Empty(context.Transacties);
    }

    [Fact]
    public async Task DeleteTransactie_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new TransactieService(context).DeleteTransactie(999));

        Assert.Equal("Transactie not found", fout.Message);
    }
}
