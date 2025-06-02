namespace AtosEvidenFlags.BLL.Interfaces
{
    using AtosEvidenFlags.BLL.DTO;
    using AtosEvidenFlags.DAL.Models;

    public interface IOfferteVlagMastService
    {
        Task<PrijsopgaveVlaggenEnMastenDTO> CreateNewOffer(
            PrijsopgaveVlaggenEnMastenDTO offerModel
        );
        Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetAllOffers();
        Task<PrijsopgaveVlaggenEnMastenDTO> GetOfferById(int offerId);

        Task<PrijsopgaveVlaggenEnMastenModel> GetOfferById(int offerId, bool model);

        Task<List<PrijsopgaveVlaggenEnMastenRegelsDTO>> GetAllOfferRulesAsync(int offerId);

        Task UpdateOffer(PrijsopgaveVlaggenEnMastenDTO offerModel);
        Task<bool> DeleteOffer(int offerId);
        Task<List<PrijsopgaveVlaggenEnMastenRegelsDTO>> GetOfferLines();
        Task<PrijsopgaveVlaggenEnMastenRegelsDTO> AddOfferLine(
            PrijsopgaveVlaggenEnMastenRegelsDTO line
        );
        Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetOffersByKlantId(int klantId);
        Task<int> GetMaxOfferIdAsync();
    }
}
