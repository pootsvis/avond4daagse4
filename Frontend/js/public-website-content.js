
document.addEventListener("DOMContentLoaded", () => {

    const API_URL = "http://localhost:5278";

    // Haalt een tekst op uit de website-inhoud.
    // Werkt zowel met camelCase als PascalCase.
    function tekst(data, naam) {
        const camelCase = naam.charAt(0).toLowerCase() + naam.slice(1);

        return data[camelCase] ?? data[naam] ?? "";
    }

    // Past alleen teksten aan als er een waarde uit de database is.
    // Zo blijven bestaande teksten staan als een veld leeg is.
    function wijzigTekst(element, waarde) {
        if (!element || !waarde || !waarde.trim()) {
            return;
        }

        element.textContent = waarde;
    }

    // Haalt de website-inhoud uit de backend.
    async function laadWebsiteInhoud() {
        try {
            const response = await fetch(`${API_URL}/api/WebsiteInhoud`, {
                cache: "no-store"
            });

            if (!response.ok) {
                throw new Error("Website-inhoud kon niet worden opgehaald.");
            }

            const inhoud = await response.json();

            laadRoutes(inhoud);
            laadPraktischeInformatie(inhoud);
            laadContact(inhoud);
            laadSponsoren(inhoud);
            laadFooter(inhoud);

        } catch (error) {
            console.error("Fout bij laden website-inhoud:", error);
        }
    }

    // ==========================================
    // ROUTES
    // ==========================================

    function laadRoutes(inhoud) {
        if (!document.body.classList.contains("pp-routes")) {
            return;
        }

        const hero = document.querySelector(".pp-hero--routes");

        wijzigTekst(
            hero?.querySelector(".pp-eyebrow"),
            tekst(inhoud, "RoutesHeroLabel")
        );

        wijzigTekst(
            hero?.querySelector(".pp-title"),
            tekst(inhoud, "RoutesHeroTitel")
        );

        wijzigTekst(
            hero?.querySelector(".pp-lead"),
            tekst(inhoud, "RoutesHeroBeschrijving")
        );

        const notice = document.querySelector("#routes-overzicht .pp-notice");

        wijzigTekst(
            notice?.querySelector("strong"),
            tekst(inhoud, "RoutesVoorlopigLabel")
        );

        wijzigTekst(
            notice?.querySelector("p"),
            tekst(inhoud, "RoutesVoorlopigTekst")
        );

        const werkwijze = document.querySelector(".pp-section--white");

        wijzigTekst(
            werkwijze?.querySelector(".pp-eyebrow"),
            tekst(inhoud, "RoutesWerkwijzeLabel")
        );

        wijzigTekst(
            werkwijze?.querySelector(".pp-section-title"),
            tekst(inhoud, "RoutesWerkwijzeTitel")
        );

        const stappen = document.querySelectorAll(".pp-step");

        const routeVelden = [
            ["RoutesKiesAfstandTitel", "RoutesKiesAfstandTekst"],
            ["RoutesBekijkRouteTitel", "RoutesBekijkRouteTekst"],
            ["RoutesWandelSamenTitel", "RoutesWandelSamenTekst"]
        ];

        stappen.forEach((stap, index) => {
            const velden = routeVelden[index];

            if (!velden) {
                return;
            }

            wijzigTekst(
                stap.querySelector("h3"),
                tekst(inhoud, velden[0])
            );

            wijzigTekst(
                stap.querySelector("p"),
                tekst(inhoud, velden[1])
            );
        });
    }

    // ==========================================
    // PRAKTISCHE INFORMATIE
    // ==========================================

    function laadPraktischeInformatie(inhoud) {
        if (!document.body.classList.contains("pp-info")) {
            return;
        }

        const hero = document.querySelector(".pp-hero--info");

        wijzigTekst(
            hero?.querySelector(".pp-eyebrow"),
            tekst(inhoud, "PraktischHeroLabel")
        );

        wijzigTekst(
            hero?.querySelector(".pp-title"),
            tekst(inhoud, "PraktischHeroTitel")
        );

        wijzigTekst(
            hero?.querySelector(".pp-lead"),
            tekst(inhoud, "PraktischHeroBeschrijving")
        );

        const overzicht = document.querySelector(
            ".pp-section--soft:not(#veelgestelde-vragen)"
        );

        wijzigTekst(
            overzicht?.querySelector(".pp-eyebrow"),
            tekst(inhoud, "PraktischOverzichtLabel")
        );

        wijzigTekst(
            overzicht?.querySelector(".pp-section-title"),
            tekst(inhoud, "PraktischOverzichtTitel")
        );

        wijzigTekst(
            overzicht?.querySelector(".pp-muted"),
            tekst(inhoud, "PraktischOverzichtTekst")
        );

        const voorbereiding = document.querySelector(".pp-section--white");

        wijzigTekst(
            voorbereiding?.querySelector(".pp-eyebrow"),
            tekst(inhoud, "PraktischVoorbereidingLabel")
        );

        wijzigTekst(
            voorbereiding?.querySelector(".pp-section-title"),
            tekst(inhoud, "PraktischVoorbereidingTitel")
        );

        wijzigTekst(
            voorbereiding?.querySelector(".pp-lead"),
            tekst(inhoud, "PraktischVoorbereidingBeschrijving")
        );

        const kaarten = voorbereiding?.querySelectorAll(".pp-card") || [];

        for (let i = 0; i < 4; i++) {
            const nummer = i + 1;
            const kaart = kaarten[i];

            if (!kaart) {
                continue;
            }

            wijzigTekst(
                kaart.querySelector("h3"),
                tekst(inhoud, `Voorbereiding${nummer}Titel`)
            );

            wijzigTekst(
                kaart.querySelector("p"),
                tekst(inhoud, `Voorbereiding${nummer}Tekst`)
            );
        }

        const faq = document.querySelector("#veelgestelde-vragen");

        wijzigTekst(
            faq?.querySelector(".pp-eyebrow"),
            tekst(inhoud, "VeelgesteldeVragenLabel")
        );

        wijzigTekst(
            faq?.querySelector(".pp-section-title"),
            tekst(inhoud, "VeelgesteldeVragenTitel")
        );

        const hulp = faq?.querySelector("aside");

        wijzigTekst(
            hulp?.querySelector(".pp-eyebrow"),
            tekst(inhoud, "PraktischHulpLabel")
        );

        wijzigTekst(
            hulp?.querySelector("h3"),
            tekst(inhoud, "PraktischHulpTitel")
        );

        wijzigTekst(
            hulp?.querySelector("p"),
            tekst(inhoud, "PraktischHulpTekst")
        );
    }

    // ==========================================
    // CONTACT
    // ==========================================

    function laadContact(inhoud) {
        if (!document.body.classList.contains("pp-contact")) {
            return;
        }

        const hero = document.querySelector(".pp-hero--contact");

        wijzigTekst(
            hero?.querySelector(".pp-eyebrow"),
            tekst(inhoud, "ContactHeroLabel")
        );

        wijzigTekst(
            hero?.querySelector(".pp-title"),
            tekst(inhoud, "ContactHeroTitel")
        );

        wijzigTekst(
            hero?.querySelector(".pp-lead"),
            tekst(inhoud, "ContactHeroBeschrijving")
        );

        const panel = document.querySelector(".pp-contact-panel");

        wijzigTekst(
            panel?.querySelector(".pp-eyebrow"),
            tekst(inhoud, "ContactOrganisatieLabel")
        );

        wijzigTekst(
            panel?.querySelector("h2"),
            tekst(inhoud, "ContactOrganisatieTitel")
        );

        wijzigTekst(
            panel?.querySelector("h2 + p"),
            tekst(inhoud, "ContactOrganisatieBeschrijving")
        );

        const blokken = panel?.querySelectorAll(":scope > div") || [];

        if (blokken[0]) {
            wijzigTekst(
                blokken[0].querySelector("h3"),
                tekst(inhoud, "ContactDeelnameTitel")
            );

            wijzigTekst(
                blokken[0].querySelector("p"),
                tekst(inhoud, "ContactDeelnameTekst")
            );
        }

        if (blokken[1]) {
            wijzigTekst(
                blokken[1].querySelector("h3"),
                tekst(inhoud, "ContactSamenwerkenTitel")
            );

            wijzigTekst(
                blokken[1].querySelector("p"),
                tekst(inhoud, "ContactSamenwerkenTekst")
            );
        }

        const formulier = document.querySelector(".pp-contact-panel .pp-card");

        wijzigTekst(
            formulier?.querySelector(".pp-eyebrow"),
            tekst(inhoud, "ContactFormulierLabel")
        );

        wijzigTekst(
            formulier?.querySelector(".pp-section-title"),
            tekst(inhoud, "ContactFormulierTitel")
        );

        wijzigTekst(
            formulier?.querySelector(".pp-muted"),
            tekst(inhoud, "ContactFormulierBeschrijving")
        );

        wijzigTekst(
            formulier?.querySelector(".pp-notice"),
            tekst(inhoud, "ContactFormulierOpslagTekst")
        );

        const afsluiting = document.querySelector(".pp-section--soft .pp-two");

        wijzigTekst(
            afsluiting?.querySelector(".pp-eyebrow"),
            tekst(inhoud, "ContactAfsluitingLabel")
        );

        wijzigTekst(
            afsluiting?.querySelector("h2"),
            tekst(inhoud, "ContactAfsluitingTitel")
        );

        wijzigTekst(
            afsluiting?.querySelector("p"),
            tekst(inhoud, "ContactAfsluitingTekst")
        );
    }

    // ==========================================
    // SPONSOREN
    // ==========================================

    function laadSponsoren(inhoud) {
        if (!document.body.classList.contains("pp-sponsors")) {
            return;
        }

        const hero = document.querySelector(".sp-hero");

        wijzigTekst(
            hero?.querySelector(".sp-eyebrow-light"),
            tekst(inhoud, "SponsorHeroLabel")
        );

        wijzigSponsorTitel(
            hero?.querySelector(".sp-hero-title"),
            tekst(inhoud, "SponsorHeroTitel")
        );

        wijzigTekst(
            hero?.querySelector(".sp-hero-description"),
            tekst(inhoud, "SponsorHeroBeschrijving")
        );

        const partners = document.querySelector(".sp-section-intro");

        wijzigTekst(
            partners?.querySelector(".sp-eyebrow"),
            tekst(inhoud, "SponsorDatabaseLabel")
        );

        wijzigTekst(
            partners?.querySelector("h2"),
            tekst(inhoud, "SponsorDatabaseTitel")
        );

        wijzigTekst(
            partners?.querySelector("p"),
            tekst(inhoud, "SponsorDatabaseTekst")
        );

        wijzigTekst(
            document.querySelector(".sp-source-note p"),
            tekst(inhoud, "SponsorBronTekst")
        );

        const samenwerken = document.querySelector(".sp-join-panel");

        wijzigTekst(
            samenwerken?.querySelector(".sp-eyebrow-light"),
            tekst(inhoud, "SponsorSamenwerkenLabel")
        );

        wijzigTekst(
            samenwerken?.querySelector("h2"),
            tekst(inhoud, "SponsorSamenwerkenTitel")
        );

        const teksten = samenwerken?.querySelectorAll("p") || [];

        wijzigTekst(
            teksten[0],
            tekst(inhoud, "SponsorSamenwerkenTekst")
        );

        wijzigTekst(
            teksten[1],
            tekst(inhoud, "SponsorSamenwerkenExtraTekst")
        );
    }

    // Past de sponsortitel aan zonder de bestaande span-opmaak te verwijderen.
    function wijzigSponsorTitel(element, waarde) {
        if (!element || !waarde || !waarde.trim()) {
            return;
        }

        const accent = element.querySelector("span");

        if (!accent) {
            element.textContent = waarde;
            return;
        }

        const woorden = waarde.trim().split(/\s+/);

        if (woorden.length < 2) {
            element.textContent = waarde;
            return;
        }

        const accentTekst = woorden.slice(-2).join(" ");
        const gewoneTekst = woorden.slice(0, -2).join(" ");

        element.firstChild.textContent = gewoneTekst + " ";
        accent.textContent = accentTekst;
    }

    // ==========================================
    // FOOTER
    // ==========================================

    function laadFooter(inhoud) {
        const slogan = tekst(inhoud, "FooterSlogan");

        if (!slogan) {
            return;
        }

        document.querySelectorAll(".pp-footer-inner > div p").forEach(element => {
            wijzigTekst(element, slogan);
        });
    }

    laadWebsiteInhoud();
});
