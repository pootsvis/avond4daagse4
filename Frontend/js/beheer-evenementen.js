document.addEventListener("DOMContentLoaded", async () => {

    const API_URL = "http://localhost:5278";

    const $ = id => document.getElementById(id);

    const dialog = $("beDialog");
    const form = $("beForm");

    let evenementen = [];
    let sponsoren = [];
    let editingId = null;
    let busy = false;
    let ready = false;


    // ======================================
    // 1. API VERBINDING
    // ======================================

    async function request(path, method = "GET", data) {

        const response = await fetch(API_URL + path, {

            method,
            credentials: "include",
            cache: "no-store",

            headers: {
                "Content-Type": "application/json"
            },

            body: data === undefined
                ? undefined
                : JSON.stringify(data)

        });

        if (response.status === 401) {
            throw new Error("Je bent niet ingelogd.");
        }

        if (response.status === 403) {
            throw new Error("Je hebt hiervoor geen rechten.");
        }

        if (!response.ok) {

            let message = `API-fout: HTTP ${response.status}`;

            try {
                const content = await response.text();

                if (content) {
                    const problem = JSON.parse(content);

                    message = problem.errors
                        ? Object.values(problem.errors).flat().join(" ")
                        : problem.detail || problem.title || message;
                }

            } catch {
                // Behoud de algemene foutmelding.
            }

            throw new Error(message);
        }

        if (response.status === 204) {
            return null;
        }

        return await response.json();
    }


    // ======================================
    // 2. HULPFUNCTIES
    // ======================================

    function element(tag, className, value) {

        const node = document.createElement(tag);

        if (className) {
            node.className = className;
        }

        if (value !== undefined) {
            node.textContent = value;
        }

        return node;
    }

    function meld(id, message, type = "") {

        const target = $(id);

        target.textContent = message;
        target.className = "be-message";

        if (type) {
            target.classList.add("be-" + type);
        }
    }

    function statusVan(event) {
        return String(event.publicatiestatus || "")
            .trim()
            .toLowerCase();
    }

    function formatDate(value) {

        if (!value) {
            return "Geen datum";
        }

        const date = new Date(value + "T00:00:00");

        if (Number.isNaN(date.getTime())) {
            return value;
        }

        return new Intl.DateTimeFormat("nl-NL", {
            day: "numeric",
            month: "long",
            year: "numeric"
        }).format(date);
    }

    function setBusy(value) {

        busy = value;

        $("beSave").disabled = value || !ready;
        $("beClose").disabled = value;
        $("beCancel").disabled = value;
        $("beNewEvent").disabled = value || !ready;
        $("beRefresh").disabled = value;

        $("beSave").textContent = value
            ? "Bezig met opslaan..."
            : "Evenement opslaan";
    }


    // ======================================
    // 3. STATISTIEKEN
    // ======================================

    function renderStats() {

        $("beTotal").textContent = evenementen.length;

        $("bePublished").textContent =
            evenementen.filter(event =>
                statusVan(event) === "gepubliceerd"
            ).length;

        $("beOpen").textContent =
            evenementen.filter(event =>
                event.inschrijvingGeopend === true
            ).length;

        $("beDrafts").textContent =
            evenementen.filter(event =>
                statusVan(event) === "concept"
            ).length;
    }


    // ======================================
    // 4. EVENEMENTKAARTEN
    // ======================================

    function renderEvents() {

        const container = $("beEvents");

        container.replaceChildren();

        const search = $("beSearch")
            .value.trim().toLowerCase();

        const filter = $("beFilter").value;

        const filtered = evenementen.filter(event => {

            const searchText = [
                event.naam,
                event.locatie,
                event.datum,
                event.beschrijving
            ].join(" ").toLowerCase();

            const matchesSearch =
                searchText.includes(search);

            const matchesFilter =
                filter === "all" ||
                statusVan(event) === filter;

            return matchesSearch && matchesFilter;
        });

        if (!filtered.length) {

            container.appendChild(
                element(
                    "p",
                    "be-muted",
                    "Geen evenementen gevonden."
                )
            );

            return;
        }

        filtered.sort((a, b) =>
            String(b.datum).localeCompare(String(a.datum))
        );

        filtered.forEach(event => {

            const card = element(
                "article",
                "be-event-card"
            );

            const top = element(
                "div",
                "be-event-top"
            );

            top.appendChild(
                element(
                    "h3",
                    "",
                    event.naam || "Naamloos evenement"
                )
            );

            const published =
                statusVan(event) === "gepubliceerd";

            top.appendChild(
                element(
                    "span",
                    published
                        ? "be-badge be-badge-green"
                        : "be-badge",
                    event.publicatiestatus || "Onbekend"
                )
            );

            card.appendChild(top);

            card.appendChild(
                element(
                    "p",
                    "",
                    event.beschrijving ||
                    "Nog geen beschrijving toegevoegd."
                )
            );

            const meta = element(
                "div",
                "be-event-meta"
            );

            meta.appendChild(
                element(
                    "div",
                    "",
                    "Datum: " + formatDate(event.datum)
                )
            );

            meta.appendChild(
                element(
                    "div",
                    "",
                    "Locatie: " +
                    (event.locatie || "Niet ingesteld")
                )
            );

            meta.appendChild(
                element(
                    "div",
                    "",
                    "Evenement-ID: " + event.evenementId
                )
            );

            const sponsorCount =
                Array.isArray(event.sponsorIds)
                    ? event.sponsorIds.length
                    : 0;

            meta.appendChild(
                element(
                    "div",
                    "",
                    "Gekoppelde sponsoren: " + sponsorCount
                )
            );

            card.appendChild(meta);

            card.appendChild(
                element(
                    "span",
                    event.inschrijvingGeopend
                        ? "be-badge be-badge-green"
                        : "be-badge be-badge-grey",
                    event.inschrijvingGeopend
                        ? "Inschrijving geopend"
                        : "Inschrijving gesloten"
                )
            );

            const actions = element(
                "div",
                "be-event-actions"
            );

            const editButton = element(
                "button",
                "be-button be-secondary",
                "Evenement bewerken"
            );

            editButton.type = "button";
            editButton.disabled = !ready;

            editButton.addEventListener("click", () => {
                if (!busy && ready) {
                    openForm(event);
                }
            });

            actions.appendChild(editButton);
            card.appendChild(actions);

            container.appendChild(card);
        });
    }


    // ======================================
    // 5. EVENEMENTEN EN SPONSOREN OPHALEN
    // ======================================

    async function loadEvents() {

        ready = false;
        $("beNewEvent").disabled = true;
        $("beRefresh").disabled = true;

        meld("beMessage", "Evenementen laden...");

        try {

            const [eventData, sponsorData] =
                await Promise.all([

                    request("/api/Evenement"),

                    request("/api/Sponsor")

                ]);

            if (
                !Array.isArray(eventData) ||
                !Array.isArray(sponsorData)
            ) {
                throw new Error(
                    "Onverwacht antwoord van de backend."
                );
            }

            evenementen = eventData;
            sponsoren = sponsorData;

            ready = true;

            renderStats();
            renderEvents();

            meld(
                "beMessage",
                evenementen.length + " evenement(en) geladen."
            );

            $("beNewEvent").disabled = false;

            return true;

        } catch (error) {

            renderEvents();

            meld(
                "beMessage",
                "Laden mislukt: " + error.message,
                "error"
            );

            return false;

        } finally {
            $("beRefresh").disabled = false;
        }
    }


    // ======================================
    // 6. SPONSOREN SELECTEREN
    // ======================================

    function renderSponsors(selectedIds = []) {

        const container = $("beSponsors");

        container.replaceChildren();

        const selected = new Set(
            selectedIds.map(Number)
        );

        const available = new Map(
            sponsoren.map(sponsor => [
                Number(sponsor.sponsorId),
                sponsor.naam
            ])
        );

        // Bestaande koppelingen niet stilzwijgend verwijderen.
        selected.forEach(id => {

            if (!available.has(id)) {
                available.set(id, "Sponsor #" + id);
            }
        });

        if (!available.size) {

            container.appendChild(
                element(
                    "p",
                    "be-muted",
                    "Er zijn nog geen sponsoren beschikbaar."
                )
            );

            return;
        }

        available.forEach((name, id) => {

            const label = element(
                "label",
                "be-sponsor-option"
            );

            const checkbox =
                document.createElement("input");

            checkbox.type = "checkbox";
            checkbox.name = "sponsor";
            checkbox.value = id;
            checkbox.checked = selected.has(id);

            label.append(
                checkbox,
                document.createTextNode(name)
            );

            container.appendChild(label);
        });
    }


    // ======================================
    // 7. FORMULIER OPENEN
    // ======================================

    function openForm(event = null) {

        if (!ready || busy) {
            return;
        }

        form.reset();

        editingId = event
            ? event.evenementId
            : null;

        $("beDialogTitle").textContent = event
            ? "Evenement bewerken"
            : "Nieuw evenement";

        $("beName").value =
            event?.naam || "";

        $("beDate").value =
            event?.datum || "";

        $("beLocation").value =
            event?.locatie || "";

        $("beDescription").value =
            event?.beschrijving || "";

        const publication = $("bePublication");

        publication.replaceChildren(
            new Option("Concept", "Concept"),
            new Option("Gepubliceerd", "Gepubliceerd")
        );

        const currentStatus =
            event?.publicatiestatus || "Concept";

        // Onbekende bestaande statussen behouden.
        if (
            !Array.from(publication.options)
                .some(option => option.value === currentStatus)
        ) {
            publication.add(
                new Option(currentStatus, currentStatus)
            );
        }

        publication.value = currentStatus;

        $("beRegistration").checked =
            event?.inschrijvingGeopend === true;

        $("beScheduleDate").value =
            event?.inzetSchema?.datum ||
            event?.datum ||
            "";

        $("beScheduleTime").value =
            event?.inzetSchema?.tijd?.slice(0, 5) ||
            "18:00";

        $("beScheduleTask").value =
            event?.inzetSchema?.taak || "";

        $("beAccessibility").value =
            event?.praktischeInformatie?.bereikbaarheid ||
            "";

        $("beParticipantInfo").value =
            event?.praktischeInformatie?.deelnemersinformatie ||
            "";

        renderSponsors(event?.sponsorIds || []);

        meld("beFormMessage", "");

        updateRegistrationControls();

dialog.showModal();
    }

    function closeForm() {

        if (busy) {
            return;
        }

        dialog.close();
        editingId = null;
    }

    $("beDate").addEventListener("change", () => {

        if (!$("beScheduleDate").value) {

            $("beScheduleDate").value =
                $("beDate").value;
        }
    });


    // ======================================
    // 8. EVENEMENT OPSLAAN
    // ======================================

    form.addEventListener("submit", async event => {

        event.preventDefault();

        if (busy || !ready) {
            return;
        }

        const sponsorIds = Array.from(

            $("beSponsors").querySelectorAll(
                'input[name="sponsor"]:checked'
            )

        ).map(input => Number(input.value));

        const payload = {

            naam: $("beName").value.trim(),

            beschrijving:
                $("beDescription").value.trim(),

            datum: $("beDate").value,

            locatie: $("beLocation").value.trim(),

            inschrijvingGeopend:
                $("beRegistration").checked,

            publicatiestatus:
                $("bePublication").value,

            inzetSchema: {

                tijd:
                    $("beScheduleTime").value + ":00",

                datum:
                    $("beScheduleDate").value,

                taak:
                    $("beScheduleTask").value.trim()

            },

            praktischeInformatie: {

                bereikbaarheid:
                    $("beAccessibility").value.trim(),

                deelnemersinformatie:
                    $("beParticipantInfo").value.trim()

            },

            sponsorIds

        };


        // ==================================
        // 9. VALIDATIE
        // ==================================

        if (
            !payload.naam ||
            !payload.locatie ||
            !payload.datum
        ) {

            meld(
                "beFormMessage",
                "Vul alle verplichte velden in.",
                "error"
            );

            return;
        }

        if (
            payload.inschrijvingGeopend &&
            payload.publicatiestatus.toLowerCase()
                !== "gepubliceerd"
        ) {

            meld(
                "beFormMessage",
                "Publiceer het evenement voordat je de inschrijvingen opent.",
                "error"
            );

            return;
        }

        // De huidige publieke inschrijfflow ondersteunt
        // maar één geopend evenement voor 2027.

        const otherOpenEvent = evenementen.some(item =>

            item.evenementId !== editingId &&

            item.inschrijvingGeopend === true &&

            String(item.datum).startsWith("2027-")

        );

        if (
            payload.inschrijvingGeopend &&
            payload.datum.startsWith("2027-") &&
            otherOpenEvent
        ) {

            meld(
                "beFormMessage",
                "Er is al een ander evenement met geopende inschrijvingen voor 2027.",
                "error"
            );

            return;
        }

        const creating = editingId === null;

        const path = creating

            ? "/api/Evenement"

            : "/api/Evenement/" + editingId;

        const method = creating
            ? "POST"
            : "PUT";

        setBusy(true);

        meld(
            "beFormMessage",
            "Evenement opslaan..."
        );

        try {

            await request(path, method, payload);

            dialog.close();
            editingId = null;

            const refreshed = await loadEvents();

            if (refreshed) {

                meld(
                    "beMessage",

                    creating
                        ? "Evenement succesvol aangemaakt."
                        : "Evenement succesvol bijgewerkt.",

                    "success"
                );

            } else {

                meld(
                    "beMessage",
                    "Evenement opgeslagen, maar het overzicht kon niet worden vernieuwd.",
                    "error"
                );
            }

        } catch (error) {

            meld(
                "beFormMessage",
                "Opslaan mislukt: " + error.message,
                "error"
            );

        } finally {
            setBusy(false);
        }
    });


    // ======================================
    // 10. KNOPPEN EN FILTERS
    // ======================================

    $("beNewEvent").addEventListener(
        "click",
        () => openForm()
    );

    $("beClose").addEventListener(
        "click",
        closeForm
    );

    $("beCancel").addEventListener(
        "click",
        closeForm
    );

    $("beSearch").addEventListener(
        "input",
        renderEvents
    );

    $("beFilter").addEventListener(
        "change",
        renderEvents
    );

    $("beRefresh").addEventListener(
        "click",
        () => {
            if (!busy) {
                loadEvents();
            }
        }
    );

    dialog.addEventListener("cancel", event => {

        if (busy) {
            event.preventDefault();
        }
    });


    // ======================================
    // 11. TOEGANG CONTROLEREN
    // ======================================

    try {

        const user = await request("/api/Auth/me");

        if (
            !Array.isArray(user.rollen) ||
            !user.rollen.includes("Voorzitter")
        ) {

            meld(
                "beMessage",
                "Alleen de Voorzitter heeft toegang.",
                "error"
            );

            return;
        }

        await loadEvents();

        } catch (error) {

        meld(
            "beMessage",
            "Toegang controleren mislukt: " + error.message,
            "error"
        );
    }


    // ======================================
    // 12. INSCHRIJVINGSINSTELLINGEN
    // ======================================

    function updateRegistrationControls() {

        const checkbox = $("beRegistration");
        const hint = $("beRegistrationHint");

        const published =
            $("bePublication").value.toLowerCase()
                === "gepubliceerd";

        const selectedDate = $("beDate").value;

        const otherOpenEvent = evenementen.some(item =>

            item.evenementId !== editingId &&

            item.inschrijvingGeopend === true &&

            String(item.datum).startsWith("2027-") &&

            selectedDate.startsWith("2027-")

        );

        let reason = "";

        if (!published) {

            reason =
                "Publiceer het evenement voordat je inschrijvingen opent.";

        } else if (otherOpenEvent) {

            reason =
                "Er staat al een ander evenement voor 2027 open.";

        }

        checkbox.disabled =
            Boolean(reason) && !checkbox.checked;

        hint.textContent = reason ||
            "Deelnemers kunnen zich inschrijven wanneer deze optie is aangevinkt.";

    }

    $("bePublication").addEventListener(
        "change",
        updateRegistrationControls
    );

    $("beDate").addEventListener(
        "change",
        updateRegistrationControls
    );

    $("beRegistration").addEventListener(
        "change",
        updateRegistrationControls
    );

});