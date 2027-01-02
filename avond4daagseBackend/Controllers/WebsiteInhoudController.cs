
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace avond4daagseBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WebsiteInhoudController(
    ApplicationDbContext context
) : ControllerBase
{
    // Algemene website-inhoud ophalen.
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<WebsiteInhoud>> GetWebsiteInhoud()
    {
        var inhoud = await context.WebsiteInhouden.FirstOrDefaultAsync();

        // Als er nog geen inhoud bestaat, worden de standaardteksten opgeslagen.
        if (inhoud == null)
        {
            inhoud = WebsiteInhoudDefaults.MaakStandaardInhoud();

            context.WebsiteInhouden.Add(inhoud);
            await context.SaveChangesAsync();
        }

        return Ok(inhoud);
    }

    // Algemene website-inhoud opslaan.
    [Authorize(Roles = "Voorzitter")]
    [HttpPut]
    public async Task<ActionResult<WebsiteInhoud>> WijzigWebsiteInhoud(
        WebsiteInhoud dto)
    {
        var inhoud = await context.WebsiteInhouden.FirstOrDefaultAsync();

        if (inhoud == null)
        {
            inhoud = WebsiteInhoudDefaults.MaakStandaardInhoud();
            context.WebsiteInhouden.Add(inhoud);
            await context.SaveChangesAsync();
        }

        // Werk alle gewone eigenschappen bij, maar verander de primaire sleutel niet.
        var entry = context.Entry(inhoud);
        var primaryKey = entry.Metadata.FindPrimaryKey();

        var sleutelNamen = primaryKey == null
            ? new HashSet<string>()
            : primaryKey.Properties.Select(p => p.Name).ToHashSet();

        foreach (var property in typeof(WebsiteInhoud).GetProperties())
        {
            if (!property.CanRead || !property.CanWrite)
            {
                continue;
            }

            if (sleutelNamen.Contains(property.Name))
            {
                continue;
            }

            var databaseProperty = entry.Property(property.Name);
            databaseProperty.CurrentValue = property.GetValue(dto);
        }

        await context.SaveChangesAsync();

        return Ok(inhoud);
    }
}
