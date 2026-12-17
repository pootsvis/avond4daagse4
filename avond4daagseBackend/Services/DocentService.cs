using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Avond4DaagseBackend.Services;

public class DocentService(
    ApplicationDbContext context,
    IPasswordHasher<Gebruiker> passwordHasher
) : IDocentService
{
    private const string DocentRol = "Docent";

    public async Task<Gebruiker> CreateDocent(CreateDocentDto docentDto)
    {
        string email = docentDto.Email.Trim().ToLowerInvariant();
        if (await context.Gebruikers.AnyAsync(g => g.Email == email))
        {
            throw new InvalidOperationException("Email already in use");
        }

        Rol? rol = await context.Rollen.FirstOrDefaultAsync(r => r.Naam == DocentRol);
        if (rol == null)
        {
            throw new InvalidOperationException("Rol Docent not found");
        }

        Gebruiker gebruiker = new()
        {
            Naam = docentDto.Naam,
            Email = email,
            School = docentDto.School.Trim()
        };
        gebruiker.Wachtwoord = passwordHasher.HashPassword(gebruiker, docentDto.Wachtwoord);
        gebruiker.GebruikerRollen.Add(new GebruikerRol { RolId = rol.RolId });

        context.Gebruikers.Add(gebruiker);
        await context.SaveChangesAsync();
        return gebruiker;
    }

    public async Task<List<DocentLeerlingResponse>> GetLeerlingen(int gebruikerId)
    {
        string school = await GetSchoolVanDocent(gebruikerId);

        return await context.Deelnemers
            .AsNoTracking()
            .Where(d => d.Deelname.School.Trim().ToLower() == school)
            .OrderBy(d => d.Persoon.Achternaam)
            .ThenBy(d => d.Persoon.Voornaam)
            .Select(d => new DocentLeerlingResponse
            {
                DeelnemerId = d.DeelnemerId,
                Voornaam = d.Persoon.Voornaam,
                Achternaam = d.Persoon.Achternaam,
                Groep = d.Deelname.Groep,
                Geboortejaar = d.Deelname.Geboortejaar
            })
            .ToListAsync();
    }

    public async Task<List<DocentInschrijvingResponse>> GetInschrijvingen(int gebruikerId)
    {
        string school = await GetSchoolVanDocent(gebruikerId);

        // Inschrijvingen met minstens één leerling van deze school.
        // In het resultaat staan alleen de leerlingen van deze school, niet die van andere scholen.
        return await context.Inschrijvingen
            .AsNoTracking()
            .Where(i => i.Deelnemers.Any(d => d.Deelname.School.Trim().ToLower() == school))
            .OrderByDescending(i => i.Inschrijfdatum)
            .Select(i => new DocentInschrijvingResponse
            {
                InschrijvingId = i.InschrijvingId,
                Inschrijfdatum = i.Inschrijfdatum,
                Status = i.Status,
                EvenementId = i.EvenementId,
                AfstandKm = i.AfstandKm,
                Leerlingen = i.Deelnemers
                    .Where(d => d.Deelname.School.Trim().ToLower() == school)
                    .Select(d => new DocentLeerlingResponse
                    {
                        DeelnemerId = d.DeelnemerId,
                        Voornaam = d.Persoon.Voornaam,
                        Achternaam = d.Persoon.Achternaam,
                        Groep = d.Deelname.Groep,
                        Geboortejaar = d.Deelname.Geboortejaar
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    // Zoekt de school van de ingelogde docent op, in kleine letters en zonder spaties aan de randen
    private async Task<string> GetSchoolVanDocent(int gebruikerId)
    {
        Gebruiker? gebruiker = await context.Gebruikers
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.GebruikerId == gebruikerId);
        if (gebruiker == null)
        {
            throw new InvalidOperationException("Gebruiker not found");
        }
        if (string.IsNullOrWhiteSpace(gebruiker.School))
        {
            throw new InvalidOperationException("Voor deze docent is geen school ingesteld");
        }
        return gebruiker.School.Trim().ToLowerInvariant();
    }
}
