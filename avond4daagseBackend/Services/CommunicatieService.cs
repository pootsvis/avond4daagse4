
using System.Net.Mail;
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Microsoft.EntityFrameworkCore;
using Avond4DaagseBackend.Models;

namespace Avond4DaagseBackend.Services;

public class CommunicatieService(
    ApplicationDbContext context,
    EmailService emailService,
    ILogger<CommunicatieService> logger
) : ICommunicatieService
{
    public async Task<CommunicatieResponse> VerstuurBerichtAsync(
        CommunicatieRequest request
    )
    {
        // ======================================
        // 1. VALIDATIE
        // ======================================

        if (
            request.InschrijvingIds == null ||
            request.InschrijvingIds.Count == 0
        )
        {
            throw new ArgumentException(
                "Selecteer minimaal één ontvanger."
            );
        }

        if (request.InschrijvingIds.Count > 100)
        {
            throw new ArgumentException(
                "Selecteer maximaal 100 inschrijvingen."
            );
        }

        string onderwerp = request.Onderwerp?.Trim() ?? "";
        string bericht = request.Bericht?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(onderwerp))
        {
            throw new ArgumentException(
                "Vul een onderwerp in."
            );
        }

        if (
            onderwerp.Length > 150 ||
            onderwerp.Contains('\r') ||
            onderwerp.Contains('\n')
        )
        {
            throw new ArgumentException(
                "Het onderwerp is ongeldig."
            );
        }

        if (
            string.IsNullOrWhiteSpace(bericht) ||
            bericht.Length > 10000
        )
        {
            throw new ArgumentException(
                "Vul een geldig bericht in van maximaal 10000 tekens."
            );
        }

        List<int> ids = request.InschrijvingIds
            .Distinct()
            .ToList();

        if (ids.Any(id => id <= 0))
        {
            throw new ArgumentException(
                "Ongeldige inschrijvings-ID."
            );
        }


        // ======================================
        // 2. INSCHRIJVINGEN OPHALEN
        // ======================================

        var inschrijvingen = await context.Inschrijvingen
            .AsNoTracking()
            .Include(i => i.Contactpersoon)
            .Where(i => ids.Contains(i.InschrijvingId))
            .ToListAsync();

        if (inschrijvingen.Count != ids.Count)
        {
            throw new ArgumentException(
                "Een of meerdere inschrijvingen bestaan niet meer."
            );
        }


        // ======================================
        // 3. GEANNULEERDE INSCHRIJVINGEN
        // ======================================

        if (inschrijvingen.Any(i =>
            string.Equals(
                i.Status,
                "Geannuleerd",
                StringComparison.OrdinalIgnoreCase
            )
        ))
        {
            throw new ArgumentException(
                "Geannuleerde inschrijvingen mogen " +
                "geen deelnemersbericht ontvangen."
            );
        }


        // ======================================
        // 4. E-MAILADRESSEN CONTROLEREN
        // ======================================

        var ontvangers = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase
        );

        foreach (var inschrijving in inschrijvingen)
        {
            string email =
                inschrijving.Contactpersoon?.Email?.Trim()
                ?? "";

            if (
                !MailAddress.TryCreate(email, out var adres) ||
                !string.Equals(
                    adres.Address,
                    email,
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                throw new ArgumentException(
                    "Een geselecteerde inschrijving heeft " +
                    "geen geldig e-mailadres."
                );
            }

            ontvangers.Add(email);
        }


        // ======================================
        // 5. E-MAILS VERSTUREN
        // ======================================

        var historie = new CommunicatieBericht
{
    Onderwerp = onderwerp,
    AantalInschrijvingen = inschrijvingen.Count,
    AantalOntvangers = ontvangers.Count,
    Verzonden = 0,
    Mislukt = 0,
    Status = "In behandeling",
    VerstuurdOp = DateTime.UtcNow
};

context.CommunicatieBerichten.Add(historie);

await context.SaveChangesAsync();

int verzonden = 0;
int mislukt = 0;

        foreach (string ontvanger in ontvangers)
        {
            try
            {
                await emailService.VerstuurAsync(
                    ontvanger,
                    onderwerp,
                    bericht
                );

                verzonden++;
            }
            catch (Exception ex)
            {
                mislukt++;

                logger.LogWarning(
                    "Deelnemersmail mislukt. Fouttype: {Fouttype}",
                    ex.GetType().Name
                );
            }
        }


        // ======================================
        // 6. VERZENDSTATUS BEPALEN
        // ======================================

        string status;

        if (mislukt == 0)
        {
            status = "Verzonden";
        }
        else if (verzonden == 0)
        {
            status = "Mislukt";
        }
        else
        {
            status = "Deels verzonden";
        }


        // ======================================
        // 7. RESULTAAT TERUGSTUREN
        // ======================================

        historie.Verzonden = verzonden;
historie.Mislukt = mislukt;
historie.Status = status;

await context.SaveChangesAsync();

return new CommunicatieResponse
{
    AantalInschrijvingen = historie.AantalInschrijvingen,
    AantalOntvangers = historie.AantalOntvangers,
    Verzonden = historie.Verzonden,
    Mislukt = historie.Mislukt,
    Status = historie.Status,
    VerstuurdOp = historie.VerstuurdOp
};
    }

    public async Task<List<CommunicatieGeschiedenisResponse>>
        GetGeschiedenisAsync()
    {
        return await context.CommunicatieBerichten
            .AsNoTracking()
            .OrderByDescending(b => b.VerstuurdOp)
            .ThenByDescending(b => b.CommunicatieBerichtId)
            .Take(100)
            .Select(b => new CommunicatieGeschiedenisResponse
            {
                CommunicatieBerichtId = b.CommunicatieBerichtId,
                Onderwerp = b.Onderwerp,
                AantalOntvangers = b.AantalOntvangers,
                Verzonden = b.Verzonden,
                Mislukt = b.Mislukt,
                Status = b.Status,
                VerstuurdOp = b.VerstuurdOp
            })
            .ToListAsync();
    }
}
