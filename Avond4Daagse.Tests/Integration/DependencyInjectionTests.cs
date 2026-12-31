
using Avond4DaagseBackend.Interfaces;
using Avond4DaagseBackend.Services;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Avond4Daagse.Tests.Integration;

public class DependencyInjectionTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public DependencyInjectionTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void AlleServices_KunnenWordenAangemaakt()
    {
        using var scope = _factory.Services.CreateScope();

        var services = scope.ServiceProvider;

        Assert.IsType<EvenementService>(
            services.GetRequiredService<IEvenementService>());

        Assert.IsType<RouteService>(
            services.GetRequiredService<IRouteService>());

        Assert.IsType<SponsorService>(
            services.GetRequiredService<ISponsorService>());

        Assert.IsType<InschrijvingService>(
            services.GetRequiredService<IInschrijvingService>());

        Assert.IsType<TransactieService>(
            services.GetRequiredService<ITransactieService>());

        Assert.IsType<ContactvraagService>(
            services.GetRequiredService<IContactvraagService>());

        Assert.IsType<GebruikerService>(
            services.GetRequiredService<IGebruikerService>());

        Assert.IsType<RolService>(
            services.GetRequiredService<IRolService>());

        Assert.IsType<RechtService>(
            services.GetRequiredService<IRechtService>());

        Assert.IsType<DraaiboektaakService>(
            services.GetRequiredService<IDraaiboektaakService>());

        Assert.IsType<VrijwilligerService>(
            services.GetRequiredService<IVrijwilligerService>());

        Assert.IsType<TaakToewijzingService>(
            services.GetRequiredService<ITaakToewijzingService>());

        Assert.IsType<DeelnemerService>(
            services.GetRequiredService<IDeelnemerService>());
    }

    [Fact]
    public void ServicesZijnScoped()
    {
        using var scope1 = _factory.Services.CreateScope();
        using var scope2 = _factory.Services.CreateScope();

        var service1 =
            scope1.ServiceProvider.GetRequiredService<IEvenementService>();

        var service2 =
            scope1.ServiceProvider.GetRequiredService<IEvenementService>();

        var service3 =
            scope2.ServiceProvider.GetRequiredService<IEvenementService>();

        Assert.Same(service1, service2);
        Assert.NotSame(service1, service3);
    }
}
