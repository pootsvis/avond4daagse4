using avond4daagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class GebruikerControllerTests
{
    private readonly FakeGebruikerService _service = new();

    private GebruikerController MaakController()
    {
        return new GebruikerController(_service);
    }

    [Fact]
    public async Task GetGebruikers_GeeftOk()
    {
        var controller = MaakController();

        var resultaat = await controller.GetGebruikers();

        var ok = Assert.IsType<OkObjectResult>(
            resultaat.Result);

        var gebruikers = Assert.IsType<List<GebruikerResponse>>(
            ok.Value);

        Assert.Single(gebruikers);
        Assert.Equal("Test", gebruikers[0].Naam);
    }

    [Fact]
    public async Task GetGebruiker_Bestaand_GeeftOk()
    {
        var controller = MaakController();

        var resultaat = await controller.GetGebruiker(1);

        var ok = Assert.IsType<OkObjectResult>(
            resultaat.Result);

        var gebruiker = Assert.IsType<GebruikerResponse>(
            ok.Value);

        Assert.Equal(1, gebruiker.GebruikerId);
    }

    [Fact]
    public async Task GetGebruiker_Onbekend_GeeftNotFound()
    {
        var controller = MaakController();

        var resultaat = await controller.GetGebruiker(99);

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task CreateGebruiker_Geldig_GeeftCreated()
    {
        var controller = MaakController();

        var resultaat = await controller.CreateGebruiker(
            new CreateGebruikerDto
            {
                Naam = "Nieuw",
                Email = "nieuw@test.nl",
                Wachtwoord = "Test12345"
            });

        var created = Assert.IsType<CreatedAtActionResult>(
            resultaat.Result);

        var gebruiker = Assert.IsType<GebruikerResponse>(
            created.Value);

        Assert.Equal("Nieuw", gebruiker.Naam);
    }

    [Fact]
    public async Task CreateGebruiker_Fout_GeeftBadRequest()
    {
        _service.FoutBijCreate = true;
        var controller = MaakController();

        var resultaat = await controller.CreateGebruiker(
            new CreateGebruikerDto());

        Assert.IsType<BadRequestObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task CreateGebruiker_OphalenMislukt_GeeftBadRequest()
    {
        _service.FoutBijOphalen = true;
        var controller = MaakController();

        var resultaat = await controller.CreateGebruiker(
            new CreateGebruikerDto());

        Assert.IsType<BadRequestObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task UpdateGebruiker_Geldig_GeeftOk()
    {
        var controller = MaakController();

        var resultaat = await controller.UpdateGebruiker(
            1, new UpdateGebruikerDto
            {
                Naam = "Gewijzigd",
                Email = "gewijzigd@test.nl"
            });

        var ok = Assert.IsType<OkObjectResult>(
            resultaat.Result);

        var gebruiker = Assert.IsType<GebruikerResponse>(
            ok.Value);

        Assert.Equal("Gewijzigd", gebruiker.Naam);
    }

    [Fact]
    public async Task UpdateGebruiker_Onbekend_GeeftNotFound()
    {
        var controller = MaakController();

        var resultaat = await controller.UpdateGebruiker(
            99, new UpdateGebruikerDto());

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task UpdateGebruiker_OphalenMislukt_GeeftNotFound()
    {
        _service.FoutBijOphalen = true;
        var controller = MaakController();

        var resultaat = await controller.UpdateGebruiker(
            1, new UpdateGebruikerDto());

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task DeleteGebruiker_Geldig_GeeftNoContent()
    {
        var controller = MaakController();

        var resultaat = await controller.DeleteGebruiker(1);

        Assert.IsType<NoContentResult>(resultaat);
    }

    [Fact]
    public async Task DeleteGebruiker_Onbekend_GeeftNotFound()
    {
        var controller = MaakController();

        var resultaat = await controller.DeleteGebruiker(99);

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    private class FakeGebruikerService : IGebruikerService
    {
        public bool FoutBijCreate { get; set; }
        public bool FoutBijOphalen { get; set; }

        private Gebruiker _gebruiker = new()
        {
            GebruikerId = 1,
            Naam = "Test",
            Email = "test@test.nl"
        };

        public Task<List<Gebruiker>> GetAllGebruikers()
        {
            return Task.FromResult(
                new List<Gebruiker> { _gebruiker });
        }

        public Task<Gebruiker> GetGebruikerById(int id)
        {
            if (id != 1 || FoutBijOphalen)
                throw new InvalidOperationException("Niet gevonden");

            return Task.FromResult(_gebruiker);
        }

        public Task<Gebruiker> CreateGebruiker(CreateGebruikerDto dto)
        {
            if (FoutBijCreate)
                throw new InvalidOperationException("Fout");

            _gebruiker = new Gebruiker
            {
                GebruikerId = 1,
                Naam = dto.Naam,
                Email = dto.Email
            };

            return Task.FromResult(_gebruiker);
        }

        public Task<Gebruiker> UpdateGebruiker(
            int id, UpdateGebruikerDto dto)
        {
            if (id != 1)
                throw new InvalidOperationException("Niet gevonden");

            _gebruiker.Naam = dto.Naam;
            _gebruiker.Email = dto.Email;

            return Task.FromResult(_gebruiker);
        }

        public Task<bool> DeleteGebruiker(int id)
        {
            if (id != 1)
                throw new InvalidOperationException("Niet gevonden");

            return Task.FromResult(true);
        }

        public Task<Gebruiker> ValidateLogin(
            string email, string wachtwoord)
        {
            throw new NotImplementedException();
        }

        public Task<Gebruiker> Register(RegisterDto dto)
        {
            throw new NotImplementedException();
        }
    }
}