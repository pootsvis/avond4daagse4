
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using RouteModel = Avond4DaagseBackend.Models.Route;

namespace Avond4Daagse.Tests.Controllers;

public class RouteControllerTests
{
    private sealed class FakeRouteService : IRouteService
    {
        public List<RouteModel> Routes { get; set; } = new();
        public RouteModel? RouteResultaat { get; set; }
        public Exception? Fout { get; set; }

        public int CreateAanroepen { get; private set; }
        public int UpdateAanroepen { get; private set; }
        public int DeleteAanroepen { get; private set; }

        public Task<List<RouteModel>> GetAllRoutes()
        {
            return Task.FromResult(Routes);
        }

        public Task<RouteModel> GetRouteById(int id)
        {
            if (Fout != null)
                throw Fout;

            if (RouteResultaat != null)
                return Task.FromResult(RouteResultaat);

            var route = Routes.FirstOrDefault(r => r.RouteId == id);

            if (route == null)
                throw new InvalidOperationException("Route not found");

            return Task.FromResult(route);
        }

        public Task<RouteModel> CreateRoute(CreateRouteDto dto)
        {
            CreateAanroepen++;

            if (Fout != null)
                throw Fout;

            var route = RouteResultaat ?? new RouteModel
            {
                RouteId = 1,
                Naam = dto.Naam,
                Afstand = dto.Afstand,
                Starttijd = dto.Starttijd,
                Controlepost = dto.Controlepost,
                EvenementId = dto.EvenementId,
                Wandelavond = dto.Wandelavond,
                Startlocatie = dto.Startlocatie
            };

            RouteResultaat = route;
            return Task.FromResult(route);
        }

        public Task<RouteModel> UpdateRoute(int id, UpdateRouteDto dto)
        {
            UpdateAanroepen++;

            if (Fout != null)
                throw Fout;

            return Task.FromResult(
                RouteResultaat ?? new RouteModel
                {
                    RouteId = id,
                    Naam = dto.Naam,
                    Afstand = dto.Afstand,
                    EvenementId = 1
                }
            );
        }

        public Task<bool> DeleteRoute(int id)
        {
            DeleteAanroepen++;

            if (Fout != null)
                throw Fout;

            return Task.FromResult(true);
        }
    }

    private static RouteModel NieuweRoute(int id = 1)
    {
        return new RouteModel
        {
            RouteId = id,
            Naam = "Testroute",
            Afstand = 5,
            Starttijd = new TimeOnly(18, 0),
            Controlepost = "Controlepost A",
            EvenementId = 1,
            Wandelavond = 1,
            Startlocatie = "Den Haag",
            GpxPuntenJson = "[[52.1,4.3],[52.2,4.4]]",
            Evenement = new Evenement
            {
                EvenementId = 1,
                Naam = "Avond4Daagse"
            }
        };
    }

    private static CreateRouteDto GeldigeCreateDto()
    {
        return new CreateRouteDto
        {
            Naam = "Nieuwe route",
            Afstand = 5,
            Starttijd = new TimeOnly(18, 0),
            Controlepost = "Controlepost",
            EvenementId = 1,
            Wandelavond = 1,
            Startlocatie = "Den Haag",
            GpxPunten = new[]
            {
                new[] { 52.1, 4.3 },
                new[] { 52.2, 4.4 }
            }
        };
    }

    private static UpdateRouteDto GeldigeUpdateDto()
    {
        return new UpdateRouteDto
        {
            Naam = "Bijgewerkte route",
            Afstand = 7,
            Starttijd = new TimeOnly(19, 0),
            Controlepost = "Controlepost B",
            Wandelavond = 2,
            Startlocatie = "Scheveningen",
            GpxPunten = new[]
            {
                new[] { 52.1, 4.3 },
                new[] { 52.2, 4.4 }
            }
        };
    }

