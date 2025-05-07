using System.Diagnostics;
using AtosEvidenFlags.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

public class KlantenController : Controller
{
    private readonly ILogger<KlantenController> _logger;

    public KlantenController(ILogger<KlantenController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Klanten()
    {
        return View();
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
