namespace Avond4DaagseBackend.DTOs;

public class CommunicatieGeschiedenisResponse
{
    public int CommunicatieBerichtId { get; set; }

    public string Onderwerp { get; set; } = string.Empty;

    public int AantalOntvangers { get; set; }

    public int Verzonden { get; set; }

    public int Mislukt { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime VerstuurdOp { get; set; }
}