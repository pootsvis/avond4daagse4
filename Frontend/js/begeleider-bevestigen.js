document.addEventListener("DOMContentLoaded", () => {
  const token = new URLSearchParams(window.location.search).get("token");
  const ja = document.getElementById("ja");
  const nee = document.getElementById("nee");
  const melding = document.getElementById("melding");
  function blokkeer(waarde) { ja.disabled = waarde; nee.disabled = waarde; }
  if (!token) { blokkeer(true); melding.textContent = "Ongeldige link."; return; }
  async function verstuur(bevestigd) {
    blokkeer(true);
    try {
      const response = await fetch("http://localhost:5278/api/begeleider/bevestigen", {
        method: "POST", headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ token, bevestigd })
      });
      if (!response.ok) throw new Error("Link ongeldig, al gebruikt of niet beschikbaar.");
      const data = await response.json();
      melding.textContent = "Je keuze is opgeslagen: " + data.status;
    } catch (error) { melding.textContent = error.message; blokkeer(false); }
  }
  ja.addEventListener("click", () => verstuur(true));
  nee.addEventListener("click", () => verstuur(false));
});