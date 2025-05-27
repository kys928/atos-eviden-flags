using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Repositories;


namespace AtosEvidenFlags.BLL.Services
{
   public class OfferteVlagMastService: IOfferteVlagMastService
   {
      private readonly PrijsopgaveVlaggenEnMastenRepo _prijsopgaveVlaggenEnMastenRepo;
      private readonly IPrijsopgaveVlaggenEnMastenRegelsRepo _prijsopgaveVlaggenEnMastenRegelsRepo;
        private readonly IPrijsopgaveBedrukteVlaggenRepo _prijsopgaveBedrukteVlaggenRepo;
        private readonly IPrijsopgaveBedrukteVlaggenEnMastenRegelsRepo _prijsopgaveBedrukteVlaggenEnMastenRegelsRepo;


      public OfferteVlagMastService(PrijsopgaveVlaggenEnMastenRepo prijsopgaveVlaggenEnMastenRepo, IPrijsopgaveVlaggenEnMastenRegelsRepo prijsopgaveVlaggenEnMastenRegelsRepo, IPrijsopgaveBedrukteVlaggenRepo prijsopgaveBedrukteVlaggenRepo, IPrijsopgaveBedrukteVlaggenEnMastenRegelsRepo prijsopgaveBedrukteVlaggenEnMastenRegelsRepo)
      {
         _prijsopgaveVlaggenEnMastenRepo = prijsopgaveVlaggenEnMastenRepo;
         _prijsopgaveVlaggenEnMastenRegelsRepo = prijsopgaveVlaggenEnMastenRegelsRepo;
            _prijsopgaveBedrukteVlaggenRepo = prijsopgaveBedrukteVlaggenRepo;
            _prijsopgaveBedrukteVlaggenEnMastenRegelsRepo = prijsopgaveBedrukteVlaggenEnMastenRegelsRepo;
      }

      public async Task<PrijsopgaveVlaggenEnMastenDTO> CreateNewOffer(PrijsopgaveVlaggenEnMastenDTO offerModel)
      {
         var newOffer = new PrijsopgaveVlaggenEnMastenModel
         {
         PrijsopgaveId = offerModel.PrijsopgaveId,
         Bijzonderheden = offerModel.Bijzonderheden,
         DatumPrijsopgave = offerModel.DatumPrijsopgave,
         KlantId = offerModel.KlantId,
         Levertijd = offerModel.Levertijd,
         BTW = offerModel.BTW,
         WerknemerId = offerModel.WerknemerId,
         Notities = offerModel.Notities,
         Geprint = offerModel.Geprint,
         OfferteInfo = offerModel.OfferteInfo,
         EmailAdres = offerModel.EmailAdres,
         Contactpersoon = offerModel.Contactpersoon,
         Template = offerModel.Template,
         Referentie = offerModel.Referentie
         };

         var createdOffer = await _prijsopgaveVlaggenEnMastenRepo.CreateNewOffer(newOffer);
         return new PrijsopgaveVlaggenEnMastenDTO(createdOffer);
      }
      public async Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetAllOffers()
      {
         List<PrijsopgaveVlaggenEnMastenModel> offers = await _prijsopgaveVlaggenEnMastenRepo.GetAllOffers();
         return offers.Select(x => new PrijsopgaveVlaggenEnMastenDTO(x)).ToList();

      }
      public async Task<PrijsopgaveVlaggenEnMastenDTO> GetOfferById(int offerId)
      {
         var offerModel = await _prijsopgaveVlaggenEnMastenRepo.GetOfferById(offerId);
         return new PrijsopgaveVlaggenEnMastenDTO(offerModel);
      }

        public async Task<PrijsopgaveVlaggenEnMastenModel> GetOfferById(int offerId, bool model)
        {
            var offerModel = await _prijsopgaveVlaggenEnMastenRepo.GetOfferById(offerId);
            return offerModel;
        }

        public async Task<List<PrijsopgaveVlaggenEnMastenRegelsDTO>> GetAllOfferRulesAsync(int offerId)
        {
            var models = await _prijsopgaveVlaggenEnMastenRegelsRepo.GetAllOfferRules(offerId);
            return models
                .Select(m => new PrijsopgaveVlaggenEnMastenRegelsDTO(m))
                .ToList();
        }

        public async Task<PrijsopgaveBedrukteVlaggenModel> GetPrintedFlagById(int flagId, bool yes)
        {
            var printedFlagModel = await _prijsopgaveBedrukteVlaggenRepo.GetOfferById(flagId);
            return printedFlagModel;
        }

        public async Task<PrijsopgaveBedrukteVlaggenModel> GetPrintedFlagById(int flagId)
        {
            var printedFlagModel = await _prijsopgaveBedrukteVlaggenRepo.GetOfferById(flagId);
            return printedFlagModel;
        }

        public async Task<List<PrijsopgaveBedrukteVlaggenRegelsModel>> GetPrintedFlagRows(int offerId)
        {
            var rows = await _prijsopgaveBedrukteVlaggenEnMastenRegelsRepo.GetAllOfferRows(offerId);
            return rows;
        }

    }
}