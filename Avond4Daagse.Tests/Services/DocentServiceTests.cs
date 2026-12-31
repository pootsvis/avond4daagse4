using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class DocentServiceTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private sealed class TestPasswordHasher : IPasswordHasher<Gebruiker>
    {
        public string HashPassword(Gebruiker user, string password)
        {
            return "HASHED_" + password;
        }

        public PasswordVerificationResult VerifyHashedPassword(
            Gebruiker user,
            string hashedPassword,
            string providedPassword)
        {
            return hashedPassword == "HASHED_" + providedPassword
                ? PasswordVerificationResult.Success
                : PasswordVerificationResult.Failed;
        }
    }

    private static DocentService CreateService(ApplicationDbContext context)
    {
        return new DocentService(context, new TestPasswordHasher());
    }

    private static CreateDocentDto CreateDto()
    {
        return new CreateDocentDto
        {
            Naam = "Docent Test",
            Email = "DOCENT@SCHOOL.NL",
            School = " School A ",
            Wachtwoord = "Test123!"
        };
    }

    [Fact]
    public async Task CreateDocent_MaaktDocentAanMetGenormaliseerdeEmailEnRol()
    {
        using var context = CreateContext();

        context.Rollen.Add(new Rol
        {
            RolId = 20,
            Naam = "Docent"
        });

        await context.SaveChangesAsync();

        var service = CreateService(context);

        var resultaat = await service.CreateDocent(CreateDto());

        Assert.Equal("docent@school.nl", resultaat.Email);
        Assert.Equal("School A", resultaat.School);
        Assert.Equal("HASHED_Test123!", resultaat.Wachtwoord);
        Assert.Single(resultaat.GebruikerRollen);
        Assert.Equal(20, resultaat.GebruikerRollen.First().RolId);

        Assert.Equal(1, await context.Gebruikers.CountAsync());
    }

    [Fact]
    public async Task CreateDocent_GeeftFoutBijBestaandEmailadres()
    {
        using var context = CreateContext();

        context.Gebruikers.Add(new Gebruiker
        {
            Naam = "Bestaande docent",
            Email = "docent@school.nl",
            Wachtwoord = "hash"
        });

        await context.SaveChangesAsync();

        var service = CreateService(context);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateDocent(CreateDto()));

        Assert.Equal("Email already in use", exception.Message);
    }

    [Fact]
    public async Task CreateDocent_GeeftFoutAlsDocentRolOntbreekt()
    {
        using var context = CreateContext();

        var service = CreateService(context);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateDocent(CreateDto()));

        Assert.Equal("Rol Docent not found", exception.Message);
        Assert.Empty(await context.Gebruikers.ToListAsync());
    }

    [Fact]
    public async Task GetLeerlingen_GeeftLeerlingenVanEigenSchoolTerug()
    {
        using var context = CreateContext();

        context.Gebruikers.Add(new Gebruiker
        {
            GebruikerId = 1,
            Naam = "Docent",
            Email = "docent@school.nl",
            School = " School A "
        });

        context.Deelnemers.AddRange(
            new Deelnemer
            {
                DeelnemerId = 10,
                Persoon = new Persoon
                {
                    Voornaam = "Zoe",
                    Achternaam = "Jansen"
                },
                Deelname = new Deelname
                {
                    School = "school a",
                    Geboortejaar = 2015
                }
            },
            new Deelnemer
            {
                DeelnemerId = 11,
                Persoon = new Persoon
                {
                    Voornaam = "Adam",
                    Achternaam = "Bakker"
                },
                Deelname = new Deelname
                {
                    School = " SCHOOL A ",
                    Geboortejaar = 2014
                }
            },
            new Deelnemer
            {
                DeelnemerId = 12,
                Persoon = new Persoon
                {
                    Voornaam = "Andere",
                    Achternaam = "School"
                },
                Deelname = new Deelname
                {
                    School = "School B",
                    Geboortejaar = 2013
                }
            });

        await context.SaveChangesAsync();

        var service = CreateService(context);

        var resultaat = await service.GetLeerlingen(1);

        Assert.Equal(2, resultaat.Count);
        Assert.Equal("Bakker", resultaat[0].Achternaam);
        Assert.Equal("Jansen", resultaat[1].Achternaam);
        Assert.DoesNotContain(resultaat, x => x.Achternaam == "School");
    }

    [Fact]
    public async Task GetLeerlingen_GeeftLegeLijstAlsSchoolGeenLeerlingenHeeft()
    {
        using var context = CreateContext();

        context.Gebruikers.Add(new Gebruiker
        {
            GebruikerId = 1,
            Naam = "Docent",
            Email = "docent@school.nl",
            School = "School A"
        });

        await context.SaveChangesAsync();

        var service = CreateService(context);

        var resultaat = await service.GetLeerlingen(1);

        Assert.Empty(resultaat);
    }

    [Fact]
    public async Task GetLeerlingen_GeeftFoutAlsGebruikerNietBestaat()
    {
        using var context = CreateContext();

        var service = CreateService(context);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetLeerlingen(999));

        Assert.Equal("Gebruiker not found", exception.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task GetLeerlingen_GeeftFoutAlsSchoolOntbreekt(string? school)
    {
        using var context = CreateContext();

        context.Gebruikers.Add(new Gebruiker
        {
            GebruikerId = 1,
            Naam = "Docent",
            Email = "docent@school.nl",
            School = school!
        });

        await context.SaveChangesAsync();

        var service = CreateService(context);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetLeerlingen(1));

        Assert.Equal(
            "Voor deze docent is geen school ingesteld",
            exception.Message);
    }

    [Fact]
    public async Task GetInschrijvingen_GeeftAlleenInschrijvingenMetLeerlingenVanEigenSchool()
    {
        using var context = CreateContext();

        context.Gebruikers.Add(new Gebruiker
        {
            GebruikerId = 1,
            Naam = "Docent",
            Email = "docent@school.nl",
            School = "School A"
        });

        var inschrijving1 = new Inschrijving
        {
            InschrijvingId = 1,
            Inschrijfdatum = new DateOnly(2026, 5, 1),
            Status = "Betaald",
            EvenementId = 1,
            ContactpersoonId = 1,
            AantalDeelnemers = 2,
            AfstandKm = 5
        };

        inschrijving1.Deelnemers.Add(new Deelnemer
        {
            DeelnemerId = 10,
            Persoon = new Persoon
            {
                Voornaam = "Lisa",
                Achternaam = "Jansen"
            },
            Deelname = new Deelname
            {
                School = "School A",
                Geboortejaar = 2015
            }
        });

        inschrijving1.Deelnemers.Add(new Deelnemer
        {
            DeelnemerId = 11,
            Persoon = new Persoon
            {
                Voornaam = "Tom",
                Achternaam = "Pieters"
            },
            Deelname = new Deelname
            {
                School = "School B",
                Geboortejaar = 2014
            }
        });

        var inschrijving2 = new Inschrijving
        {
            InschrijvingId = 2,
            Inschrijfdatum = new DateOnly(2026, 5, 2),
            Status = "Openstaand",
            EvenementId = 1,
            ContactpersoonId = 2,
            AantalDeelnemers = 1,
            AfstandKm = 10
        };

        inschrijving2.Deelnemers.Add(new Deelnemer
        {
            DeelnemerId = 12,
            Persoon = new Persoon
            {
                Voornaam = "Noah",
                Achternaam = "Bakker"
            },
            Deelname = new Deelname
            {
                School = "School A",
                Geboortejaar = 2013
            }
        });

        var inschrijvingAndereSchool = new Inschrijving
        {
            InschrijvingId = 3,
            Inschrijfdatum = new DateOnly(2026, 5, 3),
            Status = "Betaald",
            EvenementId = 1,
            ContactpersoonId = 3,
            AantalDeelnemers = 1,
            AfstandKm = 5
        };

        inschrijvingAndereSchool.Deelnemers.Add(new Deelnemer
        {
            DeelnemerId = 13,
            Persoon = new Persoon
            {
                Voornaam = "Emma",
                Achternaam = "Andere"
            },
            Deelname = new Deelname
            {
                School = "School B",
                Geboortejaar = 2012
            }
        });

        context.Inschrijvingen.AddRange(
            inschrijving1,
            inschrijving2,
            inschrijvingAndereSchool);

        await context.SaveChangesAsync();

        var service = CreateService(context);

        var resultaat = await service.GetInschrijvingen(1);

        Assert.Equal(2, resultaat.Count);

        Assert.Equal(2, resultaat[0].InschrijvingId);
        Assert.Equal(1, resultaat[1].InschrijvingId);

        Assert.Single(resultaat[1].Leerlingen);
        Assert.Equal("Lisa", resultaat[1].Leerlingen[0].Voornaam);

        Assert.DoesNotContain(
            resultaat.SelectMany(x => x.Leerlingen),
            x => x.Achternaam == "Pieters");
    }

    [Fact]
    public async Task GetInschrijvingen_GeeftLegeLijstAlsErGeenInschrijvingenZijn()
    {
        using var context = CreateContext();

        context.Gebruikers.Add(new Gebruiker
        {
            GebruikerId = 1,
            Naam = "Docent",
            Email = "docent@school.nl",
            School = "School A"
        });

        await context.SaveChangesAsync();

        var service = CreateService(context);

        var resultaat = await service.GetInschrijvingen(1);

        Assert.Empty(resultaat);
    }

    [Fact]
    public async Task GetInschrijvingen_GeeftFoutAlsGebruikerNietBestaat()
    {
        using var context = CreateContext();

        var service = CreateService(context);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetInschrijvingen(999));

        Assert.Equal("Gebruiker not found", exception.Message);
    }

    [Fact]
    public async Task GetInschrijvingen_GeeftFoutAlsSchoolOntbreekt()
    {
        using var context = CreateContext();

        context.Gebruikers.Add(new Gebruiker
        {
            GebruikerId = 1,
            Naam = "Docent",
            Email = "docent@school.nl",
            School = " "
        });

        await context.SaveChangesAsync();

        var service = CreateService(context);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetInschrijvingen(1));

        Assert.Equal(
            "Voor deze docent is geen school ingesteld",
            exception.Message);
    }
}