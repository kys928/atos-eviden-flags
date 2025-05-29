using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface IPrijsopgaveVlaggenEnMastenRepo
    {
        Task<PrijsopgaveVlaggenEnMastenModel> CreateNewOffer(PrijsopgaveVlaggenEnMastenModel offerModel);
        Task<List<PrijsopgaveVlaggenEnMastenModel>> GetAllOffers();
        Task<PrijsopgaveVlaggenEnMastenModel> GetOfferById(int offerId);
        Task<PrijsopgaveVlaggenEnMastenModel> UpdateOffer(PrijsopgaveVlaggenEnMastenModel offerModel);
        Task<bool> DeleteOffer(int offerId);
        Task<List<PrijsopgaveVlaggenEnMastenRegelsModel>> GetOfferLines();
        Task<PrijsopgaveVlaggenEnMastenRegelsModel> AddOfferLine(PrijsopgaveVlaggenEnMastenRegelsModel line);
    }
};
