(function () {
  // Normalize input to float, support comma or dot
  function normalizeFloat(value) {
    if (!value) return 0;
    const cleaned = value.toString().replace(",", ".").trim();
    return parseFloat(cleaned) || 0;
  }

  // Update BTWBedrag and Totaal based on inputs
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
      "Contactpersoon",
      "FactuurId",
      "FactuurReferentie",
      "Factuurdatum",
      "Betaling",
      "Factuurnummer",
      "Vervaldatum",
      "BTW",
      "BTWnummer",
      "FactuurNaam",
      "FactuurAdres",
      "FactuurPostcode",
      "FactuurWoonplaats",
      "FactuurContactpersoon",
      "FactuurText",
      "OpenstaandBedrag",
      "BTWBedrag",
      "Totaal",
    ];

    fieldsToClear.forEach((id) => {
      const el = document.getElementById(id);
      if (el) {
        if (id === "FactuurId") {
          el.value = window.maxInvoiceId || "";
        } else if (id === "NettoTotal") {
          el.value = "100"; // Default value
        } else {
          el.value = "";
        }
      }
    });

    // Reset dropdowns explicitly
    document.getElementById("Betaald").value = "false";
    document.getElementById("Geprint").value = "false";
    document.getElementById("DigitaalGeprint").value = "false";
    document.getElementById("Verstuurd").value = "false";

    // Clear invoice items table
    const invoiceItemsTableBody = document.querySelector(
      "#firstModal .table tbody",
    );
    if (invoiceItemsTableBody) {
      invoiceItemsTableBody.innerHTML = "";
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
    const invoices = window.invoiceData || [];

    // Set up event listeners for calculations
    document.getElementById("BTW")?.addEventListener("change", calculateTotals);
    document.getElementById("BTW")?.addEventListener("input", calculateTotals);
    document
      .getElementById("NettoTotal")
      ?.addEventListener("input", calculateTotals);

    // Handle row clicks to populate form
    document.querySelectorAll(".invoice-row").forEach((row) => {
      row.addEventListener("click", () => {
        const id = row.dataset.id;
        const invoice = invoices.find((i) => i.factuurId == id);
        if (!invoice) return;

        const fieldMap = {
          FactuurId: invoice.factuurId,
          Factuurnummer: invoice.factuurnummer,
          Factuurdatum: invoice.factuurdatum?.split("T")[0],
          Vervaldatum: invoice.vervaldatum?.split("T")[0],
          FactuurReferentie: invoice.factuurReferentie,
          Contactpersoon: invoice.contactpersoon,
          EmailAdres: invoice.emailAdres,
          FactuurNaam: invoice.factuurNaam,
          FactuurAdres: invoice.factuurAdres,
          FactuurPostcode: invoice.factuurPostcode,
          FactuurWoonplaats: invoice.factuurWoonplaats,
          FactuurContactpersoon: invoice.factuurContactpersoon,
          FactuurText: invoice.factuurText,
          Betaling: invoice.betaling,
          BTW: invoice.btw,
          BTWnummer: invoice.btWnummer,
          OpenstaandBedrag: invoice.openstaandBedrag,
          Totaal: invoice.totaal,
        };

        // Populate form fields
        Object.entries(fieldMap).forEach(([id, value]) => {
          const el = document.getElementById(id);
          if (el) el.value = value || "";
        });

          console.log("gfsgf");
        // Set dropdown values
        document.querySelector('select[name="NewInvoice.Betaald"]').value =
          invoice.betaald === true ? "true" : "false";
        document.querySelector('select[name="NewInvoice.Geprint"]').value =
          invoice.geprint === true ? "true" : "false";
        document.querySelector(
          'select[name="NewInvoice.DigitaalGeprint"]',
        ).value = invoice.digitaalGeprint === true ? "true" : "false";
        document.querySelector('select[name="NewInvoice.Verstuurd"]').value =
          invoice.verstuurd === true ? "true" : "false";

          //Builds the table correctly
          BuildTable(id);

          //Does the netto value thing
          //document.getElementById('NettoTotal').value = netto;

        document.getElementById("firstModal").style.display = "flex";
        calculateTotals();
        // Clear and repopulate invoice items table if needed
        const invoiceItemsTableBody = document.querySelector(
          "#firstModal .table tbody",
        );
        //if (invoiceItemsTableBody) {
        //  invoiceItemsTableBody.innerHTML = "";
        //  // TODO: Add logic to populate invoice items if available
        //  }

      });
    });

    // Initial calculation
    calculateTotals();
  });
})();
