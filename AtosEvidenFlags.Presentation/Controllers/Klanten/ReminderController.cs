using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.Presentation.Filters;
using AtosEvidenFlags.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

[SessionAuthorize]
public class ReminderController : Controller
{
    private readonly IHerrinneringService _reminderService;
    private readonly IKlantenService _clientService;
    private readonly IEmployeeService _employeeService;
    private readonly ISessionClientService _sessionClientService;

    public ReminderController(
        IHerrinneringService reminderService,
        IKlantenService clientService,
        IEmployeeService employeeService,
        ISessionClientService sessionClientService
    )
    {
        this._reminderService = reminderService;
        this._clientService = clientService;
        this._employeeService = employeeService;
        this._sessionClientService = sessionClientService;
    }

    [HttpGet]
    public async Task<IActionResult> CreateReminder()
    {
        KlantDTO client = await _sessionClientService.GetClientFromSessionAsync(HttpContext);

        var model = new HerrineringViewModel();

        if (client?.KlantId != null)
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            var factuur = await _reminderService.GetFactuurByKlantIdAsync(client.KlantId.Value);
            var factuurherinering = await _reminderService.GetAllHerinneringFactuurAsync();
            int MaxID = await _reminderService.GetMaxReminderId() + 1;
            var reminders = await _reminderService.GetRemindersForClient(client);
            model = new HerrineringViewModel
            {
                AllReminders = reminders,
                NewReminder = new HerinneringDTO(),
                MaxId = MaxID,
                AllFactuurs = factuur,
                AllHerinneringFactuur = factuurherinering,
                AllWerkenemrs = employees,
            };
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateReminder(HerrineringViewModel model)
    {
        KlantDTO client = await _sessionClientService.GetClientFromSessionAsync(HttpContext);

        if (client?.KlantId == null)
        {
            TempData["ServiceResponse"] = "No client selected. Please search for a client first.";
            return RedirectToAction("Klanten", "Klanten");
        }

        //if (!ModelState.IsValid)
        //{
        //	model.AllReminders = await _reminderService.GetRemindersForClient(client);
        //	return View(model);
        //}

        model.NewReminder.KlantId = client.KlantId;

        try
        {
            if (model.NewReminder.HerinneringId != null)
            {
                var existing = await _reminderService.GetReminderById(
                    model.NewReminder.HerinneringId.Value
                );
                if (existing.HerinneringId != null)
                {
                    if (_sessionClientService.IsUserAdmin(HttpContext))
                    {
                        await _reminderService.UpdateReminder(model.NewReminder);
                        TempData["ServiceResponse"] = "Reminder updated successfully.";
                    }
                }
                else
                {
                    await _reminderService.CreateNewReminder(model.NewReminder);
                    TempData["ServiceResponse"] = "Reminder created successfully.";
                    if (model.SelectedFactuurIds != null && model.SelectedFactuurIds.Any())
                    {
                        await _reminderService.AddHerinneringFacturenAsync(
                            model.NewReminder.HerinneringId.Value,
                            model.SelectedFactuurIds
                        );
                    }
                }
            }

            return RedirectToAction(nameof(CreateReminder));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Error saving reminder: " + ex.Message);
            model.AllReminders = await _reminderService.GetRemindersForClient(client);
            return View(model);
        }
    }
}
