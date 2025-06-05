using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Services
{
    public class HerrinneringService : IHerrinneringService
    {
        private readonly IHerrinneringRepo _herinneringRepo;
        private readonly IFactuurRepo _factuurRepo;

        public HerrinneringService(
            IHerrinneringRepo herinneringRepo,
            IEmployeeService employeeService,
            IFactuurRepo factuurRepo
        )
        {
            _herinneringRepo = herinneringRepo;
            _factuurRepo = factuurRepo;
        }

        public async Task<HerinneringDTO> CreateNewReminder(HerinneringDTO reminderModel)
        {
            var newReminder = new HerinneringModel
            {
                HerinneringId = reminderModel.HerinneringId,
                KlantId = reminderModel.KlantId,
                BriefTerAttentieVan = reminderModel.BriefTerAttentieVan,
                Herinneringdatum = reminderModel.Herinneringdatum,
                Onderwerp = reminderModel.Onderwerp,
                HerinneringText = reminderModel.HerinneringText,
                WerknemerId = reminderModel.WerknemerId,
                FactuurAdres = reminderModel.FactuurAdres,
                FactuurWoonplaats = reminderModel.FactuurWoonplaats,
                FactuurPostcode = reminderModel.FactuurPostcode,
                FactuurNaam = reminderModel.FactuurNaam,
                EmailAdres = reminderModel.EmailAdres,
            };

            var createdReminder = await _herinneringRepo.CreateNewReminder(newReminder);
            return new HerinneringDTO(createdReminder);
        }

        public async Task<List<HerinneringDTO>> GetRemindersForClient(KlantDTO client)
        {
            var reminders = await _herinneringRepo.GetAllReminders();
            var clientReminders = reminders.Where(r => r.KlantId == client.KlantId).ToList();
            return clientReminders.Select(r => new HerinneringDTO(r)).ToList();
        }

        public async Task<HerinneringDTO> GetReminderById(int reminderId)
        {
            HerinneringModel reminder = await _herinneringRepo.GetReminderById(reminderId);
            return new HerinneringDTO(reminder);
        }

        public async Task<int> GetMaxReminderId()
        {
            return await _herinneringRepo.GetMaxReminderId();
        }

        public async Task UpdateReminder(HerinneringDTO reminderDto)
        {
            var updatedReminder = new HerinneringModel
            {
                HerinneringId = reminderDto.HerinneringId,
                KlantId = reminderDto.KlantId,
                BriefTerAttentieVan = reminderDto.BriefTerAttentieVan,
                Herinneringdatum = reminderDto.Herinneringdatum,
                Onderwerp = reminderDto.Onderwerp,
                HerinneringText = reminderDto.HerinneringText,
                WerknemerId = reminderDto.WerknemerId,
                FactuurAdres = reminderDto.FactuurAdres,
                FactuurWoonplaats = reminderDto.FactuurWoonplaats,
                FactuurPostcode = reminderDto.FactuurPostcode,
                FactuurNaam = reminderDto.FactuurNaam,
                EmailAdres = reminderDto.EmailAdres,
            };

            await _herinneringRepo.UpdateReminder(updatedReminder);
        }

        public async Task<List<FactuurDTO>> GetFactuurByKlantIdAsync(int klantId)
        {
            var factuurModels = await _factuurRepo.GetFacturenByKlantIdAsync(klantId);
            return factuurModels.Select(fm => new FactuurDTO(fm)).ToList();
        }

        public async Task<List<HerinneringFactuurDTO>> GetAllHerinneringFactuurAsync()
        {
            var herinneringFactuurModels = await _herinneringRepo.GetAllHerinneringFactuurAsync();
            var herinneringFactuurDtos = herinneringFactuurModels
                .Select(hf => new HerinneringFactuurDTO
                {
                    HerinneringId = hf.HerinneringId,
                    FactuurId = hf.FactuurId,
                })
                .ToList();
            return herinneringFactuurDtos;
        }

        public async Task AddHerinneringFacturenAsync(
            int herinneringId,
            IEnumerable<int> factuurIds
        )
        {
            await _herinneringRepo.AddHerinneringFacturenAsync(herinneringId, factuurIds);
        }
    }
}
