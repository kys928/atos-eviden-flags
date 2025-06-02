using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Services
{
    public class OfferteVlagMastService : IOfferteVlagMastService
    {
        private readonly IPrijsopgaveVlaggenEnMastenRepo _prijsopgaveVlaggenEnMastenRepo;
        private readonly IPrijsopgaveBedrukteVlaggenRepo _bedrukteVlaggenRepo;

        public OfferteVlagMastService(
            IPrijsopgaveVlaggenEnMastenRepo vlagenEnMasten,
            IPrijsopgaveBedrukteVlaggenRepo bedrukteVlaggenRepo
        )
        {
            _prijsopgaveVlaggenEnMastenRepo = vlagenEnMasten;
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

            var createdOffer = await _prijsopgaveVlaggenEnMastenRepo.CreateNewOffer(newOffer);
            return new PrijsopgaveVlaggenEnMastenDTO(createdOffer);
        }

        public async Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetAllOffers()
        {
            List<PrijsopgaveVlaggenEnMastenModel> offers =
                await _prijsopgaveVlaggenEnMastenRepo.GetAllOffers();
            return offers.Select(x => new PrijsopgaveVlaggenEnMastenDTO(x)).ToList();
        }

        public async Task<PrijsopgaveVlaggenEnMastenDTO> GetOfferById(int offerId)
        {
            var offerModel = await _prijsopgaveVlaggenEnMastenRepo.GetOfferById(offerId);
            return new PrijsopgaveVlaggenEnMastenDTO(offerModel);
        }

        public async Task<PrijsopgaveVlaggenEnMastenModel> GetOfferById(int offerId, bool model)
        {
            return await _prijsopgaveVlaggenEnMastenRepo.GetOfferById(offerId);
        }

        public async Task UpdateOffer(PrijsopgaveVlaggenEnMastenDTO offer)
        {
            var existingOffer = new PrijsopgaveVlaggenEnMastenModel
            {
                PrijsopgaveId = offer.PrijsopgaveId,
                EmailAdres = offer.EmailAdres,
                Contactpersoon = offer.Contactpersoon,
                Bijzonderheden = offer.Bijzonderheden,
                Levertijd = offer.Levertijd,
                Referentie = offer.Referentie,
                WerknemerId = offer.WerknemerId,
                Geprint = offer.Geprint,
                OfferteInfo = offer.OfferteInfo,
                KlantId = offer.KlantId,
                DatumPrijsopgave = offer.DatumPrijsopgave,
                BTW = offer.BTW,
                Notities = offer.Notities,
                Template = offer.Template,
            };

            await _prijsopgaveVlaggenEnMastenRepo.UpdateOffer(existingOffer);
        }

        public async Task<bool> DeleteOffer(int offerId)
        {
            return await _prijsopgaveVlaggenEnMastenRepo.DeleteOffer(offerId);
        }

        public async Task<List<PrijsopgaveVlaggenEnMastenRegelsDTO>> GetOfferLines()
        {
            var models = await _prijsopgaveVlaggenEnMastenRepo.GetOfferLines();
            return models.Select(m => new PrijsopgaveVlaggenEnMastenRegelsDTO(m)).ToList();
        }

        public async Task<PrijsopgaveVlaggenEnMastenRegelsDTO> AddOfferLine(
            PrijsopgaveVlaggenEnMastenRegelsDTO dto
        )
        {
            var model = new PrijsopgaveVlaggenEnMastenRegelsModel
            {
                PrijsopgaveId = dto.PrijsopgaveId,
                Artikelnummer = dto.Artikelnummer,
                Omschrijving = dto.Omschrijving,
                Hoeveelheid = dto.Hoeveelheid,
                Prijs = dto.Prijs,
                Sorteervolgorde = dto.Sorteervolgorde,
            };
            var saved = await _prijsopgaveVlaggenEnMastenRepo.AddOfferLine(model);
            return saved == null ? null : new PrijsopgaveVlaggenEnMastenRegelsDTO(saved);
        }

        public async Task<List<PrijsopgaveVlaggenEnMastenRegelsDTO>> GetAllOfferRulesAsync(
            int offerId
        )
        {
            var regels = await _prijsopgaveVlaggenEnMastenRepo.GetAllOfferRules(offerId);
            return regels.Select(r => new PrijsopgaveVlaggenEnMastenRegelsDTO(r)).ToList();
        }

        public async Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetOffersByKlantId(int klantId)
        {
            var offers = await _prijsopgaveVlaggenEnMastenRepo.GetOffersByKlantId(klantId);
            return offers.Select(x => new PrijsopgaveVlaggenEnMastenDTO(x)).ToList();
        }

        public async Task<int> GetMaxOfferIdAsync()
        {
            return await _prijsopgaveVlaggenEnMastenRepo.GetMaxOfferIdAsync();
        }
    }
}
