using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.Presentation.Filters;
using AtosEvidenFlags.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

[SessionAuthorize]
public class PrintedFlagOfferController : Controller
{
    private readonly IPrijsopgaveBedrukteVlaggenService _printedFlagOfferService;
    private readonly IKlantenService _clientService;
    private readonly IEmployeeService _employeeService;
    private readonly ISessionClientService _sessionClientService;

    public PrintedFlagOfferController(
        IPrijsopgaveBedrukteVlaggenService printedFlagOfferService,
        IKlantenService clientService,
        IEmployeeService employeeService,
        ISessionClientService sessionClientService
    )
    {
        this._printedFlagOfferService = printedFlagOfferService;
        this._clientService = clientService;
        this._employeeService = employeeService;
        this._sessionClientService = sessionClientService;
    }

    [HttpGet]
    public async Task<IActionResult> CreatePrintedFlagOffer()
    {
        KlantDTO client = await _sessionClientService.GetClientFromSessionAsync(HttpContext);
        int clientId;

        if (client?.KlantId == null)
        {
            var emptyModel = new PrintedOffersViewModel
            {
                PrintedOffers = new List<PrijsopgaveBedrukteVlaggenDTO>(),
                NewPrijsopgave = new PrijsopgaveBedrukteVlaggenDTO(),
            };
            return View(emptyModel);
        }
        else
        {
            clientId = client.KlantId.Value; // Safe because we checked for null
        }

        int MaxID = await _printedFlagOfferService.GetMaxPrijsopgaveId() + 1;
        List<PrijsopgaveBedrukteVlaggenDTO> offers = await _clientService.GetPrintedOffersAsync(
            clientId
        );

        Dictionary<int, List<PrijsopgaveBedrukteVlaggenRegelsDTO>> regelsPerOffer = new();

        foreach (var offer in offers)
        {
            Console.WriteLine($"Offer ID: {offer.PrijsopgaveId}");

            if (offer.PrijsopgaveId != null)
            {
                var regels = await _printedFlagOfferService.GetRegelsByPrijsopgaveId(
                    offer.PrijsopgaveId.Value
                );
                Console.WriteLine(
                    $"Offer {offer.PrijsopgaveId.Value} returned {regels.Count} regels"
                );
                regelsPerOffer[offer.PrijsopgaveId.Value] = regels;
                Console.WriteLine($"Aantal offers gevonden: {offers.Count}");
                foreach (var regel in regels)
                {
                    Console.WriteLine(
                        $"PrijsopgaveId: {offer.PrijsopgaveId.Value}, RegelId: {regel.PrijsopgaveRegelId}"
                    );
                }
            }
        }
        PrintedOffersViewModel model = new PrintedOffersViewModel
        {
            PrintedOffers = offers,
            NewPrijsopgave = new PrijsopgaveBedrukteVlaggenDTO(),
            MaxId = MaxID,
            RegelsPerOffer = regelsPerOffer,
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePrintedFlagOffer(PrintedOffersViewModel model)
    {
        KlantDTO client = await _sessionClientService.GetClientFromSessionAsync(HttpContext);

        if (client?.KlantId == null)
        {
            TempData["ServiceResponse"] = "No client selected. Please search for a client first.";
            return RedirectToAction("Klanten", "Klanten");
        }
        Console.WriteLine("Si kokot?");

        if (!ModelState.IsValid)
        {
            model.PrintedOffers = await _printedFlagOfferService.GetAllOffers(client.KlantId);
            Console.WriteLine($"Fetched {model.PrintedOffers.Count} PrintedOffers for client.");

            var regelsPerOffer = new Dictionary<int, List<PrijsopgaveBedrukteVlaggenRegelsDTO>>();

            foreach (var offer in model.PrintedOffers)
            {
                if (offer.PrijsopgaveId != null)
                {
                    var regels = await _printedFlagOfferService.GetRegelsByPrijsopgaveId(
                        offer.PrijsopgaveId.Value
                    );
                    Console.WriteLine(
                        $"Fetched {regels.Count} regels for PrijsopgaveId: {offer.PrijsopgaveId.Value}"
                    );

                    regelsPerOffer[offer.PrijsopgaveId.Value] = regels;
                }
            }
            model.RegelsPerOffer = regelsPerOffer;
            Console.WriteLine($"Regels per offer{regelsPerOffer.Count}");
            return View(model);
        }

        model.NewPrijsopgave.KlantId = (int)client.KlantId;
        model.NewPrijsopgave.WerknemerId = int.Parse(HttpContext.Session.GetString("UserId"));

        try
        {
            if (model?.NewPrijsopgave.PrijsopgaveId != null)
            {
                var existing = await _printedFlagOfferService.GetOfferById(
                    model.NewPrijsopgave.PrijsopgaveId.Value
                );
                model.NewRegels.PrijsopgaveId = existing.PrijsopgaveId;
                if (existing.PrijsopgaveId != null)
                {
                    Console.WriteLine("PrijsopgaveId is not null");
                    Console.WriteLine($"PrijsopgaveId: {model.NewRegels.PrijsopgaveId}");

                    if (_sessionClientService.IsUserAdmin(HttpContext))
                    {
                        await _printedFlagOfferService.UpdateOffer(model.NewPrijsopgave);

                        var existingRegels =
                            await _printedFlagOfferService.GetRegelsByPrijsopgaveId(
                                existing.PrijsopgaveId.Value
                            );
                        var matchingRegel = existingRegels.FirstOrDefault(r =>
                            r.PrijsopgaveId == model.NewRegels.PrijsopgaveId
                        );

                        if (matchingRegel != null)
                        {
                            model.NewRegels.PrijsopgaveRegelId = matchingRegel.PrijsopgaveRegelId;
                            Console.WriteLine(
                                $"Matched regel with ID: {model.NewRegels.PrijsopgaveRegelId}"
                            );
                        }
                        else
                        {
                            Console.WriteLine("No matching regel found; will not update.");
                            TempData["ServiceResponse"] = "No matching regel found to update.";
                            return RedirectToAction(nameof(CreatePrintedFlagOffer));
                        }

                        await _printedFlagOfferService.UpdateRegels(model.NewRegels);
                        TempData["ServiceResponse"] = "Offer updated successfully.";
                    }
                }
                else
                {
                    Console.WriteLine("PrijsopgaveId is null");
                    var createdOffer = await _printedFlagOfferService.CreateNewOffer(
                        model.NewPrijsopgave
                    );
                    await _printedFlagOfferService.AddRegelToOffer(
                        createdOffer.PrijsopgaveId.Value,
                        model.NewRegels
                    );
                    TempData["ServiceResponse"] = "Offer created successfully.";
                }
            }

            return RedirectToAction(nameof(CreatePrintedFlagOffer));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Error saving reminder: " + ex.Message);
            model.PrintedOffers = await _printedFlagOfferService.GetAllOffers(client.KlantId);
            var regelsPerOffer = new Dictionary<int, List<PrijsopgaveBedrukteVlaggenRegelsDTO>>();
            return View(model);
        }
    }
}
