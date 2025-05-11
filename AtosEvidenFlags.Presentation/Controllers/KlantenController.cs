using System.Diagnostics;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

public class KlantenController : Controller
{
    private readonly ILogger<KlantenController> _logger;

    private readonly IKlantenService _clientService;
    private readonly IPrijsopgaveBedrukteVlaggenService _offerPrintedFlagService;

    public KlantenController(ILogger<KlantenController> logger, IKlantenService clientService, IPrijsopgaveBedrukteVlaggenService offerPrintedFlagService)
    {
        _logger = logger;
        _clientService = clientService;
        _offerPrintedFlagService = offerPrintedFlagService; 
    }

    [HttpGet]
    public async Task<IActionResult> Klanten()
    {
        var model = new KlantenViewModel { Client = await GetClientFromSessionAsync() };
        return View(model);
    }

    [HttpPost]
    public IActionResult Klanten(KlantenViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Klanten", model);
        }

        return View("Klanten", model);
    }

    [HttpPost]
    public async Task<IActionResult> SearchClient(string clientName, string currentAction)
    {
        if (string.IsNullOrWhiteSpace(clientName))
        {
            HttpContext.Session.SetString("ClientId", "");
            return RedirectToAction(currentAction);
        }

        try
        {
            KlantDTO client = await _clientService.GetClientAsync(clientName);
            // Store client ID in session if client is found
            HttpContext.Session.SetString("ClientId", client.KlantId.ToString());
        }
        catch (ArgumentException ex)
        {
            TempData["ServiceResponse"] = ex.Message;
            HttpContext.Session.SetString("ClientId", "");
        }
        catch (InvalidOperationException ex)
        {
            TempData["ServiceResponse"] = ex.Message;
            HttpContext.Session.SetString("ClientId", "");
        }

        return RedirectToAction(currentAction);
    }

    [HttpGet]
    public IActionResult CreateFlagMastOffer()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> CreatePrintedFlagOfferAsync()
    {
        // var allOffers = await _offerPrintedFlagService.GetAllOffers();
        // var model = new OfferteBedrukteVlagViewModel
        // {
        //     Offers = allOffers.ToList()
        // };
        return View();
    }

    [HttpGet]
    public IActionResult CreateFlagMastOrder()
    {
        return View();
    }

    [HttpGet]
    public IActionResult CreatePrintedFlagOrder()
    {
        return View();
    }

    [HttpGet]
    public IActionResult RentingContract()
    {
        return View();
    }

    [HttpGet]
    public IActionResult CreateInvoice()
    {
        return View();
    }

    [HttpGet]
    public IActionResult CreateReminder()
    {
        return View();
    }

    private async Task<KlantDTO?> GetClientFromSessionAsync()
    {
        string? clientIdStr = HttpContext.Session.GetString("ClientId");

        if (int.TryParse(clientIdStr, out int clientId))
        {
            return await _clientService.GetClientAsync(clientId);
        }

        return null;
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }
}
