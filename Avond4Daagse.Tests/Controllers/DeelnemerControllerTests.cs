using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class DeelnemerControllerTests
{
    [Fact]
    public async Task GetDeelnemers_GeeftAlleDeelnemersTerug()
    {
        var service = new FakeDeelnemerService();
        var controller = new DeelnemerController(service);

        var resultaat = await controller.GetDeelnemers();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsType<List<DeelnemerResponse>>(ok.Value);

        Assert.Single(lijst);
        Assert.Equal("Test", lijst[0].Voornaam);
    }

    [Fact]
    public async Task GetDeelnemer_BestaandeDeelnemer_GeeftDeelnemerTerug()
    {
        var service = new FakeDeelnemerService();
        var controller = new DeelnemerController(service);

        var resultaat = await controller.GetDeelnemer(1);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<DeelnemerResponse>(ok.Value);

        Assert.Equal(1, response.DeelnemerId);
        Assert.Equal("Test", response.Voornaam);
        Assert.Equal("School", response.Deelname.School);
    }

    [Fact]
    public async Task GetDeelnemer_NietBestaandeDeelnemer_GeeftNotFound()
    {
        var service = new FakeDeelnemerService
        {
            FoutBijOphalen = true
        };

        var controller = new DeelnemerController(service);

        var resultaat = await controller.GetDeelnemer(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);

        Assert.Equal("Deelnemer niet gevonden.", notFound.Value);
    }

    [Fact]
    public async Task CreateDeelnemer_GeldigeGegevens_GeeftCreated()
    {
        var service = new FakeDeelnemerService();
        var controller = new DeelnemerController(service);

        var dto = MaakCreateDto();

        var resultaat = await controller.CreateDeelnemer(dto);

        var created = Assert.IsType<CreatedAtActionResult>(resultaat.Result);
        var response = Assert.IsType<DeelnemerResponse>(created.Value);

        Assert.Equal(1, response.DeelnemerId);
        Assert.Equal("Nieuwe", response.Voornaam);
        Assert.Equal(nameof(DeelnemerController.GetDeelnemer), created.ActionName);
        Assert.Equal(1, service.AantalKeerOphalen);
    }

    [Fact]
    public async Task UpdateDeelnemer_GeldigeGegevens_GeeftBijgewerkteDeelnemer()
    {
        var service = new FakeDeelnemerService();
        var controller = new DeelnemerController(service);

        var dto = new UpdateDeelnemerDto
        {
            Voornaam = "Gewijzigd",
            Achternaam = "Persoon",
            Deelname = new DeelnameDto
            {
                School = "Nieuwe school",
                Geboortejaar = 2015,
                HoeveelheidKeer = 2,
                NeemtBegeleiderMee = false
            }
        };

        var resultaat = await controller.UpdateDeelnemer(1, dto);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<DeelnemerResponse>(ok.Value);

        Assert.Equal("Gewijzigd", response.Voornaam);
        Assert.Equal("Nieuwe school", response.Deelname.School);
    }

    [Fact]
    public async Task UpdateDeelnemer_UpdateGeeftFout_GeeftNotFound()
    {
        var service = new FakeDeelnemerService
        {
            FoutBijUpdaten = true
        };

        var controller = new DeelnemerController(service);

        var resultaat = await controller.UpdateDeelnemer(
            999,
            new UpdateDeelnemerDto()
        );

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task UpdateDeelnemer_OphalenNaUpdateGeeftFout_GeeftNotFound()
    {
        var service = new FakeDeelnemerService
        {
            FoutBijOphalenNaUpdate = true
        };

        var controller = new DeelnemerController(service);

        var resultaat = await controller.UpdateDeelnemer(
            1,
                        new UpdateDeelnemerDto
            {
                Voornaam = "Gewijzigd",
                Achternaam = "Persoon",
                Deelname = new DeelnameDto
                {
                    School = "Nieuwe school",
                    Geboortejaar = 2015,
                    HoeveelheidKeer = 2,
                    NeemtBegeleiderMee = false
                }
            }
        );

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task DeleteDeelnemer_Geslaagd_GeeftNoContent()
    {
        var service = new FakeDeelnemerService();
        var controller = new DeelnemerController(service);

        var resultaat = await controller.DeleteDeelnemer(1);

        Assert.IsType<NoContentResult>(resultaat);
    }

    [Fact]
    public async Task DeleteDeelnemer_NietBestaandeDeelnemer_GeeftNotFound()
    {
        var service = new FakeDeelnemerService
        {
            FoutBijVerwijderen = true
        };

        var controller = new DeelnemerController(service);

        var resultaat = await controller.DeleteDeelnemer(999);

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    private static CreateDeelnemerDto MaakCreateDto()
    {
        return new CreateDeelnemerDto
        {
            Voornaam = "Nieuwe",
            Achternaam = "Deelnemer",
            Deelname = new DeelnameDto
            {
                School = "School",
                Geboortejaar = 2015,
                HoeveelheidKeer = 1,
                NeemtBegeleiderMee = false
            }
        };
    }
    private class FakeDeelnemerService : IDeelnemerService
{
    public bool FoutBijOphalen { get; set; }
    public bool FoutBijAanmakenOphalen { get; set; }
    public bool FoutBijOphalenNaUpdate { get; set; }
    public bool FoutBijUpdaten { get; set; }
    public bool FoutBijVerwijderen { get; set; }

    public int AantalKeerOphalen { get; private set; }

    private Deelnemer? _deelnemer;

    private Deelnemer MaakDeelnemer(
        int id = 1,
        string voornaam = "Test",
        string achternaam = "Deelnemer",
        string school = "School"
    )
    {
        return new Deelnemer
        {
            DeelnemerId = id,
            Persoon = new Persoon
            {
                PersoonId = id,
                Voornaam = voornaam,
                Achternaam = achternaam
            },
            Deelname = new Deelname
            {
                DeelnameId = id,
                School = school,
                Geboortejaar = 2015,
                HoeveelheidKeer = 1,
                NeemtBegeleiderMee = false
            }
        };
    }

    public Task<List<Deelnemer>> GetAllDeelnemers()
    {
        return Task.FromResult(new List<Deelnemer>
        {
            _deelnemer ?? MaakDeelnemer()
        });
    }

    public Task<Deelnemer> GetDeelnemerById(int id)
    {
        AantalKeerOphalen++;

        if (FoutBijOphalen ||
            (FoutBijAanmakenOphalen && AantalKeerOphalen > 0) ||
            FoutBijOphalenNaUpdate)
        {
            throw new InvalidOperationException(
                "Deelnemer niet gevonden."
            );
        }

        return Task.FromResult(_deelnemer ?? MaakDeelnemer(id));
    }

    public Task<Deelnemer> CreateDeelnemer(
        CreateDeelnemerDto deelnemerDto
    )
    {
        _deelnemer = MaakDeelnemer(
            1,
            deelnemerDto.Voornaam,
            deelnemerDto.Achternaam,
            deelnemerDto.Deelname?.School ?? "School"
        );

        return Task.FromResult(_deelnemer);
    }

    public Task<Deelnemer> UpdateDeelnemer(
        int id,
        UpdateDeelnemerDto deelnemerDto
    )
    {
        if (FoutBijUpdaten)
        {
            throw new InvalidOperationException(
                "Deelnemer niet gevonden."
            );
        }

        _deelnemer = MaakDeelnemer(
            id,
            deelnemerDto.Voornaam,
            deelnemerDto.Achternaam,
            deelnemerDto.Deelname?.School ?? "School"
        );

        return Task.FromResult(_deelnemer);
    }

    public Task<bool> DeleteDeelnemer(int id)
    {
        if (FoutBijVerwijderen)
        {
            throw new InvalidOperationException(
                "Deelnemer niet gevonden."
            );
        }

        _deelnemer = null;

        return Task.FromResult(true);
    }
}

}