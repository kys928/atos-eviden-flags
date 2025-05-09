namespace AtosEvidenFlags.DAL.Repositories
{
      using AtosEvidenFlags.DAL.Models;
      using Microsoft.EntityFrameworkCore;
      using System.Collections.Generic;
      using System.Threading.Tasks;
   
      public class PrijsopgaveVlaggenEnMastenRepo
      {
         private readonly ApplicationDbContext _context;
   
         public PrijsopgaveVlaggenEnMastenRepo(ApplicationDbContext context)
         {
               _context = context;
         }
   
         public async Task<PrijsopgaveVlaggenEnMastenModel> CreateNewOffer(PrijsopgaveVlaggenEnMastenModel offerModel)
         {
               _context.PrijsopgaveVlaggenEnMastenModel.Add(offerModel);
               await _context.SaveChangesAsync();
               return offerModel;
         }
         public async Task<IEnumerable<PrijsopgaveVlaggenEnMastenModel>> GetAllOffers(PrijsopgaveVlaggenEnMastenModel offerModel)
         {
               return await _context.PrijsopgaveVlaggenEnMastenModel
                   .Where(o => o.KlantId == offerModel.KlantId)
                   .ToListAsync();
         }

         public async Task<PrijsopgaveVlaggenEnMastenModel> GetOfferById(int offerId)
         {
              var offer = await _context.PrijsopgaveVlaggenEnMastenModel
                   .FirstOrDefaultAsync(o => o.PrijsopgaveId == offerId);
              if (offer == null)
              {
                   return null;
              }
              return offer;
         }
      }
}