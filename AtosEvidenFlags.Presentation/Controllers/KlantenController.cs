using System.Diagnostics;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.BLL.Services;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.Presentation.Filters;
using AtosEvidenFlags.Presentation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

[SessionAuthorize]
public class KlantenController : Controller
{
    private readonly ILogger<KlantenController> _logger;
    private readonly IKlantenService _clientService;
    private readonly IOfferteVlagMastService _offerService;
    private readonly IHerrinneringService _herinneringService;
	private readonly IEmployeeService _employeeService;

	public KlantenController(
        ILogger<KlantenController> logger,
        IKlantenService clientService,
        IOfferteVlagMastService offerService,
		IHerrinneringService herinneringService,
		IEmployeeService employeeService
	)
    {
        _logger = logger;
        _clientService = clientService;
        _offerService = offerService;
		_herinneringService = herinneringService;
		_employeeService = employeeService;
	}

    //[AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Klanten()
    {
        var model = new KlantenViewModel { Client = await GetClientFromSessionAsync() };
        return View(model);
    }

    //[AllowAnonymous]
    [HttpPost]
    public IActionResult Klanten(KlantenViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View();
        }

        return View(model);
    }

    //[AllowAnonymous]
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

    //[AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> CreateFlagMastOffer()
    {
        List<PrijsopgaveVlaggenEnMastenDTO> offers =
            await _offerService.GetAllOffers() ?? new List<PrijsopgaveVlaggenEnMastenDTO>();
        OfferteVlagMastViewModel model = new OfferteVlagMastViewModel
        {
            AllOffers = offers,
            NewOffer = new PrijsopgaveVlaggenEnMastenDTO(),
        };

        return View(model);
    }

    //[AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> NewFlagMastOffer(OfferteVlagMastViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            model.NewOffer.Template = "Test";
            model.NewOffer.OfferteInfo = "Test";
            model.NewOffer.Levertijd = "Hans";
            model.NewOffer.Bijzonderheden = "";
            model.NewOffer.Referentie = "Test";
            model.NewOffer.KlantId = 37361;
            model.NewOffer.WerknemerId = 9;
            PrijsopgaveVlaggenEnMastenDTO newOffer = await _offerService.CreateNewOffer(
                model.NewOffer
            );
            TempData["ServiceResponse"] = "Offer created successfully.";
            return RedirectToAction("CreateFlagMastOffer");
        }
        catch (Exception ex)
        {
            TempData["ServiceResponse"] = ex.Message;
            return RedirectToAction("CreateFlagMastOffer");
        }
    }

    //[AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> CreatePrintedFlagOffer()
    {
        KlantDTO client = await GetClientFromSessionAsync();

        int clientId;
        if (client == null || client.KlantId == null)
        {
            clientId = 0;
        }
        else
        {
            clientId = client.KlantId.Value; // Safe because we checked for null
        }
        List<PrijsopgaveBedrukteVlaggenDTO> offers = await _clientService.GetPrintedOffersAsync(
            clientId
        );

        KlantenViewModel model = new KlantenViewModel { PrintedOffers = offers };

        return View(model);
    }

    //[AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> CreatePrintedFlagOrder()
    {
        KlantDTO client = await GetClientFromSessionAsync();

        int clientId;
        if (client == null || client.KlantId == null)
        {
            clientId = 0;
        }
        else
        {
            clientId = client.KlantId.Value;
        }
        List<OrderBedrukteVlaggenDTO> orders = await _clientService.GetPrintedOrdersAsync(clientId);

        KlantenViewModel model = new KlantenViewModel { PrintedOrders = orders };

        return View(model);
    }

    //[AllowAnonymous]
    [HttpGet]
    public IActionResult RentingContract() => View();

    //[AllowAnonymous]
    [HttpGet]
    public IActionResult CreateInvoice() => View();

	[HttpGet]
	public async Task<IActionResult> CreateReminder()
	{
		KlantDTO? client = await GetClientFromSessionAsync();

		if (client?.KlantId == null)
		{
			var emptyModel = new HerrineringViewModel
			{
				AllReminders = new List<HerinneringDTO>(),
				NewReminder = new HerinneringDTO()
			};

			return View(emptyModel);
		}

		var reminders = await _herinneringService.GetRemindersForClient(client);
		var model = new HerrineringViewModel
		{
			AllReminders = reminders,
			NewReminder = new HerinneringDTO()
		};

		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> CreateReminder(HerrineringViewModel model)
	{
		KlantDTO? client = await GetClientFromSessionAsync();

		if (client?.KlantId == null)
		{
			TempData["ServiceResponse"] = "No client selected. Please search for a client first.";
			return RedirectToAction(nameof(Klanten));
		}

		if (!ModelState.IsValid)
		{
			model.AllReminders = await _herinneringService.GetRemindersForClient(client);
			return View(model);
		}

		model.NewReminder.KlantId = client.KlantId;

		try
		{
			await _herinneringService.CreateNewReminder(model.NewReminder);

			TempData["ServiceResponse"] = "Reminder created successfully.";

			return RedirectToAction(nameof(CreateReminder));
		}
		catch (Exception ex)
		{
			ModelState.AddModelError("", "Error creating reminder: " + ex.Message);
			model.AllReminders = await _herinneringService.GetRemindersForClient(client);
			return View(model);
		}
	}


	private async Task<KlantDTO> GetClientFromSessionAsync()
    {
        string clientIdStr = HttpContext.Session.GetString("ClientId");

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
