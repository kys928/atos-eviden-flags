using AtosEvidenFlags.BLL.DTO;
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

        public async Task<PrijsopgaveBedrukteVlaggenDTO> CreateNewOffer(
            PrijsopgaveBedrukteVlaggenDTO offerDto
        )
        {
            var newOffer = new PrijsopgaveBedrukteVlaggenModel
            {
                Afwerking = offerDto.Afwerking,
                Bijzonderheden = offerDto.Bijzonderheden,
                DatumPrijsopgave = offerDto.DatumPrijsopgave,
                KlantId = offerDto.KlantId,
                Levertijd = offerDto.Levertijd,
                Materiaal = offerDto.Materiaal,
                Verpakking = offerDto.Verpakking,
                WerknemerId = offerDto.WerknemerId,
                BTW = offerDto.BTW,
                Notities = offerDto.Notities,
                Geprint = offerDto.Geprint,
                OfferteInfo = offerDto.OfferteInfo,
                EmailAdres = offerDto.EmailAdres,
                Contactpersoon = offerDto.Contactpersoon,
            };

            var createdOffer = await _prijsopgaveBedrukteVlaggenRepo.CreateNewOffer(newOffer);
            return new PrijsopgaveBedrukteVlaggenDTO(createdOffer);
        }

        public async Task<List<PrijsopgaveBedrukteVlaggenDTO>> GetAllOffers(int? clientId)
        {
            var offers = await _prijsopgaveBedrukteVlaggenRepo.GetAllOffers();
            var clientOffers = offers.Where(r => r.KlantId == clientId).ToList();
            return clientOffers.Select(r => new PrijsopgaveBedrukteVlaggenDTO(r)).ToList();
        }


        public async Task<PrijsopgaveBedrukteVlaggenDTO> GetOfferById(int offerId)
        {
            var offer = await _prijsopgaveBedrukteVlaggenRepo.GetOfferById(offerId);

            if (offer == null)
            {
                return new PrijsopgaveBedrukteVlaggenDTO();
            }
            var offerDto = new PrijsopgaveBedrukteVlaggenDTO
            {
                PrijsopgaveId = offer.PrijsopgaveId,
                KlantId = offer.KlantId,
                WerknemerId = offer.WerknemerId,
                DatumPrijsopgave = offer.DatumPrijsopgave,
                Afwerking = offer.Afwerking,
                Bijzonderheden = offer.Bijzonderheden,
                Levertijd = offer.Levertijd,
                Materiaal = offer.Materiaal,
                Verpakking = offer.Verpakking,
                BTW = offer.BTW,
                Notities = offer.Notities,
                Geprint = offer.Geprint,
                OfferteInfo = offer.OfferteInfo,
                EmailAdres = offer.EmailAdres,
                Contactpersoon = offer.Contactpersoon,
            };

            return offerDto;
        }
        

    //public async Task<List<PrijsopgaveBedrukteVlaggenRegelsDTO>> GetPrintedOfferRules(int offerId)
    //{
    //    var models = await _prijsopgaveBedrukteVlaggenRepo.GetAllOfferRules(offerId);
    //    return models.Select(x => new PrijsopgaveBedrukteVlaggenRegelsDTO(x)).ToList();
    //}


        public async Task<int> GetMaxPrijsopgaveId()
        {
            return await _prijsopgaveBedrukteVlaggenRepo.GetMaxPrijsopgaveId();
        }

        public async Task UpdateOffer(PrijsopgaveBedrukteVlaggenDTO offerDto)
        {
            var updatedOffer = new PrijsopgaveBedrukteVlaggenModel
            {
                PrijsopgaveId = offerDto.PrijsopgaveId,
                Afwerking = offerDto.Afwerking,
                Bijzonderheden = offerDto.Bijzonderheden,
                DatumPrijsopgave = offerDto.DatumPrijsopgave,
                KlantId = offerDto.KlantId,
                Levertijd = offerDto.Levertijd,
                Materiaal = offerDto.Materiaal,
                Verpakking = offerDto.Verpakking,
                WerknemerId = offerDto.WerknemerId,
                BTW = offerDto.BTW,
                Notities = offerDto.Notities,
                Geprint = offerDto.Geprint,
                OfferteInfo = offerDto.OfferteInfo,
                EmailAdres = offerDto.EmailAdres,
                Contactpersoon = offerDto.Contactpersoon,
            };

            await _prijsopgaveBedrukteVlaggenRepo.UpdateOffer(updatedOffer);
        }

        public async Task<List<PrijsopgaveBedrukteVlaggenRegelsDTO>> GetRegelsByPrijsopgaveId(
            int prijsopgaveId
        )
        {
            var regelsModels = await _prijsopgaveBedrukteVlaggenRepo.GetRegelsByPrijsopgaveId(
                prijsopgaveId
            );
            Console.WriteLine(
                $"Fetched {regelsModels.Count} regelsModels for PrijsopgaveId: {prijsopgaveId}"
            );
            var regelsDtos = regelsModels
                .Select(r => new PrijsopgaveBedrukteVlaggenRegelsDTO(r))
                .ToList();
            Console.WriteLine($"Mapped to {regelsDtos.Count} regelsDtos");
            return regelsDtos;
        }

        public async Task AddRegelToOffer(int offerId, PrijsopgaveBedrukteVlaggenRegelsDTO regel)
        {
            var entity = new PrijsopgaveBedrukteVlaggenRegelsModel
            {
                PrijsopgaveId = offerId,
                Type = regel.Type,
                Formaat = regel.Formaat,
                Hoeveelheid = regel.Hoeveelheid,
                Prijs = regel.Prijs,
            };

            await _prijsopgaveBedrukteVlaggenRepo.AddRegelAsync(entity);
        }

        public async Task UpdateRegels(PrijsopgaveBedrukteVlaggenRegelsDTO regelDto)
        {
            var updatedRegel = new PrijsopgaveBedrukteVlaggenRegelsModel
            {
                PrijsopgaveRegelId = regelDto.PrijsopgaveRegelId,
                PrijsopgaveId = regelDto.PrijsopgaveId,
                Type = regelDto.Type,
                Formaat = regelDto.Formaat,
                Kleuren = regelDto.Kleuren,
                Hoeveelheid = regelDto.Hoeveelheid,
                Prijs = regelDto.Prijs,
                Inkoopprijs = regelDto.Inkoopprijs,
            };

            await _prijsopgaveBedrukteVlaggenRepo.UpdateRegels(updatedRegel);
        }

        public async Task<List<PrijsopgaveBedrukteVlaggenRegelsDTO>> GetPrintedOfferRules(int offerId)
        {
            var regelsModels = await _prijsopgaveBedrukteVlaggenRepo.GetRegelsByPrijsopgaveId(offerId);

            var regelsDtos = regelsModels
                .Select(r => new PrijsopgaveBedrukteVlaggenRegelsDTO(r))
                .ToList();

            return regelsDtos;
        }

    }
}
