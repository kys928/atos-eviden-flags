using System.ComponentModel.DataAnnotations;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Services
{
    public class FactuurService : IFactuurService
    {
        //private readonly IFactuurManager _factuurManager;
        private readonly IFactuurRepo _factuurRepo;

        public FactuurService(IFactuurRepo factuurRepo)
        {
            _factuurRepo = factuurRepo;
        }

        public async Task CreateFactuurAsync(
            int factuurnummer,
            int order,
            int huurcontract,
            int klantId,
            DateTime factuurdatum,
            DateTime vervaldatum,
            string betaling,
            double btw,
            bool geprint,
            bool digitaalGeprint,
            string factuurAdres,
            string factuurWoonplaats,
            string factuurPostcode,
            string factuurContactpersoon,
            string factuurNaam,
            string factuurReferentie,
            string factuurText,
            bool betaald,
            decimal openstaandBedrag,
            string emailAdres,
            string contactpersoon,
            string btwnummer,
            bool verstuurd
        )
        {
            var factuur = new FactuurModel
            {
                Factuurnummer = factuurnummer,
                Order = order,
                Huurcontract = huurcontract,
                KlantId = klantId,
                Factuurdatum = factuurdatum,
                Vervaldatum = vervaldatum,
                Betaling = betaling,
                BTW = btw,
                Geprint = geprint,
                DigitaalGeprint = digitaalGeprint,
                FactuurAdres = factuurAdres,
                FactuurWoonplaats = factuurWoonplaats,
                FactuurPostcode = factuurPostcode,
                FactuurContactpersoon = factuurContactpersoon,
                FactuurNaam = factuurNaam,
                FactuurReferentie = factuurReferentie,
                FactuurText = factuurText,
                Betaald = betaald,
                OpenstaandBedrag = openstaandBedrag,
                EmailAdres = emailAdres,
                Contactpersoon = contactpersoon,
                BTWnummer = btwnummer,
                Verstuurd = verstuurd,
            };

            if (!ValidateFields(factuur))
                throw new ArgumentException(
                    "One or more fields exceed their maximum allowed length."
                );

            await _factuurRepo.AddFactuurAsync(factuur);
        }

        public async Task DeleteFactuurAsync(int factuurId)
        {
            await _factuurRepo.DeleteFactuurAsync(factuurId);
        }

        public async Task<FactuurDTO> GetFactuurInfoAsync(int factuurId)
        {
            if (factuurId < 1)
                throw new InvalidOperationException("ID cannot be less than 1");

            var factuur = await _factuurRepo.GetFactuurByIdAsync(factuurId);
            if (factuur == null)
                throw new ArgumentException($"Factuur with ID {factuurId} not found.");

            return new FactuurDTO(factuur);
        }

        public async Task UpdateFactuurAsync(
            int factuurId,
            int factuurnummer,
            int order,
            int huurcontract,
            int klantId,
            DateTime factuurdatum,
            DateTime vervaldatum,
            string betaling,
            double btw,
            bool geprint,
            bool digitaalGeprint,
            string factuurAdres,
            string factuurWoonplaats,
            string factuurPostcode,
            string factuurContactpersoon,
            string factuurNaam,
            string factuurReferentie,
            string factuurText,
            bool betaald,
            decimal openstaandBedrag,
            string emailAdres,
            string contactpersoon,
            string btwnummer,
            bool verstuurd
        )
        {
            var factuur = await _factuurRepo.GetFactuurByIdAsync(factuurId);
            if (factuur == null)
                throw new ArgumentException($"Factuur with ID {factuurId} not found.");

            factuur.Factuurnummer = factuurnummer;
            factuur.Order = order;
            factuur.Huurcontract = huurcontract;
            factuur.KlantId = klantId;
            factuur.Factuurdatum = factuurdatum;
            factuur.Vervaldatum = vervaldatum;
            factuur.Betaling = betaling;
            factuur.BTW = btw;
            factuur.Geprint = geprint;
            factuur.DigitaalGeprint = digitaalGeprint;
            factuur.FactuurAdres = factuurAdres;
            factuur.FactuurWoonplaats = factuurWoonplaats;
            factuur.FactuurPostcode = factuurPostcode;
            factuur.FactuurContactpersoon = factuurContactpersoon;
            factuur.FactuurNaam = factuurNaam;
            factuur.FactuurReferentie = factuurReferentie;
            factuur.FactuurText = factuurText;
            factuur.Betaald = betaald;
            factuur.OpenstaandBedrag = openstaandBedrag;
            factuur.EmailAdres = emailAdres;
            factuur.Contactpersoon = contactpersoon;
            factuur.BTWnummer = btwnummer;
            factuur.Verstuurd = verstuurd;

            if (!ValidateFields(factuur))
                throw new ArgumentException(
                    "One or more fields exceed their maximum allowed length."
                );

            await _factuurRepo.UpdateFactuurAsync(factuur);
        }

        public async Task<decimal> CalculateTotalAmountAsync(int factuurId)
        {
            var factuur = await _factuurRepo.GetFactuurByIdAsync(factuurId);
            if (factuur == null)
                throw new ArgumentException($"Factuur with ID {factuurId} not found.");

            if (factuur.OpenstaandBedrag == null)
                throw new InvalidOperationException("OpenstaandBedrag is not set.");
            decimal totaalExclBtw = factuur.OpenstaandBedrag ?? 0m;
            return totaalExclBtw + (totaalExclBtw * (decimal)(factuur.BTW / 100));
        }

        public async Task<List<FactuurDTO>> GetAllFacturenAsync()
        {
            var facturen = await _factuurRepo.GetAllFacturenAsync();
            return facturen.Select(f => new FactuurDTO(f)).ToList();
        }

        public async Task<IEnumerable<FactuurDTO>> GetFacturenByKlantIdAsync(int klantId)
        {
            var facturen = await _factuurRepo.GetFacturenByKlantIdAsync(klantId);
            return facturen.Select(f => new FactuurDTO(f));
        }

        public async Task MarkFactuurAsPaidAsync(int factuurId)
        {
            var factuur = await _factuurRepo.GetFactuurByIdAsync(factuurId);
            if (factuur == null)
                throw new ArgumentException($"Factuur with ID {factuurId} not found.");

            factuur.Betaald = true;
            factuur.OpenstaandBedrag = 0;

            await _factuurRepo.UpdateFactuurAsync(factuur);
        }

        public async Task SendInvoiceEmailAsync(int factuurId, string recipientEmail)
        {
            var factuur = await _factuurRepo.GetFactuurByIdAsync(factuurId);
            if (factuur == null)
                throw new ArgumentException($"Factuur with ID {factuurId} not found.");

            // Placeholder for actual email logic
            factuur.Verstuurd = true;
            await _factuurRepo.UpdateFactuurAsync(factuur);
        }

        public async Task<byte[]> GenerateInvoicePdfAsync(int factuurId)
        {
            var factuur = await _factuurRepo.GetFactuurByIdAsync(factuurId);
            if (factuur == null)
                throw new ArgumentException($"Factuur with ID {factuurId} not found.");

            // Placeholder for actual PDF generation
            return Array.Empty<byte>();
        }

        public async Task<IEnumerable<FactuurDTO>> SearchFacturenAsync(string searchTerm)
        {
            var facturen = await _factuurRepo.SearchFacturenAsync(searchTerm);
            return facturen.Select(f => new FactuurDTO(f));
        }

        private bool ValidateFields(object model)
        {
            var properties = model.GetType().GetProperties();
            foreach (var prop in properties)
            {
                var maxLengthAttr =
                    prop.GetCustomAttributes(typeof(MaxLengthAttribute), false).FirstOrDefault()
                    as MaxLengthAttribute;
                if (maxLengthAttr != null)
                {
                    var value = prop.GetValue(model) as string;
                    if (!string.IsNullOrEmpty(value) && value.Length > maxLengthAttr.Length)
                        return false;
                }
            }
            return true;
        }

        public async Task<FactuurDTO> GetFactuurByIdAsync(int factuurId)
        {
            var m = await _factuurRepo.GetFactuurByIdAsync(factuurId)
                    ?? throw new KeyNotFoundException($"Factuur {factuurId} not found");
            return new FactuurDTO(m);
        }

        public async Task<List<FactuurRegelsDTO>> GetFactuurRegelsAsync(int factuurId)
        {
            var rows = await _factuurRepo.GetFactuurRegelsAsync(factuurId);
            return rows.Select(r => new FactuurRegelsDTO(r)).ToList();
        }

    }
}
