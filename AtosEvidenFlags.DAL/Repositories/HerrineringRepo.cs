using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using AtosEvidenFlags.DAL.Interfaces;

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
			return await _context.Herinnering
								 .Include(r => r.Werknemer)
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
	}
}