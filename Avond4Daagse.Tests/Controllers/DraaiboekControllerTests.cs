
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class DraaiboekControllerTests
{
    [Fact]
    public async Task GetDraaiboektaken_GeeftAlleTakenTerug()
    {
        var service = new FakeDraaiboektaakService();
        var controller = new DraaiboekController(service);

        var resultaat = await controller.GetDraaiboektaken();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsType<List<DraaiboektaakResponse>>(ok.Value);

        Assert.Single(lijst);
        Assert.Equal("Testtaak", lijst[0].Titel);
        Assert.Equal(10, lijst[0].GebruikerIds[0]);
    }

    [Fact]
    public async Task GetDraaiboektaak_BestaandeTaak_GeeftTaakTerug()
    {
        var service = new FakeDraaiboektaakService();
        var controller = new DraaiboekController(service);

        var resultaat = await controller.GetDraaiboektaak(1);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<DraaiboektaakResponse>(ok.Value);

        Assert.Equal(1, response.TaakId);
        Assert.Equal("Testtaak", response.Titel);
        Assert.Equal("Voorbereiding", response.Categorie);
    }

    [Fact]
    public async Task GetDraaiboektaak_NietBestaandeTaak_GeeftNotFound()
    {
        var service = new FakeDraaiboektaakService
        {
            FoutBijOphalen = true
        };

        var controller = new DraaiboekController(service);

        var resultaat = await controller.GetDraaiboektaak(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);

        Assert.Equal("Draaiboektaak not found", notFound.Value);
    }

    [Fact]
    public async Task CreateDraaiboektaak_GeldigeGegevens_GeeftCreated()
    {
        var service = new FakeDraaiboektaakService();
        var controller = new DraaiboekController(service);

        var resultaat = await controller.CreateDraaiboektaak(MaakCreateDto());

        var created = Assert.IsType<CreatedAtActionResult>(resultaat.Result);
        var response = Assert.IsType<DraaiboektaakResponse>(created.Value);

        Assert.Equal(1, response.TaakId);
        Assert.Equal("Nieuwe taak", response.Titel);
        Assert.Equal(nameof(DraaiboekController.GetDraaiboektaak), created.ActionName);
        Assert.Equal(10, response.GebruikerIds[0]);
        Assert.Equal(1, service.AantalKeerOphalen);
    }

    [Fact]
    public async Task CreateDraaiboektaak_ServiceGeeftFout_GeeftBadRequest()
    {
        var service = new FakeDraaiboektaakService
        {
            FoutBijAanmaken = true
        };

        var controller = new DraaiboekController(service);

        var resultaat = await controller.CreateDraaiboektaak(MaakCreateDto());

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultaat.Result);

        Assert.Equal("Gebruiker not found", badRequest.Value);
    }

    [Fact]
    public async Task CreateDraaiboektaak_OphalenNaAanmakenGeeftFout_GeeftBadRequest()
    {
        var service = new FakeDraaiboektaakService
        {
            FoutBijOphalenNaCreate = true
        };

        var controller = new DraaiboekController(service);

        var resultaat = await controller.CreateDraaiboektaak(MaakCreateDto());

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultaat.Result);

        Assert.Equal("Draaiboektaak not found", badRequest.Value);
    }

    [Fact]
    public async Task UpdateDraaiboektaak_GeldigeUpdate_GeeftBijgewerkteTaak()
    {
        var service = new FakeDraaiboektaakService();
        var controller = new DraaiboekController(service);

        var dto = new UpdateDraaiboektaakDto
        {
            Titel = "Gewijzigde taak",
            Beschrijving = "Nieuwe beschrijving",
            Datum = new DateOnly(2027, 5, 28),
            Categorie = "Tijdens",
            Status = "Bezig",
            Verantwoordelijke = "Nieuwe verantwoordelijke",
            GebruikerIds = new List<int> { 20 }
        };

        var resultaat = await controller.UpdateDraaiboektaak(1, dto);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<DraaiboektaakResponse>(ok.Value);

        Assert.Equal("Gewijzigde taak", response.Titel);
        Assert.Equal("Nieuwe beschrijving", response.Beschrijving);
        Assert.Equal("Tijdens", response.Categorie);
        Assert.Equal("Bezig", response.Status);
        Assert.Equal(20, response.GebruikerIds[0]);
    }

    [Fact]
    public async Task UpdateDraaiboektaak_UpdateGeeftFout_GeeftNotFound()
    {
        var service = new FakeDraaiboektaakService
        {
            FoutBijUpdaten = true
        };

        var controller = new DraaiboekController(service);

        var resultaat = await controller.UpdateDraaiboektaak(
            999,
            MaakUpdateDto()
        );

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);

        Assert.Equal("Draaiboektaak not found", notFound.Value);
    }

    [Fact]
    public async Task UpdateDraaiboektaak_OphalenNaUpdateGeeftFout_GeeftNotFound()
    {
        var service = new FakeDraaiboektaakService
        {
            FoutBijOphalenNaUpdate = true
        };

        var controller = new DraaiboekController(service);

        var resultaat = await controller.UpdateDraaiboektaak(
            1,
            MaakUpdateDto()
        );

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);

        Assert.Equal("Draaiboektaak not found", notFound.Value);
    }

    [Fact]
    public async Task DeleteDraaiboektaak_Geslaagd_GeeftNoContent()
    {
        var service = new FakeDraaiboektaakService();
        var controller = new DraaiboekController(service);

        var resultaat = await controller.DeleteDraaiboektaak(1);

        Assert.IsType<NoContentResult>(resultaat);
    }

    [Fact]
    public async Task DeleteDraaiboektaak_NietBestaandeTaak_GeeftNotFound()
    {
        var service = new FakeDraaiboektaakService
        {
            FoutBijVerwijderen = true
        };

        var controller = new DraaiboekController(service);

        var resultaat = await controller.DeleteDraaiboektaak(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat);

        Assert.Equal("Draaiboektaak not found", notFound.Value);
    }

    private static CreateDraaiboektaakDto MaakCreateDto()
    {
        return new CreateDraaiboektaakDto
        {
            Titel = "Nieuwe taak",
            Beschrijving = "Nieuwe beschrijving",
            Datum = new DateOnly(2027, 5, 28),
            Categorie = "Voorbereiding",
            Status = "Open",
            Verantwoordelijke = "Testpersoon",
            GebruikerIds = new List<int> { 10 }
        };
    }

    private static UpdateDraaiboektaakDto MaakUpdateDto()
    {
        return new UpdateDraaiboektaakDto
        {
            Titel = "Gewijzigde taak",
            Beschrijving = "Nieuwe beschrijving",
            Datum = new DateOnly(2027, 5, 28),
            Categorie = "Tijdens",
            Status = "Bezig",
            Verantwoordelijke = "Testpersoon",
            GebruikerIds = new List<int> { 20 }
        };
    }

    private class FakeDraaiboektaakService : IDraaiboektaakService
    {
        public bool FoutBijOphalen { get; set; }
        public bool FoutBijAanmaken { get; set; }
        public bool FoutBijOphalenNaCreate { get; set; }
        public bool FoutBijUpdaten { get; set; }
        public bool FoutBijOphalenNaUpdate { get; set; }
        public bool FoutBijVerwijderen { get; set; }

        public int AantalKeerOphalen { get; private set; }

        private Draaiboektaak? _taak;

        private Draaiboektaak MaakTaak()
        {
            return new Draaiboektaak
            {
                TaakId = 1,
                Titel = "Testtaak",
                Beschrijving = "Testbeschrijving",
                Datum = new DateOnly(2027, 5, 28),
                Categorie = "Voorbereiding",
                Status = "Open",
                Verantwoordelijke = "Testpersoon",
                GebruikerDraaiboektaken = new List<GebruikerDraaiboektaak>
                {
                    new() { GebruikerId = 10, TaakId = 1 }
                }
            };
        }

        public Task<List<Draaiboektaak>> GetAllDraaiboektaken()
        {
            return Task.FromResult(new List<Draaiboektaak>
            {
                _taak ?? MaakTaak()
            });
        }

        public Task<Draaiboektaak> GetDraaiboektaakById(int id)
        {
            AantalKeerOphalen++;

            if (FoutBijOphalen || FoutBijOphalenNaCreate || FoutBijOphalenNaUpdate)
                throw new InvalidOperationException("Draaiboektaak not found");

            return Task.FromResult(_taak ?? MaakTaak());
        }

        public Task<Draaiboektaak> CreateDraaiboektaak(
            CreateDraaiboektaakDto draaiboektaakDto
        )
        {
            if (FoutBijAanmaken)
            {
                throw new InvalidOperationException("Gebruiker not found");
            }

            _taak = new Draaiboektaak
            {
                TaakId = 1,
                Titel = draaiboektaakDto.Titel,
                Beschrijving = draaiboektaakDto.Beschrijving,
                Datum = draaiboektaakDto.Datum,
                Categorie = draaiboektaakDto.Categorie,
                Status = draaiboektaakDto.Status,
                Verantwoordelijke = draaiboektaakDto.Verantwoordelijke,
                GebruikerDraaiboektaken = draaiboektaakDto.GebruikerIds
                    .Distinct()
                    .Select(id => new GebruikerDraaiboektaak
                    {
                        GebruikerId = id,
                        TaakId = 1
                    })
                    .ToList()
            };

            return Task.FromResult(_taak);
        }

        public Task<Draaiboektaak> UpdateDraaiboektaak(
            int id,
            UpdateDraaiboektaakDto draaiboektaakDto
        )
        {
            if (FoutBijUpdaten)
            {
                throw new InvalidOperationException(
                    "Draaiboektaak not found"
                );
            }

            _taak = new Draaiboektaak
            {
                TaakId = id,
                Titel = draaiboektaakDto.Titel,
                Beschrijving = draaiboektaakDto.Beschrijving,
                Datum = draaiboektaakDto.Datum,
                Categorie = draaiboektaakDto.Categorie,
                Status = draaiboektaakDto.Status,
                Verantwoordelijke = draaiboektaakDto.Verantwoordelijke,
                GebruikerDraaiboektaken = draaiboektaakDto.GebruikerIds
                    .Distinct()
                    .Select(gebruikerId => new GebruikerDraaiboektaak
                    {
                        GebruikerId = gebruikerId,
                        TaakId = id
                    })
                    .ToList()
            };

            return Task.FromResult(_taak);
        }

        public Task<bool> DeleteDraaiboektaak(int id)
        {
            if (FoutBijVerwijderen)
            {
                throw new InvalidOperationException(
                    "Draaiboektaak not found"
                );
            }

            _taak = null;

            return Task.FromResult(true);
        }
    }
}
