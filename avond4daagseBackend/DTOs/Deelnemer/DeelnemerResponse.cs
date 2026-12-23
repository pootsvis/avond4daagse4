namespace Avond4DaagseBackend.DTOs;

public class DeelnemerResponse
{
    public int DeelnemerId { get; set; }
    public string Voornaam { get; set; } = string.Empty;
    public string Achternaam { get; set; } = string.Empty;
    public BegeleiderResponse? Begeleider { get; set; }
    public DeelnameDto Deelname { get; set; } = null!;
}

public class BegeleiderResponse
{
    public string Naam { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
