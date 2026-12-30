
// ============================================
// AVOND4DAAGSE 2027
// HOMEPAGE - WANDELPROGRAMMA
// Evenement en routes uit de backend
// ============================================

document.addEventListener("DOMContentLoaded", () => {

    const homepage = document.querySelector("body.pub-home");

    if (!homepage) {
        return;
    }

    const API_URL = "http://localhost:5278/api";

    // ========================================
    // 1. ELEMENTEN OP DE HOMEPAGE
    // ========================================

    const nextBadge = document.getElementById("hpNextBadge");
    const nextTitle = document.getElementById("hpNextTitle");
    const nextIntro = document.getElementById("hpNextIntro");
    const nextDate = document.getElementById("hpNextDate");
    const nextTime = document.getElementById("hpNextTime");
    const nextRoute = document.getElementById("hpNextRoute");

    const eveningCards = document.querySelectorAll(
        ".hp-evening[data-evening]"
    );

    // ========================================
    // 2. DATUMFUNCTIES
    // ========================================

    function getTodayInNetherlands() {

        const formatter = new Intl.DateTimeFormat("en-GB", {
            year: "numeric",
            month: "2-digit",
            day: "2-digit",
            timeZone: "Europe/Amsterdam"
        });

        const parts = formatter.formatToParts(new Date());
        const values = {};

        parts.forEach(part => {
            if (part.type !== "literal") {
                values[part.type] = part.value;
            }
        });

        return values.year + "-" + values.month + "-" + values.day;
    }

    function calculateEveningDate(startDate, eveningNumber) {

        const [year, month, day] = startDate.split("-").map(Number);

        const date = new Date(
            Date.UTC(year, month - 1, day, 12)
        );

        date.setUTCDate(
            date.getUTCDate() + (eveningNumber - 1)
        );

        return date.toISOString().slice(0, 10);
    }

    function formatDate(value) {

        if (!value) {
            return "Datum wordt bekendgemaakt";
        }

        const [year, month, day] = value.split("-").map(Number);

        const date = new Date(
            Date.UTC(year, month - 1, day, 12)
        );

        return new Intl.DateTimeFormat("nl-NL", {
            weekday: "long",
            day: "numeric",
            month: "long",
            year: "numeric",
            timeZone: "UTC"
        }).format(date);
    }

    // ========================================
    // 3. FOUT BIJ OPHALEN EVENEMENT
    // ========================================

    function showEventError() {

        nextBadge.textContent = "GEGEVENS NIET BESCHIKBAAR";
        nextTitle.textContent = "Wandelprogramma";

        nextIntro.textContent =
            "De gegevens konden momenteel niet worden geladen.";

        nextDate.textContent = "Niet beschikbaar";
        nextTime.textContent = "Niet beschikbaar";
        nextRoute.textContent = "Probeer het later opnieuw";

        eveningCards.forEach(card => {

            const dateElement = card.querySelector(".hp-evening-date");
            const stateElement = card.querySelector(".hp-evening-state");

            if (dateElement) {
                dateElement.textContent = "Datum volgt";
            }

            if (stateElement) {
                stateElement.textContent = "Nog niet beschikbaar";
            }
        });
    }

    // ========================================
    // 4. HOMEPAGE BIJWERKEN
    // ========================================

    function updateHomepage(evenement, routes) {

        if (!evenement || !evenement.datum) {
            throw new Error("De evenementdatum ontbreekt.");
        }

        const startDate = evenement.datum;
        const today = getTodayInNetherlands();

        // Maak altijd vier wandelavonden aan.
        // Ook als er nog geen routes bestaan.

        const avonden = [];

        for (let number = 1; number <= 4; number++) {

            const route = routes.find(item => {
                return item.wandelavond === number;
            });

            avonden.push({
                wandelavond: number,
                datum: calculateEveningDate(startDate, number),
                route: route || null
            });
        }

        // Zoek de eerstvolgende wandelavond.
        const upcoming = avonden.find(avond => {
            return avond.datum >= today;
        });

        // ====================================
        // UITGELICHTE WANDELAVOND
        // ====================================

        if (!upcoming) {

            nextBadge.textContent = "EDITIE AFGELOPEN";
            nextTitle.textContent = "Wandelavonden afgelopen";

            nextIntro.textContent =
                "De geplande wandelavonden zijn voorbij. " +
                "Bedankt aan alle deelnemers en vrijwilligers.";

            nextDate.textContent = "Evenement afgelopen";
            nextTime.textContent = "Niet van toepassing";
            nextRoute.textContent = "Bekijk het routeoverzicht";

        } else {

            const route = upcoming.route;
            const isToday = upcoming.datum === today;

            nextBadge.textContent = isToday
                ? "VANDAAG WANDELEN"
                : "VOLGENDE WANDELAVOND";

            nextTitle.textContent =
                "Avond " + upcoming.wandelavond + " van 4";

            nextIntro.textContent = isToday
                ? "Vandaag staat deze wandelavond op het programma. " +
                  "Controleer de route- en startinformatie."
                : "Dit is de eerstvolgende wandelavond. " +
                  "Bekijk de datum en route-informatie.";

            // Datum komt altijd uit het evenement.
            nextDate.textContent = formatDate(upcoming.datum);

            // Starttijd komt uit de route, als die bestaat.
            nextTime.textContent = route && route.starttijd
                ? route.starttijd.substring(0, 5) + " uur"
                : "Wordt bekendgemaakt";

            // Routegegevens komen uit de backend.
            if (route) {

                const routeDetails = [];

                if (route.naam) {
                    routeDetails.push(route.naam);
                }

                if (route.afstand) {
                    routeDetails.push(route.afstand + " km");
                }

                if (route.startlocatie) {
                    routeDetails.push(route.startlocatie);
                }

                nextRoute.textContent = routeDetails.length > 0
                    ? routeDetails.join(" - ")
                    : "Route beschikbaar";

            } else {

                nextRoute.textContent = "Route nog niet gepubliceerd";
            }
        }

        // ====================================
        // 5. DE VIER WANDELAVONDEN
        // ====================================

        eveningCards.forEach(card => {

            const number = Number(card.dataset.evening);

            const dateElement = card.querySelector(
                ".hp-evening-date"
            );

            const stateElement = card.querySelector(
                ".hp-evening-state"
            );

            const avond = avonden.find(item => {
                return item.wandelavond === number;
            });

            if (!avond) {
                return;
            }

            const route = avond.route;

            // Datum wordt altijd berekend vanuit de evenementdatum.
            if (dateElement) {
                dateElement.textContent = formatDate(avond.datum);
            }

            if (!stateElement) {
                return;
            }

            card.classList.remove("is-done", "is-next");

            if (avond.datum < today) {

                card.classList.add("is-done");
                stateElement.textContent = "Afgelopen";

            } else if (avond.datum === today) {

                card.classList.add("is-next");

                stateElement.textContent = route
                    ? "Vandaag"
                    : "Vandaag - route volgt";

            } else if (upcoming && number === upcoming.wandelavond) {

                card.classList.add("is-next");
                stateElement.textContent = "Volgende avond";

            } else if (route) {

                stateElement.textContent = "Route beschikbaar";

            } else {

                stateElement.textContent = "Nog geen route";
            }
        });
    }

    // ========================================
    // 6. EVENEMENT EN ROUTES OPHALEN
    // ========================================

    async function loadHomepageData() {

        try {

            // Eerst het evenement ophalen.
            // Zonder evenementdatum kunnen we geen avonddatums berekenen.

            const evenementResponse = await fetch(
                API_URL + "/Evenement"
            );

            if (!evenementResponse.ok) {
                throw new Error("Evenement ophalen is mislukt.");
            }

            const evenementen = await evenementResponse.json();
            const evenement = evenementen[0];

            // Daarna de routes ophalen.
            // Als dit mislukt, tonen we alsnog de evenementdatums.

            let routes = [];

            try {

                const routesResponse = await fetch(
                    API_URL + "/Route"
                );

                if (routesResponse.ok) {

                    const alleRoutes = await routesResponse.json();

                    routes = alleRoutes.filter(route => {
                        return route.evenementId === evenement.evenementId;
                    });
                }

            } catch (routeError) {

                console.error(
                    "Routes konden niet worden opgehaald:",
                    routeError
                );
            }

            updateHomepage(evenement, routes);

        } catch (error) {

            console.error(
                "Fout bij ophalen evenement:",
                error
            );

            showEventError();
        }
    }

    loadHomepageData();

    // ========================================
    // 7. SCROLL-ANIMATIES
    // ========================================

    const reducedMotion = window.matchMedia(
        "(prefers-reduced-motion: reduce)"
    ).matches;

    if (reducedMotion) {
        return;
    }

    if (!("IntersectionObserver" in window)) {
        return;
    }

    const animatedElements = document.querySelectorAll(".hp-reveal");

    const observer = new IntersectionObserver(
        entries => {

            entries.forEach(entry => {

                if (!entry.isIntersecting) {
                    return;
                }

                entry.target.classList.add("hp-visible");

                observer.unobserve(entry.target);
            });
        },
        {
            threshold: 0.04,
            rootMargin: "0px 0px -15px 0px"
        }
    );

    animatedElements.forEach(element => {

        element.classList.add("hp-reveal-ready");

        observer.observe(element);
    });

});
