using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Services
{
    public class OfferteVlagMastService : IOfferteVlagMastService
    {
        private readonly IPrijsopgaveVlaggenEnMastenRepo _prijsopgaveVlaggenEnMastenRepo;

        public OfferteVlagMastService(
            IPrijsopgaveVlaggenEnMastenRepo prijsopgaveVlaggenEnMastenRepo
        )
        {
            _prijsopgaveVlaggenEnMastenRepo = prijsopgaveVlaggenEnMastenRepo;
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
                Referentie = offerModel.Referentie,
            };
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

    }
}

