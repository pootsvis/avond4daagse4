using Avond4DaagseBackend.Models;
using Microsoft.EntityFrameworkCore;
using Route = Avond4DaagseBackend.Models.Route;

namespace Avond4DaagseBackend.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Evenement> Evenementen => Set<Evenement>();
    public DbSet<InzetSchema> InzetSchemas => Set<InzetSchema>();
    public DbSet<PraktischeInformatie> PraktischeInformaties => Set<PraktischeInformatie>();
    public DbSet<Route> Routes => Set<Route>();
    public DbSet<Sponsor> Sponsors => Set<Sponsor>();
    public DbSet<EvenementSponsor> EvenementSponsors => Set<EvenementSponsor>();

    public DbSet<Persoon> Personen => Set<Persoon>();
    public DbSet<Begeleider> Begeleiders => Set<Begeleider>();
    public DbSet<Deelnemer> Deelnemers => Set<Deelnemer>();
    public DbSet<Deelname> Deelnames => Set<Deelname>();
    public DbSet<Vrijwilliger> Vrijwilligers => Set<Vrijwilliger>();

    public DbSet<Contactpersoon> Contactpersonen => Set<Contactpersoon>();
    public DbSet<Inschrijving> Inschrijvingen => Set<Inschrijving>();
    public DbSet<CommunicatieBericht> CommunicatieBerichten
    => Set<CommunicatieBericht>();
    public DbSet<Transactie> Transacties => Set<Transactie>();
    public DbSet<Betaling> Betalingen => Set<Betaling>();

    public DbSet<Gebruiker> Gebruikers => Set<Gebruiker>();
    public DbSet<Rol> Rollen => Set<Rol>();
    public DbSet<Recht> Rechten => Set<Recht>();
    public DbSet<GebruikerRol> GebruikerRollen => Set<GebruikerRol>();
    public DbSet<RolRecht> RolRechten => Set<RolRecht>();

    public DbSet<Contactvraag> Contactvragen => Set<Contactvraag>();

    public DbSet<Draaiboektaak> Draaiboektaken => Set<Draaiboektaak>();
    public DbSet<GebruikerDraaiboektaak> GebruikerDraaiboektaken => Set<GebruikerDraaiboektaak>();
    public DbSet<Taaktoewijzing> Taaktoewijzingen => Set<Taaktoewijzing>();

    public DbSet<WebsiteInhoud> WebsiteInhouden => Set<WebsiteInhoud>();
    public DbSet<VeelgesteldeVraag> VeelgesteldeVragen => Set<VeelgesteldeVraag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Begeleider>()
            .HasOne(b => b.Deelnemer)
            .WithOne(d => d.Begeleider)
            .HasForeignKey<Begeleider>(b => b.DeelnemerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Begeleider>()
            .HasIndex(b => b.BevestigingToken)
            .IsUnique();

        modelBuilder.Entity<Rol>().HasData(
            new Rol { RolId = 1, Naam = "Vrijwilliger" },
            new Rol { RolId = 2, Naam = "Penningmeester" },
            new Rol { RolId = 3, Naam = "Verkeersregelaars" },
            new Rol { RolId = 4, Naam = "Secretaris" },
            new Rol { RolId = 5, Naam = "Voorzitter" },
            new Rol { RolId = 6, Naam = "gebruiker" },
            new Rol { RolId = 7, Naam = "Beheerder" },
            new Rol { RolId = 8, Naam = "Docent" }
        );

        modelBuilder.Entity<Vrijwilliger>().HasKey(v => v.VrijwilligersId);
        modelBuilder.Entity<Draaiboektaak>().HasKey(t => t.TaakId);
        modelBuilder.Entity<Taaktoewijzing>().HasKey(t => t.ToewijzingId);

        modelBuilder.Entity<Taaktoewijzing>()
            .HasOne(t => t.Vrijwilliger)
            .WithMany(v => v.Taaktoewijzingen)
            .HasForeignKey(t => t.VrijwilligersId);

        modelBuilder.Entity<Taaktoewijzing>()
            .HasOne(t => t.Draaiboektaak)
            .WithMany(d => d.Taaktoewijzingen)
            .HasForeignKey(t => t.TaakId);

        modelBuilder.Entity<GebruikerDraaiboektaak>()
            .HasOne(gd => gd.Draaiboektaak)
            .WithMany(d => d.GebruikerDraaiboektaken)
            .HasForeignKey(gd => gd.TaakId);

        // Eén-op-één: Evenement en InzetSchema.
        modelBuilder.Entity<Evenement>()
            .HasOne(e => e.InzetSchema)
            .WithOne(i => i.Evenement)
            .HasForeignKey<Evenement>(e => e.InzetSchemaId);

        // Eén-op-één: Evenement en PraktischeInformatie.
        modelBuilder.Entity<Evenement>()
            .HasOne(e => e.PraktischeInformatie)
            .WithOne(p => p.Evenement)
            .HasForeignKey<Evenement>(e => e.PraktischeInformatieId);

        // Eén-op-één: Betaling en Transactie.
        modelBuilder.Entity<Betaling>()
            .HasOne(b => b.Transactie)
            .WithOne(t => t.Betaling)
            .HasForeignKey<Betaling>(b => b.TransactieId);

        // Gedeelde primaire sleutel: Deelnemer en Persoon.
        modelBuilder.Entity<Deelnemer>(d =>
        {
            d.Property(x => x.DeelnemerId).ValueGeneratedNever();

            d.HasOne(x => x.Persoon)
                .WithOne(p => p.Deelnemer)
                .HasForeignKey<Deelnemer>(x => x.DeelnemerId);
        });

        // Gedeelde primaire sleutel: Vrijwilliger en Persoon.
        modelBuilder.Entity<Vrijwilliger>(v =>
        {
            v.Property(x => x.VrijwilligersId)
                .ValueGeneratedNever();

            v.HasOne(x => x.Persoon)
                .WithOne(p => p.Vrijwilliger)
                .HasForeignKey<Vrijwilliger>(x => x.VrijwilligersId);

            v.HasOne(x => x.Gebruiker)
                .WithOne()
                .HasForeignKey<Vrijwilliger>(x => x.GebruikerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Koppeltabellen met samengestelde primaire sleutel.
        modelBuilder.Entity<EvenementSponsor>()
            .HasKey(x => new { x.EvenementId, x.SponsorId });

        modelBuilder.Entity<GebruikerRol>()
            .HasKey(x => new { x.GebruikerId, x.RolId });

        modelBuilder.Entity<RolRecht>()
            .HasKey(x => new { x.RolId, x.RechtId });

        modelBuilder.Entity<GebruikerDraaiboektaak>()
            .HasKey(x => new { x.GebruikerId, x.TaakId });

        // Contactvraag: Gebruiker is optioneel.
        modelBuilder.Entity<Contactvraag>()
            .HasOne(c => c.Gebruiker)
            .WithMany(g => g.Contactvragen)
            .HasForeignKey(c => c.GebruikerId)
            .IsRequired(false);

        // Geldbedragen.
        modelBuilder.Entity<Transactie>()
            .Property(t => t.Bedrag)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Betaling>()
            .Property(b => b.Bedrag)
            .HasPrecision(10, 2);
    }
}