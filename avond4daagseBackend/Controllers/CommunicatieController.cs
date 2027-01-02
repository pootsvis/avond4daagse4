using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Avond4DaagseBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Voorzitter")]
public class CommunicatieController(
    ICommunicatieService communicatieService
) : ControllerBase
{
    [HttpPost("versturen")]
    [Consumes("application/json")]
    [ProducesResponseType(
        typeof(CommunicatieResponse),
        StatusCodes.Status200OK
    )]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<CommunicatieResponse>>
        VerstuurBericht(CommunicatieRequest request)
    {
        try
        {
            CommunicatieResponse resultaat =
                await communicatieService
                    .VerstuurBerichtAsync(request);

            return Ok(resultaat);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpGet("geschiedenis")]
    public async Task<ActionResult<List<CommunicatieGeschiedenisResponse>>>
        GetGeschiedenis()
    {
        var geschiedenis =
            await communicatieService.GetGeschiedenisAsync();

        return Ok(geschiedenis);
    }
}