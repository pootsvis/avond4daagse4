using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class RolControllerTests
{
    private readonly FakeRolService _service = new();

    [Fact]
    public async Task GetRollen_GeeftOk()
    {
        var controller = new RolController(_service);

        var resultaat = await controller.GetRollen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var rollen = Assert.IsType<List<RolResponse>>(ok.Value);

        Assert.Single(rollen);
        Assert.Equal("Docent", rollen[0].Naam);
    }

    [Fact]
    public async Task GetRol_Bestaand_GeeftOk()
    {
        var controller = new RolController(_service);

        var resultaat = await controller.GetRol(1);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var rol = Assert.IsType<RolResponse>(ok.Value);

        Assert.Equal(1, rol.RolId);
    }

    [Fact]
    public async Task GetRol_Onbekend_GeeftNotFound()
    {
        var controller = new RolController(_service);

        var resultaat = await controller.GetRol(99);

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task AssignRol_Geldig_GeeftOk()
    {
        var controller = new RolController(_service);

        var resultaat = await controller.AssignRol(1, 5);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var rol = Assert.IsType<RolResponse>(ok.Value);

        Assert.Equal(1, rol.RolId);
        Assert.Equal(5, _service.GebruikerId);
    }

    [Fact]
    public async Task AssignRol_OnbekendeRol_GeeftNotFound()
    {
        var controller = new RolController(_service);

        var resultaat = await controller.AssignRol(99, 5);

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task AssignRol_OnbekendeGebruiker_GeeftNotFound()
    {
        var controller = new RolController(_service);

        var resultaat = await controller.AssignRol(1, 99);

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    private class FakeRolService : IRolService
    {
        public int GebruikerId { get; set; }

        private readonly Rol _rol = new()
        {
            RolId = 1,
            Naam = "Docent"
        };

        public Task<List<Rol>> GetAllRollen()
        {
            return Task.FromResult(new List<Rol> { _rol });
        }

        public Task<Rol> GetRolById(int id)
        {
            if (id != 1)
                throw new InvalidOperationException("Rol niet gevonden");

            return Task.FromResult(_rol);
        }

        public Task<Rol> AssignRol(int rolId, int gebruikerId)
        {
            if (rolId != 1 || gebruikerId != 5)
                throw new InvalidOperationException("Niet gevonden");

            GebruikerId = gebruikerId;

            return Task.FromResult(_rol);
        }
    }
}