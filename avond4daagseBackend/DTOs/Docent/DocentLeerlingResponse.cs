namespace Avond4DaagseBackend.DTOs;

// Bewust beperkt: een docent heeft geen volledige geboortedatum of contactgegevens nodig
public class DocentLeerlingResponse
{
    public int DeelnemerId { get; set; }
    public string Voornaam { get; set; } = string.Empty;
    public string Achternaam { get; set; } = string.Empty;
    public string Groep { get; set; } = string.Empty;
    public int Geboortejaar { get; set; }
}
