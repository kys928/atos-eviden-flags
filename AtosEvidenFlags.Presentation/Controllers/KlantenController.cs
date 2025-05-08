using System.Diagnostics;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

public class KlantenController : Controller
{
    private readonly ILogger<KlantenController> _logger;

    private readonly IKlantenService _clientService;

    public KlantenController(ILogger<KlantenController> logger, IKlantenService clientService)
    {
        _logger = logger;
        _clientService = clientService;
    }

    [HttpGet]
    public IActionResult Klanten()
    {
        return View();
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
            return RedirectToAction(currentAction);
        }
        KlantDTO client = await _clientService.GetClientAsync(clientName);

        KlantenViewModel model = new KlantenViewModel { Client = client };

        return RedirectToAction(currentAction, model);
    }

    [HttpGet]
    public IActionResult CreateFlagMastOffer()
    {
        return View();
    }

    [HttpGet]
    public IActionResult CreatePrintedFlagOffer()
    {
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

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }
}
