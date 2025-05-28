using AtosEvidenFlags.BLL.DTO;
namespace AtosEvidenFlags.BLL.Interfaces
{
   using AtosEvidenFlags.DAL.Models;

   public interface IPrijsopgaveBedrukteVlaggenService
   {
      Task<PrijsopgaveBedrukteVlaggenModel> CreateNewOffer(PrijsopgaveBedrukteVlaggenModel offerModel);
      Task<IEnumerable<PrijsopgaveBedrukteVlaggenModel>> GetAllOffers();
      Task<PrijsopgaveBedrukteVlaggenModel> GetOfferById(int offerId);
      Task<List<PrijsopgaveBedrukteVlaggenRegelsDTO>> GetPrintedOfferRules(int offerId);
   }
}
