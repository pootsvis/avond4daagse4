using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class ContactVraagControllerTests
{
    [Fact]
    public async Task GetContactvragen_GeeftAlleContactvragenTerug()
    {
        var service = new FakeContactvraagService();
        var controller = new ContactVraagController(service);

        var resultaat = await controller.GetContactvragen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsType<List<ContactvraagResponse>>(ok.Value);

        Assert.Single(lijst);
        Assert.Equal("Test", lijst[0].Voornaam);
    }

    [Fact]
    public async Task GetContactvraag_BestaandeVraag_GeeftVraagTerug()
    {
        var service = new FakeContactvraagService();
        var controller = new ContactVraagController(service);

        var resultaat = await controller.GetContactvraag(1);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<ContactvraagResponse>(ok.Value);

        Assert.Equal(1, response.ContactvraagId);
        Assert.Equal("Test", response.Voornaam);
    }

    [Fact]
    public async Task GetContactvraag_NietBestaandeVraag_GeeftNotFound()
    {
        var service = new FakeContactvraagService
        {
            FoutBijOphalen = true
        };

        var controller = new ContactVraagController(service);

        var resultaat = await controller.GetContactvraag(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);
        Assert.Equal("Contactvraag niet gevonden.", notFound.Value);
    }

    [Fact]
    public async Task CreateContactvraag_GeldigeVraag_GeeftCreated()
    {
        var service = new FakeContactvraagService();
        var controller = new ContactVraagController(service);

        var dto = new CreateContactvraagDto
        {
            Voornaam = "Nieuwe",
            Achternaam = "Bezoeker",
            Email = "nieuw@test.nl",
            Onderwerp = "Vraag",
            Bericht = "Mijn vraag."
        };

        var resultaat = await controller.CreateContactvraag(dto);

        var created = Assert.IsType<CreatedAtActionResult>(resultaat.Result);
        var response = Assert.IsType<ContactvraagResponse>(created.Value);

        Assert.Equal(1, response.ContactvraagId);
        Assert.Equal("Nieuwe", response.Voornaam);
        Assert.Equal(nameof(ContactVraagController.GetContactvraag), created.ActionName);
    }

    [Fact]
    public async Task CreateContactvraag_ServiceFout_GeeftBadRequest()
    {
        var service = new FakeContactvraagService
        {
            FoutBijAanmaken = true
        };

        var controller = new ContactVraagController(service);

        var resultaat = await controller.CreateContactvraag(
            new CreateContactvraagDto()
        );

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultaat.Result);

        Assert.Equal("Ongeldige contactvraag.", badRequest.Value);
    }

    [Fact]
    public async Task UpdateContactvraag_GeldigeUpdate_GeeftBijgewerkteVraag()
    {
        var service = new FakeContactvraagService();
        var controller = new ContactVraagController(service);

        var dto = new UpdateContactvraagDto
        {
            Status = "Beantwoord",
            Conceptreactie = "Bedankt voor uw vraag."
        };

        var resultaat = await controller.UpdateContactvraag(1, dto);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<ContactvraagResponse>(ok.Value);

        Assert.Equal(1, response.ContactvraagId);
        Assert.Equal("Beantwoord", response.Status);
    }

    [Fact]
    public async Task UpdateContactvraag_UpdateGeeftFout_GeeftNotFound()
    {
        var service = new FakeContactvraagService
        {
            FoutBijUpdaten = true
        };

        var controller = new ContactVraagController(service);

        var resultaat = await controller.UpdateContactvraag(
            999,
            new UpdateContactvraagDto()
        );

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task UpdateContactvraag_OphalenNaUpdateGeeftFout_GeeftNotFound()
    {
        var service = new FakeContactvraagService
        {
            FoutBijOphalenNaUpdate = true
        };

        var controller = new ContactVraagController(service);

        var resultaat = await controller.UpdateContactvraag(
            1,
            new UpdateContactvraagDto
            {
                Status = "Beantwoord"
            }
        );

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task DeleteContactvraag_Geslaagd_GeeftNoContent()
    {
        var service = new FakeContactvraagService();
        var controller = new ContactVraagController(service);

        var resultaat = await controller.DeleteContactvraag(1);

        Assert.IsType<NoContentResult>(resultaat);
    }

    [Fact]
    public async Task DeleteContactvraag_NietBestaandeVraag_GeeftNotFound()
    {
        var service = new FakeContactvraagService
        {
            FoutBijVerwijderen = true
        };

        var controller = new ContactVraagController(service);

        var resultaat = await controller.DeleteContactvraag(999);

        Assert.IsType<NotFoundObjectResult>(resultaat);
    }

    private class FakeContactvraagService : IContactvraagService
{
    public bool FoutBijOphalen { get; set; }
    public bool FoutBijAanmaken { get; set; }
    public bool FoutBijUpdaten { get; set; }
    public bool FoutBijOphalenNaUpdate { get; set; }
    public bool FoutBijVerwijderen { get; set; }

    private Contactvraag? _contactvraag;

    private Contactvraag MaakContactvraag()
    {
        return new Contactvraag
        {
            ContactvraagId = 1,
            Voornaam = "Test",
            Achternaam = "Gebruiker",
            Email = "test@test.nl",
            Onderwerp = "Testonderwerp",
            Bericht = "Testbericht",
            Datum = new DateOnly(2026, 12, 31),
            Status = "Nieuw"
        };
    }

    public Task<List<Contactvraag>> GetAllContactvragen()
    {
        return Task.FromResult(new List<Contactvraag>
        {
            _contactvraag ?? MaakContactvraag()
        });
    }

    public Task<Contactvraag> GetContactvraagById(int id)
    {
        if (FoutBijOphalen || FoutBijOphalenNaUpdate)
        {
            throw new InvalidOperationException(
                "Contactvraag niet gevonden."
            );
        }

        return Task.FromResult(_contactvraag ?? MaakContactvraag());
    }

    public Task<Contactvraag> CreateContactvraag(
        CreateContactvraagDto contactvraagDto
    )
    {
        if (FoutBijAanmaken)
        {
            throw new InvalidOperationException(
                "Ongeldige contactvraag."
            );
        }

        _contactvraag = new Contactvraag
        {
            ContactvraagId = 1,
            Voornaam = contactvraagDto.Voornaam,
            Achternaam = contactvraagDto.Achternaam,
            Email = contactvraagDto.Email,
            Onderwerp = contactvraagDto.Onderwerp,
            Bericht = contactvraagDto.Bericht,
            Datum = new DateOnly(2026, 12, 31),
            Status = "Nieuw"
        };

        return Task.FromResult(_contactvraag);
    }

    public Task<Contactvraag> UpdateContactvraag(
        int id,
        UpdateContactvraagDto contactvraagDto
    )
    {
        if (FoutBijUpdaten)
        {
            throw new InvalidOperationException(
                "Contactvraag niet gevonden."
            );
        }

        var vraag = _contactvraag ?? MaakContactvraag();

        vraag.Status = contactvraagDto.Status;
        vraag.Conceptreactie = contactvraagDto.Conceptreactie;
        vraag.GebruikerId = contactvraagDto.GebruikerId;

        _contactvraag = vraag;

        return Task.FromResult(vraag);
    }

    public Task<bool> DeleteContactvraag(int id)
    {
        if (FoutBijVerwijderen)
        {
            throw new InvalidOperationException(
                "Contactvraag niet gevonden."
            );
        }

        _contactvraag = null;

        return Task.FromResult(true);
    }
}
}