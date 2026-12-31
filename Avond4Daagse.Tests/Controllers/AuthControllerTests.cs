using System.Security.Claims;
using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class AuthControllerTests
{
    [Fact]
    public async Task Login_GeldigeGegevens_GeeftOkEnGebruikerTerug()
    {
        var service = new FakeGebruikerService();
        var controller = MaakController(service);

        var resultaat = await controller.Login(new LoginDto
        {
            Email = "test@test.nl",
            Wachtwoord = "Wachtwoord123"
        });

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var gebruiker = Assert.IsType<GebruikerResponse>(ok.Value);

        Assert.Equal(1, gebruiker.GebruikerId);
        Assert.Equal("Test Gebruiker", gebruiker.Naam);
        Assert.Equal("test@test.nl", gebruiker.Email);
        Assert.True(controller.HttpContext.Response.Headers.ContainsKey("Set-Cookie"));
    }

    [Fact]
    public async Task Login_OngeldigeGegevens_GeeftUnauthorized()
    {
        var service = new FakeGebruikerService
        {
            LoginFout = true
        };
        var controller = MaakController(service);

        var resultaat = await controller.Login(new LoginDto
        {
            Email = "fout@test.nl",
            Wachtwoord = "verkeerd"
        });

        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(
            resultaat.Result
        );

        Assert.Equal("Invalid email or password", unauthorized.Value);
    }

    [Fact]
    public async Task Logout_GeeftNoContent()
    {
        var controller = MaakController(new FakeGebruikerService());

        var resultaat = await controller.Logout();

        Assert.IsType<NoContentResult>(resultaat);
    }

    [Fact]
    public void Me_GeeftIngelogdeGebruikerEnRollenTerug()
    {
        var controller = MaakController(new FakeGebruikerService());

        controller.ControllerContext.HttpContext.User =
            new ClaimsPrincipal(
                new ClaimsIdentity(
                    new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, "12"),
                        new Claim(ClaimTypes.Name, "Test Gebruiker"),
                        new Claim(ClaimTypes.Email, "test@test.nl"),
                        new Claim(ClaimTypes.Role, "Vrijwilliger"),
                        new Claim(ClaimTypes.Role, "Verkeersregelaars")
                    },
                    "Test"
                )
            );

        var resultaat = Assert.IsType<OkObjectResult>(
            controller.Me()
        );

        Assert.NotNull(resultaat.Value);

        var type = resultaat.Value!.GetType();

        Assert.Equal(
            12,
            type.GetProperty("GebruikerId")!.GetValue(resultaat.Value)
        );

        Assert.Equal(
            "Test Gebruiker",
            type.GetProperty("Naam")!.GetValue(resultaat.Value)
        );

        Assert.Equal(
            "test@test.nl",
            type.GetProperty("Email")!.GetValue(resultaat.Value)
        );

        var rollen = Assert.IsType<List<string>>(
            type.GetProperty("Rollen")!.GetValue(resultaat.Value)
        );

        Assert.Equal(
            new[] { "Vrijwilliger", "Verkeersregelaars" },
            rollen
        );
    }

    [Fact]
    public async Task Register_GeldigeGegevens_GeeftCreated()
    {
        var service = new FakeGebruikerService();
        var controller = MaakController(service);

        var resultaat = await controller.Register(new RegisterDto
        {
            Naam = "Nieuwe Gebruiker",
            Email = "nieuw@test.nl",
            Wachtwoord = "Wachtwoord123"
        });

        var created = Assert.IsType<ObjectResult>(resultaat.Result);

        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);

        var gebruiker = Assert.IsType<GebruikerResponse>(created.Value);

        Assert.Equal(1, gebruiker.GebruikerId);
        Assert.Equal("Nieuwe Gebruiker", gebruiker.Naam);
        Assert.Equal("nieuw@test.nl", gebruiker.Email);
    }

    [Fact]
    public async Task Register_ServiceGeeftInvalidOperation_GeeftBadRequest()
    {
        var service = new FakeGebruikerService
        {
            RegisterFout = true
        };
        var controller = MaakController(service);

        var resultaat = await controller.Register(new RegisterDto
        {
            Naam = "Test",
            Email = "test@test.nl",
            Wachtwoord = "Wachtwoord123"
        });

        var badRequest = Assert.IsType<BadRequestObjectResult>(
            resultaat.Result
        );

        Assert.Equal("Registreren mislukt.", badRequest.Value);
    }

    private static AuthController MaakController(
        FakeGebruikerService service
    )
    {
        var services = new ServiceCollection();

        services.AddLogging();

        services
            .AddAuthentication(
                CookieAuthenticationDefaults.AuthenticationScheme
            )
            .AddCookie();

        var provider = services.BuildServiceProvider();

        var controller = new AuthController(service);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                RequestServices = provider
            }
        };

        return controller;
    }

    private class FakeGebruikerService : IGebruikerService
    {
        public bool LoginFout { get; set; }
        public bool RegisterFout { get; set; }

        private static Gebruiker MaakGebruiker()
        {
            var rol = new Rol
            {
                RolId = 1,
                Naam = "Vrijwilliger"
            };

            var gebruiker = new Gebruiker
            {
                GebruikerId = 1,
                Naam = "Test Gebruiker",
                Email = "test@test.nl",
                Wachtwoord = "hash"
            };

            gebruiker.GebruikerRollen.Add(new GebruikerRol
            {
                GebruikerId = gebruiker.GebruikerId,
                Gebruiker = gebruiker,
                RolId = rol.RolId,
                Rol = rol
            });

            return gebruiker;
        }

        public Task<Gebruiker> ValidateLogin(
            string email,
            string wachtwoord
        )
        {
            if (LoginFout)
            {
                throw new InvalidOperationException();
            }

            return Task.FromResult(MaakGebruiker());
        }

        public Task<Gebruiker> Register(RegisterDto registerDto)
        {
            if (RegisterFout)
            {
                throw new InvalidOperationException(
                    "Registreren mislukt."
                );
            }

            return Task.FromResult(new Gebruiker
            {
                GebruikerId = 1,
                Naam = registerDto.Naam,
                Email = registerDto.Email
            });
        }

        public Task<List<Gebruiker>> GetAllGebruikers()
        {
            throw new NotImplementedException();
        }

        public Task<Gebruiker> GetGebruikerById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Gebruiker> CreateGebruiker(
            CreateGebruikerDto gebruikerDto
        )
        {
            throw new NotImplementedException();
        }

        public Task<Gebruiker> UpdateGebruiker(
            int id,
            UpdateGebruikerDto gebruikerDto
        )
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteGebruiker(int id)
        {
            throw new NotImplementedException();
        }
    }
}