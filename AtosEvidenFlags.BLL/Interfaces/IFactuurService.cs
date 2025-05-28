using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IFactuurService
    {
        //Task CreateFactuurAsync(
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
        //    );
        Task CreateFactuurAsync(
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
        );
        Task DeleteFactuurAsync(int factuurId);
        //Task<FactuurDTO> GetFactuurInfoAsync(int factuurId);
        Task UpdateFactuurAsync(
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
        );
        Task<decimal> CalculateTotalAmountAsync(int factuurId);
        public Task<List<FactuurDTO>> GetAllFacturenAsync();
        Task<IEnumerable<FactuurDTO>> GetFacturenByKlantIdAsync(int klantId);
        Task MarkFactuurAsPaidAsync(int factuurId);
        Task SendInvoiceEmailAsync(int factuurId, string recipientEmail);
        Task<byte[]> GenerateInvoicePdfAsync(int factuurId);
        Task<IEnumerable<FactuurDTO>> SearchFacturenAsync(string searchTerm);
        Task<FactuurDTO> GetFactuurByIdAsync(int factuurId);
        Task<List<FactuurRegelsDTO>> GetFactuurRegelsAsync(int factuurId);
    }
}
