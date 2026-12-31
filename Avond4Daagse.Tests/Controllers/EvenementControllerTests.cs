
using avond4daagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class EvenementControllerTests
{
    [Fact]
    public async Task GetEvenementen_GeeftAlleEvenementenTerug()
    {
        var service = new FakeEvenementService();
        var controller = new EvenementController(service);

        var resultaat = await controller.GetEvenementen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsType<List<EvenementResponse>>(ok.Value);

        Assert.Single(lijst);
        Assert.Equal("Test evenement", lijst[0].Naam);
        Assert.Equal("Den Haag", lijst[0].Locatie);
        Assert.Equal("Testtaak", lijst[0].InzetSchema.Taak);
        Assert.Equal("Testbereikbaarheid", lijst[0].PraktischeInformatie.Bereikbaarheid);
        Assert.Contains(1, lijst[0].SponsorIds);
    }

    [Fact]
    public async Task GetEvenement_BestaandEvenement_GeeftOk()
    {
        var service = new FakeEvenementService();
        var controller = new EvenementController(service);

        var resultaat = await controller.GetEvenement(1);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<EvenementResponse>(ok.Value);

        Assert.Equal(1, response.EvenementId);
        Assert.Equal("Test evenement", response.Naam);
    }

    [Fact]
    public async Task GetEvenement_NietBestaandEvenement_GeeftNotFound()
    {
        var service = new FakeEvenementService
        {
            FoutBijOphalen = true
        };

        var controller = new EvenementController(service);

        var resultaat = await controller.GetEvenement(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);

        Assert.Equal("Evenement not found", notFound.Value);
    }

    [Fact]
    public async Task CreateEvenement_GeldigeGegevens_GeeftCreated()
    {
        var service = new FakeEvenementService();
        var controller = new EvenementController(service);

        var resultaat = await controller.CreateEvenement(MaakCreateDto());

        var created = Assert.IsType<CreatedAtActionResult>(resultaat.Result);
        var response = Assert.IsType<EvenementResponse>(created.Value);

        Assert.Equal(1, response.EvenementId);
        Assert.Equal("Nieuw evenement", response.Naam);
        Assert.Equal(nameof(EvenementController.GetEvenement), created.ActionName);
        Assert.Equal(1, service.AantalKeerOphalen);
    }

    [Fact]
    public async Task CreateEvenement_OphalenNaAanmakenGeeftFout_GooitException()
    {
        var service = new FakeEvenementService
        {
            FoutBijOphalenNaAanmaken = true
        };

        var controller = new EvenementController(service);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => controller.CreateEvenement(MaakCreateDto())
        );
    }

    [Fact]
    public async Task UpdateEvenement_GeldigeUpdate_GeeftOk()
    {
        var service = new FakeEvenementService();
        var controller = new EvenementController(service);

        var resultaat = await controller.UpdateEvenement(1, MaakUpdateDto());

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<EvenementResponse>(ok.Value);

        Assert.Equal("Gewijzigd evenement", response.Naam);
        Assert.Equal("Rotterdam", response.Locatie);
        Assert.Equal("Gewijzigde taak", response.InzetSchema.Taak);
        Assert.Equal("Nieuwe informatie", response.PraktischeInformatie.Deelnemersinformatie);
        Assert.Contains(2, response.SponsorIds);
    }

    [Fact]
    public async Task UpdateEvenement_UpdateGeeftFout_GeeftNotFound()
    {
        var service = new FakeEvenementService
        {
            FoutBijUpdaten = true
        };

        var controller = new EvenementController(service);

        var resultaat = await controller.UpdateEvenement(999, MaakUpdateDto());

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);

        Assert.Equal("Evenement not found", notFound.Value);
    }

    [Fact]
    public async Task UpdateEvenement_OphalenNaUpdateGeeftFout_GeeftNotFound()
    {
        var service = new FakeEvenementService
        {
            FoutBijOphalenNaUpdate = true
        };

        var controller = new EvenementController(service);

        var resultaat = await controller.UpdateEvenement(1, MaakUpdateDto());

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);

        Assert.Equal("Evenement not found", notFound.Value);
    }

    [Fact]
    public async Task DeleteEvenement_Geslaagd_GeeftNoContent()
    {
        var service = new FakeEvenementService();
        var controller = new EvenementController(service);

        var resultaat = await controller.DeleteEvenement(1);

        Assert.IsType<NoContentResult>(resultaat);
    }

    [Fact]
    public async Task DeleteEvenement_NietBestaandEvenement_GeeftNotFound()
    {
        var service = new FakeEvenementService
        {
            FoutBijVerwijderen = true
        };

        var controller = new EvenementController(service);

        var resultaat = await controller.DeleteEvenement(999);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat);

        Assert.Equal("Evenement not found", notFound.Value);
    }

    private static CreateEvenementDto MaakCreateDto()
    {
        return new CreateEvenementDto
        {
            Naam = "Nieuw evenement",
            Beschrijving = "Nieuwe beschrijving",
            Datum = new DateOnly(2027, 5, 28),
            Locatie = "Den Haag",
            InschrijvingGeopend = true,
            Publicatiestatus = "Gepubliceerd",
            InzetSchema = new InzetSchemaDto
            {
                Tijd = new TimeOnly(17, 0),
                Datum = new DateOnly(2027, 5, 28),
                Taak = "Nieuwe taak"
            },
            PraktischeInformatie = new PraktischeInformatieDto
            {
                Bereikbaarheid = "Nieuwe bereikbaarheid",
                Deelnemersinformatie = "Nieuwe informatie"
            },
            SponsorIds = new List<int> { 1, 2 }
        };
    }

    private static UpdateEvenementDto MaakUpdateDto()
    {
        return new UpdateEvenementDto
        {
            Naam = "Gewijzigd evenement",
            Beschrijving = "Gewijzigde beschrijving",
            Datum = new DateOnly(2027, 5, 29),
            Locatie = "Rotterdam",
            InschrijvingGeopend = false,
            Publicatiestatus = "Concept",
            InzetSchema = new InzetSchemaDto
            {
                Tijd = new TimeOnly(18, 0),
                Datum = new DateOnly(2027, 5, 29),
                Taak = "Gewijzigde taak"
            },
            PraktischeInformatie = new PraktischeInformatieDto
            {
                Bereikbaarheid = "Gewijzigde bereikbaarheid",
                Deelnemersinformatie = "Nieuwe informatie"
            },
            SponsorIds = new List<int> { 2, 3 }
        };
    }

    private class FakeEvenementService : IEvenementService
    {
        public bool FoutBijOphalen { get; set; }
        public bool FoutBijOphalenNaAanmaken { get; set; }
        public bool FoutBijUpdaten { get; set; }
        public bool FoutBijOphalenNaUpdate { get; set; }
        public bool FoutBijVerwijderen { get; set; }

        public int AantalKeerOphalen { get; private set; }

        private Evenement _evenement = MaakEvenement();

        private static Evenement MaakEvenement()
        {
            return new Evenement
            {
                EvenementId = 1,
                Naam = "Test evenement",
                Beschrijving = "Testbeschrijving",
                Datum = new DateOnly(2027, 5, 28),
                Locatie = "Den Haag",
                InschrijvingGeopend = true,
                Publicatiestatus = "Gepubliceerd",
                InzetSchema = new InzetSchema
                {
                    InzetSchemaId = 1,
                    Tijd = new TimeOnly(17, 0),
                    Datum = new DateOnly(2027, 5, 28),
                    Taak = "Testtaak"
                },
                PraktischeInformatie = new PraktischeInformatie
                {
                    PraktischeInformatieId = 1,
                    Bereikbaarheid = "Testbereikbaarheid",
                    Deelnemersinformatie = "Testinformatie"
                },
                EvenementSponsors = new List<EvenementSponsor>
                {
                    new() { EvenementId = 1, SponsorId = 1 }
                }
            };
        }

        public Task<List<Evenement>> GetAllEvenementen()
        {
            return Task.FromResult(new List<Evenement> { _evenement });
        }

        public Task<Evenement> GetEvenementById(int id)
        {
            AantalKeerOphalen++;

            if (FoutBijOphalen ||
                (FoutBijOphalenNaAanmaken && AantalKeerOphalen > 0) ||
                FoutBijOphalenNaUpdate)
            {
                throw new InvalidOperationException("Evenement not found");
            }

            return Task.FromResult(_evenement);
        }

        public Task<Evenement> CreateEvenement(CreateEvenementDto evenementDto)
        {
            _evenement = new Evenement
            {
                EvenementId = 1,
                Naam = evenementDto.Naam,
                Beschrijving = evenementDto.Beschrijving,
                Datum = evenementDto.Datum,
                Locatie = evenementDto.Locatie,
                InschrijvingGeopend = evenementDto.InschrijvingGeopend,
                Publicatiestatus = evenementDto.Publicatiestatus,
                InzetSchema = new InzetSchema
                {
                    InzetSchemaId = 1,
                    Tijd = evenementDto.InzetSchema.Tijd,
                    Datum = evenementDto.InzetSchema.Datum,
                    Taak = evenementDto.InzetSchema.Taak
                },
                PraktischeInformatie = new PraktischeInformatie
                {
                    PraktischeInformatieId = 1,
                    Bereikbaarheid = evenementDto.PraktischeInformatie.Bereikbaarheid,
                    Deelnemersinformatie = evenementDto.PraktischeInformatie.Deelnemersinformatie
                },
                EvenementSponsors = evenementDto.SponsorIds
                    .Distinct()
                    .Select(id => new EvenementSponsor
                    {
                        EvenementId = 1,
                        SponsorId = id
                    })
                    .ToList()
            };

            return Task.FromResult(_evenement);
        }

        public Task<Evenement> UpdateEvenement(
            int id,
            UpdateEvenementDto evenementDto
        )
        {
            if (FoutBijUpdaten)
            {
                throw new InvalidOperationException("Evenement not found");
            }

            _evenement.Naam = evenementDto.Naam;
            _evenement.Beschrijving = evenementDto.Beschrijving;
            _evenement.Datum = evenementDto.Datum;
            _evenement.Locatie = evenementDto.Locatie;
            _evenement.InschrijvingGeopend = evenementDto.InschrijvingGeopend;
            _evenement.Publicatiestatus = evenementDto.Publicatiestatus;

            _evenement.InzetSchema.Tijd = evenementDto.InzetSchema.Tijd;
            _evenement.InzetSchema.Datum = evenementDto.InzetSchema.Datum;
            _evenement.InzetSchema.Taak = evenementDto.InzetSchema.Taak;

            _evenement.PraktischeInformatie.Bereikbaarheid =
                evenementDto.PraktischeInformatie.Bereikbaarheid;

            _evenement.PraktischeInformatie.Deelnemersinformatie =
                evenementDto.PraktischeInformatie.Deelnemersinformatie;

            _evenement.EvenementSponsors = evenementDto.SponsorIds
                .Distinct()
                .Select(sponsorId => new EvenementSponsor
                {
                    EvenementId = id,
                    SponsorId = sponsorId
                })
                .ToList();

            return Task.FromResult(_evenement);
        }

        public Task<bool> DeleteEvenement(int id)
        {
            if (FoutBijVerwijderen)
            {
                throw new InvalidOperationException("Evenement not found");
            }

            return Task.FromResult(true);
        }
    }
}
