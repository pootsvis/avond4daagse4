using System.ComponentModel.DataAnnotations;

namespace Avond4DaagseBackend.DTOs;

public class CreateDocentDto
{
    [Required, StringLength(100)]
    public string Naam { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Wachtwoord { get; set; } = string.Empty;

    // De school waar de docent werkt: bepaalt welke gegevens hij mag zien
    [Required, StringLength(100)]
    public string School { get; set; } = string.Empty;
}
