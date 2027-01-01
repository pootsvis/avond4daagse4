
// ==========================================
// AVOND4DAAGSE 2027
// DEELNEMERSCOMMUNICATIE
// ==========================================

document.addEventListener("DOMContentLoaded", () => {

    const API_URL =
        "http://localhost:5278/api/Inschrijving";

    const $ = id => document.getElementById(id);

    const searchInput = $("bcSearch");
    const schoolFilter = $("bcSchool");
    const distanceFilter = $("bcDistance");
    const statusFilter = $("bcStatus");
    const recipientList = $("bcRecipientList");

    const selectAll = $("bcSelectAll");
    const clearSelection = $("bcClearSelection");

    const subjectInput = $("bcSubject");
    const messageInput = $("bcMessage");
    const previewButton = $("bcPreview");
    const sendButton = $("bcSend");
    const feedback = $("bcFeedback");

    let recipients = [];

    const selected = new Set();
    let isSending = false;


    // ======================================
    // 1. API VERBINDING
    // ======================================

    async function apiRequest() {

        const response = await fetch(API_URL, {

            credentials: "include",

            cache: "no-store"

        });

        if (response.status === 401) {

            window.location.replace("login.html");

            throw new Error("Log opnieuw in.");

        }

        if (response.status === 403) {

            throw new Error(
                "Je hebt geen toegang tot de inschrijvingen."
            );

        }

        if (!response.ok) {

            throw new Error(
                "API-fout: HTTP " + response.status
            );

        }

        return response.json();

    }


    // ======================================
    // 2. INSCHRIJVINGEN OMZETTEN
    // ======================================

    function normaliseer(data) {

        const deelnemers = Array.isArray(data.deelnemers)
            ? data.deelnemers
            : [];

        const namen = deelnemers.map(deelnemer =>

            [
                deelnemer.voornaam,
                deelnemer.achternaam
            ].filter(Boolean).join(" ")

        ).filter(Boolean);

        const scholen = [

            ...new Set(

                deelnemers.map(deelnemer =>

                    deelnemer.deelname?.school ||
                    deelnemer.deelname?.groep ||
                    ""

                ).filter(Boolean)

            )

        ];

        const contactpersoon = data.contactpersoon || {};

        const contactNaam = [

            contactpersoon.voornaam,
            contactpersoon.achternaam

        ].filter(Boolean).join(" ");

        return {

            id: Number(data.inschrijvingId),

            naam: contactNaam ||
                namen.join(", ") ||
                "Contactpersoon",

            deelnemers: namen,

            email: String(
                contactpersoon.email || ""
            ).trim(),

            telefoon:
                contactpersoon.telefoonnummer || "",

            scholen,

            school:
                scholen.join(", ") || "Geen school",

            afstand: data.afstandKm
                ? data.afstandKm + " km"
                : "Onbekend",

            status: data.status || "Onbekend"

        };

    }


    // ======================================
    // 3. FILTEROPTIES VULLEN
    // ======================================

    function updateFilterOptions() {

        schoolFilter.replaceChildren(
            new Option("Alle scholen", "")
        );

        statusFilter.replaceChildren(
            new Option("Alle statussen", "")
        );

        const scholen = [

            ...new Set(
                recipients.flatMap(item => item.scholen)
            )

        ].sort((a, b) => a.localeCompare(b, "nl"));

        scholen.forEach(school => {

            schoolFilter.add(
                new Option(school, school)
            );

        });

        const statussen = [

            ...new Set(
                recipients.map(item => item.status)
            )

        ].sort((a, b) => a.localeCompare(b, "nl"));

        statussen.forEach(status => {

            statusFilter.add(
                new Option(status, status)
            );

        });

    }


    // ======================================
    // 4. ZOEKEN EN FILTEREN
    // ======================================

    function getFilteredRecipients() {

        const search = searchInput.value
            .trim()
            .toLowerCase();

        return recipients.filter(item => {

            const searchText = [

                item.naam,
                item.email,
                item.school,
                ...item.deelnemers

            ].join(" ").toLowerCase();

            const matchesSearch =
                !search || searchText.includes(search);

            const matchesSchool =
                !schoolFilter.value ||
                item.scholen.includes(schoolFilter.value);

            const matchesDistance =
                !distanceFilter.value ||
                item.afstand === distanceFilter.value;

            const matchesStatus =
                !statusFilter.value ||
                item.status === statusFilter.value;

            return matchesSearch &&
                matchesSchool &&
                matchesDistance &&
                matchesStatus;

        });

    }


    // ======================================
    // 5. STATUSLABELS
    // ======================================

    function getStatusClass(status) {

        const value = status.toLowerCase();

        if (
            value === "betaald" ||
            value === "bevestigd"
        ) {

            return "bc-badge-success";

        }

        if (
            value === "geannuleerd" ||
            value === "mislukt" ||
            value === "geweigerd"
        ) {

            return "bc-badge-danger";

        }

        return "bc-badge-warning";

    }


    // ======================================
    // 6. ONTVANGERKAART MAKEN
    // ======================================

    function createRecipient(item) {

        const row = document.createElement("label");

        row.className = "bc-recipient";

        if (selected.has(item.id)) {

            row.classList.add("is-selected");

        }

        const checkbox = document.createElement("input");

        checkbox.type = "checkbox";

        checkbox.checked = selected.has(item.id);

        checkbox.setAttribute(
            "aria-label",
            "Selecteer " + item.naam
        );

        checkbox.addEventListener("change", () => {

            if (checkbox.checked) {

                selected.add(item.id);

            } else {

                selected.delete(item.id);

            }

            row.classList.toggle(
                "is-selected",
                checkbox.checked
            );

            updateSelection();

        });

        const info = document.createElement("div");

        info.className = "bc-recipient-info";

        const name = document.createElement("strong");

        name.textContent = item.naam;

        const email = document.createElement("small");

        email.textContent = item.email;

        const school = document.createElement("small");

        school.textContent = item.school;

        info.append(name, email, school);

        const meta = document.createElement("div");

        meta.className = "bc-recipient-meta";

        const distance = document.createElement("span");

        distance.textContent = item.afstand;

        const badge = document.createElement("span");

        badge.className =
            "bc-badge " + getStatusClass(item.status);

        badge.textContent = item.status;

        meta.append(distance, badge);

        row.append(checkbox, info, meta);

        return row;

    }


    // ======================================
    // 7. ONTVANGERS WEERGEVEN
    // ======================================

    function renderRecipients() {

        const filtered = getFilteredRecipients();

        recipientList.replaceChildren();

        if (!filtered.length) {

            const empty = document.createElement("p");

            empty.className = "bc-empty";

            empty.textContent =
                "Geen ontvangers gevonden.";

            recipientList.appendChild(empty);

        } else {

            filtered.forEach(item => {

                recipientList.appendChild(
                    createRecipient(item)
                );

            });

        }

        updateSelection();

    }


    // ======================================
    // 8. SELECTIE BIJWERKEN
    // ======================================

    function updateSelection() {

        const filtered = getFilteredRecipients();

        $("bcSelected").textContent = selected.size;

        selectAll.disabled = !filtered.length;

        clearSelection.disabled = !selected.size;

        const visibleSelected = filtered.filter(item =>
            selected.has(item.id)
        ).length;

        selectAll.checked =
            filtered.length > 0 &&
            visibleSelected === filtered.length;

        selectAll.indeterminate =
            visibleSelected > 0 &&
            visibleSelected < filtered.length;

        previewButton.disabled =

            selected.size === 0 ||

            !subjectInput.value.trim() ||

            !messageInput.value.trim();

        sendButton.disabled =
    isSending ||
    selected.size === 0 ||
    selected.size > 100 ||
    !subjectInput.value.trim() ||
    !messageInput.value.trim();

    }


    // ======================================
    // 9. ALLE ZICHTBARE ONTVANGERS SELECTEREN
    // ======================================

    selectAll.addEventListener("change", () => {

        const checked = selectAll.checked;

        getFilteredRecipients().forEach(item => {

            if (checked) {

                selected.add(item.id);

            } else {

                selected.delete(item.id);

            }

        });

        renderRecipients();

    });

    clearSelection.addEventListener("click", () => {

        selected.clear();

        renderRecipients();

    });


    // ======================================
    // 10. FILTER EVENTS
    // ======================================

    searchInput.addEventListener(
        "input",
        renderRecipients
    );

    schoolFilter.addEventListener(
        "change",
        renderRecipients
    );

    distanceFilter.addEventListener(
        "change",
        renderRecipients
    );

    statusFilter.addEventListener(
        "change",
        renderRecipients
    );

    subjectInput.addEventListener(
        "input",
        updateSelection
    );

    messageInput.addEventListener(
        "input",
        updateSelection
    );


    // ======================================
    // 11. BERICHTVOORBEELD
    // ======================================

    previewButton.addEventListener("click", () => {

        if (
            !selected.size ||
            !subjectInput.value.trim() ||
            !messageInput.value.trim()
        ) {

            return;

        }

        $("bcPreviewRecipients").textContent =
            "Geselecteerde inschrijvingen: " +
            selected.size;

        $("bcPreviewSubject").textContent =
            subjectInput.value.trim();

        $("bcPreviewMessage").textContent =
            messageInput.value.trim();

        $("bcPreviewDialog").showModal();

    });

    $("bcClosePreview").addEventListener("click", () => {

        $("bcPreviewDialog").close();

    });

    $("bcMessageForm").addEventListener("submit", async event => {

    event.preventDefault();

    const onderwerp = subjectInput.value.trim();
    const bericht = messageInput.value.trim();

    if (
        isSending ||
        !selected.size ||
        selected.size > 100 ||
        !onderwerp ||
        !bericht
    ) {
        return;
    }

    const inschrijvingIds = [...selected];

    const bevestigd = window.confirm(
        "Wil je dit bericht versturen naar de " +
        inschrijvingIds.length +
        " geselecteerde inschrijving(en)?"
    );

    if (!bevestigd) {
        return;
    }

    isSending = true;

    const controls = [
        subjectInput,
        messageInput,
        searchInput,
        schoolFilter,
        distanceFilter,
        statusFilter,
        selectAll,
        clearSelection,
        previewButton,
        ...recipientList.querySelectorAll("input")
    ];

    controls.forEach(control => {
        control.disabled = true;
    });

    sendButton.disabled = true;
    sendButton.textContent = "Bezig met versturen...";

    feedback.className = "";
    feedback.textContent = "E-mails worden verstuurd...";

    try {

        const response = await fetch(
            "http://localhost:5278/api/Communicatie/versturen",
            {
                method: "POST",
                credentials: "include",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    inschrijvingIds,
                    onderwerp,
                    bericht
                })
            }
        );

        if (response.status === 401) {
            window.location.replace("login.html");
            return;
        }

        if (response.status === 403) {
            throw new Error(
                "Je hebt geen toestemming om berichten te versturen."
            );
        }

        const result = await response.json();

        if (!response.ok) {
            throw new Error(
                result.message || result.title ||
                "Versturen mislukt."
            );
        }

        $("bcSent").textContent = result.verzonden;
        $("bcFailed").textContent = result.mislukt;

        feedback.textContent =
            result.verzonden + " e-mail(s) verzonden, " +
            result.mislukt + " mislukt.";

        feedback.className = result.mislukt === 0
            ? "bc-feedback-success"
            : "bc-feedback-error";

        if (result.verzonden > 0) {
            selected.clear();
        }

        if (result.mislukt === 0) {
            subjectInput.value = "";
            messageInput.value = "";
        } else if (result.verzonden > 0) {
            feedback.textContent +=
                " Verstuur niet opnieuw naar alle ontvangers.";
        }

    } catch (error) {

        console.error(error);

        feedback.className = "bc-feedback-error";

        feedback.textContent =
            error.message +
            " Controleer het resultaat voordat je opnieuw verstuurt.";

    } finally {

        isSending = false;

        controls.forEach(control => {
            control.disabled = false;
        });

        sendButton.textContent = "Bericht versturen";

       sendButton.textContent = "Bericht versturen";

renderRecipients();
laadGeschiedenis();

    }

});


    // ======================================
    // 12. ONTVANGERS UIT DATABASE OPHALEN
    // ======================================

    async function laadOntvangers() {

        try {

            feedback.className = "";

            feedback.textContent =
                "Ontvangers ophalen uit de database...";

            const data = await apiRequest();

            if (!Array.isArray(data)) {

                throw new Error(
                    "Ongeldige API-response."
                );

            }

            recipients = data

                .map(normaliseer)

                .filter(item =>

    Number.isInteger(item.id) &&

    item.id > 0 &&

    item.status.trim().toLowerCase() !== "geannuleerd" &&

    /^[^\s@]+@[^\s@]+\.[^\s@]+$/
        .test(item.email)

);

            recipients.sort((a, b) =>

                a.naam.localeCompare(b.naam, "nl")

            );

            $("bcTotal").textContent =
                recipients.length;

            updateFilterOptions();

            renderRecipients();

            feedback.className =
                "bc-feedback-success";

            feedback.textContent =
                recipients.length +
                " inschrijving(en) met e-mailadres geladen.";

        } catch (error) {

            console.error(error);

            recipients = [];

            selected.clear();

            $("bcTotal").textContent = "—";

            renderRecipients();

            feedback.className =
                "bc-feedback-error";

            feedback.textContent = error.message;

        }

    }


    // ======================================
    // ======================================
