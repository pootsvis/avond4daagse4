
namespace Avond4DaagseBackend.DTOs;

public class CommunicatieResponse
{
    public int AantalInschrijvingen { get; set; }

    public int AantalOntvangers { get; set; }

    public int Verzonden { get; set; }

    public int Mislukt { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime VerstuurdOp { get; set; }
}
