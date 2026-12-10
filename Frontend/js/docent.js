document.addEventListener("DOMContentLoaded", () => {

    const $ = id => document.getElementById(id);

    const API = "http://localhost:5278";

    let leerlingen = [];
    let inschrijvingen = [];

    // ======================================
    // HULPFUNCTIES
    // ======================================

    async function request(path) {

        const response = await fetch(API + path, {

            method: "GET",

            credentials: "include",

            cache: "no-store"
        });

        if (response.status === 401 || response.status === 403) {

            throw new Error(
                "Je hebt geen toegang. Log in als docent."
            );
        }

        if (!response.ok) {

            const tekst = await response.text();

            throw new Error(
                tekst || "API-fout: HTTP " + response.status
            );
        }

        return await response.json();
    }

    function feedback(message, error = false) {

        $("dcFeedback").textContent = message;

        $("dcFeedback").style.color =
            error ? "#a12b2b" : "#287651";
    }

    function create(tag, text, className) {

        const node = document.createElement(tag);

        if (text !== undefined) {

            node.textContent = text;
        }

        if (className) {

            node.className = className;
        }

        return node;
    }

    // 2026-12-03 wordt 03-12-2026
    function formatDatum(datum) {

        if (!datum) return "";

        const [jaar, maand, dag] = datum.split("-");

        return dag + "-" + maand + "-" + jaar;
    }

    function volledigeNaam(leerling) {

        return leerling.voornaam + " " + leerling.achternaam;
    }

    function legeRij(tbody, kolommen, tekst) {

        const row = create("tr");

        const cell = create("td", tekst);

        cell.colSpan = kolommen;

        row.appendChild(cell);

        tbody.appendChild(row);
    }

    // ======================================
    // TONEN
    // ======================================

    function updateStats() {

        $("dcLeerlingen").textContent =
            leerlingen.length;

        $("dcInschrijvingen").textContent =
            inschrijvingen.length;

        $("dcBetaald").textContent =
            inschrijvingen.filter(i =>
                (i.status || "").toLowerCase() === "betaald"
            ).length;
    }

    function renderLeerlingen() {

        const tbody = $("dcLeerlingenBody");

        tbody.replaceChildren();

        const zoek = $("dcSearch")
            .value.trim().toLowerCase();

        const resultaten = leerlingen.filter(l =>

            volledigeNaam(l).toLowerCase().includes(zoek) ||

            (l.groep || "").toLowerCase().includes(zoek)
        );

        if (!resultaten.length) {

            legeRij(
                tbody,
                3,
                leerlingen.length
                    ? "Geen leerlingen gevonden."
                    : "Er zijn nog geen leerlingen van jouw school ingeschreven."
            );

            return;
        }

        resultaten.forEach(l => {

            const row = create("tr");

            row.append(
                create("td", volledigeNaam(l)),
                create("td", l.groep || "—"),
                create("td", l.geboortejaar)
            );

            tbody.appendChild(row);
        });
    }

    function renderInschrijvingen() {

        const tbody = $("dcInschrijvingenBody");

        tbody.replaceChildren();

        if (!inschrijvingen.length) {

            legeRij(
                tbody,
                5,
                "Er zijn nog geen inschrijvingen van jouw school."
            );

            return;
        }

        inschrijvingen.forEach(i => {

            const row = create("tr");

            const namen = i.leerlingen
                .map(volledigeNaam)
                .join(", ");

            row.append(
                create("td", "#" + i.inschrijvingId),
                create("td", formatDatum(i.inschrijfdatum)),
                create("td", i.status),
                create("td", i.afstandKm + " km"),
                create("td", namen)
            );

            tbody.appendChild(row);
        });
    }

    // ======================================
    // LADEN
    // ======================================

    async function laadGegevens() {

        const [leerlingenData, inschrijvingenData] =
            await Promise.all([

                request("/api/Docent/leerlingen"),

                request("/api/Docent/inschrijvingen")
            ]);

        leerlingen = leerlingenData;

        inschrijvingen = inschrijvingenData;

        renderLeerlingen();

        renderInschrijvingen();

        updateStats();
    }

    $("dcSearch").addEventListener(
        "input",
        renderLeerlingen
    );

    $("dcRefresh").addEventListener(
        "click",
        async () => {

            try {

                await laadGegevens();

                feedback("Overzicht bijgewerkt.");

            } catch (error) {

                feedback(error.message, true);
            }
        }
    );

    async function initialize() {

        try {

            await laadGegevens();

        } catch (error) {

            feedback(error.message, true);

            // De "laden..."-rijen vervangen door een melding
            $("dcLeerlingenBody").replaceChildren();

            $("dcInschrijvingenBody").replaceChildren();

            legeRij(
                $("dcLeerlingenBody"),
                3,
                "De leerlingen konden niet worden geladen."
            );

            legeRij(
                $("dcInschrijvingenBody"),
                5,
                "De inschrijvingen konden niet worden geladen."
            );
        }
    }

    initialize();

});
