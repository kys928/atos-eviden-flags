using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Services
{
   public class OfferteVlagMastService: IOfferteVlagMastService
   {
      private readonly IPrijsopgaveVlaggenEnMastenRepo _vlagenEnMasten;
      private readonly IPrijsopgaveBedrukteVlaggenRepo _bedrukteVlaggenRepo;


      public OfferteVlagMastService(IPrijsopgaveVlaggenEnMastenRepo vlagenEnMasten, IPrijsopgaveBedrukteVlaggenRepo bedrukteVlaggenRepo)
      {
            _vlagenEnMasten = vlagenEnMasten;
            _bedrukteVlaggenRepo = bedrukteVlaggenRepo;
            
      }

        public async Task<PrijsopgaveVlaggenEnMastenDTO> CreateNewOffer(
            PrijsopgaveVlaggenEnMastenDTO offerModel
        )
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
                Referentie = offerModel.Referentie,
            };

         var createdOffer = await _vlagenEnMasten.CreateNewOffer(newOffer);
         return new PrijsopgaveVlaggenEnMastenDTO(createdOffer);
      }
      public async Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetAllOffers()
      {
         List<PrijsopgaveVlaggenEnMastenModel> offers = await _vlagenEnMasten.GetAllOffers();
         return offers.Select(x => new PrijsopgaveVlaggenEnMastenDTO(x)).ToList();

      }
      public async Task<PrijsopgaveVlaggenEnMastenDTO> GetOfferById(int offerId)
      {
         var offerModel = await _vlagenEnMasten.GetOfferById(offerId);
         return new PrijsopgaveVlaggenEnMastenDTO(offerModel);
      }

        public async Task<PrijsopgaveVlaggenEnMastenModel> GetOfferById(int offerId, bool model)
        {
            var offerModel = await _vlagenEnMasten.GetOfferById(offerId);
            return offerModel;
        }

        public async Task<List<PrijsopgaveVlaggenEnMastenRegelsDTO>> GetAllOfferRulesAsync(int offerId)
        {
            var models = await _vlagenEnMasten.GetAllOfferRules(offerId);
            return models
                .Select(m => new PrijsopgaveVlaggenEnMastenRegelsDTO(m))
                .ToList();
        }

        public async Task<bool> DeleteOffer(int offerId)
        {
            return await _prijsopgaveVlaggenEnMastenRepo.DeleteOffer(offerId);
        }

        public async Task<PrijsopgaveVlaggenEnMastenDTO> UpdateOffer(PrijsopgaveVlaggenEnMastenDTO offerDto)
        {
            var updatedOffer = new PrijsopgaveVlaggenEnMastenModel
            {
                PrijsopgaveId = offerDto.PrijsopgaveId,
                Bijzonderheden = offerDto.Bijzonderheden,
                DatumPrijsopgave = offerDto.DatumPrijsopgave,
                KlantId = offerDto.KlantId,
                Levertijd = offerDto.Levertijd,
                BTW = offerDto.BTW,
                WerknemerId = offerDto.WerknemerId,
                Notities = offerDto.Notities,
                Geprint = offerDto.Geprint,
                OfferteInfo = offerDto.OfferteInfo,
                EmailAdres = offerDto.EmailAdres,
                Contactpersoon = offerDto.Contactpersoon,
                Template = offerDto.Template,
                Referentie = offerDto.Referentie
            };

            var result = await _prijsopgaveVlaggenEnMastenRepo.UpdateOffer(updatedOffer);

            return new PrijsopgaveVlaggenEnMastenDTO(result);
        }

        public async Task<bool> DeleteOffer(int offerId)
        {
            throw new NotImplementedException();
        }

        public async Task<PrijsopgaveVlaggenEnMastenDTO> UpdateOffer(
            PrijsopgaveVlaggenEnMastenDTO offerModel
        )
        {
            throw new NotImplementedException();
        }
    }
}
