
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class GebruikersbeheerControllerTests
{
    private static ApplicationDbContext NieuweContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task GetGebruikers_GeeftLegeLijstAlsGeenGebruikersBestaan()
    {
        await using var context = NieuweContext();
        var controller = new GebruikersbeheerController(context);

        var resultaat = await controller.GetGebruikers();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var gebruikers = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        Assert.Empty(gebruikers);
    }

    [Fact]
    public async Task GetGebruikers_GeeftAlleGebruikersTerug()
    {
        await using var context = NieuweContext();

        context.Gebruikers.AddRange(
            new Gebruiker
            {
                Naam = "Delisha",
                Email = "delisha@example.com"
            },
            new Gebruiker
            {
                Naam = "Anna",
                Email = "anna@example.com"
            }
        );

        await context.SaveChangesAsync();

        var controller = new GebruikersbeheerController(context);

        var resultaat = await controller.GetGebruikers();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var gebruikers = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        Assert.Equal(2, gebruikers.Count());
    }

    [Fact]
    public async Task GetGebruikers_SorteertGebruikersOpNaam()
    {
        await using var context = NieuweContext();

        context.Gebruikers.AddRange(
            new Gebruiker
            {
                Naam = "Zoe",
                Email = "zoe@example.com"
            },
            new Gebruiker
            {
                Naam = "Anna",
                Email = "anna@example.com"
            },
            new Gebruiker
            {
                Naam = "Milan",
                Email = "milan@example.com"
            }
        );

        await context.SaveChangesAsync();

        var controller = new GebruikersbeheerController(context);

        var resultaat = await controller.GetGebruikers();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var gebruikers = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value)
            .ToList();

        var namen = gebruikers
            .Select(g => g.GetType().GetProperty("naam")!.GetValue(g))
            .Cast<string>()
            .ToList();

        Assert.Equal(
            new[] { "Anna", "Milan", "Zoe" },
            namen
        );
    }

    [Fact]
    public async Task GetGebruikers_GeeftEmailEnGebruikerIdTerug()
    {
        await using var context = NieuweContext();

        var gebruiker = new Gebruiker
        {
            Naam = "Testgebruiker",
            Email = "test@example.com"
        };

        context.Gebruikers.Add(gebruiker);
        await context.SaveChangesAsync();

        var controller = new GebruikersbeheerController(context);

        var resultaat = await controller.GetGebruikers();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var gebruikerResultaat = Assert.Single(
            Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value)
        );

        var type = gebruikerResultaat.GetType();

        Assert.Equal(
            gebruiker.GebruikerId,
            type.GetProperty("gebruikerId")!.GetValue(gebruikerResultaat)
        );

        Assert.Equal(
            "Testgebruiker",
            type.GetProperty("naam")!.GetValue(gebruikerResultaat)
        );

        Assert.Equal(
            "test@example.com",
            type.GetProperty("email")!.GetValue(gebruikerResultaat)
        );
    }

    [Fact]
    public async Task GetGebruikers_GeeftRollenVanGebruikerTerug()
    {
        await using var context = NieuweContext();

        var gebruiker = new Gebruiker
        {
            Naam = "Testgebruiker",
            Email = "test@example.com"
        };

        var voorzitter = new Rol
        {
            Naam = "Voorzitter"
        };

        var secretaris = new Rol
        {
            Naam = "Secretaris"
        };

        gebruiker.GebruikerRollen.Add(new GebruikerRol
        {
            Gebruiker = gebruiker,
            Rol = voorzitter
        });

        gebruiker.GebruikerRollen.Add(new GebruikerRol
        {
            Gebruiker = gebruiker,
            Rol = secretaris
        });

        context.Gebruikers.Add(gebruiker);
        await context.SaveChangesAsync();

        var controller = new GebruikersbeheerController(context);

        var resultaat = await controller.GetGebruikers();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var gebruikerResultaat = Assert.Single(
            Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value)
        );

        var rollenObject = gebruikerResultaat.GetType()
            .GetProperty("rollen")!
            .GetValue(gebruikerResultaat);

        var rollen = Assert.IsAssignableFrom<IEnumerable<string>>(rollenObject);

        Assert.Contains("Voorzitter", rollen);
        Assert.Contains("Secretaris", rollen);
        Assert.Equal(2, rollen.Count());
    }

    [Fact]
    public async Task GetGebruikers_GeeftLegeRollenlijstAlsGebruikerGeenRollenHeeft()
    {
        await using var context = NieuweContext();

        context.Gebruikers.Add(new Gebruiker
        {
            Naam = "Zonder rollen",
            Email = "zonder@example.com"
        });

        await context.SaveChangesAsync();

        var controller = new GebruikersbeheerController(context);

        var resultaat = await controller.GetGebruikers();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var gebruikerResultaat = Assert.Single(
            Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value)
        );

        var rollenObject = gebruikerResultaat.GetType()
            .GetProperty("rollen")!
            .GetValue(gebruikerResultaat);

        var rollen = Assert.IsAssignableFrom<IEnumerable<string>>(rollenObject);

        Assert.Empty(rollen);
    }

    [Fact]
    public void Controller_IsAlleenToegankelijkVoorVoorzitter()
    {
        var attribuut = typeof(GebruikersbeheerController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .Single();

        Assert.Equal("Voorzitter", attribuut.Roles);
    }
}
