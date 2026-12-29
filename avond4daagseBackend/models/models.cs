
namespace Avond4DaagseBackend.Models;

// ==========================================
// EVENEMENT EN BIJBEHORENDE GEGEVENS
// ==========================================

public class Evenement
{
    public int EvenementId { get; set; }
    public string Naam { get; set; } = string.Empty;
    public string Beschrijving { get; set; } = string.Empty;
    public DateOnly Datum { get; set; }
    public string Locatie { get; set; } = string.Empty;
    public bool InschrijvingGeopend { get; set; }
    public string Publicatiestatus { get; set; } = string.Empty;

    public int InzetSchemaId { get; set; }
    public InzetSchema InzetSchema { get; set; } = null!;

    public int PraktischeInformatieId { get; set; }
    public PraktischeInformatie PraktischeInformatie { get; set; } = null!;

    public ICollection<Route> Routes { get; set; } = new List<Route>();
    public ICollection<EvenementSponsor> EvenementSponsors { get; set; } = new List<EvenementSponsor>();
    public ICollection<Inschrijving> Inschrijvingen { get; set; } = new List<Inschrijving>();
}

public class InzetSchema
{
    public int InzetSchemaId { get; set; }
    public TimeOnly Tijd { get; set; }
    public DateOnly Datum { get; set; }
    public string Taak { get; set; } = string.Empty;

    public Evenement? Evenement { get; set; }
}

public class PraktischeInformatie
{
    public int PraktischeInformatieId { get; set; }
    public string Bereikbaarheid { get; set; } = string.Empty;
    public string Deelnemersinformatie { get; set; } = string.Empty;

    public Evenement? Evenement { get; set; }
}

public class Route
{
    public int RouteId { get; set; }
    public string Naam { get; set; } = string.Empty;
    public double Afstand { get; set; }
    public TimeOnly Starttijd { get; set; }
    public string Controlepost { get; set; } = string.Empty;

    public int? Wandelavond { get; set; }
    public string Startlocatie { get; set; } = string.Empty;
    public string GpxPuntenJson { get; set; } = "[]";

    public int EvenementId { get; set; }
    public Evenement Evenement { get; set; } = null!;
}

public class Sponsor
{
    public int SponsorId { get; set; }
    public string Naam { get; set; } = string.Empty;

    public ICollection<EvenementSponsor> EvenementSponsors { get; set; } = new List<EvenementSponsor>();
}

public class EvenementSponsor
{
    public int EvenementId { get; set; }
    public Evenement Evenement { get; set; } = null!;

    public int SponsorId { get; set; }
    public Sponsor Sponsor { get; set; } = null!;
}

// ==========================================
// PERSONEN
// ==========================================

public class Persoon
{
    public int PersoonId { get; set; }
    public string Achternaam { get; set; } = string.Empty;
    public string Voornaam { get; set; } = string.Empty;

    public Deelnemer? Deelnemer { get; set; }
    public Vrijwilliger? Vrijwilliger { get; set; }
    public ICollection<Contactvraag> Contactvragen { get; set; } = new List<Contactvraag>();
}

public class Deelnemer
{
    public int DeelnemerId { get; set; }
    public Persoon Persoon { get; set; } = null!;

    public int DeelnameId { get; set; }
    public Deelname Deelname { get; set; } = null!;

    // NIEUW: deelnemer koppelen aan een inschrijving.
    // Nullable zodat bestaande deelnemers blijven werken.
    public int? InschrijvingId { get; set; }
    public Inschrijving? Inschrijving { get; set; }

    public Begeleider? Begeleider { get; set; }
}

public class Deelname
{
    public int DeelnameId { get; set; }
    public string School { get; set; } = string.Empty;
    public string Groep { get; set; } = string.Empty;
    public int Geboortejaar { get; set; }
    public int HoeveelheidKeer { get; set; }
    public bool NeemtBegeleiderMee { get; set; }

    // NIEUW: volledige geboortedatum voor inschrijvingen.
    // Nullable om bestaande gegevens te behouden.
    public DateOnly? Geboortedatum { get; set; }

    public ICollection<Deelnemer> Deelnemers { get; set; } = new List<Deelnemer>();
}

public class Vrijwilliger
{
    public int VrijwilligersId { get; set; }
    public Persoon Persoon { get; set; } = null!;

    public string Beschikbaarheid { get; set; } = string.Empty;
    public string Telefoonnummer { get; set; } = string.Empty;
    public string Voorkeursrol { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Inzetting { get; set; } = string.Empty;

    public int? GebruikerId { get; set; }
    public Gebruiker? Gebruiker { get; set; }

    public string BeschikbaarheidJson { get; set; } = string.Empty;

    // Certificaatgegevens
    public byte[]? CertificaatBestand { get; set; }
    public string? CertificaatNaam { get; set; }
    public DateTime? CertificaatUploadDatum { get; set; }
    public string CertificaatStatus { get; set; } = "Ontbreekt";

    public ICollection<Taaktoewijzing> Taaktoewijzingen { get; set; }
        = new List<Taaktoewijzing>();
}

// ==========================================
// INSCHRIJVING EN BETALING
// ==========================================

public class Contactpersoon
{
    public int ContactpersoonId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Telefoonnummer { get; set; } = string.Empty;

