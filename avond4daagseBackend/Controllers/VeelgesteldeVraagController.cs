
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace avond4daagseBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VeelgesteldeVraagController(
    ApplicationDbContext context
) : ControllerBase
{
    // Alle veelgestelde vragen ophalen.
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<List<VeelgesteldeVraag>>> GetVeelgesteldeVragen()
    {
        var vragen = await context.VeelgesteldeVragen
            .AsNoTracking()
            .OrderBy(v => v.Volgorde)
            .ThenBy(v => v.VeelgesteldeVraagId)
            .ToListAsync();

        return Ok(vragen);
    }

    // De vijf oorspronkelijke websitevragen eenmalig toevoegen.
    [Authorize(Roles = "Voorzitter")]
    [HttpPost("initialiseren")]
    public async Task<ActionResult<List<VeelgesteldeVraag>>> InitialiseerVeelgesteldeVragen()
    {
        // Voorkom dubbele vragen als deze actie opnieuw wordt uitgevoerd.
        if (await context.VeelgesteldeVragen.AnyAsync())
        {
            var bestaandeVragen = await context.VeelgesteldeVragen
                .AsNoTracking()
                .OrderBy(v => v.Volgorde)
                .ToListAsync();

            return Ok(bestaandeVragen);
        }

        var vragen = new List<VeelgesteldeVraag>
        {
            new()
            {
                Vraag = "Wanneer is de Avond4daagse?",
                Antwoord = "In de huidige voorbeeldplanning staat 3 t/m 6 juni 2027. De organisatie moet dit nog definitief bevestigen.",
                Volgorde = 1
            },
            new()
            {
                Vraag = "Waar zijn de start en finish?",
                Antwoord = "De officiële start- en finishlocatie wordt nog toegevoegd aan de website.",
                Volgorde = 2
            },
            new()
            {
                Vraag = "Welke afstanden kan ik lopen?",
                Antwoord = "In het huidige ontwerp zijn afstanden van 5 en 10 kilometer voorzien.",
                Volgorde = 3
            },
            new()
            {
                Vraag = "Wat moet ik meenemen?",
                Antwoord = "Goede wandelschoenen, comfortabele kleding en voldoende drinkwater.",
                Volgorde = 4
            },
            new()
            {
                Vraag = "Hoe werkt de medaille-uitreiking?",
                Antwoord = "De organisatie communiceert de definitieve deelname- en medaillevoorwaarden voor het evenement.",
                Volgorde = 5
            }
        };

        context.VeelgesteldeVragen.AddRange(vragen);

        await context.SaveChangesAsync();

        return Ok(vragen);
    }

    // Een nieuwe veelgestelde vraag toevoegen.
    [Authorize(Roles = "Voorzitter")]
    [HttpPost]
    public async Task<ActionResult<VeelgesteldeVraag>> VoegVraagToe(
        VeelgesteldeVraag dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Vraag) ||
            string.IsNullOrWhiteSpace(dto.Antwoord))
        {
            return BadRequest("Vul zowel de vraag als het antwoord in.");
        }

        var vraag = new VeelgesteldeVraag
        {
            Vraag = dto.Vraag.Trim(),
            Antwoord = dto.Antwoord.Trim(),
            Volgorde = dto.Volgorde
        };

        context.VeelgesteldeVragen.Add(vraag);
        await context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetVeelgesteldeVragen),
            new { },
            vraag
        );
    }

    // Een bestaande veelgestelde vraag aanpassen.
    [Authorize(Roles = "Voorzitter")]
    [HttpPut("{id}")]
    public async Task<ActionResult<VeelgesteldeVraag>> WijzigVraag(
        int id,
        VeelgesteldeVraag dto)
    {
        var vraag = await context.VeelgesteldeVragen
            .FirstOrDefaultAsync(v => v.VeelgesteldeVraagId == id);

        if (vraag == null)
        {
            return NotFound("Veelgestelde vraag niet gevonden.");
        }

        if (string.IsNullOrWhiteSpace(dto.Vraag) ||
            string.IsNullOrWhiteSpace(dto.Antwoord))
        {
            return BadRequest("Vul zowel de vraag als het antwoord in.");
        }

        vraag.Vraag = dto.Vraag.Trim();
        vraag.Antwoord = dto.Antwoord.Trim();
        vraag.Volgorde = dto.Volgorde;

        await context.SaveChangesAsync();

        return Ok(vraag);
    }

    // Een veelgestelde vraag verwijderen.
    [Authorize(Roles = "Voorzitter")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> VerwijderVraag(int id)
    {
        var vraag = await context.VeelgesteldeVragen
            .FirstOrDefaultAsync(v => v.VeelgesteldeVraagId == id);

        if (vraag == null)
        {
            return NotFound("Veelgestelde vraag niet gevonden.");
        }

        context.VeelgesteldeVragen.Remove(vraag);
        await context.SaveChangesAsync();

        return NoContent();
    }
}
