
using Avond4Daagse.Tests.Helpers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class BetalingServiceTests
{
    private BetalingService MaakService(
        Avond4DaagseBackend.Data.ApplicationDbContext context,
        IConfiguration? configuration = null)
    {
        configuration ??= new ConfigurationBuilder().Build();

        var emailService = new EmailService(configuration);

        return new BetalingService(
            context,
            emailService,
            NullLogger<BetalingService>.Instance,
            configuration
        );
    }

    private async Task<Inschrijving> MaakInschrijving(
        Avond4DaagseBackend.Data.ApplicationDbContext context,
        int aantalDeelnemers = 1,
        string status = "Ingediend")
    {
        var inschrijving = new Inschrijving
        {
            AantalDeelnemers = aantalDeelnemers,
            Status = status,
            AfstandKm = 5,
            Inschrijfdatum = DateOnly.FromDateTime(DateTime.Today),
            EvenementId = 1,
            ContactpersoonId = 1
        };

        context.Inschrijvingen.Add(inschrijving);
        await context.SaveChangesAsync();

        return inschrijving;
    }

    [Fact]
    public async Task MaakStripeCheckout_OnbekendeInschrijving_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = MaakService(context);

        var dto = new StripeCheckoutDto
        {
            InschrijvingId = 999
        };

        var fout = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.MaakStripeCheckout(dto)
        );

        Assert.Equal("Inschrijving niet gevonden.", fout.Message);
    }

    [Fact]
    public async Task MaakStripeCheckout_GeenDeelnemers_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = MaakService(context);

        var inschrijving = await MaakInschrijving(
            context,
            aantalDeelnemers: 0
        );

        var dto = new StripeCheckoutDto
        {
            InschrijvingId = inschrijving.InschrijvingId
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.MaakStripeCheckout(dto)
        );
    }

    [Fact]
    public async Task MaakStripeCheckout_AlBetaald_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = MaakService(context);

        var inschrijving = await MaakInschrijving(
            context,
            status: "Betaald"
        );

        var dto = new StripeCheckoutDto
        {
            InschrijvingId = inschrijving.InschrijvingId
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.MaakStripeCheckout(dto)
        );
    }

    [Fact]
    public async Task MaakStripeCheckout_BetaaldeTransactie_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = MaakService(context);

        var inschrijving = await MaakInschrijving(context);

        var transactie = new Transactie
        {
            Type = "Inkomst",
            Datum = DateOnly.FromDateTime(DateTime.Today),
            Bedrag = 8.50m,
            Omschrijving = "Testbetaling",
            Categorie = "Inschrijvingen",
            Rekening = "Stripe",
            Betaalstatus = "Betaald",
            Factuur = "",
            InschrijvingId = inschrijving.InschrijvingId
        };

        context.Transacties.Add(transactie);
        await context.SaveChangesAsync();

        var dto = new StripeCheckoutDto
        {
            InschrijvingId = inschrijving.InschrijvingId
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.MaakStripeCheckout(dto)
        );
    }

    [Fact]
    public async Task AnnuleerStripeCheckout_OngeldigInschrijvingId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = MaakService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AnnuleerStripeCheckout(0, "cs_test")
        );
    }

    [Fact]
    public async Task AnnuleerStripeCheckout_LegeSessionId_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = MaakService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AnnuleerStripeCheckout(1, "")
        );
    }

    [Fact]
    public async Task AnnuleerStripeCheckout_NietBestaandeTransactie_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = MaakService(context);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.AnnuleerStripeCheckout(999, "cs_test")
        );
    }

    [Fact]
    public async Task AnnuleerStripeCheckout_BetaaldeTransactie_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();
        var service = MaakService(context);

        var inschrijving = await MaakInschrijving(context);

        var transactie = new Transactie
        {
            Type = "Inkomst",
            Datum = DateOnly.FromDateTime(DateTime.Today),
            Bedrag = 8.50m,
            Omschrijving = "Testbetaling",
            Categorie = "Inschrijvingen",
            Rekening = "Stripe",
            Betaalstatus = "Betaald",
            Factuur = "",
            InschrijvingId = inschrijving.InschrijvingId,
            StripeCheckoutSessionId = "cs_test"
        };

        context.Transacties.Add(transactie);
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AnnuleerStripeCheckout(
                inschrijving.InschrijvingId,
                "cs_test"
            )
        );
    }

    [Fact]
    public async Task VerwerkStripeWebhook_OntbrekendWebhookSecret_GeeftFout()
    {
        using var context = TestDbContextFactory.Create();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>()
            )
            .Build();

        var service = MaakService(context, configuration);

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.VerwerkStripeWebhook(
                "{}",
                "test-signature"
            )
        );

        Assert.Equal("Stripe Webhook Secret ontbreekt.", fout.Message);
    }
}
