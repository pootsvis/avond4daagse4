
document.addEventListener("DOMContentLoaded", () => {

  // ==========================================
  // AVOND4DAAGSE 2027
  // PUBLIEKE PAGINA'S + INSCHRIJVING + STRIPE
  // ==========================================

const API_URL = "http://localhost:5278";
const REGISTRATION_KEY = "a4d_registration_pending";
const PAYMENT_REGISTRATION_KEY = "a4d_registration_created";
const PAYMENT_SESSION_KEY = "a4d_stripe_session_id";
const PRICE_PER_PERSON = 8.50;

  // ==========================================
  // WEBSITE-INHOUD UIT DE DATABASE LADEN
  // ==========================================

  const laadWebsiteInhoud = async () => {
    try {
      const response = await fetch(
        API_URL + "/api/WebsiteInhoud",
        {
          method: "GET",
          cache: "no-store"
        }
      );

      if (!response.ok) {
        throw new Error(
          "Website-inhoud ophalen mislukt (HTTP " +
          response.status + ")."
        );
      }

      const inhoud = await response.json();

      // Ondersteunt de gebruikelijke JSON-namen
      // van ASP.NET Core.
      const tekst = naam =>
        inhoud[naam.charAt(0).toLowerCase() + naam.slice(1)] ??
        inhoud[naam];

      const wijzigTekst = (element, waarde) => {
        if (element && typeof waarde === "string" && waarde.trim()) {
          element.textContent = waarde;
        }
      };

      // HERO
      const heroTitel = tekst("HeroTitel");
      const heroTitelElement = document.querySelector(
        "#pub-hero-title"
      );

      if (
        heroTitelElement &&
        typeof heroTitel === "string" &&
        heroTitel.trim()
      ) {
        const accent = heroTitelElement.querySelector(
          ".pub-hero-accent"
        );

        if (accent && heroTitel.includes(".")) {
          const punt = heroTitel.indexOf(".");

          heroTitelElement.childNodes[0].textContent =
            heroTitel.substring(0, punt + 1) + " ";

          accent.textContent =
            heroTitel.substring(punt + 1).trim();
        } else {
          heroTitelElement.textContent = heroTitel;
        }
      }

      wijzigTekst(
        document.querySelector(".hero-description"),
        tekst("HeroBeschrijving")
      );

      // WANDELPROGRAMMA
      wijzigTekst(
        document.querySelector("#hp-program-title"),
        tekst("ProgrammaTitel")
      );

      const programmaKop = document.querySelector(
        ".hp-section-heading"
      );

      if (programmaKop) {
        const beschrijving = programmaKop.querySelector("p:not(.hp-eyebrow)");
        wijzigTekst(
          beschrijving,
          tekst("ProgrammaBeschrijving")
        );
      }

      wijzigTekst(
        document.querySelector(".hp-planning-note"),
        tekst("PlanningOpmerking")
      );

      wijzigTekst(
        document.querySelector(".hp-program-disclaimer"),
        tekst("ProgrammaDisclaimer")
      );

      // KAARTEN OP DE HOMEPAGE
      const kaarten = document.querySelectorAll(
        ".hp-explore-card"
      );

      if (kaarten.length >= 3) {
        wijzigTekst(
          kaarten[0].querySelector("p"),
          tekst("InschrijvenBeschrijving")
        );

        wijzigTekst(
          kaarten[1].querySelector("p"),
          tekst("PraktischeInfoBeschrijving")
        );

        wijzigTekst(
          kaarten[2].querySelector("p"),
          tekst("ContactBeschrijving")
        );
      }

      // AFSLUITENDE SECTIE
      const afsluiting = document.querySelector(".hp-closing");

      if (afsluiting) {
        wijzigTekst(
          afsluiting.querySelector(".hp-eyebrow"),
          tekst("AfsluitingLabel")
        );

        wijzigTekst(
          afsluiting.querySelector("h2"),
          tekst("AfsluitingTitel")
        );

        wijzigTekst(
          afsluiting.querySelector("h2 + p"),
          tekst("AfsluitingBeschrijving")
        );
      }

      // FOOTER
      wijzigTekst(
        document.querySelector(".hp-footer-inner > div p"),
        tekst("FooterSlogan")
      );

    } catch (error) {
      console.error(
        "Website-inhoud laden mislukt:",
        error
      );
    }
  };

  laadWebsiteInhoud();

  
  // ==========================================
  // 1. SCROLL-ANIMATIES
  // ==========================================

  const reducedMotion = window.matchMedia(
    "(prefers-reduced-motion: reduce)"
  ).matches;

  if (
    !reducedMotion &&
    "IntersectionObserver" in window
  ) {
    const observer = new IntersectionObserver(
      entries => {
        entries.forEach(entry => {
          if (entry.isIntersecting) {
            entry.target.classList.add("pp-visible");
            observer.unobserve(entry.target);
          }
        });
      },
      {
        threshold: 0.06,
        rootMargin: "0px 0px -16px 0px"
      }
    );

    document.querySelectorAll(".pp-reveal")
      .forEach(element => {
        element.classList.add("pp-reveal-ready");
        observer.observe(element);
      });
  }


  // ==========================================
  // 2. ROUTEKAART
  // ==========================================

  const mapElement = document.getElementById("ppMap");

  if (mapElement) {

    const status = document.getElementById(
      "ppMapStatus"
    );

    if (typeof window.L !== "undefined") {

      const startView = [52.1326, 5.2913];

      const map = window.L.map("ppMap", {
        scrollWheelZoom: false
      }).setView(startView, 8);

      window.L.tileLayer(
        "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
        {
          maxZoom: 19,
          attribution:
            '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
        }
      ).addTo(map);

      const resetButton = document.getElementById(
        "ppMapReset"
      );

      resetButton?.addEventListener("click", () => {
        map.setView(startView, 8);

        if (status) {
          status.textContent =
            "Nederland in beeld. Er is nog geen officiële GPX-route beschikbaar.";
        }
      });

      const locateButton = document.getElementById(
        "ppLocate"
      );

      let myLocationMarker = null;

      locateButton?.addEventListener("click", () => {

        if (!navigator.geolocation) {
          if (status) {
            status.textContent =
              "Je browser ondersteunt geen locatiebepaling.";
          }
          return;
        }

        if (status) {
          status.textContent =
            "Je locatie wordt opgezocht...";
        }

        navigator.geolocation.getCurrentPosition(
          position => {

            const coordinates = [
              position.coords.latitude,
              position.coords.longitude
            ];

            if (myLocationMarker) {
              map.removeLayer(myLocationMarker);
            }

            myLocationMarker = window.L.marker(
              coordinates
            ).addTo(map);

            myLocationMarker
              .bindPopup("Jouw huidige locatie")
              .openPopup();

            map.setView(coordinates, 13);

            if (status) {
              status.textContent =
                "Je locatie staat op de kaart. Dit is geen officieel startpunt.";
            }
          },
          () => {
            if (status) {
              status.textContent =
                "Locatietoegang is geweigerd of niet beschikbaar.";
            }
          },
          {
            enableHighAccuracy: false,
            timeout: 10000
          }
        );
      });

      setTimeout(() => map.invalidateSize(), 150);

    } else if (status) {
      status.textContent =
        "De kaartbibliotheek kon niet laden.";
    }

    // Filters voor wandelroutes.

    const distanceFilter = document.getElementById(
      "ppDistanceFilter"
    );

    const dayFilter = document.getElementById(
      "ppDayFilter"
    );

    const routeCards = [
      ...document.querySelectorAll(
        ".pp-route-card[data-distance]"
      )
    ];

    const routeCount = document.getElementById(
      "ppRouteCount"
    );

    const updateRouteFilter = () => {

      const distance =
        distanceFilter?.value || "all";

      let visible = 0;

      routeCards.forEach(card => {

        const matches =
          distance === "all" ||
          card.dataset.distance === distance;

        card.hidden = !matches;

        if (matches) {
          visible++;
        }
      });

      if (routeCount) {

        const dateText =
          dayFilter?.selectedOptions[0]
            ?.textContent || "de gekozen avond";

        routeCount.textContent =
          `${visible} conceptafstand(en) voor ${dateText}. ` +
          "Definitieve wandelroutes volgen na vaststelling.";
      }
    };

    distanceFilter?.addEventListener(
      "change",
      updateRouteFilter
    );

    dayFilter?.addEventListener(
      "change",
      updateRouteFilter
    );

    updateRouteFilter();
  }


  // ==========================================
  // 3. PUBLIEK INSCHRIJFFORMULIER
  // ==========================================

  const registrationForm = document.getElementById(
    "ppRegistrationForm"
  );

  if (registrationForm) {

    const participants = document.getElementById(
      "ppParticipants"
    );

    const addButton = document.getElementById(
      "ppAddParticipant"
    );

    const countElement = document.getElementById(
      "ppParticipantCount"
    );

    const priceElement = document.getElementById(
      "ppTotalPrice"
    );

    const distanceSelect = document.getElementById(
      "ppDistanceSelect"
    );

    const maxParticipants = 8;


    // ========================================
    // 4. FORMULIERTEKSTEN
    // ========================================

    const notice = registrationForm.querySelector(
      ".pp-notice"
    );

    if (notice) {

      const title = notice.querySelector("strong");
      const description = notice.querySelector("p");

      if (title) {
        title.textContent =
          "Inschrijving voorbereiden";
      }

      if (description) {
        description.textContent =
          "Controleer alle gegevens op de volgende pagina. " +
          "De inschrijving wordt pas na bevestiging " +
          "opgeslagen in de lokale testdatabase. " +
          "Er wordt nog niet betaald.";
      }
    }

    const agreement = registrationForm.querySelector(
      ".pp-checkbox span"
    );

    if (agreement) {
      agreement.textContent =
        "Ik begrijp dat mijn inschrijving na bevestiging " +
        "wordt opgeslagen en dat ik daarna via Stripe " +
        "de betaling kan afronden.";
    }


    // ========================================
    // 5. DEELNEMERS EN PRIJS
    // ========================================

    const getCount = () => {
      return participants.querySelectorAll(
        ".pp-participant"
      ).length;
    };

    const updateSummary = () => {

      const count = getCount();
      const total = count * PRICE_PER_PERSON;

      if (countElement) {
        countElement.textContent =
          `${count} deelnemer${count === 1 ? "" : "s"}`;
      }

      if (priceElement) {
        priceElement.textContent =
          total.toLocaleString("nl-NL", {
            style: "currency",
            currency: "EUR"
          });
      }

      if (addButton) {
        addButton.disabled =
          count >= maxParticipants;
      }
    };


    // ========================================
    // 6. NIEUWE DEELNEMER MAKEN
    // INCLUSIEF BEGELEIDERSVRAAG
    // ========================================

    const koppelBegeleiderVelden = fieldset => {
      const keuze = fieldset.querySelector('[name="begeleider[]"]');
      const velden = fieldset.querySelector('[data-begeleider-velden]');
      if (!keuze || !velden) return;
      const inputs = velden.querySelectorAll("input");

      const updateVelden = () => {
        const mee = keuze.value === "ja";
        velden.hidden = !mee;
        velden.style.display = mee ? "" : "none";
        inputs.forEach(input => {
          input.disabled = !mee;
          input.required = mee;
          if (!mee) input.value = "";
        });
      };
      keuze.addEventListener("change", updateVelden);
      updateVelden();
    };

    // Ook de eerste deelnemer staat al in inschrijven.html.
    participants.querySelectorAll(".pp-participant").forEach(koppelBegeleiderVelden);

    const createParticipant = number => {

      const fieldset = document.createElement(
        "fieldset"
      );

      fieldset.className = "pp-participant";

      fieldset.innerHTML = `
        <legend>Deelnemer ${number}</legend>

        <div class="pp-field-grid">

          <label>
            Voornaam
            <input
              name="voornaam[]"
              type="text"
              maxlength="80"
              required>
          </label>

          <label>
            Achternaam
            <input
              name="achternaam[]"
              type="text"
              maxlength="80"
              required>
          </label>

        </div>

        <div class="pp-field-grid">

          <label>
            Schoolnaam
            <input
              name="school[]"
              type="text"
              maxlength="100"
              placeholder="Bijv. De Regenboog">
          </label>

          <label>
            Geboortedatum
            <input
              name="geboortedatum[]"
              type="date"
              required>
          </label>

        </div>

        <label>
          Hoeveelste deelname?
          <input
            name="keer[]"
            type="number"
            min="1"
            max="50"
            value="1"
            required>
        </label>

        <div style="
          padding-top:20px;
          margin-top:12px;
          border-top:1px solid #e1e9e2;">

          <label>
            Loopt deze deelnemer
            met een begeleider mee?

            <select
              name="begeleider[]"
              required>

              <option
                value=""
                selected
                disabled>
                Maak een keuze
              </option>

              <option value="nee">
                Nee, zonder begeleider
              </option>

              <option value="ja">
                Ja, met begeleider
              </option>

            </select>
          </label>

          <div class="pp-field-grid" data-begeleider-velden hidden>
            <label>Naam begeleider
              <input name="begeleiderNaam[]" maxlength="160" disabled>
            </label>
            <label>E-mail begeleider
              <input name="begeleiderEmail[]" type="email" maxlength="254" disabled>
            </label>
          </div>
          <p
            class="pp-muted"
            style="font-size:13px;margin-top:10px;">

            Een begeleider loopt mee tijdens
            de wandeltocht. De contactpersoon
            hoeft niet dezelfde persoon te zijn.

          </p>

        </div>

        <button
          type="button"
          class="pp-btn pp-btn--light pp-remove-person">

          Verwijder deze deelnemer

        </button>
      `;

      koppelBegeleiderVelden(fieldset);
      return fieldset;
    };


    // ========================================
    // 7. DEELNEMER TOEVOEGEN
    // ========================================

    addButton?.addEventListener("click", () => {

      if (getCount() >= maxParticipants) {
        return;
      }

      participants.appendChild(
        createParticipant(getCount() + 1)
      );

      updateSummary();
    });


    // ========================================
    // 8. DEELNEMER VERWIJDEREN
    // ========================================

    participants?.addEventListener(
      "click",
      event => {

        const button = event.target.closest(
          ".pp-remove-person"
        );

        if (!button) {
          return;
        }

        button.closest(
          ".pp-participant"
        )?.remove();

        participants.querySelectorAll(
          ".pp-participant"
        ).forEach((person, index) => {

          person.querySelector(
            "legend"
          ).textContent = `Deelnemer ${index + 1}`;
        });

        updateSummary();
      }
    );

    updateSummary();


    // ========================================
    // 9. INSCHRIJFFORMULIER VERWERKEN
    // ========================================

    registrationForm.addEventListener(
      "submit",
      event => {

        event.preventDefault();

        if (!registrationForm.reportValidity()) {
          return;
        }

        const fieldsets = [
          ...participants.querySelectorAll(
            ".pp-participant"
          )
        ];

        const deelnemers = fieldsets.map(fieldset => {

          const voornaam = fieldset.querySelector(
            '[name="voornaam[]"]'
          ).value.trim();

          const achternaam = fieldset.querySelector(
            '[name="achternaam[]"]'
          ).value.trim();

          const school = fieldset.querySelector(
            '[name="school[]"]'
          ).value.trim();

          const geboortedatum = fieldset.querySelector(
            '[name="geboortedatum[]"]'
          ).value;

          const hoeveelheidKeer = Number(
            fieldset.querySelector(
              '[name="keer[]"]'
            ).value
          );

          const begeleiderKeuze = fieldset.querySelector(
            '[name="begeleider[]"]'
          ).value;

          return {
            voornaam,
            achternaam,
            school,
            geboortedatum,
            hoeveelheidKeer,
            neemtBegeleiderMee:
              begeleiderKeuze === "ja",

            // Alleen voor controle van de invoer.
            begeleiderKeuze,
            begeleiderNaam: begeleiderKeuze === "ja"
              ? fieldset.querySelector('[name="begeleiderNaam[]"]').value.trim() : null,
            begeleiderEmail: begeleiderKeuze === "ja"
              ? fieldset.querySelector('[name="begeleiderEmail[]"]').value.trim() : null
          };
        });


        // ====================================
        // 10. GEGEVENS CONTROLEREN
        // ====================================

        const distance = Number(
          distanceSelect.value
        );

        if (![5, 10].includes(distance)) {

          window.alert(
            "Kies 5 of 10 kilometer."
          );

          return;
        }

        if (
          deelnemers.length < 1 ||
          deelnemers.length > maxParticipants
        ) {

          window.alert(
            "Voeg minimaal één en maximaal acht deelnemers toe."
          );

          return;
        }

        const invalidParticipant = deelnemers.some(
          deelnemer => {

            return (
              !deelnemer.voornaam ||
              !deelnemer.achternaam ||
              !deelnemer.geboortedatum ||
              deelnemer.voornaam.length > 80 ||
              deelnemer.achternaam.length > 80 ||
              !Number.isInteger(
                deelnemer.hoeveelheidKeer
              ) ||
              deelnemer.hoeveelheidKeer < 1 ||
              deelnemer.hoeveelheidKeer > 50 ||
              (deelnemer.neemtBegeleiderMee &&
                (!deelnemer.begeleiderNaam || !deelnemer.begeleiderEmail)) ||
              !["ja", "nee"].includes(
                deelnemer.begeleiderKeuze
              )
            );
          }
        );

        if (invalidParticipant) {

          window.alert(
            "Controleer alle deelnemergegevens " +
            "en kies per deelnemer Ja of Nee " +
            "bij de begeleidersvraag."
          );

          return;
        }

        const now = new Date();

        const today =
          now.getFullYear() + "-" +
          String(now.getMonth() + 1).padStart(2, "0") + "-" +
          String(now.getDate()).padStart(2, "0");

        if (
          deelnemers.some(
            deelnemer =>
              deelnemer.geboortedatum > today
          )
        ) {

          window.alert(
            "Een geboortedatum mag niet in de toekomst liggen."
          );

          return;
        }

        const email = registrationForm.querySelector(
          '[name="email"]'
        ).value.trim();

        const telefoonnummer = registrationForm.querySelector(
          '[name="telefoon"]'
        ).value.trim();


        // ====================================
        // 11. GEGEVENS TIJDELIJK OPSLAAN
        // ====================================

        const deelnemersVoorBackend = deelnemers.map(
          ({ begeleiderKeuze, ...gegevens }) => gegevens
        );

        const draft = {

          afstandKm: distance,

          aantalDeelnemers:
            deelnemersVoorBackend.length,

          contactpersoon: {
            email,
            telefoonnummer
          },

          deelnemers: deelnemersVoorBackend
        };

        try {

          // Een nieuwe inschrijving begint altijd schoon.
          // Oude betaalpogingen mogen niet opnieuw worden gebruikt.
          sessionStorage.removeItem(PAYMENT_REGISTRATION_KEY);
          sessionStorage.removeItem(PAYMENT_SESSION_KEY);

          sessionStorage.setItem(
            REGISTRATION_KEY,
            JSON.stringify(draft)
          );

        } catch (error) {

          console.error(error);

          window.alert(
            "Je gegevens konden niet tijdelijk " +
            "worden opgeslagen."
          );

          return;
        }

        window.location.assign(
          "controle.html"
        );
      }
    );
  }


  // ==========================================
  // 12. CONTACTFORMULIER
  // ==========================================

  const contactForm = document.getElementById(
    "ppContactForm"
  );

  if (contactForm) {

    const subject = document.getElementById(
      "ppSubject"
    );

    const message = document.getElementById(
      "ppMessage"
    );

    const counter = document.getElementById(
      "ppMessageCount"
    );

    const status = document.getElementById(
      "ppContactStatus"
    );

    const params = new URLSearchParams(
      window.location.search
    );

    if (params.get("onderwerp") === "sponsoring") {
      subject.value = "Sponsoring";
    }

    const updateCounter = () => {

      if (counter) {
        counter.textContent =
          `${message.value.length} / 2000 tekens`;
      }
    };

    message?.addEventListener(
      "input",
      updateCounter
    );

    updateCounter();

    contactForm.addEventListener(
      "submit",
      event => {

        event.preventDefault();

        if (!contactForm.reportValidity()) {
          return;
        }

        if (status) {
          status.textContent =
            "Demo: je formulier is gecontroleerd, " +
            "maar het bericht is nog niet verzonden. " +
            "De backendkoppeling volgt later.";
        }
      }
    );
  }

// ==========================================
// 13. CONTROLEPAGINA
// ==========================================

const paymentButton = document.getElementById(
  "ppPaymentDemo"
);

if (paymentButton) {

  const paymentStatus = document.getElementById(
    "ppPaymentStatus"
  );

  const countElement = document.getElementById(
    "ppPaymentCount"
  );

  const distanceElement = document.getElementById(
    "ppPaymentDistance"
  );

  const totalElement = document.getElementById(
    "ppPaymentTotal"
  );

  const participantsReview = document.getElementById(
    "ppParticipantsReview"
  );

  let draft = null;
  let savedRegistration = null;

  // ----------------------------------------
  // TIJDELIJKE INSCHRIJFGEGEVENS OPHALEN
  // ----------------------------------------

  try {
    const savedDraft = sessionStorage.getItem(
      REGISTRATION_KEY
    );

    if (savedDraft) {
      draft = JSON.parse(savedDraft);
    }
  } catch (error) {
    console.error(
      "Inschrijfgegevens lezen mislukt:",
      error
    );
  }

  // ----------------------------------------
  // EVENTUEEL AANGEMAAKTE INSCHRIJVING OPHALEN
  // ----------------------------------------

  try {
    const savedPaymentRegistration = sessionStorage.getItem(
      PAYMENT_REGISTRATION_KEY
    );

    if (savedPaymentRegistration) {
      savedRegistration = JSON.parse(
        savedPaymentRegistration
      );
    }
  } catch (error) {
    console.error(
      "Opgeslagen inschrijving lezen mislukt:",
      error
    );
  }

  const heeftDraft =
    draft &&
    Array.isArray(draft.deelnemers) &&
    draft.deelnemers.length > 0;

  const heeftOpgeslagenInschrijving =
    savedRegistration &&
    Number.isInteger(savedRegistration.inschrijvingId) &&
    savedRegistration.inschrijvingId > 0;

  // ----------------------------------------
  // OVERZICHT INVULLEN
  // ----------------------------------------

  if (heeftDraft) {

    const aantal = draft.deelnemers.length;
    const totaal = aantal * PRICE_PER_PERSON;

    if (countElement) {
      countElement.textContent = String(aantal);
    }

    if (distanceElement) {
      distanceElement.textContent =
        draft.afstandKm + " km";
    }

    if (totalElement) {
      totalElement.textContent =
        totaal.toLocaleString("nl-NL", {
          style: "currency",
          currency: "EUR"
        });
    }

    // Alle deelnemers tonen.
    if (participantsReview) {

      participantsReview.replaceChildren();

      const heading = document.createElement("h3");
      heading.textContent = "Deelnemers";
      heading.style.marginBottom = "15px";

      participantsReview.appendChild(heading);

      draft.deelnemers.forEach((deelnemer, index) => {

        const card = document.createElement("div");

        card.style.padding = "15px";
        card.style.marginBottom = "12px";
        card.style.border = "1px solid #e1e9e2";
        card.style.borderRadius = "10px";

        const name = document.createElement("strong");

        name.textContent =
          `Deelnemer ${index + 1}: ` +
          `${deelnemer.voornaam} ${deelnemer.achternaam}`;

        card.appendChild(name);

        const details = [
          `Geboortedatum: ${deelnemer.geboortedatum}`,
          `School: ${deelnemer.school || "Niet ingevuld"}`,
          `Hoeveelste deelname: ${deelnemer.hoeveelheidKeer}`,
          `Begeleider: ${deelnemer.neemtBegeleiderMee ? "Ja" : "Nee"}`
        ];

        if (deelnemer.neemtBegeleiderMee) {
          details.push(
            `Naam begeleider: ${deelnemer.begeleiderNaam || "Niet ingevuld"}`,
            `E-mail begeleider: ${deelnemer.begeleiderEmail || "Niet ingevuld"}`
          );
        }

        details.forEach(detail => {
          const paragraph = document.createElement("p");

          paragraph.className = "pp-muted";
          paragraph.style.marginTop = "6px";
          paragraph.textContent = detail;

          card.appendChild(paragraph);
        });

        participantsReview.appendChild(card);
      });

      const contact = document.createElement("p");

      contact.className = "pp-muted";
      contact.style.marginTop = "15px";
      contact.textContent =
        "Contactpersoon: " +
        draft.contactpersoon.email +
        " · " +
        draft.contactpersoon.telefoonnummer;

      participantsReview.appendChild(contact);
    }

  } else if (heeftOpgeslagenInschrijving) {

    if (countElement) {
      countElement.textContent =
        String(savedRegistration.aantalDeelnemers);
    }

    if (distanceElement) {
      distanceElement.textContent =
        savedRegistration.afstandKm + " km";
    }

    if (totalElement) {
      totalElement.textContent =
        Number(savedRegistration.bedrag).toLocaleString(
          "nl-NL",
          {
            style: "currency",
            currency: "EUR"
          }
        );
    }
  }

  // ----------------------------------------
  // BETAALPANEEL
  // ----------------------------------------

  const panel = paymentButton.closest(".pp-card");

  const notice = panel?.querySelector(".pp-notice");
  const noteTitle = notice?.querySelector("strong");
  const noteBody = notice?.querySelector("p");

  if (noteTitle) {
    noteTitle.textContent = "Veilig betalen via Stripe";
  }

  if (noteBody) {
    noteBody.textContent =
      "Je wordt doorgestuurd naar de beveiligde testbetaalomgeving van Stripe. " +
      "Er wordt geen echt geld afgeschreven. " +
      "Bij annulering worden je voorlopige inschrijfgegevens verwijderd.";
  }

  paymentButton.textContent = heeftOpgeslagenInschrijving
    ? "Betaling opnieuw proberen"
    : "Inschrijving bevestigen en betalen";

  if (!heeftDraft && !heeftOpgeslagenInschrijving) {

    paymentButton.disabled = true;

    if (paymentStatus) {
      paymentStatus.textContent =
        "Geen inschrijfgegevens gevonden. Ga eerst naar de inschrijfpagina.";
    }
  }

  // ----------------------------------------
  // INSCHRIJVING OPSLAAN EN STRIPE STARTEN
  // ----------------------------------------

  paymentButton.addEventListener("click", async () => {

    if (paymentButton.disabled) {
      return;
    }

    if (!heeftDraft && !heeftOpgeslagenInschrijving) {
      return;
    }

    paymentButton.disabled = true;

    if (paymentStatus) {
      paymentStatus.textContent =
        "We verwerken je inschrijving...";
    }

    try {

      // ------------------------------------
      // DEEL 1: INSCHRIJVING OPSLAAN
      // ------------------------------------

      if (!savedRegistration) {

        const eventResponse = await fetch(
          API_URL + "/api/Evenement",
          {
            cache: "no-store"
          }
        );

        if (!eventResponse.ok) {
          throw new Error(
            "Evenementen konden niet worden opgehaald."
          );
        }

        const events = await eventResponse.json();

        const openEvents = events.filter(event =>
          event.inschrijvingGeopend === true &&
          typeof event.datum === "string" &&
          event.datum.startsWith("2027-")
        );

        if (openEvents.length !== 1) {
          throw new Error(
            openEvents.length === 0
              ? "Er is geen open evenement voor 2027."
              : "Er zijn meerdere open evenementen. De organisatie moet eerst het evenement kiezen."
          );
        }

        const body = {
          evenementId: openEvents[0].evenementId,
          afstandKm: draft.afstandKm,
          aantalDeelnemers: draft.aantalDeelnemers,
          contactpersoon: draft.contactpersoon,
          deelnemers: draft.deelnemers
        };

        const registrationResponse = await fetch(
          API_URL + "/api/Inschrijving",
          {
            method: "POST",
            headers: {
              "Content-Type": "application/json"
            },
            body: JSON.stringify(body)
          }
        );

        if (!registrationResponse.ok) {
          throw new Error(
            "Opslaan van de inschrijving mislukt (HTTP " +
            registrationResponse.status + ")."
          );
        }

        const created = await registrationResponse.json();

        if (!created.inschrijvingId) {
          throw new Error(
            "Er is geen inschrijving-ID ontvangen."
          );
        }

        savedRegistration = {
          inschrijvingId: created.inschrijvingId,
          aantalDeelnemers: draft.aantalDeelnemers,
          afstandKm: draft.afstandKm,
          bedrag: draft.aantalDeelnemers * PRICE_PER_PERSON,
          status: created.status
        };

        sessionStorage.setItem(
          PAYMENT_REGISTRATION_KEY,
          JSON.stringify(savedRegistration)
        );

        // De draft blijft tijdelijk bestaan.
        // Daardoor kan het deelnemersoverzicht behouden blijven
        // als het starten van Stripe een keer mislukt.
      }

      // ------------------------------------
      // DEEL 2: STRIPE CHECKOUT STARTEN
      // ------------------------------------

      if (paymentStatus) {
        paymentStatus.textContent =
          "Inschrijving opgeslagen. We openen nu Stripe...";
      }

      const paymentResponse = await fetch(
        API_URL + "/api/Betaling/stripe-checkout",
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json"
          },
          body: JSON.stringify({
            inschrijvingId: savedRegistration.inschrijvingId
          })
        }
      );

      if (!paymentResponse.ok) {

        const errorText = await paymentResponse.text();

        throw new Error(
          "Stripe Checkout kon niet worden gestart (HTTP " +
          paymentResponse.status + "). " +
          errorText
        );
      }

      const paymentResult = await paymentResponse.json();

      if (!paymentResult.checkoutUrl || !paymentResult.sessionId) {
        throw new Error(
          "Stripe heeft geen geldige betaalsessie teruggegeven."
        );
      }

      // Het sessienummer bewaren.
      // De annuleringspagina heeft dit nodig om de juiste
      // voorlopige inschrijving te kunnen verwijderen.
      sessionStorage.setItem(
        PAYMENT_SESSION_KEY,
        paymentResult.sessionId
      );

      // Bezoeker doorsturen naar Stripe.
      window.location.assign(
        paymentResult.checkoutUrl
      );

    } catch (error) {

      console.error(
        "Stripe Checkout starten mislukt:",
        error
      );

      if (paymentStatus) {
        paymentStatus.textContent = error.message;
      }

      paymentButton.textContent = savedRegistration
        ? "Betaling opnieuw proberen"
        : "Opnieuw proberen";

      paymentButton.disabled = false;
    }
  });
}

});



