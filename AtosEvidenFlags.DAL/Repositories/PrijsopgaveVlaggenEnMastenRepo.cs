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
            _context.PrijsopgaveVlaggenEnMasten.Add(offerModel);
            await _context.SaveChangesAsync();
            return offerModel;
        }

        public async Task<List<PrijsopgaveVlaggenEnMastenModel>> GetAllOffers()
        {
            return await _context.PrijsopgaveVlaggenEnMasten.ToListAsync();
        }

        public async Task<PrijsopgaveVlaggenEnMastenModel> GetOfferById(int offerId)
        {
            var offer = await _context.PrijsopgaveVlaggenEnMasten.FirstOrDefaultAsync(o =>
                o.PrijsopgaveId == offerId
            );
            if (offer == null)
            {
                return new PrijsopgaveVlaggenEnMastenModel();
            }
            return offer;
        }

        public async Task<IEnumerable<PrijsopgaveVlaggenEnMastenRegelsModel>> GetAllOfferRules(int offerId)
        {
            return await _context.PrijsopgaveVlaggenEnMastenRegels
                                 .Where(r => r.PrijsopgaveId == offerId)
                                 .ToListAsync();
        }
    }
}
