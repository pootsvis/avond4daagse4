
using Avond4Daagse.Tests.Helpers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class GebruikerServiceTests
{
    private sealed class FakePasswordHasher : IPasswordHasher<Gebruiker>
    {
        public string HashPassword(Gebruiker user, string password)
            => "HASH-" + password;

        public PasswordVerificationResult VerifyHashedPassword(
            Gebruiker user,
            string hashedPassword,
            string providedPassword)
            => hashedPassword == "HASH-" + providedPassword
                ? PasswordVerificationResult.Success
                : PasswordVerificationResult.Failed;
    }

    private static GebruikerService CreateService(
        Avond4DaagseBackend.Data.ApplicationDbContext context)
        => new(context, new FakePasswordHasher());

    [Fact]
    public async Task GetAllGebruikers_GeeftAlleGebruikersTerug()
    {
        using var context = TestDbContextFactory.Create();
        context.Gebruikers.AddRange(
            new Gebruiker { Naam = "Jan", Email = "jan@test.nl" },
            new Gebruiker { Naam = "Lisa", Email = "lisa@test.nl" });
        await context.SaveChangesAsync();

        var resultaat = await CreateService(context).GetAllGebruikers();

        Assert.Equal(2, resultaat.Count);
    }

    [Fact]
    public async Task GetAllGebruikers_GeeftLegeLijstTerug()
    {
        using var context = TestDbContextFactory.Create();

        var resultaat = await CreateService(context).GetAllGebruikers();

        Assert.Empty(resultaat);
    }

    [Fact]
    public async Task GetGebruikerById_GeeftGebruikerTerug()
    {
        using var context = TestDbContextFactory.Create();
        var gebruiker = new Gebruiker { Naam = "Jan", Email = "jan@test.nl" };
        context.Gebruikers.Add(gebruiker);
        await context.SaveChangesAsync();

        var resultaat = await CreateService(context)
            .GetGebruikerById(gebruiker.GebruikerId);

        Assert.Equal("Jan", resultaat.Naam);
    }

    [Fact]
    public async Task GetGebruikerById_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService(context).GetGebruikerById(999));

        Assert.Equal("Gebruiker not found", fout.Message);
    }

    [Fact]
    public async Task CreateGebruiker_MaaktGebruikerEnHashWachtwoord()
    {
        using var context = TestDbContextFactory.Create();

        var resultaat = await CreateService(context).CreateGebruiker(
            new CreateGebruikerDto
            {
                Naam = "Jan",
                Email = " JAN@TEST.NL ",
                Wachtwoord = "Geheim123"
            });

        Assert.Equal("Jan", resultaat.Naam);
        Assert.Equal("jan@test.nl", resultaat.Email);
        Assert.Equal("HASH-Geheim123", resultaat.Wachtwoord);
        Assert.Single(context.Gebruikers);
    }

    [Fact]
    public async Task UpdateGebruiker_WerktGegevensBij()
    {
        using var context = TestDbContextFactory.Create();
        var gebruiker = new Gebruiker
        {
            Naam = "Oud",
            Email = "oud@test.nl",
            Wachtwoord = "HASH"
        };
        context.Gebruikers.Add(gebruiker);
        await context.SaveChangesAsync();

        var resultaat = await CreateService(context).UpdateGebruiker(
            gebruiker.GebruikerId,
            new UpdateGebruikerDto
            {
                Naam = "Nieuw",
                Email = " NIEUW@TEST.NL "
            });

        Assert.Equal("Nieuw", resultaat.Naam);
        Assert.Equal("nieuw@test.nl", resultaat.Email);
        Assert.Equal("HASH", resultaat.Wachtwoord);
    }

    [Fact]
    public async Task UpdateGebruiker_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService(context).UpdateGebruiker(
                999,
                new UpdateGebruikerDto { Naam = "Test", Email = "test@test.nl" }));

        Assert.Equal("Gebruiker not found", fout.Message);
    }

    [Fact]
    public async Task DeleteGebruiker_VerwijdertGebruiker()
    {
        using var context = TestDbContextFactory.Create();
        var gebruiker = new Gebruiker { Naam = "Jan", Email = "jan@test.nl" };
        context.Gebruikers.Add(gebruiker);
        await context.SaveChangesAsync();

        var resultaat = await CreateService(context)
            .DeleteGebruiker(gebruiker.GebruikerId);

        Assert.True(resultaat);
        Assert.Empty(context.Gebruikers);
    }

    [Fact]
    public async Task DeleteGebruiker_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService(context).DeleteGebruiker(999));

        Assert.Equal("Gebruiker not found", fout.Message);
    }

    [Fact]
    public async Task ValidateLogin_GeeftGebruikerTerugBijJuisteGegevens()
    {
        using var context = TestDbContextFactory.Create();
        context.Gebruikers.Add(new Gebruiker
        {
            Naam = "Jan",
            Email = "jan@test.nl",
            Wachtwoord = "HASH-Geheim123"
        });
        await context.SaveChangesAsync();

        var resultaat = await CreateService(context)
            .ValidateLogin(" JAN@TEST.NL ", "Geheim123");

        Assert.Equal("Jan", resultaat.Naam);
    }

    [Fact]
    public async Task ValidateLogin_GooitFoutBijOnbekendEmailadres()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService(context).ValidateLogin("onbekend@test.nl", "Geheim123"));

        Assert.Equal("Invalid email or password", fout.Message);
    }

    [Fact]
    public async Task ValidateLogin_GooitFoutBijVerkeerdWachtwoord()
    {
        using var context = TestDbContextFactory.Create();
        context.Gebruikers.Add(new Gebruiker
        {
            Naam = "Jan",
            Email = "jan@test.nl",
            Wachtwoord = "HASH-Geheim123"
        });
        await context.SaveChangesAsync();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService(context).ValidateLogin("jan@test.nl", "Verkeerd"));

        Assert.Equal("Invalid email or password", fout.Message);
    }

 
    [Fact]
    public async Task Register_MaaktGebruikerMetStandaardRol()
    {
        using var context = TestDbContextFactory.Create();

        // Voeg de standaardrol handmatig toe aan de InMemory-database.
        context.Rollen.Add(new Rol
        {
            RolId = 6,
            Naam = "gebruiker"
        });

        await context.SaveChangesAsync();

        var resultaat = await CreateService(context).Register(
            new RegisterDto
            {
                Naam = "Nieuwe gebruiker",
                Email = " NIEUW@TEST.NL ",
                Wachtwoord = "Geheim123"
            });

        Assert.Equal("nieuw@test.nl", resultaat.Email);
        Assert.Equal("HASH-Geheim123", resultaat.Wachtwoord);
        Assert.Single(resultaat.GebruikerRollen);
        Assert.Equal(6, resultaat.GebruikerRollen.First().RolId);
    }


    [Fact]
    public async Task Register_GooitFoutAlsEmailAlBestaat()
    {
        using var context = TestDbContextFactory.Create();
        context.Gebruikers.Add(new Gebruiker
        {
            Naam = "Bestaand",
            Email = "test@test.nl"
        });
        await context.SaveChangesAsync();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService(context).Register(
                new RegisterDto
                {
                    Naam = "Nieuw",
                    Email = " TEST@TEST.NL ",
                    Wachtwoord = "Geheim123"
                }));

        Assert.Equal("Email already in use", fout.Message);
    }

    [Fact]
    public async Task Register_GooitFoutAlsStandaardRolOntbreekt()
    {
        using var context = TestDbContextFactory.Create();

        // De standaardrol wordt door ApplicationDbContext als seeddata toegevoegd.
        // Verwijder deze uit de InMemory-database om de fouttak te testen.
        var rol = await context.Rollen.FindAsync(6);
        if (rol != null)
        {
            context.Rollen.Remove(rol);
            await context.SaveChangesAsync();
        }

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService(context).Register(
                new RegisterDto
                {
                    Naam = "Nieuw",
                    Email = "nieuw@test.nl",
                    Wachtwoord = "Geheim123"
                }));

        Assert.Equal("Default rol not found", fout.Message);
    }
}
