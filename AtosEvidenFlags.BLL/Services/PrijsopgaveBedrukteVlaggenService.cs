using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Repositories;


namespace AtosEvidenFlags.BLL.Services
{
      public class PrijsopgaveBedrukteVlaggenService : IPrijsopgaveBedrukteVlaggenService
      {
         private readonly IPrijsopgaveBedrukteVlaggenRepo _prijsopgaveBedrukteVlaggenRepo;

        public PrijsopgaveBedrukteVlaggenService(IPrijsopgaveBedrukteVlaggenRepo prijsopgaveBedrukteVlaggenRepo)
        {
            _prijsopgaveBedrukteVlaggenRepo = prijsopgaveBedrukteVlaggenRepo;
        }



        public async Task<PrijsopgaveBedrukteVlaggenDTO> CreateNewOffer(PrijsopgaveBedrukteVlaggenDTO offerDto)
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
                Contactpersoon = offerDto.Contactpersoon
            };

            var createdOffer = await _prijsopgaveBedrukteVlaggenRepo.CreateNewOffer(newOffer);
            return new PrijsopgaveBedrukteVlaggenDTO(createdOffer);
        }


        public async Task<List<PrijsopgaveBedrukteVlaggenDTO>> GetAllOffers(KlantDTO client)
        {
            var offers = await _prijsopgaveBedrukteVlaggenRepo.GetAllOffers();
            var clientOffers = offers.Where(r => r.KlantId == client.KlantId).ToList();
            return clientOffers.Select(r => new PrijsopgaveBedrukteVlaggenDTO(r)).ToList();
        }

            return models
                .Select(x => new PrijsopgaveBedrukteVlaggenRegelsDTO(x))
                .ToList();
        }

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
                Contactpersoon = offerDto.Contactpersoon
            };

            await _prijsopgaveBedrukteVlaggenRepo.UpdateOffer(updatedOffer);
        }

    }
}
