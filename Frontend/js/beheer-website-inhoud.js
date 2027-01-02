
// ==========================================
// AVOND4DAAGSE
// ALGEMENE WEBSITE-INHOUD BEHEREN
// ==========================================

document.addEventListener("DOMContentLoaded", () => {

    const API_URL = "http://localhost:5278";

    const $ = id => document.getElementById(id);

    const editor = $("wiEditor");
    const fieldsContainer = $("wiFields");
    const message = $("wiMessage");
    const form = $("wiForm");
    const saveButton = $("wiSaveButton");

    const faqList = $("wiFaqList");
    const faqDialog = $("wiFaqDialog");
    const faqForm = $("wiFaqForm");

    let huidigeVragen = [];
    let teBewerkenVraagId = null;

    // ======================================
    // 1. VELDEN PER PAGINA
    // ======================================

    const veldGroepen = [

        {
            titel: "Homepage",
            velden: [
                ["HeroTitel", "Hoofdtitel", "text"],
                ["HeroBeschrijving", "Beschrijving", "textarea"],
                ["ProgrammaTitel", "Titel wandelprogramma", "text"],
                ["ProgrammaBeschrijving", "Beschrijving wandelprogramma", "textarea"],
                ["PlanningOpmerking", "Opmerking planning", "textarea"],
                ["ProgrammaDisclaimer", "Disclaimer wandelprogramma", "textarea"],
                ["InschrijvenBeschrijving", "Beschrijving inschrijven", "textarea"],
                ["PraktischeInfoBeschrijving", "Beschrijving praktische informatie", "textarea"],
                ["ContactBeschrijving", "Beschrijving contact", "textarea"],
                ["AfsluitingLabel", "Label afsluitende sectie", "text"],
                ["AfsluitingTitel", "Titel afsluitende sectie", "text"],
                ["AfsluitingBeschrijving", "Beschrijving afsluitende sectie", "textarea"]
            ]
        },

        {
            titel: "Routes",
            velden: [
                ["RoutesHeroLabel", "Bovenkop", "text"],
                ["RoutesHeroTitel", "Hoofdtitel", "text"],
                ["RoutesHeroBeschrijving", "Beschrijving", "textarea"],
                ["RoutesVoorlopigLabel", "Label voorlopige routeinformatie", "text"],
                ["RoutesVoorlopigTekst", "Tekst voorlopige routeinformatie", "textarea"],
                ["RoutesWerkwijzeLabel", "Bovenkop werkwijze", "text"],
                ["RoutesWerkwijzeTitel", "Titel werkwijze", "text"],
                ["RoutesKiesAfstandTitel", "Titel: Kies je afstand", "text"],
                ["RoutesKiesAfstandTekst", "Tekst: Kies je afstand", "textarea"],
                ["RoutesBekijkRouteTitel", "Titel: Bekijk de route", "text"],
                ["RoutesBekijkRouteTekst", "Tekst: Bekijk de route", "textarea"],
                ["RoutesWandelSamenTitel", "Titel: Wandel samen", "text"],
                ["RoutesWandelSamenTekst", "Tekst: Wandel samen", "textarea"]
            ]
        },

        {
            titel: "Praktische informatie",
            velden: [
                ["PraktischHeroLabel", "Bovenkop", "text"],
                ["PraktischHeroTitel", "Hoofdtitel", "text"],
                ["PraktischHeroBeschrijving", "Beschrijving", "textarea"],
                ["PraktischOverzichtLabel", "Label overzicht", "text"],
                ["PraktischOverzichtTitel", "Titel overzicht", "text"],
                ["PraktischOverzichtTekst", "Tekst overzicht", "textarea"],
                ["PraktischVoorbereidingLabel", "Label voorbereiding", "text"],
                ["PraktischVoorbereidingTitel", "Titel voorbereiding", "text"],
                ["PraktischVoorbereidingBeschrijving", "Beschrijving voorbereiding", "textarea"],
                ["Voorbereiding1Titel", "Voorbereiding 1: titel", "text"],
                ["Voorbereiding1Tekst", "Voorbereiding 1: tekst", "textarea"],
                ["Voorbereiding2Titel", "Voorbereiding 2: titel", "text"],
                ["Voorbereiding2Tekst", "Voorbereiding 2: tekst", "textarea"],
                ["Voorbereiding3Titel", "Voorbereiding 3: titel", "text"],
                ["Voorbereiding3Tekst", "Voorbereiding 3: tekst", "textarea"],
                ["Voorbereiding4Titel", "Voorbereiding 4: titel", "text"],
                ["Voorbereiding4Tekst", "Voorbereiding 4: tekst", "textarea"],
                ["VeelgesteldeVragenLabel", "Label veelgestelde vragen", "text"],
                ["VeelgesteldeVragenTitel", "Titel veelgestelde vragen", "text"],
                ["PraktischHulpLabel", "Label hulpblok", "text"],
                ["PraktischHulpTitel", "Titel hulpblok", "text"],
                ["PraktischHulpTekst", "Tekst hulpblok", "textarea"]
            ]
        },

        {
            titel: "Contact",
            velden: [
                ["ContactHeroLabel", "Bovenkop", "text"],
                ["ContactHeroTitel", "Hoofdtitel", "text"],
                ["ContactHeroBeschrijving", "Beschrijving", "textarea"],
                ["ContactOrganisatieLabel", "Label organisatie", "text"],
                ["ContactOrganisatieTitel", "Titel organisatie", "text"],
                ["ContactOrganisatieBeschrijving", "Beschrijving organisatie", "textarea"],
                ["ContactDeelnameTitel", "Titel deelname", "text"],
                ["ContactDeelnameTekst", "Tekst deelname", "textarea"],
                ["ContactSamenwerkenTitel", "Titel samenwerken", "text"],
                ["ContactSamenwerkenTekst", "Tekst samenwerken", "textarea"],
                ["ContactFormulierLabel", "Label contactformulier", "text"],
                ["ContactFormulierTitel", "Titel contactformulier", "text"],
                ["ContactFormulierBeschrijving", "Beschrijving contactformulier", "textarea"],
                ["ContactFormulierOpslagTekst", "Tekst bij verzenden/opslag", "textarea"],
                ["ContactAfsluitingLabel", "Label afsluiting", "text"],
                ["ContactAfsluitingTitel", "Titel afsluiting", "text"],
                ["ContactAfsluitingTekst", "Tekst afsluiting", "textarea"]
            ]
        },

        {
            titel: "Sponsoren",
            velden: [
                ["SponsorHeroLabel", "Bovenkop", "text"],
                ["SponsorHeroTitel", "Hoofdtitel", "text"],
                ["SponsorHeroBeschrijving", "Beschrijving", "textarea"],
                ["SponsorDatabaseLabel", "Label sponsoren uit database", "text"],
                ["SponsorDatabaseTitel", "Titel sponsoren uit database", "text"],
                ["SponsorDatabaseTekst", "Beschrijving sponsoren uit database", "textarea"],
                ["SponsorDankLabel", "Label dankwoord", "text"],
                ["SponsorDankTitel", "Titel dankwoord", "text"],
                ["SponsorDankTekst", "Beschrijving dankwoord", "textarea"],
                ["SponsorBronTekst", "Tekst sponsorenoverzicht vorige editie", "textarea"],
                ["SponsorSamenwerkenLabel", "Label samenwerken", "text"],
                ["SponsorSamenwerkenTitel", "Titel samenwerken", "text"],
                ["SponsorSamenwerkenTekst", "Beschrijving samenwerken", "textarea"],
                ["SponsorSamenwerkenExtraTekst", "Aanvullende tekst samenwerken", "textarea"]
            ]
        },

        {
            titel: "Inschrijven",
            velden: [
                ["InschrijfHeroLabel", "Bovenkop", "text"],
                ["InschrijfHeroTitel", "Hoofdtitel", "text"],
                ["InschrijfHeroBeschrijving", "Beschrijving", "textarea"],
                ["InschrijfFormulierLabel", "Label inschrijfformulier", "text"],
                ["InschrijfFormulierTitel", "Titel inschrijfformulier", "text"],
                ["InschrijfFormulierBeschrijving", "Beschrijving inschrijfformulier", "textarea"],
                ["InschrijfMeldingTitel", "Titel melding", "text"],
                ["InschrijfMeldingTekst", "Tekst melding", "textarea"],
                ["InschrijfWistJeDatTitel", "Titel Wist je dat", "text"],
                ["InschrijfWistJeDatTekst", "Tekst Wist je dat", "textarea"],
                ["InschrijfAfsluitingLabel", "Label afsluiting", "text"],
                ["InschrijfAfsluitingTitel", "Titel afsluiting", "text"],
                ["InschrijfAfsluitingTekst", "Tekst afsluiting", "textarea"]
            ]
        },

        {
            titel: "Footer",
            velden: [
                ["FooterSlogan", "Footerslogan", "text"]
            ]
        }

    ];

    // ======================================
    // 2. API-FUNCTIES
    // ======================================

    async function apiRequest(path, options = {}) {

        const response = await fetch(API_URL + path, {
            credentials: "include",
            cache: "no-store",
            ...options,
            headers: {
                "Accept": "application/json",
                ...(options.headers || {})
            }
        });

        if (response.status === 401) {
            throw new Error("Je bent niet ingelogd. Log opnieuw in.");
        }

        if (response.status === 403) {
            throw new Error("Je hebt geen toestemming voor deze actie.");
        }

        if (!response.ok) {

            const tekst = await response.text();

            throw new Error(
                tekst || "Er is iets misgegaan. HTTP " + response.status
            );
        }

        if (response.status === 204) {
            return null;
        }

        const tekst = await response.text();

        return tekst ? JSON.parse(tekst) : null;
    }

    function naarCamelCase(naam) {
        return naam.charAt(0).toLowerCase() + naam.slice(1);
    }

    // ======================================
    // 3. MELDINGEN TONEN
    // ======================================

    function toonMelding(tekst, type = "success") {

        message.textContent = tekst;
        message.className = "wi-message wi-visible wi-" + type;

        message.scrollIntoView({
            behavior: "smooth",
            block: "nearest"
        });
    }

    function verbergMelding() {

        message.textContent = "";
        message.className = "wi-message";
    }

    // ======================================
    // 4. TEKSTVELDEN OPBOUWEN
    // ======================================

    function maakVelden() {

        fieldsContainer.replaceChildren();

        veldGroepen.forEach((groep, groepIndex) => {

            const details = document.createElement("details");
            details.className = "wi-group";

            const summary = document.createElement("summary");
            summary.textContent = groep.titel;

            const inhoud = document.createElement("div");
            inhoud.className = "wi-group-content";

            groep.velden.forEach(veld => {

                const [naam, label, type] = veld;

                const wrapper = document.createElement("div");
                wrapper.className = "wi-field";

                const veldLabel = document.createElement("label");
                veldLabel.textContent = label;
                veldLabel.htmlFor = "wi-" + naam;

                let invoer;

                if (type === "textarea") {

                    invoer = document.createElement("textarea");
                    invoer.rows = 3;

                } else {

                    invoer = document.createElement("input");
                    invoer.type = "text";
                }

                invoer.id = "wi-" + naam;
                invoer.name = naam;

                wrapper.append(veldLabel, invoer);
                inhoud.appendChild(wrapper);
            });

            details.append(summary, inhoud);
            fieldsContainer.appendChild(details);
        });
    }

    // ======================================
    // 5. ALGEMENE WEBSITE-INHOUD OPHALEN
    // ======================================

    async function laadWebsiteInhoud() {

        verbergMelding();
        editor.hidden = true;

        try {

            const inhoud = await apiRequest(
                "/api/WebsiteInhoud"
            );

            if (!inhoud) {
                throw new Error("Geen website-inhoud ontvangen.");
            }

            maakVelden();

            veldGroepen.forEach(groep => {

                groep.velden.forEach(veld => {

                    const naam = veld[0];
                    const invoer = $("wi-" + naam);

                    if (invoer) {
                        invoer.value = inhoud[naarCamelCase(naam)] ?? "";
                    }
                });
            });

            editor.hidden = false;

            await laadVeelgesteldeVragen();

        } catch (error) {

            console.error(error);

            toonMelding(
                "Website-inhoud laden mislukt: " + error.message,
                "error"
            );
        }
    }

    // ======================================
    // 6. WEBSITE-INHOUD OPSLAAN
    // ======================================

    async function slaWebsiteInhoudOp(event) {

        event.preventDefault();

        const inhoud = {};

        veldGroepen.forEach(groep => {

            groep.velden.forEach(veld => {

                const naam = veld[0];
                const invoer = $("wi-" + naam);

                inhoud[naarCamelCase(naam)] = invoer.value.trim();
            });
        });

        saveButton.disabled = true;
        saveButton.textContent = "Opslaan...";

        try {

            await apiRequest("/api/WebsiteInhoud", {
                method: "PUT",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(inhoud)
            });

            toonMelding(
                "De website-inhoud is opgeslagen."
            );

        } catch (error) {

            console.error(error);

            toonMelding(
                "Opslaan mislukt: " + error.message,
                "error"
            );

        } finally {

            saveButton.disabled = false;
            saveButton.textContent = "Wijzigingen opslaan";
        }
    }

    // ======================================
    // 7. VEELGESTELDE VRAGEN OPHALEN
    // ======================================

    async function laadVeelgesteldeVragen() {

        faqList.replaceChildren();

        try {

            huidigeVragen = await apiRequest(
                "/api/VeelgesteldeVraag"
            );

            if (!Array.isArray(huidigeVragen)) {
                huidigeVragen = [];
            }

            if (huidigeVragen.length === 0) {

                const leeg = document.createElement("p");

                leeg.textContent =
                    "Er zijn nog geen veelgestelde vragen toegevoegd.";

                faqList.appendChild(leeg);
                return;
            }

            huidigeVragen.forEach(vraag => {

                const item = document.createElement("article");
                item.className = "wi-faq-item";

                const titel = document.createElement("h3");
                titel.textContent = vraag.vraag;

                const antwoord = document.createElement("p");
                antwoord.textContent = vraag.antwoord;

                const volgorde = document.createElement("small");
                volgorde.textContent = "Volgorde: " + vraag.volgorde;

                const acties = document.createElement("div");
                acties.className = "wi-faq-actions";

                const bewerken = document.createElement("button");
                bewerken.type = "button";
                bewerken.textContent = "Bewerken";

                bewerken.addEventListener("click", () => {
                    openVraagBewerken(vraag);
                });

                const verwijderen = document.createElement("button");
                verwijderen.type = "button";
                verwijderen.textContent = "Verwijderen";
                verwijderen.className = "wi-delete";

                verwijderen.addEventListener("click", () => {
                    verwijderVraag(vraag);
                });

                acties.append(bewerken, verwijderen);
                item.append(titel, antwoord, volgorde, acties);
                faqList.appendChild(item);
            });

        } catch (error) {

            console.error(error);

            const fout = document.createElement("p");

            fout.textContent =
                "De veelgestelde vragen konden niet worden geladen: " +
                error.message;

            faqList.appendChild(fout);
        }
    }

    // ======================================
    // 8. NIEUWE VRAAG OPENEN
    // ======================================

    function openVraagToevoegen() {

        teBewerkenVraagId = null;

        $("wiFaqDialogTitle").textContent = "Vraag toevoegen";
        $("wiFaqQuestion").value = "";
        $("wiFaqAnswer").value = "";

        const hoogsteVolgorde = huidigeVragen.reduce(
            (hoogste, vraag) => Math.max(hoogste, vraag.volgorde),
            0
        );

        $("wiFaqOrder").value = hoogsteVolgorde + 1;

        faqDialog.showModal();
    }

    // ======================================
    // 9. BESTAANDE VRAAG BEWERKEN
    // ======================================

    function openVraagBewerken(vraag) {

        teBewerkenVraagId = vraag.veelgesteldeVraagId;

        $("wiFaqDialogTitle").textContent = "Vraag bewerken";
        $("wiFaqQuestion").value = vraag.vraag;
        $("wiFaqAnswer").value = vraag.antwoord;
        $("wiFaqOrder").value = vraag.volgorde;

        faqDialog.showModal();
    }

    // ======================================
    // 10. VRAAG OPSLAAN
    // ======================================

    async function slaVraagOp(event) {

        event.preventDefault();

        const vraag = {
            vraag: $("wiFaqQuestion").value.trim(),
            antwoord: $("wiFaqAnswer").value.trim(),
            volgorde: Number($("wiFaqOrder").value)
        };

        if (!vraag.vraag || !vraag.antwoord) {

            window.alert("Vul zowel de vraag als het antwoord in.");
            return;
        }

        const isBewerken = teBewerkenVraagId !== null;

        const pad = isBewerken
            ? "/api/VeelgesteldeVraag/" + teBewerkenVraagId
            : "/api/VeelgesteldeVraag";

        $("wiFaqSave").disabled = true;

        try {

            await apiRequest(pad, {
                method: isBewerken ? "PUT" : "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(vraag)
            });

            faqDialog.close();

            await laadVeelgesteldeVragen();

            toonMelding(
                isBewerken
                    ? "De vraag is aangepast."
                    : "De vraag is toegevoegd."
            );

        } catch (error) {

            console.error(error);

            window.alert(
                "Vraag opslaan mislukt: " + error.message
            );

        } finally {

            $("wiFaqSave").disabled = false;
        }
    }

    // ======================================
    // 11. VRAAG VERWIJDEREN
    // ======================================

    async function verwijderVraag(vraag) {

        const bevestiging = window.confirm(
            "Weet je zeker dat je deze vraag wilt verwijderen?\n\n" +
            vraag.vraag
        );

        if (!bevestiging) {
            return;
        }

        try {

            await apiRequest(
                "/api/VeelgesteldeVraag/" + vraag.veelgesteldeVraagId,
                {
                    method: "DELETE"
                }
            );

            await laadVeelgesteldeVragen();

            toonMelding("De vraag is verwijderd.");

        } catch (error) {

            console.error(error);

            window.alert(
                "Vraag verwijderen mislukt: " + error.message
            );
        }
    }

    // ======================================
    // 12. GEBEURTENISSEN
    // ======================================

    form.addEventListener("submit", slaWebsiteInhoudOp);

    $("wiAddQuestion").addEventListener(
        "click",
        openVraagToevoegen
    );

    faqForm.addEventListener("submit", slaVraagOp);

    $("wiFaqCancel").addEventListener(
        "click",
        () => faqDialog.close()
    );

    // ======================================
    // 13. START
    // ======================================

    laadWebsiteInhoud();

});
