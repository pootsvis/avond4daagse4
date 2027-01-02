
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;

namespace Avond4DaagseBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InschrijvingController(
    IInschrijvingService inschrijvingService,
    EmailService emailService,
    IConfiguration configuration,
    ILogger<InschrijvingController> logger
) : ControllerBase
{
    [Authorize(Roles = "Voorzitter")]
    [HttpGet]
    [ProducesResponseType(typeof(List<InschrijvingResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<InschrijvingResponse>>> GetInschrijvingen()
    {
        List<Inschrijving> inschrijvingen =
            await inschrijvingService.GetAllInschrijvingen();

        return Ok(inschrijvingen.Select(i => i.ToResponse()).ToList());
    }

    [Authorize(Roles = "Voorzitter")]
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(InschrijvingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InschrijvingResponse>> GetInschrijving(int id)
    {
        try
        {
            Inschrijving inschrijving =
                await inschrijvingService.GetInschrijvingById(id);

            return Ok(inschrijving.ToResponse());
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [AllowAnonymous]
    [HttpPost]
    [ProducesResponseType(typeof(InschrijvingResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<InschrijvingResponse>> CreateInschrijving(
        CreateInschrijvingDto dto)
    {
        string email = dto.Contactpersoon?.Email?.Trim() ?? "";

        if (!MailAddress.TryCreate(email, out var adres) ||
            adres.Address != email)
        {
            return BadRequest("Vul een geldig e-mailadres in.");
        }

        try
        {
            Inschrijving aangemaakt =
                await inschrijvingService.CreateInschrijving(dto);

            Inschrijving inschrijving =
                await inschrijvingService.GetInschrijvingById(
                    aangemaakt.InschrijvingId);

            string frontend =
                (configuration["Frontend:BaseUrl"] ??
                "http://localhost:5500").TrimEnd('/');

            foreach (var deelnemer in inschrijving.Deelnemers)
            {
                var begeleider = deelnemer.Begeleider;

                if (begeleider == null)
                    continue;

                try
                {
                    string link =
                        $"{frontend}/begeleider-bevestigen.html?token={begeleider.BevestigingToken}";

                    await emailService.VerstuurAsync(
                        begeleider.Email,
                        "Avond4daagse - bevestig je begeleiding",
                        $"Beste {begeleider.Naam},\n\n" +
                        $"Je bent opgegeven als begeleider van " +
                        $"{deelnemer.Persoon?.Voornaam} {deelnemer.Persoon?.Achternaam}.\n" +
                        $"Bevestig of weiger via deze link:\n{link}\n\n" +
                        "Team Avond4daagse");
                }
                catch (Exception ex)
                {
                    logger.LogWarning(
                        "Begeleidersmail voor inschrijving {Id} mislukt: {Type}",
                        inschrijving.InschrijvingId,
                        ex.GetType().Name);
                }
            }

            return CreatedAtAction(
                nameof(GetInschrijving),
                new { id = inschrijving.InschrijvingId },
                inschrijving.ToResponse());
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "Voorzitter")]
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(InschrijvingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InschrijvingResponse>> UpdateInschrijving(
        int id,
        UpdateInschrijvingDto dto)
    {
        try
        {
            await inschrijvingService.UpdateInschrijving(id, dto);

            Inschrijving inschrijving =
                await inschrijvingService.GetInschrijvingById(id);

            return Ok(inschrijving.ToResponse());
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [Authorize(Roles = "Voorzitter")]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteInschrijving(int id)
    {
        try
        {
            await inschrijvingService.DeleteInschrijving(id);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // BULKMAIL - ALLE BEGELEIDERS VAN BETAALDE INSCHRIJVINGEN

    [Authorize(Roles = "Voorzitter")]
    [HttpPost("email/begeleiders")]
    public async Task<IActionResult> MailBegeleiders(
        [FromBody] BulkEmailRequest request)
    {
        return await VerstuurBulkEmail(request, true);
    }

    // BULKMAIL - ALLE CONTACTPERSONEN VAN BETAALDE INSCHRIJVINGEN

    [Authorize(Roles = "Voorzitter")]
    [HttpPost("email/contactpersonen")]
    public async Task<IActionResult> MailContactpersonen(
        [FromBody] BulkEmailRequest request)
    {
        return await VerstuurBulkEmail(request, false);
    }

    private async Task<IActionResult> VerstuurBulkEmail(
        BulkEmailRequest request,
        bool begeleiders)
    {
        string onderwerp = request.Onderwerp?.Trim() ?? "";
        string bericht = request.Bericht?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(onderwerp) ||
            string.IsNullOrWhiteSpace(bericht))
        {
            return BadRequest(
                "Vul zowel een onderwerp als een bericht in.");
        }

        if (onderwerp.Length > 200 || bericht.Length > 10000)
        {
            return BadRequest(
                "Het onderwerp of bericht is te lang.");
        }

        // Alleen inschrijvingen met de status Betaald meenemen.
        List<Inschrijving> betaaldeInschrijvingen =
            (await inschrijvingService.GetAllInschrijvingen())
            .Where(i => i.Status == "Betaald")
            .ToList();

        IEnumerable<string?> adressen;

        if (begeleiders)
            {
                adressen = betaaldeInschrijvingen
                    .SelectMany(i => i.Deelnemers)
                    .Where(d =>
                        d.Begeleider != null &&
                        (
                            d.Begeleider.Status.Trim().Equals(
                                "In afwachting",
                                StringComparison.OrdinalIgnoreCase
                            ) ||
                            d.Begeleider.Status.Trim().Equals(
                                "Bevestigd",
                                StringComparison.OrdinalIgnoreCase
                            )
                        )
                    )
                    .Select(d => d.Begeleider!.Email);
            }
        else
        {
            adressen = betaaldeInschrijvingen
                .Select(i => i.Contactpersoon?.Email);
        }

        // Dubbele e-mailadressen verwijderen.
        List<string> uniekeAdressen = adressen
            .Where(e => !string.IsNullOrWhiteSpace(e))
            .Select(e => e!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (uniekeAdressen.Count == 0)
            {
                string melding = begeleiders
                    ? "Er zijn geen begeleiders om te mailen."
                    : "Er zijn geen contactpersonen om te mailen.";

                return BadRequest(melding);
            }

        int verzonden = 0;
        int mislukt = 0;

        foreach (string adres in uniekeAdressen)
        {
            if (!MailAddress.TryCreate(adres, out var geldigAdres) ||
                geldigAdres.Address != adres)
            {
                mislukt++;
                continue;
            }

            try
            {
                await emailService.VerstuurAsync(
                    adres,
                    onderwerp,
                    bericht);

                verzonden++;
            }
            catch (Exception ex)
            {
                mislukt++;

                logger.LogWarning(
                    "Bulkmail verzenden mislukt. Type: {Type}",
                    ex.GetType().Name);
            }
        }

        return Ok(new
        {
            ontvangers = uniekeAdressen.Count,
            verzonden,
            mislukt
        });
    }
}

// Gegevens die de beheerpagina meestuurt.
public sealed class BulkEmailRequest
{
    public string Onderwerp { get; set; } = "";
    public string Bericht { get; set; } = "";
}
