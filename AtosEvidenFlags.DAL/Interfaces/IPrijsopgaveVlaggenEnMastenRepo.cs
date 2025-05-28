using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface IPrijsopgaveVlaggenEnMastenRepo
    {
        Task<PrijsopgaveVlaggenEnMastenModel> CreateNewOffer(
            PrijsopgaveVlaggenEnMastenModel offerModel
        );
        Task<List<PrijsopgaveVlaggenEnMastenModel>> GetAllOffers();
        Task<PrijsopgaveVlaggenEnMastenModel> GetOfferById(int offerId);

        Task<IEnumerable<PrijsopgaveVlaggenEnMastenRegelsModel>> GetAllOfferRules(int offerId);
        Task<PrijsopgaveVlaggenEnMastenModel> UpdateOffer(
            PrijsopgaveVlaggenEnMastenModel offerModel
        );
        Task<bool> DeleteOffer(int offerId);
    }
};
