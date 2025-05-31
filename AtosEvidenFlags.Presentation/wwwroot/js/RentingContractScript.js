(function () {
  // Normalize input to float, support comma or dot
  function normalizeFloat(value) {
    const cleaned = value.replace(",", ".").trim();
    return parseFloat(cleaned) || 0;
  }

  // Update BTWBedrag and Totaal based on inputs
  // Update BTWBedrag and Totaal based on BTW % and fixed NettoTotal
  function calculateTotals() {
    const nettoInput = document.getElementById("NettoTotal");
    const btwInput = document.getElementById("BTW");
    const btwBedragInput = document.getElementById("BTWBedrag");
    const totaalInput = document.getElementById("Totaal");

    if (!nettoInput || !btwInput || !btwBedragInput || !totaalInput) return;

    const netto = normalizeFloat(nettoInput.value);
    const btwPercentage = normalizeFloat(btwInput.value);

    if (btwPercentage < 0 || btwPercentage > 100) {
      btwInput.classList.add("error");
      btwBedragInput.value = "";
      totaalInput.value = "";
      return;
    } else {
      btwInput.classList.remove("error");
    }

    const btwBedrag = netto * (btwPercentage / 100);
    const totaal = netto + btwBedrag;

    btwBedragInput.value = btwBedrag.toFixed(2);
    totaalInput.value = totaal.toFixed(2);
  }

  // Expose modal functions globally
  window.openModal = function () {
    const fieldsToClear = [
      "EmailAdres",
      "ContactPersoon",
      "HuurcontractId",
      "Bevestiging",
      "Orderdatum",
      "Betaling",
      "HurenVanaf",
      "Referentie",
      "HurenTot",
      "AfleverAan",
      "Adres",
      "BTW",
      "BTWBedrag",
      "TAV",
      "Totaal",
      "Postcode",
      "Woonplaats",
      "Telefoonnummer",
      "WerknemerId",
      "Notities",
      "NettoTotal",
    ];

    fieldsToClear.forEach((id) => {
      const el = document.getElementById(id);
      if (el) {
        if (id === "HuurcontractId") {
          el.value = window.maxContractId || "";
        } else if (id !== "NettoTotal") {
          el.value = "";
        }
      }
    });

    // Reset dropdowns explicitly
    document.getElementById("Geprint").value = "false";
    document.getElementById("Afgeleverd").value = "false";
    document.getElementById("Gefactureerd").value = "Nee";

    // Clear invoice rows
    const invoiceTableBody = document.querySelector("#firstModal .table tbody");
    if (invoiceTableBody) {
      invoiceTableBody.innerHTML = "";
    }

    // Show modal and recalculate totals
    document.getElementById("firstModal").style.display = "flex";
    calculateTotals();
  };

  window.closeModal = function () {
    document.getElementById("firstModal").style.display = "none";
  };

  // On DOM ready
  document.addEventListener("DOMContentLoaded", function () {
    const contracts = window.contractData || [];

    document.getElementById("BTW")?.addEventListener("change", calculateTotals);
    document.getElementById("BTW")?.addEventListener("input", calculateTotals);

    document.querySelectorAll(".contract-row").forEach((row) => {
      row.addEventListener("click", () => {
        const id = row.dataset.id;
        const contract = contracts.find((c) => c.huurcontractId == id);
        if (!contract) return;

        const fieldMap = {
          HuurcontractId: contract.huurcontractId,
          Orderdatum: contract.orderdatum?.split("T")[0],
          HurenVanaf: contract.hurenVanaf?.split("T")[0],
          HurenTot: contract.hurenTot?.split("T")[0],
          Referentie: contract.referentie,
          ContactPersoon: contract.contactPersoon,
          EmailAdres: contract.emailAdres,
          WerknemerId: contract.werknemerId,
          Notities: contract.notities,
          Betaling: contract.betaling,
          Bevestiging: contract.acceptatie,
          AfleverAan: contract.afleverNaam,
          Adres: contract.afleverAdres,
          Postcode: contract.afleverPostcode,
          Woonplaats: contract.afleverWoonplaats,
          Telefoonnummer: contract.afleverTelefoon,
          TAV: contract.afleverContactpersoon,
          BTW: contract.btw,
          BTWBedrag: contract.btwBedrag,
          // NettoTotal: contract.nettoTotal,
          Totaal: contract.totaal,
        };

        // const nettoValue = contract.nettoTotal || "100";
        const nettoValue = "100";
        document.getElementById("NettoTotal").value = nettoValue;

        Object.entries(fieldMap).forEach(([id, value]) => {
          const el = document.getElementById(id);
          if (el) el.value = value || "";
        });

        document.querySelector('select[name="NewContract.Geprint"]').value =
          contract.geprint === true ? "true" : "false";
        document.querySelector('select[name="NewContract.Afgeleverd"]').value =
          contract.afgeleverd || "Nee";
        document.querySelector(
          'select[name="NewContract.Gefactureerd"]',
        ).value = contract.gefactureerd || "Nee";

        const invoiceTableBody = document.querySelector(
          "#firstModal .table tbody",
        );
        if (invoiceTableBody) {
          invoiceTableBody.innerHTML = "";
        }

        document.getElementById("firstModal").style.display = "flex";
        calculateTotals();
      });
    });

    // Attach event listeners for dynamic calculation
    document.getElementById("BTW")?.addEventListener("input", calculateTotals);
    document
      .getElementById("NettoTotal")
      ?.addEventListener("input", calculateTotals);

    calculateTotals();
  });
})();
