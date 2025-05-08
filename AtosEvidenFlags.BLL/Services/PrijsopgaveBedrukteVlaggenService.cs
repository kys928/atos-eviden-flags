using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Repositories;

namespace AtosEvidenFlags.BLL.Services
{
      public class PrijsopgaveBedrukteVlaggenService
      {
         private readonly PrijsopgaveBedrukteVlaggenRepo _prijsopgaveBedrukteVlaggenRepo;
   
         public PrijsopgaveBedrukteVlaggenService(PrijsopgaveBedrukteVlaggenRepo prijsopgaveBedrukteVlaggenRepo)
         {
               _prijsopgaveBedrukteVlaggenRepo = prijsopgaveBedrukteVlaggenRepo;
         }
   
         public Task<PrijsopgaveBedrukteVlaggenModel> CreateNewOffer(PrijsopgaveBedrukteVlaggenModel offerModel)
         {
               return _prijsopgaveBedrukteVlaggenRepo.CreateNewOffer(offerModel);
         }
   
         public Task<IEnumerable<PrijsopgaveBedrukteVlaggenModel>> GetAllOffers(PrijsopgaveBedrukteVlaggenModel offerModel)
         {
               return _prijsopgaveBedrukteVlaggenRepo.GetAllOffers(offerModel);
         }
   
         public Task<PrijsopgaveBedrukteVlaggenModel> GetOfferById(int offerId)
         {
               return _prijsopgaveBedrukteVlaggenRepo.GetOfferById(offerId);
         }
      }
}
