
using Avond4DaagseBackend.DTOs;

namespace Avond4DaagseBackend.Interfaces;

public interface IBetalingService
{
    Task<StripeCheckoutResponse> MaakStripeCheckout(
        StripeCheckoutDto dto
    );

    Task VerwerkStripeWebhook(
        string payload,
        string stripeSignature
    );
}
