using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class SponsorControllerTests
{
    private readonly FakeSponsorService _service = new();

    [Fact]
    public async Task GetSponsors_GeeftOk()
    {
        var controller = new SponsorController(_service);

        var resultaat = await controller.GetSponsors();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var sponsors = Assert.IsType<List<SponsorResponse>>(ok.Value);

        Assert.Single(sponsors);
        Assert.Equal("Test sponsor", sponsors[0].Naam);
    }

    [Fact]
    public async Task GetSponsor_Bestaand_GeeftOk()
    {
        var controller = new SponsorController(_service);

        var resultaat = await controller.GetSponsor(1);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var sponsor = Assert.IsType<SponsorResponse>(ok.Value);

        Assert.Equal(1, sponsor.SponsorId);
    }

    [Fact]
    public async Task GetSponsor_Onbekend_GeeftNotFound()
    {
        var controller = new SponsorController(_service);

        var resultaat = await controller.GetSponsor(99);

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task CreateSponsor_Geldig_GeeftCreated()
    {
        var controller = new SponsorController(_service);

        var resultaat = await controller.CreateSponsor(
            new CreateSponsorDto());

        var created = Assert.IsType<CreatedAtActionResult>(
            resultaat.Result);

        Assert.IsType<SponsorResponse>(created.Value);
    }

    [Fact]
    public async Task CreateSponsor_Fout_GeeftBadRequest()
    {
        _service.GeeftFout = true;
        var controller = new SponsorController(_service);

        var resultaat = await controller.CreateSponsor(
            new CreateSponsorDto());

        Assert.IsType<BadRequestObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task UpdateSponsor_Geldig_GeeftOk()
    {
        var controller = new SponsorController(_service);

        var resultaat = await controller.UpdateSponsor(
            1, new UpdateSponsorDto());

        Assert.IsType<OkObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task UpdateSponsor_Onbekend_GeeftNotFound()
    {
        var controller = new SponsorController(_service);

        var resultaat = await controller.UpdateSponsor(
            99, new UpdateSponsorDto());

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task DeleteSponsor_Geldig_GeeftNoContent()
    {
        var controller = new SponsorController(_service);

        var resultaat = await controller.DeleteSponsor(1);

        Assert.IsType<NoContentResult>(resultaat);
    }

    [Fact]
    public async Task DeleteSponsor_Onbekend_GeeftNotFound()
    {
        var controller = new SponsorController(_service);

        var resultaat = await controller.DeleteSponsor(99);

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    private class FakeSponsorService : ISponsorService
    {
        public bool GeeftFout { get; set; }

        private readonly Sponsor _sponsor = new()
        {
            SponsorId = 1,
            Naam = "Test sponsor"
        };

        public Task<List<Sponsor>> GetAllSponsors()
        {
            return Task.FromResult(new List<Sponsor> { _sponsor });
        }

        public Task<Sponsor> GetSponsorById(int id)
        {
            if (id != 1 || GeeftFout)
                throw new InvalidOperationException("Niet gevonden");

            return Task.FromResult(_sponsor);
        }

        public Task<Sponsor> CreateSponsor(CreateSponsorDto dto)
        {
            if (GeeftFout)
                throw new InvalidOperationException("Fout");

            return Task.FromResult(_sponsor);
        }

        public Task<Sponsor> UpdateSponsor(int id, UpdateSponsorDto dto)
        {
            return GetSponsorById(id);
        }

        public Task<bool> DeleteSponsor(int id)
        {
            if (id != 1 || GeeftFout)
                throw new InvalidOperationException("Niet gevonden");

            return Task.FromResult(true);
        }
    }
}