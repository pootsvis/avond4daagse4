using avond4daagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class RechtControllerTests
{
    private readonly FakeRechtService _service = new();

    [Fact]
    public async Task GetRechten_GeeftOk()
    {
        var controller = new RechtController(_service);

        var resultaat = await controller.GetRechten();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var rechten = Assert.IsType<List<RechtResponse>>(ok.Value);

        Assert.Single(rechten);
        Assert.Equal("Testrecht", rechten[0].Naam);
    }

    [Fact]
    public async Task GetRecht_Bestaand_GeeftOk()
    {
        var controller = new RechtController(_service);

        var resultaat = await controller.GetRecht(1);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var recht = Assert.IsType<RechtResponse>(ok.Value);

        Assert.Equal(1, recht.RechtId);
    }

    [Fact]
    public async Task GetRecht_Onbekend_GeeftNotFound()
    {
        var controller = new RechtController(_service);

        var resultaat = await controller.GetRecht(99);

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task CreateRecht_Geldig_GeeftCreated()
    {
        var controller = new RechtController(_service);

        var resultaat = await controller.CreateRecht(
            new CreateRechtDto());

        var created = Assert.IsType<CreatedAtActionResult>(
            resultaat.Result);

        Assert.IsType<RechtResponse>(created.Value);
    }

    [Fact]
    public async Task CreateRecht_Fout_GeeftBadRequest()
    {
        _service.GeeftFout = true;
        var controller = new RechtController(_service);

        var resultaat = await controller.CreateRecht(
            new CreateRechtDto());

        Assert.IsType<BadRequestObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task UpdateRecht_Geldig_GeeftOk()
    {
        var controller = new RechtController(_service);

        var resultaat = await controller.UpdateRecht(
            1, new UpdateRechtDto());

        Assert.IsType<OkObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task UpdateRecht_Onbekend_GeeftNotFound()
    {
        var controller = new RechtController(_service);

        var resultaat = await controller.UpdateRecht(
            99, new UpdateRechtDto());

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task DeleteRecht_Geldig_GeeftNoContent()
    {
        var controller = new RechtController(_service);

        var resultaat = await controller.DeleteRecht(1);

        Assert.IsType<NoContentResult>(resultaat);
    }

    [Fact]
    public async Task DeleteRecht_Onbekend_GeeftNotFound()
    {
        var controller = new RechtController(_service);

        var resultaat = await controller.DeleteRecht(99);

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    private class FakeRechtService : IRechtService
    {
        public bool GeeftFout { get; set; }

        private readonly Recht _recht = new()
        {
            RechtId = 1,
            Naam = "Testrecht"
        };

        public Task<List<Recht>> GetAllRechten()
        {
            return Task.FromResult(new List<Recht> { _recht });
        }

        public Task<Recht> GetRechtById(int id)
        {
            if (id != 1 || GeeftFout)
                throw new InvalidOperationException("Niet gevonden");

            return Task.FromResult(_recht);
        }

        public Task<Recht> CreateRecht(CreateRechtDto dto)
        {
            if (GeeftFout)
                throw new InvalidOperationException("Fout");

            return Task.FromResult(_recht);
        }

        public Task<Recht> UpdateRecht(int id, UpdateRechtDto dto)
        {
            return GetRechtById(id);
        }

        public Task<bool> DeleteRecht(int id)
        {
            if (id != 1 || GeeftFout)
                throw new InvalidOperationException("Niet gevonden");

            return Task.FromResult(true);
        }
    }
}