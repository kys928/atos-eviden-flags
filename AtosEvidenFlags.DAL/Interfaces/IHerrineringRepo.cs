using AtosEvidenFlags.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Interfaces
{
	public interface IHerrinneringRepo
	{
		Task<HerinneringModel> CreateNewReminder(HerinneringModel reminderModel);
		Task<List<HerinneringModel>> GetAllReminders();
		Task<HerinneringModel> GetReminderById(int reminderId);
		Task<int> GetMaxReminderId();
		Task UpdateReminder(HerinneringModel reminderModel);
		Task<List<HerinneringFactuurModel>> GetAllHerinneringFactuurAsync();
		Task AddHerinneringFacturenAsync(int herinneringId, IEnumerable<int> factuurIds);

	}
}