// 13. VERZENDGESCHIEDENIS LADEN
// ======================================

let historyRequestId = 0;

async function laadGeschiedenis() {

    const requestId = ++historyRequestId;
    const historyBody = $("bcHistoryBody");

    function toonMelding(tekst) {

        historyBody.replaceChildren();

        const row = document.createElement("tr");
        const cell = document.createElement("td");

        cell.colSpan = 6;
        cell.className = "bc-empty";
        cell.textContent = tekst;

        row.appendChild(cell);
        historyBody.appendChild(row);
    }

    try {

        const response = await fetch(
            "http://localhost:5278/api/Communicatie/geschiedenis",
            {
                credentials: "include",
                cache: "no-store"
            }
        );

        if (requestId !== historyRequestId) {
            return;
        }

        if (response.status === 401) {
            window.location.replace("login.html");
            return;
        }

        if (!response.ok) {
            throw new Error(
                "Verzendgeschiedenis ophalen mislukt."
            );
        }

        const data = await response.json();

        if (requestId !== historyRequestId) {
            return;
        }

        if (!Array.isArray(data)) {
            throw new Error("Ongeldige API-response.");
        }

        historyBody.replaceChildren();

        if (data.length === 0) {

            toonMelding("Er zijn nog geen berichten verstuurd.");

            return;
        }

        data.forEach(item => {

            const row = document.createElement("tr");

            const pending = item.status === "In behandeling";

            const waarden = [
                new Date(item.verstuurdOp).toLocaleString("nl-NL"),
                item.onderwerp,
                item.aantalOntvangers,
                pending ? "—" : item.verzonden,
                pending ? "—" : item.mislukt
            ];

            waarden.forEach(waarde => {

                const cell = document.createElement("td");

                cell.textContent = waarde;

                row.appendChild(cell);
            });

            const statusCell = document.createElement("td");
            const badge = document.createElement("span");

            badge.className = "bc-badge ";

            if (item.status === "Verzonden") {
                badge.className += "bc-badge-success";
            } else if (item.status === "Mislukt") {
                badge.className += "bc-badge-danger";
            } else {
                badge.className += "bc-badge-warning";
            }

            badge.textContent = item.status;

            statusCell.appendChild(badge);
            row.appendChild(statusCell);

            historyBody.appendChild(row);
        });

    } catch (error) {

        if (requestId === historyRequestId) {
            toonMelding(error.message);
        }

        console.error(error);
    }
}


// ======================================
// 14. START
// ======================================

laadOntvangers();
laadGeschiedenis();

});
