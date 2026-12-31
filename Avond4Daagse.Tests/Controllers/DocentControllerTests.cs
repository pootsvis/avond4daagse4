using System.Security.Claims;
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class DocentControllerTests
{
    [Fact]
    public async Task GetLeerlingen_GeldigeGebruiker_GeeftLeerlingenTerug()
    {
        var service = new FakeDocentService();
        var controller = MaakController(service, "15");

        var resultaat = await controller.GetLeerlingen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsType<List<DocentLeerlingResponse>>(ok.Value);

        Assert.Single(lijst);
        Assert.Equal(15, service.LaatstGebruikteGebruikerId);
        Assert.Equal("Leerling", lijst[0].Voornaam);
    }

    [Fact]
    public async Task GetLeerlingen_OngeldigeGebruikerId_GeeftUnauthorized()
    {
        var service = new FakeDocentService();
        var controller = MaakController(service, "geen-getal");

        var resultaat = await controller.GetLeerlingen();

        Assert.IsType<UnauthorizedResult>(resultaat.Result);
    }

    [Fact]
    public async Task GetLeerlingen_ServiceFout_GeeftBadRequest()
    {
        var service = new FakeDocentService
        {
            FoutBijLeerlingen = true
        };

        var controller = MaakController(service, "15");

        var resultaat = await controller.GetLeerlingen();

        var badRequest = Assert.IsType<BadRequestObjectResult>(
            resultaat.Result
        );

        Assert.Equal("Docent heeft geen school.", badRequest.Value);
    }

    [Fact]
    public async Task GetInschrijvingen_GeldigeGebruiker_GeeftInschrijvingenTerug()
    {
        var service = new FakeDocentService();
        var controller = MaakController(service, "15");

        var resultaat = await controller.GetInschrijvingen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsType<List<DocentInschrijvingResponse>>(ok.Value);

        Assert.Single(lijst);
        Assert.Equal(15, service.LaatstGebruikteGebruikerId);
        Assert.Equal(1, lijst[0].InschrijvingId);
    }

    [Fact]
    public async Task GetInschrijvingen_OngeldigeGebruikerId_GeeftUnauthorized()
    {
        var service = new FakeDocentService();
        var controller = MaakController(service, "ongeldig");

        var resultaat = await controller.GetInschrijvingen();

        Assert.IsType<UnauthorizedResult>(resultaat.Result);
    }

    [Fact]
    public async Task GetInschrijvingen_ServiceFout_GeeftBadRequest()
    {
        var service = new FakeDocentService
        {
            FoutBijInschrijvingen = true
        };

        var controller = MaakController(service, "15");

        var resultaat = await controller.GetInschrijvingen();

        var badRequest = Assert.IsType<BadRequestObjectResult>(
            resultaat.Result
        );

        Assert.Equal("Geen inschrijvingen beschikbaar.", badRequest.Value);
    }

    [Fact]
    public async Task CreateDocent_GeldigeGegevens_GeeftCreated()
    {
        var service = new FakeDocentService();
        var controller = MaakController(service, "15");

        var dto = new CreateDocentDto
        {
            Naam = "Nieuwe Docent",
            Email = "docent@test.nl",
            Wachtwoord = "Wachtwoord123",
            School = "Basisschool"
        };

        var resultaat = await controller.CreateDocent(dto);

        var created = Assert.IsType<ObjectResult>(resultaat.Result);
        var response = Assert.IsType<GebruikerResponse>(created.Value);

        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
        Assert.Equal("Nieuwe Docent", response.Naam);
        Assert.Equal("docent@test.nl", response.Email);
    }

    [Fact]
    public async Task CreateDocent_ServiceFout_GeeftBadRequest()
    {
        var service = new FakeDocentService
        {
            FoutBijAanmaken = true
        };

        var controller = MaakController(service, "15");

        var resultaat = await controller.CreateDocent(
            new CreateDocentDto
            {
                Naam = "Docent",
                Email = "docent@test.nl",
                Wachtwoord = "Wachtwoord123",
                School = "School"
            }
        );

        var badRequest = Assert.IsType<BadRequestObjectResult>(
            resultaat.Result
        );

        Assert.Equal("E-mailadres bestaat al.", badRequest.Value);
    }

    private static DocentController MaakController(
        FakeDocentService service,
        string? gebruikerId
    )
    {
        var controller = new DocentController(service);

        var claims = new List<Claim>();

        if (gebruikerId != null)
        {
            claims.Add(
                new Claim(ClaimTypes.NameIdentifier, gebruikerId)
            );
        }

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

    private class FakeDocentService : IDocentService
    {
        public bool FoutBijLeerlingen { get; set; }
        public bool FoutBijInschrijvingen { get; set; }
        public bool FoutBijAanmaken { get; set; }

        public int? LaatstGebruikteGebruikerId { get; private set; }

        public Task<List<DocentLeerlingResponse>> GetLeerlingen(
            int gebruikerId
        )
        {
            LaatstGebruikteGebruikerId = gebruikerId;

            if (FoutBijLeerlingen)
            {
                throw new InvalidOperationException(
                    "Docent heeft geen school."
                );
            }

            return Task.FromResult(new List<DocentLeerlingResponse>
            {
                new()
                {
                    DeelnemerId = 1,
                    Voornaam = "Leerling",
                    Achternaam = "Test",
                    Groep = "8A",
                    Geboortejaar = 2015
                }
            });
        }

        public Task<List<DocentInschrijvingResponse>> GetInschrijvingen(
            int gebruikerId
        )
        {
            LaatstGebruikteGebruikerId = gebruikerId;

            if (FoutBijInschrijvingen)
            {
                throw new InvalidOperationException(
                    "Geen inschrijvingen beschikbaar."
                );
            }

            return Task.FromResult(new List<DocentInschrijvingResponse>
            {
                new()
                {
                    InschrijvingId = 1,
                    Inschrijfdatum = new DateOnly(2026, 12, 31),
                    Status = "Ingeschreven",
                    EvenementId = 1,
                    AfstandKm = 5
                }
            });
        }

        public Task<Gebruiker> CreateDocent(CreateDocentDto docentDto)
        {
            if (FoutBijAanmaken)
            {
                throw new InvalidOperationException(
                    "E-mailadres bestaat al."
                );
            }

            return Task.FromResult(new Gebruiker
            {
                GebruikerId = 20,
                Naam = docentDto.Naam,
                Email = docentDto.Email,
                Wachtwoord = "hash",
                School = docentDto.School
            });
        }
    }
}