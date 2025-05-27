namespace AtosEvidenFlags.DAL.Repositories
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using AtosEvidenFlags.DAL.Interfaces;
    using AtosEvidenFlags.DAL.Models;
    using Microsoft.EntityFrameworkCore;

    public class PrijsopgaveVlaggenEnMastenRepo: IPrijsopgaveVlaggenEnMastenRepo
    {
        private readonly ApplicationDbContext _context;

        public PrijsopgaveVlaggenEnMastenRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PrijsopgaveVlaggenEnMastenModel> CreateNewOffer(
            PrijsopgaveVlaggenEnMastenModel offerModel
        )
        {
            _context.PrijsopgaveVlaggenEnMastenModel.Add(offerModel);
            await _context.SaveChangesAsync();
            return offerModel;
        }

        public async Task<List<PrijsopgaveVlaggenEnMastenModel>> GetAllOffers()
        {
            return await _context.PrijsopgaveVlaggenEnMastenModel.ToListAsync();
        }

        public async Task<PrijsopgaveVlaggenEnMastenModel> GetOfferById(int offerId)
        {
            var offer = await _context.PrijsopgaveVlaggenEnMastenModel.FirstOrDefaultAsync(o =>
                o.PrijsopgaveId == offerId
            );
            if (offer == null)
            {
                return new PrijsopgaveVlaggenEnMastenModel();
            }
            return offer;
        }
    }
}

