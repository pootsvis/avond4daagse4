
using System.ComponentModel.DataAnnotations;

namespace Avond4DaagseBackend.DTOs;

public class CommunicatieRequest
{
    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    public List<int> InschrijvingIds { get; set; } = new();

    [Required]
    [StringLength(150)]
    public string Onderwerp { get; set; } = string.Empty;

    [Required]
    [StringLength(10000)]
    public string Bericht { get; set; } = string.Empty;
}
