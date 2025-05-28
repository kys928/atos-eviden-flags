using AtosEvidenFlags.BLL.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Interfaces
{
	public interface IHerrinneringService
	{
		Task<HerinneringDTO> CreateNewReminder(HerinneringDTO reminderModel);
		Task<List<HerinneringDTO>> GetRemindersForClient(KlantDTO client);
		Task<HerinneringDTO> GetReminderById(int reminderId);
		Task<int> GetMaxReminderId();
		Task UpdateReminder(HerinneringDTO reminderDto);
		Task<List<FactuurDTO>> GetFactuurByKlantIdAsync(int klantId);
		Task<List<HerinneringFactuurDTO>> GetAllHerinneringFactuurAsync();
		Task AddHerinneringFacturenAsync(int herinneringId, IEnumerable<int> factuurIds);

	}
}