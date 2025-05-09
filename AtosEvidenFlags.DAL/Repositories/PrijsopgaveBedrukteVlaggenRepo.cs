namespace AtosEvidenFlags.DAL.Repositories
{
   using AtosEvidenFlags.DAL.Models;
   using Microsoft.EntityFrameworkCore;
   using System.Collections.Generic;
   using System.Threading.Tasks;
   using AtosEvidenFlags.DAL.Interfaces;

   public class PrijsopgaveBedrukteVlaggenRepo : IPrijsopgaveVlaggenEnMastenRepo<PrijsopgaveBedrukteVlaggenModel>
   {
      private readonly ApplicationDbContext _context;

      public PrijsopgaveBedrukteVlaggenRepo(ApplicationDbContext context)
      {
         _context = context;
      }

      public async Task<PrijsopgaveBedrukteVlaggenModel> CreateNewOffer(PrijsopgaveBedrukteVlaggenModel offerModel)
      {
         _context.PrijsopgaveBedrukteVlaggenModel.Add(offerModel);
         await _context.SaveChangesAsync();
         return offerModel;
      }

      public async Task<IEnumerable<PrijsopgaveBedrukteVlaggenModel>> GetAllOffers(PrijsopgaveBedrukteVlaggenModel offerModel)
      {
         return await _context.PrijsopgaveBedrukteVlaggenModel
         .Where(o => o.KlantId == offerModel.KlantId)
         .ToListAsync();
      }

      public async Task<PrijsopgaveBedrukteVlaggenModel> GetOfferById(int offerId)
      {
         var offer = await _context.PrijsopgaveBedrukteVlaggenModel
         .FirstOrDefaultAsync(o => o.PrijsopgaveId == offerId);
         if (offer == null)
         {
            return null;
         }
         return offer;
      }
   }
}