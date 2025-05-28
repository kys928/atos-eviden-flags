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
        Task<PrijsopgaveBedrukteVlaggenModel> GetPrintedFlagById(int flagId);
        Task<PrijsopgaveBedrukteVlaggenModel> GetPrintedFlagById(int flagId, bool yes);
        Task<List<PrijsopgaveBedrukteVlaggenRegelsModel>> GetPrintedFlagRows(int offerId);

        Task<PrijsopgaveVlaggenEnMastenDTO> GetOfferById(int offerId);

        Task<PrijsopgaveVlaggenEnMastenDTO> UpdateOffer(
           PrijsopgaveVlaggenEnMastenDTO offerModel);
        Task<bool> DeleteOffer(int offerId);
    }
}