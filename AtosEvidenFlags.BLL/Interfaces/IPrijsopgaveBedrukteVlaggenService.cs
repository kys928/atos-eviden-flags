namespace AtosEvidenFlags.BLL.Interfaces
{
    using AtosEvidenFlags.BLL.DTO;
    using AtosEvidenFlags.DAL.Models;

    public interface IPrijsopgaveBedrukteVlaggenService
    {
        Task<PrijsopgaveBedrukteVlaggenDTO> CreateNewOffer(
            PrijsopgaveBedrukteVlaggenDTO offerModel
        );
        Task<List<PrijsopgaveBedrukteVlaggenDTO>> GetAllOffers(KlantDTO klant);
        Task<PrijsopgaveBedrukteVlaggenModel> GetOfferById(int offerId);
        Task<int> GetMaxPrijsopgaveId();
        /* Task UpdateOffer(PrijsopgaveBedrukteVlaggenDTO offer); */
        Task<List<PrijsopgaveBedrukteVlaggenRegelsDTO>> GetPrintedOfferRules(int offerId);
    }
}
