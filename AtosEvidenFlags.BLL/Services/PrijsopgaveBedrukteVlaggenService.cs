using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Repositories;

public class PrijsopgaveBedrukteVlaggenService : IPrijsopgaveBedrukteVlaggenService
{
    private readonly IPrijsopgaveBedrukteVlaggenRepo _prijsopgaveBedrukteVlaggenRepo;

    private readonly IPrijsopgaveBedrukteVlaggenRepo _regelsRepo;

    public PrijsopgaveBedrukteVlaggenService(IPrijsopgaveBedrukteVlaggenRepo prijsopgaveBedrukteVlaggenRepo, IPrijsopgaveBedrukteVlaggenRepo regelsRepo)
    {
        _prijsopgaveBedrukteVlaggenRepo = prijsopgaveBedrukteVlaggenRepo;
        _regelsRepo = regelsRepo;
    }

    public Task<PrijsopgaveBedrukteVlaggenModel> CreateNewOffer(PrijsopgaveBedrukteVlaggenModel offerModel)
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

    public async Task<List<PrijsopgaveBedrukteVlaggenRegelsDTO>> GetPrintedOfferRules(int offerId)
    {
        var models = await _regelsRepo.GetAllOfferRows(offerId);

        return models
            .Select(x => new PrijsopgaveBedrukteVlaggenRegelsDTO(x))
            .ToList();
    }
public async Task<List<PrijsopgaveBedrukteVlaggenDTO>> GetAllOffers(KlantDTO client)
        {
            var offers = await _prijsopgaveBedrukteVlaggenRepo.GetAllOffers();
            var clientOffers = offers.Where(r => r.KlantId == client.KlantId).ToList();
            return clientOffers.Select(r => new PrijsopgaveBedrukteVlaggenDTO(r)).ToList();
        }
    }
}
