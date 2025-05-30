namespace AtosEvidenFlags.BLL.Interfaces
{
	using AtosEvidenFlags.BLL.DTO;
	using System.Threading.Tasks;

	public interface IPrijsopgaveBedrukteVlaggenService
	{
		Task<PrijsopgaveBedrukteVlaggenDTO> CreateNewOffer(PrijsopgaveBedrukteVlaggenDTO offerModel);
		Task<List<PrijsopgaveBedrukteVlaggenDTO>> GetAllOffers(KlantDTO klant);
		Task<PrijsopgaveBedrukteVlaggenDTO> GetOfferById(int offerId);
		Task<int> GetMaxPrijsopgaveId();
		Task UpdateOffer(PrijsopgaveBedrukteVlaggenDTO offer);
		Task<List<PrijsopgaveBedrukteVlaggenRegelsDTO>> GetRegelsByPrijsopgaveId(int prijsopgaveId);
		Task AddRegelToOffer(int offerId, PrijsopgaveBedrukteVlaggenRegelsDTO regel);
		Task UpdateRegels(PrijsopgaveBedrukteVlaggenRegelsDTO regelDto);

	}
}