    [Fact]
    public async Task GetRoutes_GeeftOkMetLegeLijst()
    {
        var controller = new RouteController(new FakeRouteService());

        var resultaat = await controller.GetRoutes();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<RouteResponse>>(ok.Value));
    }

    [Fact]
    public async Task GetRoutes_GeeftAlleRoutesTerug()
    {
        var service = new FakeRouteService
        {
            Routes = new List<RouteModel>
            {
                NieuweRoute(1),
                NieuweRoute(2)
            }
        };

        var controller = new RouteController(service);

        var resultaat = await controller.GetRoutes();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var routes = Assert.IsAssignableFrom<IEnumerable<RouteResponse>>(ok.Value);

        Assert.Equal(2, routes.Count());
    }

    [Fact]
    public async Task GetRoute_GeeftRouteTerug()
    {
        var service = new FakeRouteService
        {
            RouteResultaat = NieuweRoute()
        };

        var controller = new RouteController(service);

        var resultaat = await controller.GetRoute(1);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var route = Assert.IsType<RouteResponse>(ok.Value);

        Assert.Equal(1, route.RouteId);
        Assert.Equal("Testroute", route.Naam);
        Assert.Equal(5, route.Afstand);
        Assert.Equal("Avond4Daagse", route.EvenementNaam);
    }

    [Fact]
    public async Task GetRoute_GeeftNotFoundAlsRouteNietBestaat()
    {
        var service = new FakeRouteService
        {
            Fout = new InvalidOperationException("Route not found")
        };

        var controller = new RouteController(service);

        var resultaat = await controller.GetRoute(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);
        Assert.Equal("Route not found", notFound.Value);
    }

    [Fact]
    public async Task CreateRoute_GeeftCreatedAtAction()
    {
        var service = new FakeRouteService();
        var controller = new RouteController(service);

        var resultaat = await controller.CreateRoute(GeldigeCreateDto());

        var created = Assert.IsType<CreatedAtActionResult>(resultaat.Result);

        Assert.Equal(nameof(RouteController.GetRoute), created.ActionName);
        Assert.Equal(1, service.CreateAanroepen);
    }

    [Fact]
    public async Task CreateRoute_GeeftBadRequestBijArgumentException()
    {
        var service = new FakeRouteService
        {
            Fout = new ArgumentException("Ongeldige route")
        };

        var controller = new RouteController(service);

        var resultaat = await controller.CreateRoute(GeldigeCreateDto());

        Assert.IsType<BadRequestObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task CreateRoute_GeeftBadRequestAlsEvenementNietBestaat()
    {
        var service = new FakeRouteService
        {
            Fout = new InvalidOperationException("Evenement not found")
        };

        var controller = new RouteController(service);

        var resultaat = await controller.CreateRoute(GeldigeCreateDto());

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultaat.Result);
        Assert.Equal("Evenement not found", badRequest.Value);
    }

    [Fact]
    public async Task CreateRoute_GeeftBadRequestAlsTweedeOphalenMislukt()
    {
        var service = new FakeRouteService
        {
            RouteResultaat = NieuweRoute(),
            Fout = new InvalidOperationException("Route not found")
        };

        var controller = new RouteController(service);

        var resultaat = await controller.CreateRoute(GeldigeCreateDto());

        Assert.IsType<BadRequestObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task UpdateRoute_GeeftOkBijSucces()
    {
        var service = new FakeRouteService
        {
            RouteResultaat = NieuweRoute()
        };

        var controller = new RouteController(service);

        var resultaat = await controller.UpdateRoute(1, GeldigeUpdateDto());

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        Assert.IsType<RouteResponse>(ok.Value);
        Assert.Equal(1, service.UpdateAanroepen);
    }

    [Fact]
    public async Task UpdateRoute_GeeftBadRequestBijArgumentException()
    {
        var service = new FakeRouteService
        {
            Fout = new ArgumentException("Ongeldige GPX-punten")
        };

        var controller = new RouteController(service);

        var resultaat = await controller.UpdateRoute(1, GeldigeUpdateDto());

        Assert.IsType<BadRequestObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task UpdateRoute_GeeftNotFoundAlsRouteNietBestaat()
    {
        var service = new FakeRouteService
        {
            Fout = new InvalidOperationException("Route not found")
        };

        var controller = new RouteController(service);

        var resultaat = await controller.UpdateRoute(999, GeldigeUpdateDto());

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task DeleteRoute_GeeftNoContentBijSucces()
    {
        var service = new FakeRouteService();
        var controller = new RouteController(service);

        var resultaat = await controller.DeleteRoute(1);

        Assert.IsType<NoContentResult>(resultaat);
        Assert.Equal(1, service.DeleteAanroepen);
    }

    [Fact]
    public async Task DeleteRoute_GeeftNotFoundAlsRouteNietBestaat()
    {
        var service = new FakeRouteService
        {
            Fout = new InvalidOperationException("Route not found")
        };

        var controller = new RouteController(service);

        var resultaat = await controller.DeleteRoute(999);

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    [Fact]
    public void CreateEnWijzigEnVerwijderZijnAlleenVoorzitter()
    {
        var methoden = new[]
        {
            typeof(RouteController).GetMethod(nameof(RouteController.CreateRoute))!,
            typeof(RouteController).GetMethod(nameof(RouteController.UpdateRoute))!,
            typeof(RouteController).GetMethod(nameof(RouteController.DeleteRoute))!
        };

        foreach (var methode in methoden)
        {
            var attribuut = methode
                .GetCustomAttributes(
                    typeof(Microsoft.AspNetCore.Authorization.AuthorizeAttribute),
                    true
                )
                .Cast<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>()
                .Single();

            Assert.Equal("Voorzitter", attribuut.Roles);
        }
    }

    [Fact]
    public void GetEndpointsZijnAnoniemToegankelijk()
    {
        var methoden = new[]
        {
            typeof(RouteController).GetMethod(nameof(RouteController.GetRoutes))!,
            typeof(RouteController).GetMethod(nameof(RouteController.GetRoute))!
        };

        foreach (var methode in methoden)
        {
            Assert.NotNull(
                methode.GetCustomAttributes(
                    typeof(Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute),
                    true
                ).SingleOrDefault()
            );
        }
    }
}
