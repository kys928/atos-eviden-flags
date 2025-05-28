using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Repositories;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Services
{
      public class PrijsopgaveBedrukteVlaggenService : IPrijsopgaveBedrukteVlaggenService
      {
         private readonly IPrijsopgaveBedrukteVlaggenRepo _prijsopgaveBedrukteVlaggenRepo;
   
         public PrijsopgaveBedrukteVlaggenService(IPrijsopgaveBedrukteVlaggenRepo prijsopgaveBedrukteVlaggenRepo)
         {
               _prijsopgaveBedrukteVlaggenRepo = prijsopgaveBedrukteVlaggenRepo;
         }
   
         public Task<PrijsopgaveBedrukteVlaggenModel> CreateNewOffer(PrijsopgaveBedrukteVlaggenModel offerModel)
         {
               return _prijsopgaveBedrukteVlaggenRepo.CreateNewOffer(offerModel);
         }
   
         public async Task<List<PrijsopgaveBedrukteVlaggenDTO>> GetAllOffers()
         {
            List<PrijsopgaveBedrukteVlaggenDTO> rs = new();
            foreach (PrijsopgaveBedrukteVlaggenModel x in await _prijsopgaveBedrukteVlaggenRepo.GetAllOffers()) {
                rs.Add(new PrijsopgaveBedrukteVlaggenDTO(x));
            }
            return rs;
         }
   
         public Task<PrijsopgaveBedrukteVlaggenModel> GetOfferById(int offerId)
         {
               return _prijsopgaveBedrukteVlaggenRepo.GetOfferById(offerId);
         }
      }
}
