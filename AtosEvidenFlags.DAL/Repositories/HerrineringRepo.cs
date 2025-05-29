using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AtosEvidenFlags.DAL.Repositories
{
    public class HerrinneringRepo : IHerrinneringRepo
    {
        private readonly ApplicationDbContext _context;

        public HerrinneringRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<HerinneringModel> CreateNewReminder(HerinneringModel reminderModel)
        {
            _context.Herinnering.Add(reminderModel);
            await _context.SaveChangesAsync();
            return reminderModel;
        }

        public async Task<List<HerinneringModel>> GetAllReminders()
        {
            return await _context
                .Herinnering.Include(r => r.Werknemer)
                .Include(r => r.Klant)
                .ToListAsync();
        }

		public async Task<HerinneringModel> GetReminderById(int reminderId)
		{
			return await _context.Herinnering
								 .Include(r => r.Werknemer)
								 .Include(r => r.Klant)
								 .FirstOrDefaultAsync(r => r.HerinneringId == reminderId)
				   ?? new HerinneringModel();
		}
		public async Task<int> GetMaxReminderId()
		{
			return await _context.Herinnering
								 .MaxAsync(r => (int?)r.HerinneringId) ?? 0;
		}

		public async Task UpdateReminder(HerinneringModel reminderModel)
		{
			var existing = await _context.Herinnering.FindAsync(reminderModel.HerinneringId);

			if (existing == null)
				throw new Exception("Reminder not found");

			existing.KlantId = reminderModel.KlantId;
			existing.BriefTerAttentieVan = reminderModel.BriefTerAttentieVan;
			existing.Herinneringdatum = reminderModel.Herinneringdatum;
			existing.Onderwerp = reminderModel.Onderwerp;
			existing.HerinneringText = reminderModel.HerinneringText;
			existing.WerknemerId = reminderModel.WerknemerId;
			existing.FactuurAdres = reminderModel.FactuurAdres;
			existing.FactuurWoonplaats = reminderModel.FactuurWoonplaats;
			existing.FactuurPostcode = reminderModel.FactuurPostcode;
			existing.FactuurNaam = reminderModel.FactuurNaam;
			existing.EmailAdres = reminderModel.EmailAdres;

			await _context.SaveChangesAsync();
		}

		public async Task<List<HerinneringFactuurModel>> GetAllHerinneringFactuurAsync()
		{
			return await _context.HerinneringFactuur.ToListAsync();
		}
		public async Task AddHerinneringFacturenAsync(int herinneringId, IEnumerable<int> factuurIds)
		{
			foreach (var factuurId in factuurIds)
			{
				var entity = new HerinneringFactuurModel
				{
					HerinneringId = herinneringId,
					FactuurId = factuurId
				};
				_context.HerinneringFactuur.Add(entity);
			}
			await _context.SaveChangesAsync();
		}

	}
}

