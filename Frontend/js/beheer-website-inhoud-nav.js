
PAGINA_RECHTEN["website-inhoud.html"] = [
    "Voorzitter"
];

const oorspronkelijkeWebsiteInhoudNavigatie = pasNavigatieAan;

pasNavigatieAan = function (rollen) {

    if (rollen.includes("Voorzitter")) {

        const nav = document.querySelector(
            "#bmSidebar .bm-navigation"
        );

        if (
            nav &&
            !nav.querySelector('a[href="website-inhoud.html"]')
        ) {

            const link = document.createElement("a");
            link.href = "website-inhoud.html";

            const icon = document.createElement("span");
            icon.className = "bm-nav-icon";
            icon.textContent = "✎";

            link.append(
                icon,
                document.createTextNode(" Website-inhoud")
            );

            const evenementenLink = nav.querySelector(
                'a[href="evenementen.html"]'
            );

            if (evenementenLink) {
                evenementenLink.after(link);
            } else {
                nav.prepend(link);
            }
        }
    }

    oorspronkelijkeWebsiteInhoudNavigatie(rollen);
};
