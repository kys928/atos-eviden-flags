using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AtosEvidenFlags.DAL.Repositories
{
    public class PrijsopgaveVlaggenEnMastenRepo : IPrijsopgaveVlaggenEnMastenRepo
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

        public async Task UpdateOffer(PrijsopgaveVlaggenEnMastenModel offerModel)
        {
            var existingOffer = await _context.PrijsopgaveVlaggenEnMasten.FirstOrDefaultAsync(o =>
                o.PrijsopgaveId == offerModel.PrijsopgaveId
            );

            if (existingOffer == null)
            {
                Console.WriteLine("Offer not found in the database.");
            }

            // Update fields
            existingOffer!.EmailAdres = offerModel.EmailAdres;
            existingOffer.Contactpersoon = offerModel.Contactpersoon;
            existingOffer.Bijzonderheden = offerModel.Bijzonderheden;
            existingOffer.Levertijd = offerModel.Levertijd;
            existingOffer.Referentie = offerModel.Referentie;
            existingOffer.WerknemerId = offerModel.WerknemerId;
            existingOffer.Geprint = offerModel.Geprint;
            existingOffer.OfferteInfo = offerModel.OfferteInfo;
            existingOffer.KlantId = offerModel.KlantId;
            existingOffer.DatumPrijsopgave = offerModel.DatumPrijsopgave;
            existingOffer.BTW = offerModel.BTW;
            existingOffer.Notities = offerModel.Notities;
            // Add other fields as necessary

            await _context.SaveChangesAsync();
            Console.WriteLine("Offer updated successfully.");
        }

        public async Task<bool> DeleteOffer(int offerId)
        {
            var offer = await _context.PrijsopgaveVlaggenEnMasten.FindAsync(offerId);
            if (offer == null)
            {
                return false;
            }

            _context.PrijsopgaveVlaggenEnMasten.Remove(offer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<PrijsopgaveVlaggenEnMastenRegelsModel>> GetOfferLines()
        {
            return await _context
                .PrijsopgaveVlaggenEnMastenRegels.Include(r => r.Prijsopgave)
                .Where(r => r.Prijsopgave != null)
                .ToListAsync();
        }

        public async Task<PrijsopgaveVlaggenEnMastenRegelsModel> AddOfferLine(
            PrijsopgaveVlaggenEnMastenRegelsModel m
        )
        {
            _context.PrijsopgaveVlaggenEnMastenRegels.Add(m);
            await _context.SaveChangesAsync();
            return m;
        }

        public async Task<IEnumerable<PrijsopgaveVlaggenEnMastenRegelsModel>> GetAllOfferRules(
            int offerId
        )
        {
            return await _context
                .PrijsopgaveVlaggenEnMastenRegels.Where(r => r.PrijsopgaveId == offerId)
                .Include(r => r.Prijsopgave)
                .ToListAsync();
        }

        public async Task<List<PrijsopgaveVlaggenEnMastenModel>> GetOffersByKlantId(int klantId)
        {
            return await _context
                .PrijsopgaveVlaggenEnMasten.Where(o => o.KlantId == klantId)
                .ToListAsync();
        }

        public async Task<int> GetMaxOfferIdAsync()
        {
            return await _context.PrijsopgaveVlaggenEnMasten.MaxAsync(r => (int?)r.PrijsopgaveId)
                ?? 0;
        }
    }
}
