(function () {
   // Utility Functions
   function normalizeFloat(value) {
      if (!value) return 0;
      const cleaned = value.toString().replace(",", ".").trim();
      return parseFloat(cleaned) || 0;
   }

   function formatDate(dateString) {
      if (!dateString) return "";
      const date = new Date(dateString);
      return date.toISOString().split("T")[0];
   }

   // Calculate totals based on BTW percentage and netto total
   function calculateTotals() {
      const nettoInput = document.getElementById("NettoTotaal");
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

   // Safely set value for an element if it exists
   function safeSetValue(id, value) {
      const element = document.getElementById(id);
      if (element) {
         element.value = value || "";
      }
   }

   // Safely set select value
   function safeSetSelect(id, value) {
      const element = document.getElementById(id);
      if (element) {
         element.value = value || "";
      }
   }

   // Modal control functions
   window.openModal = function (mode, offerId) {
      const modal = document.getElementById("offerModal");
      if (!modal) return;

      if (mode == "edit") {
         const offer = window.offerData.find((o) => o.prijsopgaveId == offerId);
         const fieldMap = {
            PrijsopgaveId: offer.prijsopgaveId,
            EmailAdres: offer.emailAdres,
            Contactpersoon: offer.contactpersoon,
            DatumPrijsopgave: formatDate(offer.datumPrijsopgave),
            WerknemerId: offer.werknemerId,
            Levertijd: offer.levertijd,
            Referentie: offer.referentie,
            Notities: offer.notities,
            OfferteInfo: offer.offerteInfo,
            BTW: offer.BTW,
            Geprint: offer.geprint,
         };

         Object.entries(fieldMap).forEach(([id, value]) => {
            const el = document.getElementById(id);
            if (el) el.value = value || "";
         });
         document.querySelector('select[name="NewOffer.Geprint"]').value =
            offer.Geprint === true ? "true" : "false";
         const invoiceTableBody = document.querySelector(
            "#firstModal .table tbody"
         );
         if (invoiceTableBody) {
            invoiceTableBody.innerHTML = "";
         }

         document.getElementById("offerModal").style.display = "flex";
         calculateTotals();
      }

      // Set modal title based on mode
      const modalTitle = document.getElementById("modalTitle");
      if (modalTitle) {
         modalTitle.textContent =
            mode === "new"
               ? "Nieuwe prijsopgave"
               : mode === "edit"
               ? "Bewerk Prijsopgave"
               : "Voorbeeld Offerte";
      }

      // Set action type
      safeSetValue("actionType", mode);

      // Fields to clear/reset when opening modal
      const fieldsToClear = [
         "EmailAdres",
         "Contactpersoon",
         "PrijsopgaveId",
         "DatumPrijsopgave",
         "WerknemerId",
         "Levertijd",
         "Referentie",
         "Notities",
         "Artikelnummer",
         "Omschrijving",
         "Hoeveelheid",
         "Prijs",
         "OfferteInfo",
         "BTW",
         "BTWBedrag",
         "Template",
         "Totaal",
      ];

      // Clear all fields first
      fieldsToClear.forEach((id) => safeSetValue(id, ""));

      // Set default values for new offers
      safeSetValue("DatumPrijsopgave", formatDate(new Date()));
      safeSetSelect("Geprint", "Nee");

      // Show/hide delete button based on mode
      const deleteButton = document.getElementById("deleteButton");
      if (deleteButton) {
         deleteButton.style.display = mode === "edit" ? "block" : "none";
      }

      // If editing an existing offer, populate the data
      if (offerId && window.offerData) {
         const offer = window.offerData.find((o) => o.prijsopgaveId == offerId);
         if (offer) {
            const fieldMap = {
               PrijsopgaveId: offer.prijsopgaveId,
               EmailAdres: offer.emailAdres,
               Contactpersoon: offer.contactpersoon,
               DatumPrijsopgave: formatDate(offer.datumPrijsopgave),
               WerknemerId: offer.werknemerId,
               Levertijd: offer.levertijd,
               Referentie: offer.referentie,
               Notities: offer.notities,
               OfferteInfo: offer.offerteInfo,
               BTW: offer.BTW,
               Geprint: offer.geprint,
            };

            Object.entries(fieldMap).forEach(([id, value]) => {
               if (id === "Geprint") {
                  safeSetSelect(id, value);
               } else {
                  safeSetValue(id, value);
               }
            });

            // Set print form KlantId
            safeSetValue(
               "printKlantId",
               offer.KlantId || window.currentKlantId
            );
         }
      }

      // Clear any existing line items (except the new line row)
      const itemsTableBody = document.querySelector("#inside-lines-body");
      if (itemsTableBody) {
         itemsTableBody.innerHTML = ""; // Clear all rows

         // Add back the template row for new lines
         itemsTableBody.innerHTML = `
        <tr>
          <td><input id="Artikelnummer" name="NewLine.Artikelnummer" class="form-control" /></td>
          <td><input id="Omschrijving" name="NewLine.Omschrijving" class="form-control" /></td>
          <td><input id="Hoeveelheid" name="NewLine.Hoeveelheid" class="form-control" type="number" /></td>
          <td><input id="Prijs" name="NewLine.Prijs" class="form-control" type="number" step="0.01" /></td>
          <td><!-- calc client-side if needed --></td>
          <td><input id="Sorteervolgorde" name="NewLine.Sorteervolgorde" class="form-control" type="number" /></td>
        </tr>
      `;

         // If editing, populate existing lines
         if (mode === "edit" && window.insideLinesData) {
            const offerLines = window.insideLinesData.filter(
               (line) => line.PrijsopgaveId == offerId
            );

            offerLines.forEach((line) => {
               const newRow = document.createElement("tr");
               newRow.innerHTML = `
            <td>${line.Artikelnummer || ""}</td>
            <td>${line.Omschrijving || ""}</td>
            <td>${line.Hoeveelheid || ""}</td>
            <td>${line.Prijs ? line.Prijs.toFixed(2) : ""}</td>
            <td>${
               line.Hoeveelheid && line.Prijs
                  ? (line.Hoeveelheid * line.Prijs).toFixed(2)
                  : ""
            }</td>
            <td>${line.Sorteervolgorde || ""}</td>
          `;
               itemsTableBody.insertBefore(newRow, itemsTableBody.firstChild);
            });
         }
      }

      modal.style.display = "flex";
      calculateTotals();
   };

   window.closeModal = function () {
      const modal = document.getElementById("offerModal");
      if (modal) modal.style.display = "none";
   };

   // Initialize when DOM is loaded
   document.addEventListener("DOMContentLoaded", function () {
      // Set up offer row click handlers
      document.querySelectorAll(".offer-row").forEach((row) => {
         row.addEventListener("click", function () {
            const offerId = this.dataset.id;
            openModal("edit", offerId);
         });
      });

      // Set up event listeners for dynamic calculation
      document
         .getElementById("BTW")
         ?.addEventListener("input", calculateTotals);
      document
         .getElementById("NettoTotaal")
         ?.addEventListener("input", calculateTotals);

      // Initial calculation
      calculateTotals();
   });

   // Expose confirmDelete globally
   window.confirmDelete = function () {
      if (confirm("Weet je zeker dat je deze prijsopgave wilt verwijderen?")) {
         document.getElementById("actionType").value = "delete";
         document.getElementById("offerForm").submit();
      }
   };
})();
