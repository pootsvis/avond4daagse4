namespace Avond4DaagseBackend.DTOs;

// Een inschrijving, met alleen de leerlingen van de school van de docent.
// Geen contactpersoon: dat zijn gegevens van ouders of andere personen.
public class DocentInschrijvingResponse
{
    public int InschrijvingId { get; set; }
    public DateOnly Inschrijfdatum { get; set; }
    public string Status { get; set; } = string.Empty;
    public int EvenementId { get; set; }
    public double AfstandKm { get; set; }
    public List<DocentLeerlingResponse> Leerlingen { get; set; } = new();
}
