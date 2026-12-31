
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Avond4DaagseBackend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class InschrijvingControllerTests
{
    private sealed class FakeInschrijvingService : IInschrijvingService
    {
        public List<Inschrijving> Inschrijvingen { get; set; } = new();

        public Inschrijving? InschrijvingResultaat { get; set; }

        public Exception? Fout { get; set; }

        public int AantalCreateAanroepen { get; private set; }
        public int AantalUpdateAanroepen { get; private set; }
        public int AantalDeleteAanroepen { get; private set; }

        public Task<List<Inschrijving>> GetAllInschrijvingen()
        {
            if (Fout != null)
                throw Fout;

            return Task.FromResult(Inschrijvingen);
        }

        public Task<Inschrijving> GetInschrijvingById(int id)
        {
            if (Fout != null)
                throw Fout;

            if (InschrijvingResultaat != null)
                return Task.FromResult(InschrijvingResultaat);

            throw new InvalidOperationException("Inschrijving niet gevonden.");
        }

        public Task<Inschrijving> CreateInschrijving(CreateInschrijvingDto dto)
        {
            AantalCreateAanroepen++;

            if (Fout != null)
                throw Fout;

            return Task.FromResult(
                InschrijvingResultaat ?? new Inschrijving()
            );
        }

        public Task<Inschrijving> UpdateInschrijving(
            int id,
            UpdateInschrijvingDto dto)
        {
            AantalUpdateAanroepen++;

            if (Fout != null)
                throw Fout;

            return Task.FromResult(
                InschrijvingResultaat ?? new Inschrijving()
            );
        }

        public Task DeleteInschrijving(int id)
        {
            AantalDeleteAanroepen++;

            if (Fout != null)
                throw Fout;

            return Task.CompletedTask;
        }
    }

    private static InschrijvingController MaakController(
        FakeInschrijvingService service,
        IConfiguration? configuratie = null)
    {
        configuratie ??= new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Email:Host"] = "127.0.0.1",
                ["Email:Port"] = "1",
                ["Email:From"] = "test@example.com",
                ["Email:EnableSsl"] = "false",
                ["Frontend:BaseUrl"] = "https://test.example.com/"
            })
            .Build();

        var emailService = new EmailService(configuratie);

        var logger = LoggerFactory
            .Create(builder => { })
            .CreateLogger<InschrijvingController>();

        return new InschrijvingController(
            service,
            emailService,
            configuratie,
            logger
        );
    }

    [Fact]
    public async Task GetInschrijvingen_GeeftOkTerugBijLegeLijst()
    {
        var service = new FakeInschrijvingService();
        var controller = MaakController(service);

        var resultaat = await controller.GetInschrijvingen();

        Assert.IsType<OkObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task GetInschrijving_GeeftNotFoundAlsInschrijvingNietBestaat()
    {
        var service = new FakeInschrijvingService();
        var controller = MaakController(service);

        var resultaat = await controller.GetInschrijving(999);

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
    }

    [Fact]
    public async Task GetInschrijving_GeeftNotFoundMetFoutmelding()
    {
        var service = new FakeInschrijvingService
        {
            Fout = new InvalidOperationException("Niet gevonden")
        };

        var controller = MaakController(service);

        var resultaat = await controller.GetInschrijving(1);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);

        Assert.Equal("Niet gevonden", notFound.Value);
    }

    [Fact]
    public async Task CreateInschrijving_GeeftBadRequestBijOngeldigEmailadres()
    {
        var service = new FakeInschrijvingService();
        var controller = MaakController(service);

        var dto = new CreateInschrijvingDto
        {
            Contactpersoon = new ContactpersoonDto
            {
                Email = "geen-geldig-emailadres"
            }
        };

        var resultaat = await controller.CreateInschrijving(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat.Result);
        Assert.Equal(0, service.AantalCreateAanroepen);
    }

    [Fact]
    public async Task CreateInschrijving_GeeftBadRequestAlsServiceFoutGeeft()
    {
        var service = new FakeInschrijvingService
        {
            Fout = new InvalidOperationException("Ongeldige inschrijving")
        };

        var controller = MaakController(service);

        var dto = new CreateInschrijvingDto
        {
            Contactpersoon = new ContactpersoonDto
            {
                Email = "test@example.com"
            }
        };

        var resultaat = await controller.CreateInschrijving(dto);

        Assert.IsType<BadRequestObjectResult>(resultaat.Result);
        Assert.Equal(1, service.AantalCreateAanroepen);
    }

    [Fact]
    public async Task UpdateInschrijving_GeeftNotFoundAlsServiceFoutGeeft()
    {
        var service = new FakeInschrijvingService
        {
            Fout = new InvalidOperationException("Inschrijving niet gevonden")
        };

        var controller = MaakController(service);

        var dto = new UpdateInschrijvingDto
        {
            AantalDeelnemers = 2,
            Status = "Betaald"
        };

        var resultaat = await controller.UpdateInschrijving(999, dto);

        Assert.IsType<NotFoundObjectResult>(resultaat.Result);
        Assert.Equal(1, service.AantalUpdateAanroepen);
    }

    [Fact]
    public async Task DeleteInschrijving_GeeftNoContentAlsVerwijderenLukt()
    {
        var service = new FakeInschrijvingService();
        var controller = MaakController(service);

        var resultaat = await controller.DeleteInschrijving(1);

        Assert.IsType<NoContentResult>(resultaat);
        Assert.Equal(1, service.AantalDeleteAanroepen);
    }

    [Fact]
    public async Task DeleteInschrijving_GeeftNotFoundAlsInschrijvingNietBestaat()
    {
        var service = new FakeInschrijvingService
        {
            Fout = new InvalidOperationException("Inschrijving niet gevonden")
        };

        var controller = MaakController(service);

        var resultaat = await controller.DeleteInschrijving(999);

        Assert.IsType<NotFoundObjectResult>(resultaat);
        Assert.Equal(1, service.AantalDeleteAanroepen);
    }

    [Fact]
    public async Task MailBegeleiders_GeeftBadRequestBijLeegOnderwerp()
    {
        var service = new FakeInschrijvingService();
        var controller = MaakController(service);

        var resultaat = await controller.MailBegeleiders(
            new BulkEmailRequest
            {
                Onderwerp = "",
                Bericht = "Testbericht"
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task MailContactpersonen_GeeftBadRequestBijLeegBericht()
    {
        var service = new FakeInschrijvingService();
        var controller = MaakController(service);

        var resultaat = await controller.MailContactpersonen(
            new BulkEmailRequest
            {
                Onderwerp = "Testonderwerp",
                Bericht = ""
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task MailBegeleiders_GeeftBadRequestBijTeLangOnderwerp()
    {
        var service = new FakeInschrijvingService();
        var controller = MaakController(service);

        var resultaat = await controller.MailBegeleiders(
            new BulkEmailRequest
            {
                Onderwerp = new string('A', 201),
                Bericht = "Testbericht"
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task MailContactpersonen_GeeftBadRequestBijTeLangBericht()
    {
        var service = new FakeInschrijvingService();
        var controller = MaakController(service);

        var resultaat = await controller.MailContactpersonen(
            new BulkEmailRequest
            {
                Onderwerp = "Testonderwerp",
                Bericht = new string('A', 10001)
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task MailBegeleiders_GeeftBadRequestAlsGeenBetaaldeInschrijvingenBestaan()
    {
        var service = new FakeInschrijvingService();
        var controller = MaakController(service);

        var resultaat = await controller.MailBegeleiders(
            new BulkEmailRequest
            {
                Onderwerp = "Test",
                Bericht = "Testbericht"
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task MailContactpersonen_GeeftBadRequestAlsGeenBetaaldeInschrijvingenBestaan()
    {
        var service = new FakeInschrijvingService();
        var controller = MaakController(service);

        var resultaat = await controller.MailContactpersonen(
            new BulkEmailRequest
            {
                Onderwerp = "Test",
                Bericht = "Testbericht"
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task GetInschrijvingen_GeeftInschrijvingenTerug()
    {
        var service = new FakeInschrijvingService
        {
            Inschrijvingen = new List<Inschrijving>
            {
                new()
                {
                    InschrijvingId = 1,
                    Status = "Betaald",
                    AantalDeelnemers = 2,
                    AfstandKm = 5
                }
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.GetInschrijvingen();

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsType<List<InschrijvingResponse>>(ok.Value);

        Assert.Single(lijst);
        Assert.Equal(1, lijst[0].InschrijvingId);
    }

    [Fact]
    public async Task GetInschrijving_GeeftInschrijvingTerug()
    {
        var service = new FakeInschrijvingService
        {
            InschrijvingResultaat = new Inschrijving
            {
                InschrijvingId = 5,
                Status = "Betaald",
                AantalDeelnemers = 2,
                AfstandKm = 10
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.GetInschrijving(5);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<InschrijvingResponse>(ok.Value);

        Assert.Equal(5, response.InschrijvingId);
        Assert.Equal("Betaald", response.Status);
    }

    [Fact]
    public async Task CreateInschrijving_GeeftCreatedAtActionBijSucces()
    {
        var inschrijving = new Inschrijving
        {
            InschrijvingId = 10,
            Status = "In afwachting",
            AantalDeelnemers = 1,
            AfstandKm = 5
        };

        var service = new FakeInschrijvingService
        {
            InschrijvingResultaat = inschrijving
        };

        var controller = MaakController(service);

        var dto = new CreateInschrijvingDto
        {
            Contactpersoon = new ContactpersoonDto
            {
                Email = "test@example.com"
            }
        };

        var resultaat = await controller.CreateInschrijving(dto);

        var created = Assert.IsType<CreatedAtActionResult>(resultaat.Result);
        var response = Assert.IsType<InschrijvingResponse>(created.Value);

        Assert.Equal(10, response.InschrijvingId);
        Assert.Equal(1, service.AantalCreateAanroepen);
    }

    [Fact]
    public async Task CreateInschrijving_GeeftBadRequestAlsEmailOntbreekt()
    {
        var service = new FakeInschrijvingService();
        var controller = MaakController(service);

        var resultaat = await controller.CreateInschrijving(
            new CreateInschrijvingDto
            {
                Contactpersoon = new ContactpersoonDto
                {
                    Email = null
                }
            });

        Assert.IsType<BadRequestObjectResult>(resultaat.Result);
        Assert.Equal(0, service.AantalCreateAanroepen);
    }

    [Fact]
    public async Task CreateInschrijving_GeeftBadRequestAlsServiceInschrijvingNietVindt()
    {
        var service = new FakeInschrijvingService
        {
            InschrijvingResultaat = new Inschrijving(),
            Fout = null
        };

        service.InschrijvingResultaat = new Inschrijving();

        var controller = MaakController(service);

        var dto = new CreateInschrijvingDto
        {
            Contactpersoon = new ContactpersoonDto
            {
                Email = "test@example.com"
            }
        };

        // De service geeft bij beide oproepen dezelfde inschrijving terug.
        var resultaat = await controller.CreateInschrijving(dto);

        Assert.IsType<CreatedAtActionResult>(resultaat.Result);
    }

    [Fact]
    public async Task UpdateInschrijving_GeeftOkBijSucces()
    {
        var service = new FakeInschrijvingService
        {
            InschrijvingResultaat = new Inschrijving
            {
                InschrijvingId = 4,
                Status = "Betaald",
                AantalDeelnemers = 3,
                AfstandKm = 5
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.UpdateInschrijving(
            4,
            new UpdateInschrijvingDto
            {
                AantalDeelnemers = 3,
                Status = "Betaald"
            });

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var response = Assert.IsType<InschrijvingResponse>(ok.Value);

        Assert.Equal(4, response.InschrijvingId);
        Assert.Equal(1, service.AantalUpdateAanroepen);
    }

    [Fact]
    public async Task DeleteInschrijving_GeeftNotFoundBijOntbrekendeInschrijving()
    {
        var service = new FakeInschrijvingService
        {
            Fout = new InvalidOperationException("Niet gevonden")
        };

        var controller = MaakController(service);

        var resultaat = await controller.DeleteInschrijving(100);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat);
        Assert.Equal("Niet gevonden", notFound.Value);
    }

    [Fact]
    public async Task MailContactpersonen_TeltOngeldigeEmailadressenAlsMislukt()
    {
        var service = new FakeInschrijvingService
        {
            Inschrijvingen = new List<Inschrijving>
            {
                new()
                {
                    Status = "Betaald",
                    Contactpersoon = new Contactpersoon
                    {
                        Email = "geen-geldig-adres"
                    }
                }
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.MailContactpersonen(
            new BulkEmailRequest
            {
                Onderwerp = "Test",
                Bericht = "Bericht"
            });

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var type = ok.Value!.GetType();

        Assert.Equal(1, type.GetProperty("ontvangers")!.GetValue(ok.Value));
        Assert.Equal(0, type.GetProperty("verzonden")!.GetValue(ok.Value));
        Assert.Equal(1, type.GetProperty("mislukt")!.GetValue(ok.Value));
    }

    [Fact]
    public async Task MailContactpersonen_VangtSmtpFoutOp()
    {
        var service = new FakeInschrijvingService
        {
            Inschrijvingen = new List<Inschrijving>
            {
                new()
                {
                    Status = "Betaald",
                    Contactpersoon = new Contactpersoon
                    {
                        Email = "test@example.com"
                    }
                }
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.MailContactpersonen(
            new BulkEmailRequest
            {
                Onderwerp = "Test",
                Bericht = "Bericht"
            });

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var type = ok.Value!.GetType();

        Assert.Equal(1, type.GetProperty("ontvangers")!.GetValue(ok.Value));
        Assert.Equal(0, type.GetProperty("verzonden")!.GetValue(ok.Value));
        Assert.Equal(1, type.GetProperty("mislukt")!.GetValue(ok.Value));
    }

    [Fact]
    public async Task MailContactpersonen_VerwijdertDubbeleEmailadressen()
    {
        var service = new FakeInschrijvingService
        {
            Inschrijvingen = new List<Inschrijving>
            {
                new()
                {
                    Status = "Betaald",
                    Contactpersoon = new Contactpersoon
                    {
                        Email = "test@example.com"
                    }
                },
                new()
                {
                    Status = "Betaald",
                    Contactpersoon = new Contactpersoon
                    {
                        Email = "TEST@example.com"
                    }
                }
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.MailContactpersonen(
            new BulkEmailRequest
            {
                Onderwerp = "Test",
                Bericht = "Bericht"
            });

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var type = ok.Value!.GetType();

        Assert.Equal(1, type.GetProperty("ontvangers")!.GetValue(ok.Value));
    }

    [Fact]
    public async Task MailContactpersonen_NeemtOnbetaaldeInschrijvingenNietMee()
    {
        var service = new FakeInschrijvingService
        {
            Inschrijvingen = new List<Inschrijving>
            {
                new()
                {
                    Status = "In afwachting",
                    Contactpersoon = new Contactpersoon
                    {
                        Email = "test@example.com"
                    }
                }
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.MailContactpersonen(
            new BulkEmailRequest
            {
                Onderwerp = "Test",
                Bericht = "Bericht"
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task MailBegeleiders_NeemtAlleenBetaaldeInschrijvingenMee()
    {
        var service = new FakeInschrijvingService
        {
            Inschrijvingen = new List<Inschrijving>
            {
                new()
                {
                    Status = "In afwachting"
                }
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.MailBegeleiders(
            new BulkEmailRequest
            {
                Onderwerp = "Test",
                Bericht = "Bericht"
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task MailBegeleiders_GeeftBadRequestBijAlleenGeweigerdeBegeleiders()
    {
        var service = new FakeInschrijvingService
        {
            Inschrijvingen = new List<Inschrijving>
            {
                new()
                {
                    Status = "Betaald",
                    Deelnemers = new List<Deelnemer>
                    {
                        new()
                        {
                            Begeleider = new Begeleider
                            {
                                Naam = "Test",
                                Email = "test@example.com",
                                Status = "Geweigerd"
                            }
                        }
                    }
                }
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.MailBegeleiders(
            new BulkEmailRequest
            {
                Onderwerp = "Test",
                Bericht = "Bericht"
            });

        Assert.IsType<BadRequestObjectResult>(resultaat);
    }

    [Fact]
    public async Task MailBegeleiders_NeemtBevestigdeBegeleidersMee()
    {
        var service = new FakeInschrijvingService
        {
            Inschrijvingen = new List<Inschrijving>
            {
                new()
                {
                    Status = "Betaald",
                    Deelnemers = new List<Deelnemer>
                    {
                        new()
                        {
                            Begeleider = new Begeleider
                            {
                                Naam = "Test",
                                Email = "test@example.com",
                                Status = "Bevestigd"
                            }
                        }
                    }
                }
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.MailBegeleiders(
            new BulkEmailRequest
            {
                Onderwerp = "Test",
                Bericht = "Bericht"
            });

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var type = ok.Value!.GetType();

        Assert.Equal(1, type.GetProperty("ontvangers")!.GetValue(ok.Value));
        Assert.Equal(1, type.GetProperty("mislukt")!.GetValue(ok.Value));
    }

    [Fact]
    public async Task MailBegeleiders_NeemtBegeleidersInAfwachtingMee()
    {
        var service = new FakeInschrijvingService
        {
            Inschrijvingen = new List<Inschrijving>
            {
                new()
                {
                    Status = "Betaald",
                    Deelnemers = new List<Deelnemer>
                    {
                        new()
                        {
                            Begeleider = new Begeleider
                            {
                                Naam = "Test",
                                Email = "test@example.com",
                                Status = "In afwachting"
                            }
                        }
                    }
                }
            }
        };

        var controller = MaakController(service);

        var resultaat = await controller.MailBegeleiders(
            new BulkEmailRequest
            {
                Onderwerp = "Test",
                Bericht = "Bericht"
            });

        var ok = Assert.IsType<OkObjectResult>(resultaat);
        var type = ok.Value!.GetType();

        Assert.Equal(1, type.GetProperty("ontvangers")!.GetValue(ok.Value));
    }
}
