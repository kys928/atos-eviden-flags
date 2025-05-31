namespace AtosEvidenFlags.DAL.Repositories
{
	using AtosEvidenFlags.DAL.Interfaces;
	using AtosEvidenFlags.DAL.Models;
	using Microsoft.EntityFrameworkCore;
	using System.Collections.Generic;
	using System.Threading.Tasks;


	public class PrijsopgaveBedrukteVlaggenRepo : IPrijsopgaveBedrukteVlaggenRepo
	{
		private readonly ApplicationDbContext _context;

		public PrijsopgaveBedrukteVlaggenRepo(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<PrijsopgaveBedrukteVlaggenModel> CreateNewOffer(PrijsopgaveBedrukteVlaggenModel offerModel)
		{
			_context.PrijsopgaveBedrukteVlaggen.Add(offerModel);
			await _context.SaveChangesAsync();
			return offerModel;
		}

		public async Task<List<PrijsopgaveBedrukteVlaggenModel>> GetAllOffers()
		{
			var offers = await _context.PrijsopgaveBedrukteVlaggen
				 .Include(r => r.Werknemer)
				 .Include(r => r.Klant)
				 .ToListAsync();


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

		public async Task<int> GetMaxPrijsopgaveId()
		{
			return await _context.PrijsopgaveBedrukteVlaggen
								 .MaxAsync(r => (int?)r.PrijsopgaveId) ?? 0;
		}

		public async Task UpdateOffer(PrijsopgaveBedrukteVlaggenModel offerModel)
		{
			var existing = await _context.PrijsopgaveBedrukteVlaggen.FindAsync(offerModel.PrijsopgaveId);

			if (existing == null)
				throw new Exception("Offer not found");

			existing.Afwerking = offerModel.Afwerking;
			existing.Bijzonderheden = offerModel.Bijzonderheden;
			existing.DatumPrijsopgave = offerModel.DatumPrijsopgave;
			existing.KlantId = offerModel.KlantId;
			existing.Levertijd = offerModel.Levertijd;
			existing.Materiaal = offerModel.Materiaal;
			existing.Verpakking = offerModel.Verpakking;
			existing.WerknemerId = offerModel.WerknemerId;
			existing.BTW = offerModel.BTW;
			existing.Notities = offerModel.Notities;
			existing.Geprint = offerModel.Geprint;
			existing.OfferteInfo = offerModel.OfferteInfo;
			existing.EmailAdres = offerModel.EmailAdres;
			existing.Contactpersoon = offerModel.Contactpersoon;

			await _context.SaveChangesAsync();
		}

		public async Task<List<PrijsopgaveBedrukteVlaggenRegelsModel>> GetRegelsByPrijsopgaveId(int prijsopgaveId)
		{
			var regels = await _context.PrijsopgaveBedrukteVlaggenRegels
									.Where(r => r.PrijsopgaveId == prijsopgaveId)
									.ToListAsync();

			return regels;
		}


		public async Task AddRegelAsync(PrijsopgaveBedrukteVlaggenRegelsModel regel)
		{
			Console.WriteLine($"Adding regel for PrijsopgaveId: {regel.PrijsopgaveId}...");
			_context.PrijsopgaveBedrukteVlaggenRegels.Add(regel);
			await _context.SaveChangesAsync();
			Console.WriteLine("Regel added successfully.");
		}

		public async Task UpdateRegels(PrijsopgaveBedrukteVlaggenRegelsModel regelModel)
		{
			Console.WriteLine("UpdateRegels (Repo) called");

			var existingRegel = await _context.PrijsopgaveBedrukteVlaggenRegels
				.FindAsync(regelModel.PrijsopgaveRegelId);


			if (existingRegel == null)
			{
				Console.WriteLine($"No regel found with ID: {regelModel.PrijsopgaveRegelId}");
				throw new InvalidOperationException($"Regel with ID {regelModel.PrijsopgaveRegelId} not found.");
			}


			existingRegel.PrijsopgaveId = regelModel.PrijsopgaveId;
			existingRegel.Type = regelModel.Type;
			existingRegel.Formaat = regelModel.Formaat;
			existingRegel.Kleuren = regelModel.Kleuren;
			existingRegel.Hoeveelheid = regelModel.Hoeveelheid;
			existingRegel.Prijs = regelModel.Prijs;
			existingRegel.Inkoopprijs = regelModel.Inkoopprijs;

			await _context.SaveChangesAsync();

		}


	}
}
