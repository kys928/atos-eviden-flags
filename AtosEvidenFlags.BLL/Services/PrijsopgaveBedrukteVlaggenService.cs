using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Services
{
    public class PrijsopgaveBedrukteVlaggenService : IPrijsopgaveBedrukteVlaggenService
    {
        private readonly IPrijsopgaveBedrukteVlaggenRepo _prijsopgaveBedrukteVlaggenRepo;

        public PrijsopgaveBedrukteVlaggenService(
            IPrijsopgaveBedrukteVlaggenRepo prijsopgaveBedrukteVlaggenRepo
        )
        {
            _prijsopgaveBedrukteVlaggenRepo = prijsopgaveBedrukteVlaggenRepo;
        }

        public Task<PrijsopgaveBedrukteVlaggenModel> CreateNewOffer(
            PrijsopgaveBedrukteVlaggenModel offerModel
        )
        {
            return _prijsopgaveBedrukteVlaggenRepo.CreateNewOffer(offerModel);
        }

        public Task<IEnumerable<PrijsopgaveBedrukteVlaggenModel>> GetAllOffers()
        {
            return _prijsopgaveBedrukteVlaggenRepo.GetAllOffers();
        }

        public Task<PrijsopgaveBedrukteVlaggenModel> GetOfferById(int offerId)
        {
            return _prijsopgaveBedrukteVlaggenRepo.GetOfferById(offerId);
        }
    }
}
