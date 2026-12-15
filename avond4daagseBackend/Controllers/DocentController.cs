using System.Security.Claims;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Avond4DaagseBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocentController(
    IDocentService docentService
) : ControllerBase
{
    /// <summary>
    /// Leerlingen van de school van de ingelogde docent.
    /// </summary>
    [Authorize(Roles = "Docent")]
    [HttpGet("leerlingen")]
    [ProducesResponseType(typeof(List<DocentLeerlingResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<DocentLeerlingResponse>>> GetLeerlingen()
    {
        if (!TryGetGebruikerId(out int gebruikerId))
        {
            return Unauthorized();
        }

        try
        {
            return Ok(await docentService.GetLeerlingen(gebruikerId));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Overzicht van de inschrijvingen waarin leerlingen van de school van de ingelogde docent zitten.
    /// </summary>
    [Authorize(Roles = "Docent")]
    [HttpGet("inschrijvingen")]
    [ProducesResponseType(typeof(List<DocentInschrijvingResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<DocentInschrijvingResponse>>> GetInschrijvingen()
    {
        if (!TryGetGebruikerId(out int gebruikerId))
        {
            return Unauthorized();
        }

        try
        {
            return Ok(await docentService.GetInschrijvingen(gebruikerId));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Maakt een docent-account aan. Alleen voor beheerders.
    /// </summary>
    [Authorize(Roles = "Voorzitter")]
    [HttpPost]
    [ProducesResponseType(typeof(GebruikerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GebruikerResponse>> CreateDocent(CreateDocentDto docentDto)
    {
        try
        {
            Gebruiker docent = await docentService.CreateDocent(docentDto);
            return StatusCode(StatusCodes.Status201Created, docent.ToResponse());
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    private bool TryGetGebruikerId(out int gebruikerId)
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out gebruikerId);
    }
}
