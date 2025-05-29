namespace AtosEvidenFlags.BLL.Interfaces
{
    using AtosEvidenFlags.BLL.DTO;

    public interface IOfferteVlagMastService
    {
        Task<PrijsopgaveVlaggenEnMastenDTO> CreateNewOffer(
            PrijsopgaveVlaggenEnMastenDTO offerModel
        );
        Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetAllOffers();
        Task<PrijsopgaveVlaggenEnMastenDTO> GetOfferById(int offerId);

        Task<PrijsopgaveVlaggenEnMastenDTO> UpdateOffer(
           PrijsopgaveVlaggenEnMastenDTO offerModel);
        Task<bool> DeleteOffer(int offerId);
        Task<List<PrijsopgaveVlaggenEnMastenRegelsDTO>> GetOfferLines();
        Task<PrijsopgaveVlaggenEnMastenRegelsDTO> AddOfferLine(PrijsopgaveVlaggenEnMastenRegelsDTO line);

    }
}