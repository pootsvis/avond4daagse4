using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Avond4DaagseBackend.Data;

namespace Avond4DaagseBackend.Controllers;

public class BegeleiderKeuzeDto
{
    public string Token { get; set; } = string.Empty;
    public bool Bevestigd { get; set; }
}

[ApiController]
[Route("api/begeleider")]
public class BegeleiderController(ApplicationDbContext context) : ControllerBase
{
    // Een link openen verandert niets; pas na de keuze wordt de status opgeslagen.
    [AllowAnonymous]
    [HttpPost("bevestigen")]
    public async Task<IActionResult> Bevestigen(BegeleiderKeuzeDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Token)) return BadRequest("Ongeldige link.");
        string status = dto.Bevestigd ? "Bevestigd" : "Geweigerd";
        string nieuwToken = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        int gewijzigd = await context.Begeleiders
            .Where(b => b.BevestigingToken == dto.Token && b.Status == "In afwachting")
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(b => b.Status, status)
                .SetProperty(b => b.BevestigingToken, nieuwToken));
        if (gewijzigd == 0) return NotFound("Link ongeldig of al gebruikt.");
        return Ok(new { status });
    }
}
