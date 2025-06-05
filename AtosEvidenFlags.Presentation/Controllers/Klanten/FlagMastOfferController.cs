using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.Presentation.Filters;
using AtosEvidenFlags.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

[SessionAuthorize]
public class FlagMastOfferController : Controller
{
    private readonly IOfferteVlagMastService _flagMastOfferService;
    private readonly IKlantenService _clientService;
    private readonly IEmployeeService _employeeService;
    private readonly ISessionClientService _sessionClientService;

    public FlagMastOfferController(
        IOfferteVlagMastService flagMastOfferService,
        IKlantenService clientService,
        IEmployeeService employeeService,
        ISessionClientService sessionClientService
    )
    {
        this._flagMastOfferService = flagMastOfferService;
        this._clientService = clientService;
        this._employeeService = employeeService;
        this._sessionClientService = sessionClientService;
    }

    [HttpGet]
    public async Task<IActionResult> CreateFlagMastOffer()
    {
        KlantDTO client = await _sessionClientService.GetClientFromSessionAsync(HttpContext);

        if (client?.KlantId == null)
        {
            return View(
                new FlagMastOffersViewModel
                {
                    FlagMastOffers = new List<PrijsopgaveVlaggenEnMastenDTO>(),
                    MaxId = await _flagMastOfferService.GetMaxOfferIdAsync() + 1,
                    InsideLines = new List<PrijsopgaveVlaggenEnMastenRegelsDTO>(),
                }
            );
        }

        int maxId = await _flagMastOfferService.GetMaxOfferIdAsync() + 1;
        var offers = await _clientService.GetFlagOffersAsync(client.KlantId.Value);
        var employees = await _employeeService.GetAllEmployeesAsync();

        var model = new FlagMastOffersViewModel
        {
            FlagMastOffers = offers,
            InsideLines = new List<PrijsopgaveVlaggenEnMastenRegelsDTO>(),
            MaxId = maxId,
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFlagMastOffer(
        FlagMastOffersViewModel model,
        string action
    )
    {
        KlantDTO client = await _sessionClientService.GetClientFromSessionAsync(HttpContext);

        if (client?.KlantId == null)
        {
            TempData["ServiceResponse"] = "No client selected. Please search for a client first.";
            return RedirectToAction("Klanten", "Klanten");
        }

        if (action == "delete")
        {
            bool result = await _flagMastOfferService.DeleteOffer(model.CurrentOffer.PrijsopgaveId);
            TempData["ServiceResponse"] = result
                ? "Offer deleted successfully."
                : "Failed to delete offer.";
            return RedirectToAction(nameof(CreateFlagMastOffer));
        }

        if (!ModelState.IsValid)
        {
            model.FlagMastOffers = await _clientService.GetFlagOffersAsync(client.KlantId.Value);
            model.InsideLines = await _flagMastOfferService.GetOfferLines();
            return View(model);
        }

        int maxId = await _flagMastOfferService.GetMaxOfferIdAsync() + 1;

        if (model.NewOffer.PrijsopgaveId < maxId)
        {
            int id = model.NewOffer.PrijsopgaveId;

            // Existing offer - update
            var existing = await _flagMastOfferService.GetOfferById(id);
            if (existing != null)
            {
                await _flagMastOfferService.UpdateOffer(model.NewOffer);
                TempData["ServiceResponse"] = "Contract successfully updated.";
            }
        }
        else
        {
            // New offer - create
            await _flagMastOfferService.CreateNewOffer(model.NewOffer);
            TempData["ServiceResponse"] = "Contract successfully created.";
        }

        return RedirectToAction(nameof(CreateFlagMastOffer));
    }
}
