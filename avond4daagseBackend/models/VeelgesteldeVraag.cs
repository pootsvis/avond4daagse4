
namespace Avond4DaagseBackend.Models;

public class VeelgesteldeVraag
{
    public int VeelgesteldeVraagId { get; set; }

    public string Vraag { get; set; } = string.Empty;
    public string Antwoord { get; set; } = string.Empty;

    public int Volgorde { get; set; }
}