    public ICollection<Inschrijving> Inschrijvingen { get; set; } = new List<Inschrijving>();
}

public class Inschrijving
{
    public int InschrijvingId { get; set; }
    public DateOnly Inschrijfdatum { get; set; }
    public string Status { get; set; } = string.Empty;
    public int AantalDeelnemers { get; set; }

    public int EvenementId { get; set; }
    public Evenement Evenement { get; set; } = null!;

    public int ContactpersoonId { get; set; }
    public Contactpersoon Contactpersoon { get; set; } = null!;

    public ICollection<Transactie> Transacties { get; set; } = new List<Transactie>();

    // NIEUW: de gekozen wandelafstand.
    public int AfstandKm { get; set; }

    // NIEUW: alle deelnemers bij deze inschrijving.
    public ICollection<Deelnemer> Deelnemers { get; set; } = new List<Deelnemer>();
}

public class Transactie
{
    public int TransactieId { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateOnly Datum { get; set; }
    public decimal Bedrag { get; set; }
    public string Omschrijving { get; set; } = string.Empty;
    public string Categorie { get; set; } = string.Empty;
    public string Rekening { get; set; } = string.Empty;
    public string Betaalstatus { get; set; } = string.Empty;
    public string Factuur { get; set; } = string.Empty;

    public int? InschrijvingId { get; set; }
    public Inschrijving? Inschrijving { get; set; }

    public Betaling? Betaling { get; set; }
    public string? StripeCheckoutSessionId { get; set; }
}

public class Betaling
{
    public int BetalingId { get; set; }
    public decimal Bedrag { get; set; }
    public DateOnly Betaaldatum { get; set; }
    public string Status { get; set; } = string.Empty;

    public int TransactieId { get; set; }
    public Transactie Transactie { get; set; } = null!;
}

// ==========================================
// GEBRUIKERS, ROLLEN EN RECHTEN
// ==========================================

public class Gebruiker
{
    public int GebruikerId { get; set; }
    public string Naam { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Wachtwoord { get; set; } = string.Empty;
    public string? School { get; set; }   // alleen ingevuld bij docenten

    public ICollection<GebruikerRol> GebruikerRollen { get; set; } = new List<GebruikerRol>();
    public ICollection<GebruikerDraaiboektaak> GebruikerDraaiboektaken { get; set; } = new List<GebruikerDraaiboektaak>();
    public ICollection<Contactvraag> Contactvragen { get; set; } = new List<Contactvraag>();
}

public class Rol
{
    public int RolId { get; set; }
    public string Naam { get; set; } = string.Empty;

    public ICollection<GebruikerRol> GebruikerRollen { get; set; } = new List<GebruikerRol>();
    public ICollection<RolRecht> RolRechten { get; set; } = new List<RolRecht>();
}

public class Recht
{
    public int RechtId { get; set; }
    public string Naam { get; set; } = string.Empty;

    public ICollection<RolRecht> RolRechten { get; set; } = new List<RolRecht>();
}

public class GebruikerRol
{
    public int GebruikerId { get; set; }
    public Gebruiker Gebruiker { get; set; } = null!;

    public int RolId { get; set; }
    public Rol Rol { get; set; } = null!;
}

public class RolRecht
{
    public int RolId { get; set; }
    public Rol Rol { get; set; } = null!;

    public int RechtId { get; set; }
    public Recht Recht { get; set; } = null!;
}

// ==========================================
// CONTACTVRAGEN
// ==========================================

public class Contactvraag
{
    public int ContactvraagId { get; set; }
    public string Voornaam { get; set; } = string.Empty;
    public string Achternaam { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Onderwerp { get; set; } = string.Empty;
    public string Bericht { get; set; } = string.Empty;
    public DateOnly Datum { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Conceptreactie { get; set; }

    public int PersoonId { get; set; }
    public Persoon Persoon { get; set; } = null!;

    public int? GebruikerId { get; set; }
    public Gebruiker? Gebruiker { get; set; }
}

// ==========================================
// DRAAIBOEK EN TAKEN
// ==========================================

public class Draaiboektaak
{
    public int TaakId { get; set; }
    public string Titel { get; set; } = string.Empty;
    public string Beschrijving { get; set; } = string.Empty;
    public DateOnly Datum { get; set; }
    public string Categorie { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Verantwoordelijke { get; set; } = string.Empty;

    public ICollection<GebruikerDraaiboektaak> GebruikerDraaiboektaken { get; set; } = new List<GebruikerDraaiboektaak>();
    public ICollection<Taaktoewijzing> Taaktoewijzingen { get; set; } = new List<Taaktoewijzing>();
}

public class GebruikerDraaiboektaak
{
    public int GebruikerId { get; set; }
    public Gebruiker Gebruiker { get; set; } = null!;

    public int TaakId { get; set; }
    public Draaiboektaak Draaiboektaak { get; set; } = null!;
}

public class Taaktoewijzing
{
    public int ToewijzingId { get; set; }

    public int VrijwilligersId { get; set; }
    public Vrijwilliger Vrijwilliger { get; set; } = null!;

    public int TaakId { get; set; }
    public Draaiboektaak Draaiboektaak { get; set; } = null!;
}

// Eén begeleider per deelnemer. Oude deelnemers kunnen zonder begeleider blijven.
public class Begeleider
{
    public int BegeleiderId { get; set; }
    public int DeelnemerId { get; set; }
    public Deelnemer Deelnemer { get; set; } = null!;
    public string Naam { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Status { get; set; } = "In afwachting";
    public string BevestigingToken { get; set; } = string.Empty;
}
