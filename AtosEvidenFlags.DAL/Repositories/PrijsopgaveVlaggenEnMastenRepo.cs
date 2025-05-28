namespace AtosEvidenFlags.DAL.Repositories
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using AtosEvidenFlags.DAL.Interfaces;
    using AtosEvidenFlags.DAL.Models;
    using Microsoft.EntityFrameworkCore;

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

        public async Task<PrijsopgaveVlaggenEnMastenModel> UpdateOffer(
            PrijsopgaveVlaggenEnMastenModel offerModel
        )
        {
            var existingOffer = await _context.PrijsopgaveVlaggenEnMasten.FindAsync(
                offerModel.PrijsopgaveId
            );
            if (existingOffer == null)
            {
                throw new Exception("Offer not found.");
            }

            // Map DTO properties to the entity
            existingOffer.EmailAdres = offerModel.EmailAdres;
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

            // Save changes
            _context.PrijsopgaveVlaggenEnMasten.Update(existingOffer);
            await _context.SaveChangesAsync();

            return existingOffer;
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

        public async Task<IEnumerable<PrijsopgaveVlaggenEnMastenRegelsModel>> GetAllOfferRules(
            int offerId
        )
        {
            return await _context
                .PrijsopgaveVlaggenEnMastenRegels.Where(r => r.PrijsopgaveId == offerId)
                .ToListAsync();
        }
    }
}
