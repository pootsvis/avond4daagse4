
using Avond4DaagseBackend.Services;
using Xunit;

namespace Avond4Daagse.Tests.Services;

public class WebsiteInhoudDefaultsTests
{
    [Fact]
    public void MaakStandaardInhoud_GeeftWebsiteInhoudTerug()
    {
        var resultaat = WebsiteInhoudDefaults.MaakStandaardInhoud();

        Assert.NotNull(resultaat);
    }

    [Fact]
    public void MaakStandaardInhoud_VultHomepageInhoud()
    {
        var resultaat = WebsiteInhoudDefaults.MaakStandaardInhoud();

        Assert.Equal(
            "Vier avonden. Duizend herinneringen.",
            resultaat.HeroTitel
        );

        Assert.Equal(
            "Vier avonden. Eén bijzonder avontuur.",
            resultaat.ProgrammaTitel
        );

        Assert.Equal(
            "SAMEN OP PAD",
            resultaat.AfsluitingLabel
        );
    }

    [Fact]
    public void MaakStandaardInhoud_VultRoutesInhoud()
    {
        var resultaat = WebsiteInhoudDefaults.MaakStandaardInhoud();

        Assert.Equal(
            "ONTDEK DE WANDELING",
            resultaat.RoutesHeroLabel
        );

        Assert.Equal(
            "Elke avond een nieuw avontuur.",
            resultaat.RoutesHeroTitel
        );

        Assert.NotEmpty(resultaat.RoutesVoorlopigTekst);
    }

    [Fact]
    public void MaakStandaardInhoud_VultPraktischeInformatie()
    {
        var resultaat = WebsiteInhoudDefaults.MaakStandaardInhoud();

        Assert.Equal(
            "ALLES OP EEN RIJTJE",
            resultaat.PraktischHeroLabel
        );

        Assert.Equal(
            "Goede schoenen",
            resultaat.Voorbereiding1Titel
        );

        Assert.Equal(
            "Genoeg drinken",
            resultaat.Voorbereiding2Titel
        );
    }

    [Fact]
    public void MaakStandaardInhoud_VultVeelgesteldeVragen()
    {
        var resultaat = WebsiteInhoudDefaults.MaakStandaardInhoud();

        Assert.Equal(
            "VEELGESTELDE VRAGEN",
            resultaat.VeelgesteldeVragenLabel
        );

        Assert.Equal(
            "Heb je nog vragen?",
            resultaat.VeelgesteldeVragenTitel
        );
    }

    [Fact]
    public void MaakStandaardInhoud_VultContactInhoud()
    {
        var resultaat = WebsiteInhoudDefaults.MaakStandaardInhoud();

        Assert.Equal(
            "WE HOREN GRAAG VAN JE",
            resultaat.ContactHeroLabel
        );

        Assert.Equal(
            "Een vraag? Laat van je horen.",
            resultaat.ContactHeroTitel
        );
    }

    [Fact]
    public void MaakStandaardInhoud_VultSponsorInhoud()
    {
        var resultaat = WebsiteInhoudDefaults.MaakStandaardInhoud();

        Assert.Equal(
            "SAMEN MAKEN WE HET MOGELIJK",
            resultaat.SponsorHeroLabel
        );

        Assert.Equal(
            "Onze partners.",
            resultaat.SponsorDankTitel
        );
    }

    [Fact]
    public void MaakStandaardInhoud_VultInschrijfInhoud()
    {
        var resultaat = WebsiteInhoudDefaults.MaakStandaardInhoud();

        Assert.Equal(
            "DOE MEE IN 2027",
            resultaat.InschrijfHeroLabel
        );

        Assert.Equal(
            "Wie loopt er mee?",
            resultaat.InschrijfFormulierTitel
        );
    }

    [Fact]
    public void MaakStandaardInhoud_VultFooter()
    {
        var resultaat = WebsiteInhoudDefaults.MaakStandaardInhoud();

        Assert.Equal(
            "Vier avonden. Duizend herinneringen.",
            resultaat.FooterSlogan
        );
    }
}
