
using avond4daagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class VrijwilligerControllerTests
{
    private sealed class FakeVrijwilligerService : IVrijwilligerService
    {
        public List<Vrijwilliger> Vrijwilligers { get; set; } = new();

        public Vrijwilliger? Resultaat { get; set; }

        public Exception? FoutGetAll { get; set; }
        public Exception? FoutGetById { get; set; }
        public Exception? FoutCreate { get; set; }
        public Exception? FoutUpdate { get; set; }
        public Exception? FoutDelete { get; set; }

        public int GetAllAanroepen { get; private set; }
        public int GetByIdAanroepen { get; private set; }
        public int CreateAanroepen { get; private set; }
        public int UpdateAanroepen { get; private set; }
        public int DeleteAanroepen { get; private set; }

        public int LaatsteId { get; private set; }

        public Task<List<Vrijwilliger>> GetAllVrijwilligers()
        {
            GetAllAanroepen++;

            if (FoutGetAll != null)
                throw FoutGetAll;

            return Task.FromResult(Vrijwilligers);
        }

        public Task<Vrijwilliger> GetVrijwilligerById(int id)
        {
            GetByIdAanroepen++;
            LaatsteId = id;

            if (FoutGetById != null)
                throw FoutGetById;

            if (Resultaat != null)
                return Task.FromResult(Resultaat);

            var vrijwilliger = Vrijwilligers.FirstOrDefault(
                v => v.VrijwilligersId == id);

            if (vrijwilliger != null)
                return Task.FromResult(vrijwilliger);

            throw new InvalidOperationException("Vrijwilliger not found");
        }

        public Task<Vrijwilliger> CreateVrijwilliger(
            CreateVrijwilligerDto dto)
        {
            CreateAanroepen++;

            if (FoutCreate != null)
                throw FoutCreate;

            return Task.FromResult(
                Resultaat ?? new Vrijwilliger
                {
                    VrijwilligersId = 1,
                    Persoon = new Persoon
                    {
                        Voornaam = dto.Voornaam,
                        Achternaam = dto.Achternaam
                    },
                    Telefoonnummer = dto.Telefoonnummer,
                    Beschikbaarheid = dto.Beschikbaarheid,
                    Voorkeursrol = dto.Voorkeursrol
                });
        }

        public Task<Vrijwilliger> UpdateVrijwilliger(
            int id,
            UpdateVrijwilligerDto dto)
        {
            UpdateAanroepen++;
            LaatsteId = id;

            if (FoutUpdate != null)
                throw FoutUpdate;

            return Task.FromResult(
                Resultaat ?? new Vrijwilliger
                {
                    VrijwilligersId = id,
                    Persoon = new Persoon(),
                    Telefoonnummer = dto.Telefoonnummer,
                    Beschikbaarheid = dto.Beschikbaarheid,
                    Voorkeursrol = dto.Voorkeursrol,
                    Status = dto.Status,
                    Inzetting = dto.Inzetting
                });
        }

        public Task<bool> DeleteVrijwilliger(int id)
        {
            DeleteAanroepen++;
            LaatsteId = id;

            if (FoutDelete != null)
                throw FoutDelete;

            return Task.FromResult(true);
        }
    }

    private static VrijwilligerController MaakController(
        FakeVrijwilligerService service)
    {
        return new VrijwilligerController(service);
    }

    private static Vrijwilliger MaakVrijwilliger(
        int id = 1,
        string voornaam = "Jan",
        string achternaam = "Jansen")
    {
        return new Vrijwilliger
        {
            VrijwilligersId = id,
            Persoon = new Persoon
            {
                Voornaam = voornaam,
                Achternaam = achternaam
            },
            Beschikbaarheid = "Weekend",
            Telefoonnummer = "0612345678",
            Voorkeursrol = "Verkeersregelaar",
            Status = "Actief",
            Inzetting = "Routepost"
        };
    }

    // GET ALLE VRIJWILLIGERS

    [Fact]
    public async Task GetVrijwilligers_GeeftOkMetLegeLijst()
    {
        var service = new FakeVrijwilligerService();
        var controller = MaakController(service);

        var resultaat = await controller.GetVrijwilligers();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsType<List<VrijwilligerResponse>>(ok.Value);

        Assert.Empty(lijst);
        Assert.Equal(1, service.GetAllAanroepen);
    }

    [Fact]
    public async Task GetVrijwilligers_GeeftAlleVrijwilligersTerug()
    {
        var service = new FakeVrijwilligerService
        {
            Vrijwilligers = new List<Vrijwilliger>
            {
                MaakVrijwilliger(1, "Jan", "Jansen"),
                MaakVrijwilliger(2, "Piet", "Pietersen")
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.GetVrijwilligers();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsType<List<VrijwilligerResponse>>(ok.Value);

        Assert.Equal(2, lijst.Count);
        Assert.Equal("Jan", lijst[0].Voornaam);
        Assert.Equal("Jansen", lijst[0].Achternaam);
        Assert.Equal("Piet", lijst[1].Voornaam);
        Assert.Equal("Pietersen", lijst[1].Achternaam);
    }

    [Fact]
    public async Task GetVrijwilligers_GeeftAlleResponseVeldenTerug()
    {
        var service = new FakeVrijwilligerService
        {
            Vrijwilligers = new List<Vrijwilliger>
            {
                MaakVrijwilliger()
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.GetVrijwilligers();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsType<List<VrijwilligerResponse>>(ok.Value);
        var response = Assert.Single(lijst);

        Assert.Equal(1, response.VrijwilligersId);
        Assert.Equal("Jan", response.Voornaam);
        Assert.Equal("Jansen", response.Achternaam);
        Assert.Equal("Weekend", response.Beschikbaarheid);
        Assert.Equal("0612345678", response.Telefoonnummer);
        Assert.Equal("Verkeersregelaar", response.Voorkeursrol);
        Assert.Equal("Actief", response.Status);
        Assert.Equal("Routepost", response.Inzetting);
    }

    [Fact]
    public async Task GetVrijwilligers_GeeftLegeNamenAlsPersoonOntbreekt()
    {
        var service = new FakeVrijwilligerService
        {
            Vrijwilligers = new List<Vrijwilliger>
            {
                new()
                {
                    VrijwilligersId = 3,
                    Persoon = null!
                }
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.GetVrijwilligers();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsType<List<VrijwilligerResponse>>(ok.Value);
        var response = Assert.Single(lijst);

        Assert.Equal(string.Empty, response.Voornaam);
        Assert.Equal(string.Empty, response.Achternaam);
    }

    // GET ÉÉN VRIJWILLIGER

    [Fact]
    public async Task GetVrijwilliger_GeeftOkBijBestaandeVrijwilliger()
    {
        var service = new FakeVrijwilligerService
        {
            Resultaat = MaakVrijwilliger(5)
        };

        var controller = MaakController(service);

        var resultaat = await controller.GetVrijwilliger(5);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<VrijwilligerResponse>(ok.Value);

        Assert.Equal(5, response.VrijwilligersId);
        Assert.Equal("Jan", response.Voornaam);
        Assert.Equal(1, service.GetByIdAanroepen);
        Assert.Equal(5, service.LaatsteId);
    }

    [Fact]
    public async Task GetVrijwilliger_GeeftNotFoundAlsNietGevonden()
    {
        var service = new FakeVrijwilligerService
        {
            FoutGetById = new InvalidOperationException(
                "Vrijwilliger not found")
        };

        var controller = MaakController(service);

        var resultaat = await controller.GetVrijwilliger(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(
            resultaat.Result);

        Assert.Equal("Vrijwilliger not found", notFound.Value);
    }

    // CREATE

    [Fact]
    public async Task CreateVrijwilliger_GeeftCreatedAtActionBijSucces()
    {
        var vrijwilliger = MaakVrijwilliger(10);

        var service = new FakeVrijwilligerService
        {
            Resultaat = vrijwilliger
        };

        var controller = MaakController(service);

        var dto = new CreateVrijwilligerDto
        {
            Voornaam = "Jan",
            Achternaam = "Jansen",
            Beschikbaarheid = "Weekend",
            Telefoonnummer = "0612345678",
            Voorkeursrol = "Verkeersregelaar"
        };

        var resultaat = await controller.CreateVrijwilliger(dto);

        var created = Assert.IsType<CreatedAtActionResult>(
            resultaat.Result);

        var response = Assert.IsType<VrijwilligerResponse>(
            created.Value);

        Assert.Equal(nameof(VrijwilligerController.GetVrijwilliger),
            created.ActionName);
        Assert.Equal(10, response.VrijwilligersId);
        Assert.Equal(1, service.CreateAanroepen);
        Assert.Equal(1, service.GetByIdAanroepen);
    }

    [Fact]
    public async Task CreateVrijwilliger_GeeftBadRequestAlsAanmakenMislukt()
    {
        var service = new FakeVrijwilligerService
        {
            FoutCreate = new InvalidOperationException(
                "Gebruiker bestaat niet")
        };

        var controller = MaakController(service);

        var resultaat = await controller.CreateVrijwilliger(
            new CreateVrijwilligerDto());

        var badRequest = Assert.IsType<BadRequestObjectResult>(
            resultaat.Result);

        Assert.Equal("Gebruiker bestaat niet", badRequest.Value);
        Assert.Equal(1, service.CreateAanroepen);
        Assert.Equal(0, service.GetByIdAanroepen);
    }

    [Fact]
    public async Task CreateVrijwilliger_GeeftBadRequestAlsOpnieuwOphalenMislukt()
    {
        var service = new FakeVrijwilligerService
        {
            Resultaat = MaakVrijwilliger(11),
            FoutGetById = new InvalidOperationException(
                "Vrijwilliger not found")
        };

        var controller = MaakController(service);

        var resultaat = await controller.CreateVrijwilliger(
            new CreateVrijwilligerDto
            {
                Voornaam = "Jan",
                Achternaam = "Jansen",
                Telefoonnummer = "0612345678"
            });

        var badRequest = Assert.IsType<BadRequestObjectResult>(
            resultaat.Result);

        Assert.Equal("Vrijwilliger not found", badRequest.Value);
        Assert.Equal(1, service.CreateAanroepen);
        Assert.Equal(1, service.GetByIdAanroepen);
    }

    // UPDATE

    [Fact]
    public async Task UpdateVrijwilliger_GeeftOkBijSucces()
    {
        var service = new FakeVrijwilligerService
        {
            Resultaat = MaakVrijwilliger(7)
        };

        var controller = MaakController(service);

        var dto = new UpdateVrijwilligerDto
        {
            Beschikbaarheid = "Doordeweeks",
            Telefoonnummer = "0698765432",
            Voorkeursrol = "EHBO",
            Status = "Actief",
            Inzetting = "Startpunt"
        };

        var resultaat = await controller.UpdateVrijwilliger(7, dto);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<VrijwilligerResponse>(ok.Value);

        Assert.Equal(7, response.VrijwilligersId);
        Assert.Equal(1, service.UpdateAanroepen);
        Assert.Equal(1, service.GetByIdAanroepen);
        Assert.Equal(7, service.LaatsteId);
    }

    [Fact]
    public async Task UpdateVrijwilliger_GeeftNotFoundAlsUpdateMislukt()
    {
        var service = new FakeVrijwilligerService
        {
            FoutUpdate = new InvalidOperationException(
                "Vrijwilliger not found")
        };

        var controller = MaakController(service);

        var resultaat = await controller.UpdateVrijwilliger(
            999,
            new UpdateVrijwilligerDto());

        var notFound = Assert.IsType<NotFoundObjectResult>(
            resultaat.Result);

        Assert.Equal("Vrijwilliger not found", notFound.Value);
        Assert.Equal(1, service.UpdateAanroepen);
        Assert.Equal(0, service.GetByIdAanroepen);
    }

    [Fact]
    public async Task UpdateVrijwilliger_GeeftNotFoundAlsOpnieuwOphalenMislukt()
    {
        var service = new FakeVrijwilligerService
        {
            FoutGetById = new InvalidOperationException(
                "Vrijwilliger not found")
        };

        var controller = MaakController(service);

        var resultaat = await controller.UpdateVrijwilliger(
            12,
            new UpdateVrijwilligerDto());

        var notFound = Assert.IsType<NotFoundObjectResult>(
            resultaat.Result);

        Assert.Equal("Vrijwilliger not found", notFound.Value);
        Assert.Equal(1, service.UpdateAanroepen);
        Assert.Equal(1, service.GetByIdAanroepen);
    }

    // DELETE

    [Fact]
    public async Task DeleteVrijwilliger_GeeftNoContentBijSucces()
    {
        var service = new FakeVrijwilligerService();
        var controller = MaakController(service);

        var resultaat = await controller.DeleteVrijwilliger(5);

        Assert.IsType<NoContentResult>(resultaat);
        Assert.Equal(1, service.DeleteAanroepen);
        Assert.Equal(5, service.LaatsteId);
    }

    [Fact]
    public async Task DeleteVrijwilliger_GeeftNotFoundAlsNietBestaat()
    {
        var service = new FakeVrijwilligerService
        {
            FoutDelete = new InvalidOperationException(
                "Vrijwilliger not found")
        };

        var controller = MaakController(service);

        var resultaat = await controller.DeleteVrijwilliger(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat);

        Assert.Equal("Vrijwilliger not found", notFound.Value);
        Assert.Equal(1, service.DeleteAanroepen);
    }

    // AUTORISATIE

    [Fact]
    public void AlleActiesZijnAlleenVoorzitter()
    {
        var type = typeof(VrijwilligerController);

        var methodes = new[]
        {
            nameof(VrijwilligerController.GetVrijwilligers),
            nameof(VrijwilligerController.GetVrijwilliger),
            nameof(VrijwilligerController.CreateVrijwilliger),
            nameof(VrijwilligerController.UpdateVrijwilliger),
            nameof(VrijwilligerController.DeleteVrijwilliger)
        };

        foreach (var naam in methodes)
        {
            var methode = type.GetMethod(naam);

            Assert.NotNull(methode);

            var autorisatie = methode!.GetCustomAttributes(
                typeof(AuthorizeAttribute), true)
                .Cast<AuthorizeAttribute>()
                .Single();

            Assert.Equal("Voorzitter", autorisatie.Roles);
        }
    }
}
