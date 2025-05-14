namespace AtosEvidenFlags.BLL.Interfaces
{
   using AtosEvidenFlags.BLL.DTO;
   using AtosEvidenFlags.DAL.Models;

   public interface IOfferteVlagMastService
   {
      Task<PrijsopgaveVlaggenEnMastenDTO> CreateNewOffer(PrijsopgaveVlaggenEnMastenDTO offerModel);
      Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetAllOffers();
      // Task<PrijsopgaveVlaggenEnMastenDTO> GetOfferById(int offerId);
   }
}