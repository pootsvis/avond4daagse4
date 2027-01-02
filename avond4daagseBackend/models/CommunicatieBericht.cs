using System.ComponentModel.DataAnnotations;

namespace Avond4DaagseBackend.Models;

public class CommunicatieBericht
{
    public int CommunicatieBerichtId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Onderwerp { get; set; } = string.Empty;

    public int AantalInschrijvingen { get; set; }

    public int AantalOntvangers { get; set; }

    public int Verzonden { get; set; }

    public int Mislukt { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "In behandeling";

    public DateTime VerstuurdOp { get; set; }
}