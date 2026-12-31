using System.Security.Claims;
using System.Text.Json;
using Avond4Daagse.Tests.Helpers;
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class BeschikbaarheidControllerTests
{
    [Fact]
    public async Task GetMijnBeschikbaarheid_GeenVrijwilliger_GeeftNotFound()
    {
        using var context = TestDbContextFactory.Create();
        var controller = MaakController(context, 99);

        var resultaat = await controller.GetMijnBeschikbaarheid();

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task GetMijnBeschikbaarheid_LegeJson_GeeftLegeBeschikbaarheid()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 10, "", 10);

        var controller = MaakController(context, 10);

        var resultaat = await controller.GetMijnBeschikbaarheid();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var dto = Assert.IsType<BeschikbaarheidController.BeschikbaarheidDto>(
            ok.Value
        );

        Assert.Empty(dto.Avonden);
        Assert.Equal(string.Empty, dto.Toelichting);
    }

    [Fact]
    public async Task GetMijnBeschikbaarheid_GeldigeJson_GeeftInhoudTerug()
    {
        using var context = TestDbContextFactory.Create();

        var json = JsonSerializer.Serialize(
            new BeschikbaarheidController.BeschikbaarheidDto
            {
                Avonden = new Dictionary<string, string>
                {
                    ["1"] = "beschikbaar"
                },
                Toelichting = "Ik kan maandag."
            }
        );

        await VoegVrijwilligerToe(context, 10, json, 10);

        var controller = MaakController(context, 10);

        var resultaat = await controller.GetMijnBeschikbaarheid();

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var dto = Assert.IsType<BeschikbaarheidController.BeschikbaarheidDto>(
            ok.Value
        );

        Assert.Equal("beschikbaar", dto.Avonden["1"]);
        Assert.Equal("Ik kan maandag.", dto.Toelichting);
    }

    [Fact]
    public async Task GetMijnBeschikbaarheid_OngeldigeJson_GeeftProblem()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 10, "{", 10);

        var controller = MaakController(context, 10);

        var resultaat = await controller.GetMijnBeschikbaarheid();

        Assert.IsType<ObjectResult>(resultaat);
        var problem = Assert.IsType<ObjectResult>(resultaat);
        Assert.Equal(500, problem.StatusCode);
    }

    [Fact]
    public async Task UpdateMijnBeschikbaarheid_GeenVrijwilliger_GeeftNotFound()
    {
        using var context = TestDbContextFactory.Create();
        var controller = MaakController(context, 99);

        var resultaat = await controller.UpdateMijnBeschikbaarheid(
            new BeschikbaarheidController.BeschikbaarheidDto()
        );

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task UpdateMijnBeschikbaarheid_NullAvonden_GeeftBadRequest()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 10, "", 10);

        var controller = MaakController(context, 10);

        var dto = new BeschikbaarheidController.BeschikbaarheidDto
        {
            Avonden = null!
        };

        var resultaat = await controller.UpdateMijnBeschikbaarheid(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task UpdateMijnBeschikbaarheid_NullToelichting_GeeftBadRequest()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 10, "", 10);

        var controller = MaakController(context, 10);

        var dto = new BeschikbaarheidController.BeschikbaarheidDto
        {
            Toelichting = null!
        };

        var resultaat = await controller.UpdateMijnBeschikbaarheid(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task UpdateMijnBeschikbaarheid_ToelichtingTeLang_GeeftBadRequest()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 10, "", 10);

        var controller = MaakController(context, 10);

        var dto = new BeschikbaarheidController.BeschikbaarheidDto
        {
            Toelichting = new string('a', 601)
        };

        var resultaat = await controller.UpdateMijnBeschikbaarheid(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task UpdateMijnBeschikbaarheid_OngeldigeAvond_GeeftBadRequest()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 10, "", 10);

        var controller = MaakController(context, 10);

        var dto = new BeschikbaarheidController.BeschikbaarheidDto
        {
            Avonden = new Dictionary<string, string>
            {
                ["5"] = "beschikbaar"
            }
        };

        var resultaat = await controller.UpdateMijnBeschikbaarheid(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task UpdateMijnBeschikbaarheid_OngeldigeStatus_GeeftBadRequest()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 10, "", 10);

        var controller = MaakController(context, 10);

        var dto = new BeschikbaarheidController.BeschikbaarheidDto
        {
            Avonden = new Dictionary<string, string>
            {
                ["1"] = "misschien-wel"
            }
        };

        var resultaat = await controller.UpdateMijnBeschikbaarheid(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task UpdateMijnBeschikbaarheid_GeldigeGegevens_SlaatOp()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 10, "", 10);

        var controller = MaakController(context, 10);

        var dto = new BeschikbaarheidController.BeschikbaarheidDto
        {
            Avonden = new Dictionary<string, string>
            {
                ["1"] = "beschikbaar",
                ["2"] = "niet",
                ["3"] = "",
                ["4"] = "misschien"
            },
            Toelichting = "Ik ben drie avonden beschikbaar."
        };

        var resultaat = await controller.UpdateMijnBeschikbaarheid(dto);

        Assert.IsType<OkObjectResult>(resultaat);

        var opgeslagen = await context.Vrijwilligers
            .FirstAsync(v => v.GebruikerId == 10);

        Assert.Contains("Avond 1: beschikbaar", opgeslagen.Beschikbaarheid);
        Assert.Contains("Avond 2: niet beschikbaar", opgeslagen.Beschikbaarheid);
        Assert.Contains("Avond 4: misschien", opgeslagen.Beschikbaarheid);

        var opgeslagenDto =
            JsonSerializer.Deserialize<BeschikbaarheidController.BeschikbaarheidDto>(
                opgeslagen.BeschikbaarheidJson
            );

        Assert.NotNull(opgeslagenDto);
        Assert.Equal(
            "Ik ben drie avonden beschikbaar.",
            opgeslagenDto.Toelichting
        );
    }

    [Fact]
    public async Task KoppelAccount_VrijwilligerBestaatNiet_GeeftNotFound()
    {
        using var context = TestDbContextFactory.Create();
        var controller = MaakController(context, 1, "Voorzitter");

        var resultaat = await controller.KoppelAccount(
            999,
            new BeschikbaarheidController.KoppelAccountDto
            {
                GebruikerId = 10
            }
        );

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task KoppelAccount_GebruikerBestaatNiet_GeeftNotFound()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, "", 1);

        var controller = MaakController(context, 1, "Voorzitter");

        var resultaat = await controller.KoppelAccount(
            1,
            new BeschikbaarheidController.KoppelAccountDto
            {
                GebruikerId = 999
            }
        );

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public async Task KoppelAccount_GebruikerHeeftGeenVrijwilligersrol_GeeftBadRequest()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, "", 1);

        context.Gebruikers.Add(new Gebruiker
        {
            GebruikerId = 10,
            Naam = "Test",
            Email = "test@test.nl",
            Wachtwoord = "hash"
        });

        await context.SaveChangesAsync();

        var controller = MaakController(context, 1, "Voorzitter");

        var resultaat = await controller.KoppelAccount(
            1,
            new BeschikbaarheidController.KoppelAccountDto
            {
                GebruikerId = 10
            }
        );

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task KoppelAccount_VrijwilligerHeeftAnderAccount_GeeftConflict()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, "", 20);

        context.Gebruikers.Add(new Gebruiker
        {
            GebruikerId = 10,
            Naam = "Nieuw",
            Email = "nieuw@test.nl",
            Wachtwoord = "hash"
        });

        context.Rollen.Add(new Rol
        {
            RolId = 1,
            Naam = "Vrijwilliger"
        });

        await context.SaveChangesAsync();

        context.GebruikerRollen.Add(new GebruikerRol
        {
            GebruikerId = 10,
            RolId = 1
        });

        await context.SaveChangesAsync();

        var controller = MaakController(context, 1, "Voorzitter");

        var resultaat = await controller.KoppelAccount(
            1,
            new BeschikbaarheidController.KoppelAccountDto
            {
                GebruikerId = 10
            }
        );

        Assert.IsType<ConflictObjectResult>(resultaat);
    }

    [Fact]
    public async Task KoppelAccount_AccountIsAlAanAndereVrijwilligerGekoppeld_GeeftConflict()
    {
        using var context = TestDbContextFactory.Create();
        await VoegVrijwilligerToe(context, 1, "", 1);
        await VoegVrijwilligerToe(context, 2, "", 10);

        context.Gebruikers.Add(new Gebruiker
        {
            GebruikerId = 10,
            Naam = "Test",
            Email = "test@test.nl",
            Wachtwoord = "hash"
        });

        context.Rollen.Add(new Rol
        {
            RolId = 1,
            Naam = "Vrijwilliger"
        });

        await context.SaveChangesAsync();

        context.GebruikerRollen.Add(new GebruikerRol
        {
            GebruikerId = 10,
            RolId = 1
        });

        await context.SaveChangesAsync();

        var controller = MaakController(context, 1, "Voorzitter");

        var resultaat = await controller.KoppelAccount(
            1,
            new BeschikbaarheidController.KoppelAccountDto
            {
                GebruikerId = 10
            }
        );

        Assert.IsType<ConflictObjectResult>(resultaat);
    }

    [Fact]
    public async Task KoppelAccount_GeldigeKoppeling_GeeftNoContent()
    {
        using var context = TestDbContextFactory.Create();

        var persoon = new Persoon
        {
            PersoonId = 1,
            Voornaam = "Test",
            Achternaam = "Vrijwilliger"
        };

        var vrijwilliger = new Vrijwilliger
        {
            VrijwilligersId = 1,
            Persoon = persoon,
            GebruikerId = null,
            BeschikbaarheidJson = ""
        };

        var gebruiker = new Gebruiker
        {
            GebruikerId = 10,
            Naam = "Test",
            Email = "test@test.nl",
            Wachtwoord = "hash"
        };

        var rol = new Rol
        {
            RolId = 100,
            Naam = "Vrijwilliger"
        };

        var gebruikerRol = new GebruikerRol
        {
            Gebruiker = gebruiker,
            Rol = rol
        };

        context.Personen.Add(persoon);
        context.Vrijwilligers.Add(vrijwilliger);
        context.Gebruikers.Add(gebruiker);
        context.Rollen.Add(rol);
        context.GebruikerRollen.Add(gebruikerRol);

        await context.SaveChangesAsync();

        var controller = MaakController(
            context,
            1,
            "Voorzitter"
        );

        var resultaat = await controller.KoppelAccount(
            1,
            new BeschikbaarheidController.KoppelAccountDto
            {
                GebruikerId = 10
            }
        );

        Assert.IsType<NoContentResult>(resultaat);

        var opgeslagen = await context.Vrijwilligers.FindAsync(1);

        Assert.NotNull(opgeslagen);
        Assert.Equal(10, opgeslagen.GebruikerId);
    }

        private static async Task VoegVrijwilligerToe(
        ApplicationDbContext context,
        int vrijwilligerId,
        string beschikbaarheidJson,
        int? gebruikerId = null
    )
    {
        var persoon = new Persoon
        {
            PersoonId = vrijwilligerId,
            Voornaam = "Test",
            Achternaam = "Vrijwilliger"
        };

        var vrijwilliger = new Vrijwilliger
        {
            VrijwilligersId = vrijwilligerId,
            Persoon = persoon,
            GebruikerId = gebruikerId,
            BeschikbaarheidJson = beschikbaarheidJson
        };

        context.Personen.Add(persoon);
        context.Vrijwilligers.Add(vrijwilliger);

        await context.SaveChangesAsync();
    }

    private static BeschikbaarheidController MaakController(
        ApplicationDbContext context,
        int gebruikerId,
        string rol = "Vrijwilliger"
    )
    {
        var controller = new BeschikbaarheidController(context);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, gebruikerId.ToString()),
            new(ClaimTypes.Role, rol)
        };

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(
                    new ClaimsIdentity(claims, "Test")
                )
            }
        };

        return controller;
    }
}