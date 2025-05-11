using AtosEvidenFlags.DAL.Models;
namespace AtosEvidenFlags.DAL.Interfaces
{
   public interface IPrijsopgaveVlaggenEnMastenRepo<T>
   {  
      Task<T> CreateNewOffer(T offerModel);
      Task<IEnumerable<T>> GetAllOffers();
      Task<T> GetOfferById(int offerId);
   }
};
