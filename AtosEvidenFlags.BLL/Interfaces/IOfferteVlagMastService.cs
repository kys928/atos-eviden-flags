namespace AtosEvidenFlags.BLL.Interfaces
{
   using AtosEvidenFlags.DAL.Models;

   public interface IOfferteVlagMastService
   {
      Task<PrijsopgaveVlaggenEnMastenModel> CreateNewOffer(PrijsopgaveVlaggenEnMastenModel offerModel);
      Task<IEnumerable<PrijsopgaveVlaggenEnMastenModel>> GetAllOffers(PrijsopgaveVlaggenEnMastenModel offerModel);
      Task<PrijsopgaveVlaggenEnMastenModel> GetOfferById(int offerId);
   }
}