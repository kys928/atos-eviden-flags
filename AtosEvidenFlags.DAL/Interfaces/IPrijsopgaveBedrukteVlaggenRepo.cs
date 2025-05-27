using AtosEvidenFlags.DAL.Models;
namespace AtosEvidenFlags.DAL.Interfaces
{
      public interface IPrijsopgaveBedrukteVlaggenRepo
      {
         Task<PrijsopgaveBedrukteVlaggenModel> CreateNewOffer(PrijsopgaveBedrukteVlaggenModel offerModel);
         Task<IEnumerable<PrijsopgaveBedrukteVlaggenModel>> GetAllOffers();
         Task<PrijsopgaveBedrukteVlaggenModel> GetOfferById(int offerId);
        Task<List<PrijsopgaveBedrukteVlaggenRegelsModel>> GetAllOfferRows(int offerId);

    }
}