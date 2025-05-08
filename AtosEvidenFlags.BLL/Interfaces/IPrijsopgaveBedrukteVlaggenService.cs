namespace AtosEvidenFlags.BLL.Interfaces
{
   using AtosEvidenFlags.DAL.Models;

   public interface IPrijsopgaveBedrukteVlaggenService
   {
      Task<PrijsopgaveBedrukteVlaggenModel> CreateNewOffer(PrijsopgaveBedrukteVlaggenModel offerModel);
      Task<IEnumerable<PrijsopgaveBedrukteVlaggenModel>> GetAllOffers(PrijsopgaveBedrukteVlaggenModel offerModel);
      Task<PrijsopgaveBedrukteVlaggenModel> GetOfferById(int offerId);
   }
}
