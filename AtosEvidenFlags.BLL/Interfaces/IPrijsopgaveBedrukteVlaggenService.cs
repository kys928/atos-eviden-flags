namespace AtosEvidenFlags.BLL.Interfaces
{
   using AtosEvidenFlags.DAL.Models;
    using AtosEvidenFlags.BLL.DTO;

   public interface IPrijsopgaveBedrukteVlaggenService
   {
      Task<PrijsopgaveBedrukteVlaggenModel> CreateNewOffer(PrijsopgaveBedrukteVlaggenModel offerModel);
      Task<List<PrijsopgaveBedrukteVlaggenDTO>> GetAllOffers();
      Task<PrijsopgaveBedrukteVlaggenModel> GetOfferById(int offerId);
   }
}
