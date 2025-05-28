namespace AtosEvidenFlags.DAL.Repositories
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using AtosEvidenFlags.DAL.Interfaces;
    using AtosEvidenFlags.DAL.Models;
    using Microsoft.EntityFrameworkCore;

    public class PrijsopgaveBedrukteVlaggenRepo : IPrijsopgaveBedrukteVlaggenRepo
    {
        private readonly ApplicationDbContext _context;

        public PrijsopgaveBedrukteVlaggenRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PrijsopgaveBedrukteVlaggenModel> CreateNewOffer(
            PrijsopgaveBedrukteVlaggenModel offerModel
        )
        {
            _context.PrijsopgaveBedrukteVlaggen.Add(offerModel);
            await _context.SaveChangesAsync();
            return offerModel;
        }

        public async Task<IEnumerable<PrijsopgaveBedrukteVlaggenModel>> GetAllOffers()
        {
            var offers = await _context.PrijsopgaveBedrukteVlaggen.ToListAsync();
            return offers;
        }

        public async Task<PrijsopgaveBedrukteVlaggenModel> GetOfferById(int offerId)
        {
            var offer = await _context.PrijsopgaveBedrukteVlaggen.FirstOrDefaultAsync(o =>
                o.PrijsopgaveId == offerId
            );
            if (offer == null)
            {
                return new PrijsopgaveBedrukteVlaggenModel();
            }
            return offer;
        }

        public async Task<PrijsopgaveBedrukteVlaggenModel> GetOfferById(int offerId, bool yes)
        {
            var offer = await _context.PrijsopgaveBedrukteVlaggen.FirstOrDefaultAsync(o =>
                o.PrijsopgaveId == offerId
            );
            if (offer == null)
            {
                return new PrijsopgaveBedrukteVlaggenModel();
            }
            return offer;
        }

        public async Task<List<PrijsopgaveBedrukteVlaggenRegelsModel>> GetAllOfferRows(int offerId)
        {
            return await _context.PrijsopgaveBedrukteVlaggenRegels
                        .Where(r => r.PrijsopgaveId == offerId)
                        .ToListAsync();
        }
                     
    }
}
