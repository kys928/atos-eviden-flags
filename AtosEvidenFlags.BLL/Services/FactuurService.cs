using System.ComponentModel.DataAnnotations;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Services
{
    public class FactuurService : IFactuurService
    {
        //private readonly IFactuurManager _factuurManager;
        private readonly IFactuurRepo _factuurRepo;

        public FactuurService(IFactuurRepo factuurREpo)
        {
            //_factuurManager = factuurManager;
            _factuurRepo = factuurREpo;
        }

        //public async Task CreateFactuurAsync(
        //    int factuurnummer,
        //    int order,
        //    int huurcontract,
        //    int klantId,
        //    DateTime factuurdatum,
        //    DateTime vervaldatum,
        //    string betaling,
        //    double btw,
        //    bool geprint,
        //    bool digitaalGeprint,
        //    string factuurAdres,
        //    string factuurWoonplaats,
        //    string factuurPostcode,
        //    string factuurContactpersoon,
        //    string factuurNaam,
        //    string factuurReferentie,
        //    string factuurText,
        //    bool betaald,
        //    decimal openstaandBedrag,
        //    string emailAdres,
        //    string contactpersoon,
        //    string btwnummer,
        //    bool verstuurd
        //)
        //{
        //    FactuurModel factuur = new FactuurModel
        //    {
        //        Factuurnummer = factuurnummer,
        //        Order = order,
        //        Huurcontract = huurcontract,
        //        KlantId = klantId,
        //        Factuurdatum = factuurdatum,
        //        Vervaldatum = vervaldatum,
        //        Betaling = betaling,
        //        BTW = btw,
        //        Geprint = geprint,
        //        DigitaalGeprint = digitaalGeprint,
        //        FactuurAdres = factuurAdres,
        //        FactuurWoonplaats = factuurWoonplaats,
        //        FactuurPostcode = factuurPostcode,
        //        FactuurContactpersoon = factuurContactpersoon,
        //        FactuurNaam = factuurNaam,
        //        FactuurReferentie = factuurReferentie,
        //        FactuurText = factuurText,
        //        Betaald = betaald,
        //        OpenstaandBedrag = openstaandBedrag,
        //        EmailAdres = emailAdres,
        //        Contactpersoon = contactpersoon,
        //        BTWnummer = btwnummer,
        //        Verstuurd = verstuurd,
        //    };

        //    if (!ValidateFields(factuur))
        //    {
        //        throw new ArgumentException(
        //            "One or more fields exceed their maximum allowed length."
        //        );
        //    }

        //    _factuurManager.AddFactuur(factuur);
        //    await Task.CompletedTask;
        //}

        public async Task DeleteFactuurAsync(int factuurId)
        {
            throw new NotImplementedException("Placeholder: Remove placeholders for unit testing");
        }

        //public async Task<FactuurDTO> GetFactuurInfoAsync(int factuurId)
        //{
        //    return await Task.Run(() =>
        //    {
        //        if (factuurId < 1)
        //        {
        //            throw new InvalidOperationException("ID cannot be negative");
        //        }

        //        var factuur = _factuurManager.GetFactuurById(factuurId);
        //        if (factuur == null)
        //        {
        //            throw new ArgumentException($"Factuur with ID {factuurId} not found.");
        //        }

        //        return new FactuurDTO(factuur);
        //    });
        //}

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
            throw new NotImplementedException("Placeholder: Remove placeholders for unit testing");
        }

        public async Task<decimal> CalculateTotalAmountAsync(int factuurId)
        {
            throw new NotImplementedException("Placeholder: Remove placeholders for unit testing");
        }

        public async Task<List<FactuurDTO>> GetAllFacturenAsync()
        {
            List<FactuurModel> allInvoiceModels = await _factuurRepo.GetAllInvoices();
            List<FactuurDTO> result = new();
            foreach (FactuurModel x in allInvoiceModels) {
                result.Add(new FactuurDTO(x));
            }
            return result;
        }

        public async Task<IEnumerable<FactuurDTO>> GetFacturenByKlantIdAsync(int klantId)
        {
            throw new NotImplementedException("Placeholder: Remove placeholders for unit testing");
        }

        public async Task MarkFactuurAsPaidAsync(int factuurId)
        {
            throw new NotImplementedException("Placeholder: Remove placeholders for unit testing");
        }

        public async Task SendInvoiceEmailAsync(int factuurId, string recipientEmail)
        {
            throw new NotImplementedException("Placeholder: Remove placeholders for unit testing");
        }

        public async Task<byte[]> GenerateInvoicePdfAsync(int factuurId)
        {
            throw new NotImplementedException("Placeholder: Remove placeholders for unit testing");
        }

        public async Task<IEnumerable<FactuurDTO>> SearchFacturenAsync(string searchTerm)
        {
            throw new NotImplementedException("Placeholder: Remove placeholders for unit testing");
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
                    {
                        Console.WriteLine(
                            $"Property {prop.Name} exceeds max length of {maxLengthAttr.Length}."
                        );
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
