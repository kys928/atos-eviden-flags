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
        Task<List<PrijsopgaveVlaggenEnMastenRegelsModel>> GetAllOfferRows(int offerId);
        Task<PrijsopgaveBedrukteVlaggenModel> GetPrintedFlagById(int flagId);
        Task<PrijsopgaveBedrukteVlaggenModel> GetPrintedFlagById(int flagId, bool yes);
        Task<List<PrijsopgaveBedrukteVlaggenRegelsModel>> GetPrintedFlagRows(int offerId);

    }
}

