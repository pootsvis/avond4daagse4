using Avond4DaagseBackend.Controllers;
using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Xunit;

namespace Avond4Daagse.Tests.Controllers;

public class BetalingControllerTests
{
    private class FakeBetalingService : IBetalingService
    {
        public Exception? CheckoutException { get; set; }
        public Exception? AnnuleerException { get; set; }
        public Exception? WebhookException { get; set; }

        public StripeCheckoutResponse Response { get; set; } = new()
        {
            CheckoutUrl = "https://example.com",
            SessionId = "test-session",
            Bedrag = 17m
        };

        public StripeCheckoutDto? OntvangenDto { get; private set; }
        public int OntvangenInschrijvingId { get; private set; }
        public string? OntvangenSessionId { get; private set; }
        public string? OntvangenPayload { get; private set; }
        public string? OntvangenSignature { get; private set; }

        public Task<StripeCheckoutResponse> MaakStripeCheckout(
            StripeCheckoutDto dto)
        {
            OntvangenDto = dto;

            if (CheckoutException != null)
                throw CheckoutException;

            return Task.FromResult(Response);
        }

        public Task AnnuleerStripeCheckout(
            int inschrijvingId,
            string sessionId)
        {
            OntvangenInschrijvingId = inschrijvingId;
            OntvangenSessionId = sessionId;

            if (AnnuleerException != null)
                throw AnnuleerException;

            return Task.CompletedTask;
        }

        public Task VerwerkStripeWebhook(
            string payload,
            string stripeSignature)
        {
            OntvangenPayload = payload;
            OntvangenSignature = stripeSignature;

            if (WebhookException != null)
                throw WebhookException;

            return Task.CompletedTask;
        }
    }

    private static BetalingController CreateController(
        FakeBetalingService service)
    {
        return new BetalingController(service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [Fact]
    public async Task MaakStripeCheckout_GeeftOkBijSucces()
    {
        var service = new FakeBetalingService();
        var controller = CreateController(service);
        var dto = new StripeCheckoutDto { InschrijvingId = 1 };

        var resultaat = await controller.MaakStripeCheckout(dto);

        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        Assert.Same(service.Response, ok.Value);
        Assert.Same(dto, service.OntvangenDto);
    }

    [Fact]
    public async Task MaakStripeCheckout_GeeftNotFoundBijOntbrekendeInschrijving()
    {
        var service = new FakeBetalingService
        {
            CheckoutException = new KeyNotFoundException("Niet gevonden")
        };

        var controller = CreateController(service);

        var resultaat = await controller.MaakStripeCheckout(
            new StripeCheckoutDto { InschrijvingId = 1 });

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat.Result);
        Assert.Equal("Niet gevonden", notFound.Value);
    }

    [Fact]
    public async Task MaakStripeCheckout_GeeftConflictBijOngeldigeStatus()
    {
        var service = new FakeBetalingService
        {
            CheckoutException = new InvalidOperationException("Al betaald")
        };

        var controller = CreateController(service);

        var resultaat = await controller.MaakStripeCheckout(
            new StripeCheckoutDto { InschrijvingId = 1 });

        var conflict = Assert.IsType<ConflictObjectResult>(resultaat.Result);
        Assert.Equal("Al betaald", conflict.Value);
    }

    [Fact]
    public async Task AnnuleerStripeCheckout_GeeftNoContentBijSucces()
    {
        var service = new FakeBetalingService();
        var controller = CreateController(service);

        var resultaat = await controller.AnnuleerStripeCheckout(5, "sessie");

        Assert.IsType<NoContentResult>(resultaat);
        Assert.Equal(5, service.OntvangenInschrijvingId);
        Assert.Equal("sessie", service.OntvangenSessionId);
    }

    [Fact]
    public async Task AnnuleerStripeCheckout_GeeftNotFound()
    {
        var service = new FakeBetalingService
        {
            AnnuleerException = new KeyNotFoundException("Niet gevonden")
        };

        var controller = CreateController(service);

        var resultaat = await controller.AnnuleerStripeCheckout(5, "sessie");

        var notFound = Assert.IsType<NotFoundObjectResult>(resultaat);
        Assert.Equal("Niet gevonden", notFound.Value);
    }

    [Fact]
    public async Task AnnuleerStripeCheckout_GeeftConflict()
    {
        var service = new FakeBetalingService
        {
            AnnuleerException = new InvalidOperationException("Betaald")
        };

        var controller = CreateController(service);

        var resultaat = await controller.AnnuleerStripeCheckout(5, "sessie");

        var conflict = Assert.IsType<ConflictObjectResult>(resultaat);
        Assert.Equal("Betaald", conflict.Value);
    }

    [Fact]
    public async Task AnnuleerStripeCheckout_GeeftBadGatewayBijStripeFout()
    {
        var service = new FakeBetalingService
        {
            AnnuleerException = new StripeException("Stripe fout")
        };

        var controller = CreateController(service);

        var resultaat = await controller.AnnuleerStripeCheckout(5, "sessie");

        var status = Assert.IsType<ObjectResult>(resultaat);
        Assert.Equal(502, status.StatusCode);
    }

    [Fact]
    public async Task Webhook_GeeftBadRequestAlsSignatureOntbreekt()
    {
        var service = new FakeBetalingService();
        var controller = CreateController(service);

        controller.Request.Body = new MemoryStream(
            System.Text.Encoding.UTF8.GetBytes("{}"));

        var resultaat = await controller.VerwerkStripeWebhook();

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultaat);
        Assert.Equal("Stripe-signature ontbreekt.", badRequest.Value);
    }

    [Fact]
    public async Task Webhook_GeeftOkBijSucces()
    {
        var service = new FakeBetalingService();
        var controller = CreateController(service);

        controller.Request.Body = new MemoryStream(
            System.Text.Encoding.UTF8.GetBytes("{\"test\":true}"));

        controller.Request.Headers["Stripe-Signature"] = "signature";

        var resultaat = await controller.VerwerkStripeWebhook();

        Assert.IsType<OkResult>(resultaat);
        Assert.Equal("{\"test\":true}", service.OntvangenPayload);
        Assert.Equal("signature", service.OntvangenSignature);
    }

    [Fact]
    public async Task Webhook_GeeftBadRequestBijStripeFout()
    {
        var service = new FakeBetalingService
        {
            WebhookException = new StripeException("Ongeldig")
        };

        var controller = CreateController(service);

        controller.Request.Body = new MemoryStream(
            System.Text.Encoding.UTF8.GetBytes("{}"));

        controller.Request.Headers["Stripe-Signature"] = "signature";

        var resultaat = await controller.VerwerkStripeWebhook();

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultaat);
        Assert.Equal("Ongeldige Stripe-webhook.", badRequest.Value);
    }
}