using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;

namespace Avond4DaagseBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BetalingController(
    IBetalingService betalingService
) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("stripe-checkout")]
    [ProducesResponseType(typeof(StripeCheckoutResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StripeCheckoutResponse>>
        MaakStripeCheckout(StripeCheckoutDto dto)
    {
        try
        {
            StripeCheckoutResponse resultaat =
                await betalingService.MaakStripeCheckout(dto);

            return Ok(resultaat);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // Annulering na terugkeer vanuit Stripe.
    // Het sessienummer wordt gecontroleerd voordat gegevens worden verwijderd.
    [AllowAnonymous]
    [HttpPost("annuleren")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AnnuleerStripeCheckout(
        [FromQuery] int inschrijvingId,
        [FromQuery] string sessionId)
    {
        try
        {
            await betalingService.AnnuleerStripeCheckout(
                inschrijvingId,
                sessionId
            );

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
        catch (StripeException)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                "De Stripe-sessie kon niet worden gecontroleerd. Probeer het opnieuw."
            );
        }
    }

    [AllowAnonymous]
    [HttpPost("webhook")]
    public async Task<IActionResult> VerwerkStripeWebhook()
    {
        using var reader = new StreamReader(Request.Body);
        string payload = await reader.ReadToEndAsync();

        string stripeSignature =
            Request.Headers["Stripe-Signature"].ToString();

        if (string.IsNullOrWhiteSpace(stripeSignature))
        {
            return BadRequest("Stripe-signature ontbreekt.");
        }

        try
        {
            await betalingService.VerwerkStripeWebhook(
                payload,
                stripeSignature
            );

            return Ok();
        }
        catch (StripeException)
        {
            return BadRequest("Ongeldige Stripe-webhook.");
        }
    }
}