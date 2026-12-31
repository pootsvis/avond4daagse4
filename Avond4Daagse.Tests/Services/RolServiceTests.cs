
using Avond4Daagse.Tests.Helpers;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class RolServiceTests
{
    
    [Fact]
    public async Task GetAllRollen_GeeftRollenTerug()
    {
        using var context = TestDbContextFactory.Create();

        context.Rollen.Add(new Rol
        {
            Naam = "Extra rol"
        });

        await context.SaveChangesAsync();

        var resultaat = await new RolService(context).GetAllRollen();

        Assert.Single(resultaat);
        Assert.Equal("Extra rol", resultaat[0].Naam);
    }


    [Fact]
    public async Task GetRolById_GeeftRolTerug()
    {
        using var context = TestDbContextFactory.Create();
        var rol = new Rol { Naam = "Testrol" };
        context.Rollen.Add(rol);
        await context.SaveChangesAsync();

        var resultaat = await new RolService(context).GetRolById(rol.RolId);

        Assert.Equal("Testrol", resultaat.Naam);
    }

    [Fact]
    public async Task GetRolById_GooitFoutBijOnbekendId()
    {
        using var context = TestDbContextFactory.Create();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new RolService(context).GetRolById(999));

        Assert.Equal("Rol not found", fout.Message);
    }

    [Fact]
    public async Task AssignRol_KoppeltRolAanGebruiker()
    {
        using var context = TestDbContextFactory.Create();
        var gebruiker = new Gebruiker { Naam = "Jan", Email = "jan@test.nl" };
        var rol = new Rol { Naam = "Testrol" };
        context.AddRange(gebruiker, rol);
        await context.SaveChangesAsync();

        var resultaat = await new RolService(context)
            .AssignRol(rol.RolId, gebruiker.GebruikerId);

        Assert.Equal("Testrol", resultaat.Naam);
        Assert.Single(context.GebruikerRollen);
        Assert.Equal(gebruiker.GebruikerId, context.GebruikerRollen.First().GebruikerId);
        Assert.Equal(rol.RolId, context.GebruikerRollen.First().RolId);
    }

    [Fact]
    public async Task AssignRol_DoetNietsAlsRolAlToegewezenIs()
    {
        using var context = TestDbContextFactory.Create();
        var gebruiker = new Gebruiker { Naam = "Jan", Email = "jan@test.nl" };
        var rol = new Rol { Naam = "Testrol" };
        context.AddRange(gebruiker, rol);
        await context.SaveChangesAsync();

        context.GebruikerRollen.Add(new GebruikerRol
        {
            GebruikerId = gebruiker.GebruikerId,
            RolId = rol.RolId
        });
        await context.SaveChangesAsync();

        var resultaat = await new RolService(context)
            .AssignRol(rol.RolId, gebruiker.GebruikerId);

        Assert.Equal("Testrol", resultaat.Naam);
        Assert.Single(context.GebruikerRollen);
    }

    [Fact]
    public async Task AssignRol_GooitFoutAlsRolNietBestaat()
    {
        using var context = TestDbContextFactory.Create();
        var gebruiker = new Gebruiker { Naam = "Jan", Email = "jan@test.nl" };
        context.Gebruikers.Add(gebruiker);
        await context.SaveChangesAsync();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new RolService(context).AssignRol(999, gebruiker.GebruikerId));

        Assert.Equal("Rol not found", fout.Message);
    }

    [Fact]
    public async Task AssignRol_GooitFoutAlsGebruikerNietBestaat()
    {
        using var context = TestDbContextFactory.Create();
        var rol = new Rol { Naam = "Testrol" };
        context.Rollen.Add(rol);
        await context.SaveChangesAsync();

        var fout = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new RolService(context).AssignRol(rol.RolId, 999));

        Assert.Equal("Gebruiker not found", fout.Message);
    }
}
