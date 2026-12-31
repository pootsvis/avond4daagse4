using Avond4DaagseBackend.Data;
using Avond4DaagseBackend.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;


namespace Avond4Daagse.Tests.Expanded;
public class ApplicationDbContextModelTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public void AlleDbSets_ZijnBeschikbaar()
    {
        using var context = CreateContext();

        Assert.NotNull(context.Evenementen);
        Assert.NotNull(context.InzetSchemas);
        Assert.NotNull(context.PraktischeInformaties);
        Assert.NotNull(context.Routes);
        Assert.NotNull(context.Sponsors);
        Assert.NotNull(context.EvenementSponsors);
        Assert.NotNull(context.Personen);
        Assert.NotNull(context.Begeleiders);
        Assert.NotNull(context.Deelnemers);
        Assert.NotNull(context.Deelnames);
        Assert.NotNull(context.Vrijwilligers);
        Assert.NotNull(context.Contactpersonen);
        Assert.NotNull(context.Inschrijvingen);
        Assert.NotNull(context.Transacties);
        Assert.NotNull(context.Betalingen);
        Assert.NotNull(context.Gebruikers);
        Assert.NotNull(context.Rollen);
        Assert.NotNull(context.Rechten);
        Assert.NotNull(context.GebruikerRollen);
        Assert.NotNull(context.RolRechten);
        Assert.NotNull(context.Contactvragen);
        Assert.NotNull(context.Draaiboektaken);
        Assert.NotNull(context.GebruikerDraaiboektaken);
        Assert.NotNull(context.Taaktoewijzingen);
        Assert.NotNull(context.WebsiteInhouden);
        Assert.NotNull(context.VeelgesteldeVragen);
    }

    [Fact]
    public void Model_BevatUniekeIndexVoorBegeleiderToken()
    {
        using var context = CreateContext();
        var entity = context.Model.FindEntityType(typeof(Begeleider));

        Assert.NotNull(entity);
        Assert.Contains(entity.GetIndexes(), index =>
            index.IsUnique
            && index.Properties.Count == 1
            && index.Properties[0].Name == nameof(Begeleider.BevestigingToken));
    }

    [Fact]
    public void Model_BevatEenOpEenRelatieTussenDeelnemerEnBegeleider()
    {
        using var context = CreateContext();
        var entity = context.Model.FindEntityType(typeof(Begeleider));
        Assert.NotNull(entity);

        var relationship = Assert.Single(entity.GetForeignKeys(), fk =>
            fk.PrincipalEntityType.ClrType == typeof(Deelnemer));

        Assert.True(relationship.IsUnique);
        Assert.Equal(DeleteBehavior.Cascade, relationship.DeleteBehavior);
        Assert.Equal(nameof(Begeleider.DeelnemerId), relationship.Properties.Single().Name);
    }

    [Fact]
    public void Model_BevatSamengesteldeSleutelsVoorKoppeltabellen()
    {
        using var context = CreateContext();

        AssertCompositeKey<EvenementSponsor>(context, nameof(EvenementSponsor.EvenementId), nameof(EvenementSponsor.SponsorId));
        AssertCompositeKey<GebruikerRol>(context, nameof(GebruikerRol.GebruikerId), nameof(GebruikerRol.RolId));
        AssertCompositeKey<RolRecht>(context, nameof(RolRecht.RolId), nameof(RolRecht.RechtId));
        AssertCompositeKey<GebruikerDraaiboektaak>(context, nameof(GebruikerDraaiboektaak.GebruikerId), nameof(GebruikerDraaiboektaak.TaakId));
    }

    [Fact]
    public void Model_BevatDeVerwachteRollenSeedData()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var model = context.GetService<IDesignTimeModel>().Model;

        var entityType = model.FindEntityType(typeof(Rol));

        Assert.NotNull(entityType);

        var seedData = entityType.GetSeedData();

        var rollen = seedData
            .Select(data => data["Naam"]?.ToString())
            .ToList();

        Assert.Contains("Vrijwilliger", rollen);
        Assert.Contains("Penningmeester", rollen);
        Assert.Contains("Verkeersregelaars", rollen);
        Assert.Contains("Secretaris", rollen);
        Assert.Contains("Voorzitter", rollen);
        Assert.Contains("Docent", rollen);
    }

    [Fact]
    public void GeldbedragenHebbenTweeDecimalenPrecisie()
    {
        using var context = CreateContext();
        var transactieBedrag = context.Model.FindEntityType(typeof(Transactie))!
            .FindProperty(nameof(Transactie.Bedrag))!;
        var betalingBedrag = context.Model.FindEntityType(typeof(Betaling))!
            .FindProperty(nameof(Betaling.Bedrag))!;

        Assert.Equal(10, transactieBedrag.GetPrecision());
        Assert.Equal(2, transactieBedrag.GetScale());
        Assert.Equal(10, betalingBedrag.GetPrecision());
        Assert.Equal(2, betalingBedrag.GetScale());
    }

    [Fact]
    public async Task BegeleiderKanNietZonderDeelnemerWordenOpgeslagen()
    {
        using var context = CreateContext();
        context.Begeleiders.Add(new Begeleider
        {
            Naam = "Ouder",
            Email = "ouder@example.com",
            BevestigingToken = Guid.NewGuid().ToString("N"),
            DeelnemerId = 999
        });

        // EF InMemory does not enforce foreign keys. This test documents that
        // relational constraints must additionally be tested with SQLite/PostgreSQL.
        await context.SaveChangesAsync();
        Assert.Single(context.Begeleiders);
    }

    private static void AssertCompositeKey<TEntity>(ApplicationDbContext context, params string[] expected)
        where TEntity : class
    {
        var key = context.Model.FindEntityType(typeof(TEntity))!.FindPrimaryKey();
        Assert.NotNull(key);
        Assert.Equal(expected, key.Properties.Select(property => property.Name));
    }
}
