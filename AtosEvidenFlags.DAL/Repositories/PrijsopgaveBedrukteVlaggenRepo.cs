namespace AtosEvidenFlags.DAL.Repositories
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using AtosEvidenFlags.DAL.Interfaces;
    using AtosEvidenFlags.DAL.Models;
    using Microsoft.EntityFrameworkCore;

    public class PrijsopgaveBedrukteVlaggenRepo
        : IPrijsopgaveVlaggenEnMastenRepo<PrijsopgaveBedrukteVlaggenModel>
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
            _context.PrijsopgaveBedrukteVlaggenModel.Add(offerModel);
            await _context.SaveChangesAsync();
            return offerModel;
        }

        public async Task<IEnumerable<PrijsopgaveBedrukteVlaggenModel>> GetAllOffers()
        {
            var offers = await _context.PrijsopgaveBedrukteVlaggenModel.ToListAsync();
            return offers;
        }

        public async Task<PrijsopgaveBedrukteVlaggenModel> GetOfferById(int offerId)
        {
            var offer = await _context.PrijsopgaveBedrukteVlaggenModel.FirstOrDefaultAsync(o =>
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
    }
}

