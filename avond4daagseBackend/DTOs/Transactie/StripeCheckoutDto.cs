using System.ComponentModel.DataAnnotations;

namespace Avond4DaagseBackend.DTOs;

public class StripeCheckoutDto
{
    [Range(1, int.MaxValue)]
    public int InschrijvingId { get; set; }
}