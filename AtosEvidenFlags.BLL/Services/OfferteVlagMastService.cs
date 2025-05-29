using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Repositories;


namespace AtosEvidenFlags.BLL.Services
{
   public class OfferteVlagMastService : IOfferteVlagMastService
   {
      private readonly IPrijsopgaveVlaggenEnMastenRepo _prijsopgaveVlaggenEnMastenRepo;

      public OfferteVlagMastService(IPrijsopgaveVlaggenEnMastenRepo prijsopgaveVlaggenEnMastenRepo)
      {
         _prijsopgaveVlaggenEnMastenRepo = prijsopgaveVlaggenEnMastenRepo;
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

         return new PrijsopgaveVlaggenEnMastenDTO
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
      }
      public async Task<PrijsopgaveVlaggenEnMastenDTO> UpdateOffer(PrijsopgaveVlaggenEnMastenDTO offer)
      {
         var existingOffer = await _prijsopgaveVlaggenEnMastenRepo.GetOfferById(offer.PrijsopgaveId);
         if (existingOffer == null)
         {
            throw new Exception("Offer not found.");
         }

         existingOffer.EmailAdres = offer.EmailAdres;
         existingOffer.Contactpersoon = offer.Contactpersoon;
         existingOffer.Bijzonderheden = offer.Bijzonderheden;
         existingOffer.Levertijd = offer.Levertijd;
         existingOffer.Referentie = offer.Referentie;
         existingOffer.WerknemerId = offer.WerknemerId;
         existingOffer.Geprint = offer.Geprint;
         existingOffer.OfferteInfo = offer.OfferteInfo;
         existingOffer.KlantId = offer.KlantId;
         existingOffer.DatumPrijsopgave = offer.DatumPrijsopgave;
         existingOffer.BTW = offer.BTW;
         existingOffer.Notities = offer.Notities;


         await _prijsopgaveVlaggenEnMastenRepo.UpdateOffer(existingOffer);

         return new PrijsopgaveVlaggenEnMastenDTO(existingOffer);
      }
      public async Task<bool> DeleteOffer(int offerId)
      {
         return await _prijsopgaveVlaggenEnMastenRepo.DeleteOffer(offerId);
      }

      public async Task<List<PrijsopgaveVlaggenEnMastenRegelsDTO>> GetOfferLines()
      {
         var models = await _prijsopgaveVlaggenEnMastenRepo.GetOfferLines();
         return models
               .Select(m => new PrijsopgaveVlaggenEnMastenRegelsDTO(m))
               .ToList();
      }
      
      public async Task<PrijsopgaveVlaggenEnMastenRegelsDTO> AddOfferLine(PrijsopgaveVlaggenEnMastenRegelsDTO dto)
      {
         var model = new PrijsopgaveVlaggenEnMastenRegelsModel {
            PrijsopgaveId = dto.PrijsopgaveId,
            Artikelnummer = dto.Artikelnummer,
            Omschrijving  = dto.Omschrijving,
            Hoeveelheid   = dto.Hoeveelheid,
            Prijs         = dto.Prijs,
            Sorteervolgorde = dto.Sorteervolgorde
         };
         var saved = await _prijsopgaveVlaggenEnMastenRepo.AddOfferLine(model);
         return saved == null ? null : new PrijsopgaveVlaggenEnMastenRegelsDTO(saved);
      }
    }
}