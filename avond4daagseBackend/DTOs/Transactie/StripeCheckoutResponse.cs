namespace Avond4DaagseBackend.DTOs;

public class StripeCheckoutResponse
{
    public string CheckoutUrl { get; set; } = string.Empty;

    public string SessionId { get; set; } = string.Empty;

    public decimal Bedrag { get; set; }
}