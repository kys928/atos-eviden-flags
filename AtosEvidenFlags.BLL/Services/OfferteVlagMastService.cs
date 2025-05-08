using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Repositories;

namespace AtosEvidenFlags.BLL.Services
{
   public class OfferteVlagMastService
   {
      private readonly PrijsopgaveVlaggenEnMastenRepo _prijsopgaveVlaggenEnMastenRepo;

      public OfferteVlagMastService(PrijsopgaveVlaggenEnMastenRepo prijsopgaveVlaggenEnMastenRepo)
      {
         _prijsopgaveVlaggenEnMastenRepo = prijsopgaveVlaggenEnMastenRepo;
      }

      public Task<PrijsopgaveVlaggenEnMastenModel> CreateNewOffer(PrijsopgaveVlaggenEnMastenModel offerModel)
      {
         return _prijsopgaveVlaggenEnMastenRepo.CreateNewOffer(offerModel);
      }
      public Task<IEnumerable<PrijsopgaveVlaggenEnMastenModel>> GetAllOffers(PrijsopgaveVlaggenEnMastenModel offerModel)
      {
         return _prijsopgaveVlaggenEnMastenRepo.GetAllOffers(offerModel);
      }
      public Task<PrijsopgaveVlaggenEnMastenModel> GetOfferById(int offerId)
      {
         return _prijsopgaveVlaggenEnMastenRepo.GetOfferById(offerId);
      }
   }
}