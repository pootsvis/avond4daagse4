using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;

namespace Avond4DaagseBackend.Services;

public class BetalingService(
    ApplicationDbContext context,
    EmailService emailService,
    ILogger<BetalingService> logger,
    IConfiguration configuration
) : IBetalingService
{
    private const decimal BedragPerDeelnemer = 8.50m;

    public async Task<StripeCheckoutResponse> MaakStripeCheckout(
        StripeCheckoutDto dto)
    {
        var inschrijving = await context.Inschrijvingen
            .Include(i => i.Transacties)
                .ThenInclude(t => t.Betaling)
            .FirstOrDefaultAsync(i =>
                i.InschrijvingId == dto.InschrijvingId);

        if (inschrijving == null)
        {
            throw new KeyNotFoundException(
                "Inschrijving niet gevonden.");
        }

        if (inschrijving.AantalDeelnemers < 1)
        {
            throw new InvalidOperationException(
                "De inschrijving bevat geen deelnemers.");
        }

        if (inschrijving.Status == "Betaald")
        {
            throw new InvalidOperationException(
                "Deze inschrijving is al betaald.");
        }

        bool alBetaald = inschrijving.Transacties.Any(t =>
            t.Betaalstatus == "Betaald" ||
            t.Betaling?.Status == "Geslaagd");

        if (alBetaald)
        {
            throw new InvalidOperationException(
                "Deze inschrijving is al betaald.");
        }

        decimal bedrag =
            inschrijving.AantalDeelnemers * BedragPerDeelnemer;

        Transactie? transactie = inschrijving.Transacties
            .FirstOrDefault(t =>
                t.Rekening == "Stripe" &&
                t.Betaalstatus == "Openstaand");

        if (transactie == null)
        {
            transactie = new Transactie
            {
                Type = "Inkomst",
                Datum = DateOnly.FromDateTime(DateTime.Today),
                Bedrag = bedrag,
                Omschrijving =
                    $"Betaling Avond4daagse inschrijving #{inschrijving.InschrijvingId}",
                Categorie = "Inschrijvingen",
                Rekening = "Stripe",
                Betaalstatus = "Openstaand",
                Factuur = string.Empty,
                InschrijvingId = inschrijving.InschrijvingId
            };

            context.Transacties.Add(transactie);
        }
        else
        {
            transactie.Bedrag = bedrag;
            transactie.Datum = DateOnly.FromDateTime(DateTime.Today);
        }

        await context.SaveChangesAsync();

        var options = new SessionCreateOptions
        {
            Mode = "payment",

            SuccessUrl =
                "http://localhost:5500/betaling-succes.html?session_id={CHECKOUT_SESSION_ID}",

            CancelUrl =
                "http://localhost:5500/betaling-geannuleerd.html",

            LineItems = new List<SessionLineItemOptions>
            {
                new()
                {
                    Quantity = inschrijving.AantalDeelnemers,
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "eur",
                        UnitAmount = 850,
                        ProductData =
                            new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = "Avond4daagse 2027 deelname"
                            }
                    }
                }
            },

            Metadata = new Dictionary<string, string>
            {
                ["InschrijvingId"] =
                    inschrijving.InschrijvingId.ToString(),

                ["TransactieId"] =
                    transactie.TransactieId.ToString()
            }
        };

        var stripeService = new SessionService();
        var session = await stripeService.CreateAsync(options);

        transactie.StripeCheckoutSessionId = session.Id;

        await context.SaveChangesAsync();

        return new StripeCheckoutResponse
        {
            CheckoutUrl = session.Url,
            SessionId = session.Id,
            Bedrag = bedrag
        };
    }

    public async Task AnnuleerStripeCheckout(
        int inschrijvingId,
        string sessionId)
    {
        if (inschrijvingId <= 0 ||
            string.IsNullOrWhiteSpace(sessionId))
        {
            throw new InvalidOperationException(
                "De inschrijving of Stripe-sessie ontbreekt.");
        }

        // Zoek de transactie die precies bij deze Stripe-sessie hoort.
        var transactie = await context.Transacties
            .Include(t => t.Betaling)
            .FirstOrDefaultAsync(t =>
                t.InschrijvingId == inschrijvingId &&
                t.StripeCheckoutSessionId == sessionId);

        if (transactie == null)
        {
            throw new KeyNotFoundException(
                "De bijbehorende betaling is niet gevonden.");
        }

        // Een betaalde transactie mag nooit worden verwijderd.
        if (transactie.Betaalstatus == "Betaald" ||
            transactie.Betaling != null)
        {
            throw new InvalidOperationException(
                "Deze inschrijving is al betaald en kan niet worden geannuleerd.");
        }

        var inschrijving = await context.Inschrijvingen
            .Include(i => i.Contactpersoon)
            .FirstOrDefaultAsync(i =>
                i.InschrijvingId == inschrijvingId);

        if (inschrijving == null)
        {
            throw new KeyNotFoundException(
                "De bijbehorende inschrijving is niet gevonden.");
        }

        if (inschrijving.Status == "Betaald")
        {
            throw new InvalidOperationException(
                "Deze inschrijving is al betaald en kan niet worden verwijderd.");
        }

        // Controleer de echte status bij Stripe.
        var stripeService = new SessionService();
        var stripeSession = await stripeService.GetAsync(sessionId);

        if (stripeSession.PaymentStatus == "paid" ||
            stripeSession.Status == "complete")
        {
            throw new InvalidOperationException(
                "Stripe geeft aan dat deze betaling al is afgerond. De inschrijving blijft behouden.");
        }

        // Zorg dat een oude Checkout-link niet alsnog gebruikt kan worden.
        if (stripeSession.Status == "open")
        {
            await stripeService.ExpireAsync(sessionId);
        }

        // Deelnemers met hun gekoppelde persoon en deelname ophalen.
        var deelnemers = await context.Deelnemers
            .Include(d => d.Persoon)
            .Include(d => d.Deelname)
            .Where(d => d.InschrijvingId == inschrijvingId)
            .ToListAsync();

        foreach (var deelnemer in deelnemers)
        {
            int persoonId = deelnemer.DeelnemerId;
            int deelnameId = deelnemer.DeelnameId;

            context.Deelnemers.Remove(deelnemer);

            // Een persoon mag niet worden verwijderd als die ook
            // vrijwilliger is of contactvragen heeft.
            bool isVrijwilliger = await context.Vrijwilligers
                .AnyAsync(v => v.VrijwilligersId == persoonId);

            bool heeftContactvragen = await context.Contactvragen
                .AnyAsync(c => c.PersoonId == persoonId);

            if (!isVrijwilliger && !heeftContactvragen)
            {
                var persoon = await context.Personen
                    .FirstOrDefaultAsync(p =>
                        p.PersoonId == persoonId);

                if (persoon != null)
                {
                    context.Personen.Remove(persoon);
                }
            }

            // Een deelname kan door meerdere deelnemers worden gebruikt.
            // Verwijder deze daarom alleen als niemand anders ernaar verwijst.
            bool deelnameWordtNogGebruikt =
                await context.Deelnemers.AnyAsync(d =>
                    d.DeelnameId == deelnameId &&
                    d.DeelnemerId != persoonId);

            if (!deelnameWordtNogGebruikt)
            {
                var deelname = await context.Deelnames
                    .FirstOrDefaultAsync(d =>
                        d.DeelnameId == deelnameId);

                if (deelname != null)
                {
                    context.Deelnames.Remove(deelname);
                }
            }
        }

        // Verwijder alleen de contactpersoon als die niet
        // aan een andere inschrijving gekoppeld is.
        bool contactpersoonWordtNogGebruikt =
            await context.Inschrijvingen.AnyAsync(i =>
                i.ContactpersoonId == inschrijving.ContactpersoonId &&
                i.InschrijvingId != inschrijvingId);

        if (!contactpersoonWordtNogGebruikt)
        {
            context.Contactpersonen.Remove(
                inschrijving.Contactpersoon
            );
        }

        context.Transacties.Remove(transactie);
        context.Inschrijvingen.Remove(inschrijving);

        await context.SaveChangesAsync();

        logger.LogInformation(
            "Geannuleerde inschrijving {Id} en bijbehorende voorlopige gegevens verwijderd.",
            inschrijvingId
        );
    }

    public async Task VerwerkStripeWebhook(
        string payload,
        string stripeSignature)
    {
        string? webhookSecret =
            configuration["Stripe:WebhookSecret"];

        if (string.IsNullOrWhiteSpace(webhookSecret))
        {
            throw new InvalidOperationException(
                "Stripe Webhook Secret ontbreekt.");
        }

        Event stripeEvent = EventUtility.ConstructEvent(
            payload,
            stripeSignature,
            webhookSecret);

        if (stripeEvent.Type != "checkout.session.completed")
        {
            return;
        }

        var session = stripeEvent.Data.Object as Session;

        if (session == null || session.PaymentStatus != "paid")
        {
            return;
        }

        if (session.Metadata == null ||
            !session.Metadata.TryGetValue(
                "TransactieId", out string? transactieIdTekst) ||
            !int.TryParse(transactieIdTekst, out int transactieId))
        {
            throw new InvalidOperationException(
                "TransactieId ontbreekt in de Stripe-sessie.");
        }

        if (!session.Metadata.TryGetValue(
                "InschrijvingId", out string? inschrijvingIdTekst) ||
            !int.TryParse(inschrijvingIdTekst, out int inschrijvingId))
        {
            throw new InvalidOperationException(
                "InschrijvingId ontbreekt in de Stripe-sessie.");
        }

        var transactie = await context.Transacties
            .Include(t => t.Betaling)
            .Include(t => t.Inschrijving)
                .ThenInclude(i => i!.Contactpersoon)
            .FirstOrDefaultAsync(t =>
                t.TransactieId == transactieId &&
                t.InschrijvingId == inschrijvingId);

        if (transactie == null || transactie.Inschrijving == null)
        {
            throw new InvalidOperationException(
                "De bijbehorende transactie of inschrijving is niet gevonden.");
        }

        if (transactie.StripeCheckoutSessionId != session.Id)
        {
            throw new InvalidOperationException(
                "De Stripe-sessie hoort niet bij deze transactie.");
        }

        if (transactie.Betaalstatus == "Betaald" &&
            transactie.Betaling != null)
        {
            logger.LogInformation(
                "Stripe-betaling voor transactie {Id} was al verwerkt.",
                transactie.TransactieId);

            return;
        }

        transactie.Betaalstatus = "Betaald";

        if (transactie.Betaling == null)
        {
            transactie.Betaling = new Betaling
            {
                Bedrag = transactie.Bedrag,
                Betaaldatum = DateOnly.FromDateTime(DateTime.Today),
                Status = "Geslaagd"
            };
        }

        var inschrijving = transactie.Inschrijving;
        inschrijving.Status = "Betaald";

        await context.SaveChangesAsync();

        try
        {
            string bericht = $"""
                Beste deelnemer,

                Bedankt voor je betaling voor de Avond4daagse 2027!

                BETAALGEGEVENS

                Inschrijfnummer: {inschrijving.InschrijvingId}
                Aantal deelnemers: {inschrijving.AantalDeelnemers}
                Afstand: {inschrijving.AfstandKm} km
                Bedrag per deelnemer: € {BedragPerDeelnemer:F2}
                Totaalbedrag: € {transactie.Bedrag:F2}
                Betaaldatum: {DateOnly.FromDateTime(DateTime.Today)}
                Betaalstatus: Geslaagd

                Met vriendelijke groet,

                Team Avond4daagse 2027
                """;

            await emailService.VerstuurAsync(
                inschrijving.Contactpersoon.Email,
                $"Avond4daagse 2027 - Betaalbevestiging #{inschrijving.InschrijvingId}",
                bericht
            );

            logger.LogInformation(
                "Betaalbevestiging verzonden voor inschrijving {Id}.",
                inschrijving.InschrijvingId
            );
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                "Betaalbevestiging voor inschrijving {Id} kon niet worden verzonden: {Type}",
                inschrijving.InschrijvingId,
                ex.GetType().Name
            );
        }
    }
}