
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class TaaktoewijzingControllerTests
{
    private sealed class FakeTaakToewijzingService : ITaakToewijzingService
    {
        public List<Taaktoewijzing> Toewijzingen { get; set; } = new();
        public Taaktoewijzing? ToewijzingResultaat { get; set; }
        public Exception? Fout { get; set; }

        public int CreateAanroepen { get; private set; }
        public int DeleteAanroepen { get; private set; }

        public Task<List<Taaktoewijzing>> GetAllTaaktoewijzingen()
        {
            return Task.FromResult(Toewijzingen);
        }

        public Task<Taaktoewijzing> GetTaaktoewijzingById(int id)
        {
            if (Fout != null)
                throw Fout;

            var resultaat = ToewijzingResultaat
                ?? Toewijzingen.FirstOrDefault(t => t.ToewijzingId == id);

            if (resultaat == null)
                throw new InvalidOperationException("Taaktoewijzing not found");

            return Task.FromResult(resultaat);
        }

        public Task<Taaktoewijzing> CreateTaaktoewijzing(
            CreateTaaktoewijzingDto dto)
        {
            CreateAanroepen++;

            if (Fout != null)
                throw Fout;

            var resultaat = ToewijzingResultaat ?? new Taaktoewijzing
            {
                ToewijzingId = 1,
                VrijwilligersId = dto.VrijwilligersId,
                TaakId = dto.TaakId
            };

            ToewijzingResultaat = resultaat;

            return Task.FromResult(resultaat);
        }

        public Task DeleteTaaktoewijzing(int id)
        {
            DeleteAanroepen++;

            if (Fout != null)
                throw Fout;

            return Task.CompletedTask;
        }
    }

    private static Taaktoewijzing NieuweToewijzing(int id = 1)
    {
        return new Taaktoewijzing
        {
            ToewijzingId = id,
            VrijwilligersId = 10,
            TaakId = 20
        };
    }

    private static CreateTaaktoewijzingDto GeldigeDto()
    {
        return new CreateTaaktoewijzingDto
        {
            VrijwilligersId = 10,
            TaakId = 20
        };
    }

    [Fact]
    public async Task GetTaaktoewijzingen_GeeftLegeLijstTerug()
    {
        var controller = new TaaktoewijzingController(
            new FakeTaakToewijzingService()
        );

        var resultaat = await controller.GetTaaktoewijzingen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsAssignableFrom<IEnumerable<TaaktoewijzingResponse>>(ok.Value);

        Assert.Empty(lijst);
    }

    [Fact]
    public async Task GetTaaktoewijzingen_GeeftAlleToewijzingenTerug()
    {
        var service = new FakeTaakToewijzingService
        {
            Toewijzingen = new List<Taaktoewijzing>
            {
                NieuweToewijzing(1),
                NieuweToewijzing(2)
            }
        };

        var controller = new TaaktoewijzingController(service);

        var resultaat = await controller.GetTaaktoewijzingen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsAssignableFrom<IEnumerable<TaaktoewijzingResponse>>(ok.Value);

        Assert.Equal(2, lijst.Count());
    }

    [Fact]
    public async Task GetTaaktoewijzing_GeeftToewijzingTerug()
    {
        var service = new FakeTaakToewijzingService
        {
            ToewijzingResultaat = NieuweToewijzing()
        };

        var controller = new TaaktoewijzingController(service);

        var resultaat = await controller.GetTaaktoewijzing(1);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<TaaktoewijzingResponse>(ok.Value);

        Assert.Equal(1, response.ToewijzingId);
        Assert.Equal(10, response.VrijwilligersId);
        Assert.Equal(20, response.TaakId);
    }

    [Fact]
    public async Task GetTaaktoewijzing_GeeftNotFoundAlsNietBestaat()
    {
        var service = new FakeTaakToewijzingService
        {
            Fout = new InvalidOperationException("Taaktoewijzing not found")
        };

        var controller = new TaaktoewijzingController(service);

        var resultaat = await controller.GetTaaktoewijzing(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);
        Assert.Equal("Taaktoewijzing not found", notFound.Value);
    }

    [Fact]
    public async Task CreateTaaktoewijzing_GeeftCreatedAtActionBijSucces()
    {
        var service = new FakeTaakToewijzingService();
        var controller = new TaaktoewijzingController(service);

        var resultaat = await controller.CreateTaaktoewijzing(GeldigeDto());

        var created = Assert.IsType<CreatedAtActionResult>(resultaat.Result);

        Assert.Equal(
            nameof(TaaktoewijzingController.GetTaaktoewijzing),
            created.ActionName
        );

        Assert.Equal(1, service.CreateAanroepen);
    }

    [Theory]
    [InlineData("Vrijwilliger not found")]
    [InlineData("Draaiboektaak not found")]
    public async Task CreateTaaktoewijzing_GeeftBadRequestBijOngeldigeRelatie(
        string foutmelding)
    {
        var service = new FakeTaakToewijzingService
        {
            Fout = new InvalidOperationException(foutmelding)
        };

        var controller = new TaaktoewijzingController(service);

        var resultaat = await controller.CreateTaaktoewijzing(GeldigeDto());

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultaat.Result);

        Assert.Equal(foutmelding, badRequest.Value);
    }

    [Fact]
    public async Task DeleteTaaktoewijzing_GeeftNoContentBijSucces()
    {
        var service = new FakeTaakToewijzingService();
        var controller = new TaaktoewijzingController(service);

        var resultaat = await controller.DeleteTaaktoewijzing(1);

        Assert.IsType<NoContentResult>(resultaat);
        Assert.Equal(1, service.DeleteAanroepen);
    }

    [Fact]
    public async Task DeleteTaaktoewijzing_GeeftNotFoundAlsNietBestaat()
    {
        var service = new FakeTaakToewijzingService
        {
            Fout = new InvalidOperationException("Taaktoewijzing not found")
        };

        var controller = new TaaktoewijzingController(service);

        var resultaat = await controller.DeleteTaaktoewijzing(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat);

        Assert.Equal("Taaktoewijzing not found", notFound.Value);
    }

    [Fact]
    public void GetEndpointsZijnToegankelijkVoorDeVijfRollen()
    {
        var methoden = new[]
        {
            typeof(TaaktoewijzingController).GetMethod(nameof(TaaktoewijzingController.GetTaaktoewijzingen))!,
            typeof(TaaktoewijzingController).GetMethod(nameof(TaaktoewijzingController.GetTaaktoewijzing))!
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

            Assert.Equal(
                "Voorzitter,Secretaris,Verkeersregelaars,Penningmeester,Vrijwilliger",
                attribuut.Roles
            );
        }
    }

    [Fact]
    public void CreateEnDeleteZijnAlleenVoorVoorzitterEnSecretaris()
    {
        var methoden = new[]
        {
            typeof(TaaktoewijzingController).GetMethod(nameof(TaaktoewijzingController.CreateTaaktoewijzing))!,
            typeof(TaaktoewijzingController).GetMethod(nameof(TaaktoewijzingController.DeleteTaaktoewijzing))!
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

            Assert.Equal("Voorzitter,Secretaris", attribuut.Roles);
        }
    }
}
