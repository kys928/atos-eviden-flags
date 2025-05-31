using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces
{
	public interface IPrijsopgaveBedrukteVlaggenRepo
	{
		Task<PrijsopgaveBedrukteVlaggenModel> CreateNewOffer(PrijsopgaveBedrukteVlaggenModel offerModel);
		Task<List<PrijsopgaveBedrukteVlaggenModel>> GetAllOffers();
		Task<PrijsopgaveBedrukteVlaggenModel> GetOfferById(int offerId);
		Task<int> GetMaxPrijsopgaveId();
		Task UpdateOffer(PrijsopgaveBedrukteVlaggenModel offerModel);
		Task<List<PrijsopgaveBedrukteVlaggenRegelsModel>> GetRegelsByPrijsopgaveId(int prijsopgaveId);
		Task AddRegelAsync(PrijsopgaveBedrukteVlaggenRegelsModel regel);
		Task UpdateRegels(PrijsopgaveBedrukteVlaggenRegelsModel regelModel);

	}
}