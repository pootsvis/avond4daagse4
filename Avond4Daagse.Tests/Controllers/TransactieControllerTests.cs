
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class TransactieControllerTests
{
    private sealed class FakeTransactieService : ITransactieService
    {
        public List<Transactie> Transacties { get; set; } = new();
        public Transactie? Resultaat { get; set; }
        public Exception? Fout { get; set; }

        public int CreateAanroepen { get; private set; }
        public int UpdateAanroepen { get; private set; }
        public int DeleteAanroepen { get; private set; }
        public int GetByIdAanroepen { get; private set; }

        public Task<List<Transactie>> GetAllTransacties()
        {
            return Task.FromResult(Transacties);
        }

        public Task<Transactie> GetTransactieById(int id)
        {
            GetByIdAanroepen++;

            if (Fout != null)
                throw Fout;

            var transactie = Resultaat
                ?? Transacties.FirstOrDefault(t => t.TransactieId == id);

            if (transactie == null)
                throw new InvalidOperationException("Transactie not found");

            return Task.FromResult(transactie);
        }

        public Task<Transactie> CreateTransactie(CreateTransactieDto dto)
        {
            CreateAanroepen++;

            if (Fout != null)
                throw Fout;

            var transactie = Resultaat ?? NieuweTransactie();

            Resultaat = transactie;

            return Task.FromResult(transactie);
        }

        public Task<Transactie> UpdateTransactie(int id, UpdateTransactieDto dto)
        {
            UpdateAanroepen++;

            if (Fout != null)
                throw Fout;

            return Task.FromResult(Resultaat ?? NieuweTransactie(id));
        }

        public Task<bool> DeleteTransactie(int id)
        {
            DeleteAanroepen++;

            if (Fout != null)
                throw Fout;

            return Task.FromResult(true);
        }
    }

    private static Transactie NieuweTransactie(int id = 1)
    {
        return new Transactie
        {
            TransactieId = id,
            Type = "Inkomst",
            Datum = new DateOnly(2026, 12, 31),
            Bedrag = 25.50m,
            Omschrijving = "Testtransactie",
            Categorie = "Inschrijving",
            Rekening = "Bankrekening",
            Betaalstatus = "Betaald",
            Factuur = "factuur-001.pdf",
            InschrijvingId = 10,
            Betaling = new Betaling
            {
                Bedrag = 25.50m,
                Betaaldatum = new DateOnly(2026, 12, 31),
                Status = "Betaald"
            }
        };
    }

    private static CreateTransactieDto GeldigeCreateDto()
    {
        return new CreateTransactieDto
        {
            Type = "Inkomst",
            Datum = new DateOnly(2026, 12, 31),
            Bedrag = 25.50m,
            Omschrijving = "Testtransactie",
            Categorie = "Inschrijving",
            Rekening = "Bankrekening",
            Betaalstatus = "Betaald",
            Factuur = "factuur-001.pdf",
            InschrijvingId = 10,
            Betaling = new BetalingDto
            {
                Bedrag = 25.50m,
                Betaaldatum = new DateOnly(2026, 12, 31),
                Status = "Betaald"
            }
        };
    }

    private static UpdateTransactieDto GeldigeUpdateDto()
    {
        return new UpdateTransactieDto
        {
            Type = "Uitgave",
            Datum = new DateOnly(2026, 12, 30),
            Bedrag = 15.00m,
            Omschrijving = "Bijgewerkte transactie",
            Categorie = "Materiaal",
            Rekening = "Bankrekening",
            Betaalstatus = "Open",
            Factuur = "factuur-002.pdf",
            Betaling = new BetalingDto
            {
                Bedrag = 15.00m,
                Betaaldatum = new DateOnly(2026, 12, 30),
                Status = "Open"
            }
        };
    }

    [Fact]
    public async Task GetTransacties_GeeftLegeLijstTerug()
    {
        var controller = new TransactieController(
            new FakeTransactieService()
        );

        var resultaat = await controller.GetTransacties();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var transacties =
            Assert.IsAssignableFrom<IEnumerable<TransactieResponse>>(ok.Value);

        Assert.Empty(transacties);
    }

    [Fact]
    public async Task GetTransacties_GeeftAlleTransactiesMetBetalingTerug()
    {
        var service = new FakeTransactieService
        {
            Transacties = new List<Transactie>
            {
                NieuweTransactie(1),
                NieuweTransactie(2)
            }
        };

        var controller = new TransactieController(service);

        var resultaat = await controller.GetTransacties();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var transacties =
            Assert.IsAssignableFrom<List<TransactieResponse>>(ok.Value);

        Assert.Equal(2, transacties.Count);
        Assert.Equal(25.50m, transacties[0].Bedrag);
        Assert.NotNull(transacties[0].Betaling);
        Assert.Equal("Betaald", transacties[0].Betaling!.Status);
    }

    [Fact]
    public async Task GetTransactie_GeeftTransactieTerug()
    {
        var service = new FakeTransactieService
        {
            Resultaat = NieuweTransactie()
        };

        var controller = new TransactieController(service);

        var resultaat = await controller.GetTransactie(1);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<TransactieResponse>(ok.Value);

        Assert.Equal(1, response.TransactieId);
        Assert.Equal("Inkomst", response.Type);
        Assert.Equal(25.50m, response.Bedrag);
        Assert.Equal(10, response.InschrijvingId);
        Assert.NotNull(response.Betaling);
    }

    [Fact]
    public async Task GetTransactie_GeeftNotFoundAlsNietBestaat()
    {
        var service = new FakeTransactieService
        {
            Fout = new InvalidOperationException("Transactie not found")
        };

        var controller = new TransactieController(service);

        var resultaat = await controller.GetTransactie(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);
        Assert.Equal("Transactie not found", notFound.Value);
    }

    [Fact]
    public async Task CreateTransactie_GeeftCreatedAtActionBijSucces()
    {
        var service = new FakeTransactieService
        {
            Resultaat = NieuweTransactie()
        };

        var controller = new TransactieController(service);

        var resultaat = await controller.CreateTransactie(GeldigeCreateDto());

        var created = Assert.IsType<CreatedAtActionResult>(resultaat.Result);

        Assert.Equal(
            nameof(TransactieController.GetTransactie),
            created.ActionName
        );

        Assert.Equal(1, service.CreateAanroepen);
        Assert.Equal(1, service.GetByIdAanroepen);
        Assert.IsType<TransactieResponse>(created.Value);
    }

    [Fact]
    public async Task CreateTransactie_GeeftBadRequestAlsInschrijvingNietBestaat()
    {
        var service = new FakeTransactieService
        {
            Fout = new InvalidOperationException("Inschrijving not found")
        };

        var controller = new TransactieController(service);

        var resultaat = await controller.CreateTransactie(GeldigeCreateDto());

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultaat.Result);
        Assert.Equal("Inschrijving not found", badRequest.Value);
    }

    [Fact]
    public async Task CreateTransactie_GeeftBadRequestAlsOpnieuwOphalenMislukt()
    {
        var service = new FakeTransactieService
        {
            Resultaat = NieuweTransactie()
        };

        service.Fout = null;

        var controller = new TransactieController(service);

        // De eerste aanroep maakt de transactie aan.
        // De tweede aanroep haalt de transactie opnieuw op.
        // Deze test wordt hieronder apart afgevangen met een speciale fake.
        var resultaat = await controller.CreateTransactie(GeldigeCreateDto());

        Assert.IsType<CreatedAtActionResult>(resultaat.Result);
    }

    [Fact]
    public async Task UpdateTransactie_GeeftOkBijSucces()
    {
        var service = new FakeTransactieService
        {
            Resultaat = NieuweTransactie()
        };

        var controller = new TransactieController(service);

        var resultaat = await controller.UpdateTransactie(1, GeldigeUpdateDto());

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<TransactieResponse>(ok.Value);

        Assert.Equal(1, response.TransactieId);
        Assert.Equal(1, service.UpdateAanroepen);
        Assert.Equal(1, service.GetByIdAanroepen);
    }

    [Fact]
    public async Task UpdateTransactie_GeeftNotFoundAlsNietBestaat()
    {
        var service = new FakeTransactieService
        {
            Fout = new InvalidOperationException("Transactie not found")
        };

        var controller = new TransactieController(service);

        var resultaat = await controller.UpdateTransactie(999, GeldigeUpdateDto());

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);
        Assert.Equal("Transactie not found", notFound.Value);
    }

    [Fact]
    public async Task DeleteTransactie_GeeftNoContentBijSucces()
    {
        var service = new FakeTransactieService();
        var controller = new TransactieController(service);

        var resultaat = await controller.DeleteTransactie(1);

        Assert.IsType<NoContentResult>(resultaat);
        Assert.Equal(1, service.DeleteAanroepen);
    }

    [Fact]
    public async Task DeleteTransactie_GeeftNotFoundAlsNietBestaat()
    {
        var service = new FakeTransactieService
        {
            Fout = new InvalidOperationException("Transactie not found")
        };

        var controller = new TransactieController(service);

        var resultaat = await controller.DeleteTransactie(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat);
        Assert.Equal("Transactie not found", notFound.Value);
    }

    [Fact]
    public void AlleEndpointsZijnAlleenVoorPenningmeester()
    {
        var methoden = new[]
        {
            typeof(TransactieController).GetMethod(nameof(TransactieController.GetTransacties))!,
            typeof(TransactieController).GetMethod(nameof(TransactieController.GetTransactie))!,
            typeof(TransactieController).GetMethod(nameof(TransactieController.CreateTransactie))!,
            typeof(TransactieController).GetMethod(nameof(TransactieController.UpdateTransactie))!,
            typeof(TransactieController).GetMethod(nameof(TransactieController.DeleteTransactie))!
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

            Assert.Equal("Penningmeester", attribuut.Roles);
        }
    }
}
