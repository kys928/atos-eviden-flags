using System.Diagnostics;
using System.Text.Json;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.BLL.Services;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.Presentation.Filters;
using AtosEvidenFlags.Presentation.Models;
using MailKit.Search;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

[SessionAuthorize]
public class KlantenController : Controller
{
<<<<<<< AtosEvidenFlags.Presentation/Controllers/KlantenController.cs
	private readonly ILogger<KlantenController> _logger;
	private readonly IKlantenService _clientService;
	private readonly IHuurcontractService _contractService;
	private readonly IOfferteVlagMastService _offerService;
	private readonly IEmailService _emailService;
	private readonly PDFService _pdfService;
	private readonly IHerrinneringService _herinneringService;
	private readonly IEmployeeService _employeeService;
	private readonly IPrijsopgaveBedrukteVlaggenService _prijsopgaveService;

	public KlantenController(
		ILogger<KlantenController> logger,
		IKlantenService clientService,
		IHuurcontractService contractService,
		IOfferteVlagMastService offerService,
		IPDFService pdfService,
		IEmailService emailService,
		IHerrinneringService herinneringService,
		IEmployeeService employeeService,
		IPrijsopgaveBedrukteVlaggenService prijsopgaveService
	)
	{
		_logger = logger;
		_clientService = clientService;
		_contractService = contractService;
		_emailService = emailService;
		_offerService = offerService;
		_herinneringService = herinneringService;
		_employeeService = employeeService;
		_prijsopgaveService = prijsopgaveService;
	}
=======
    private readonly ILogger<KlantenController> _logger;
    private readonly IKlantenService _clientService;
    private readonly IHuurcontractService _contractService;
    private readonly IOfferteVlagMastService _offerService;
    private readonly IPrijsopgaveBedrukteVlaggenService _bedrukteVlaggen;
    private readonly IEmailService _emailService;
    private readonly IPDFService _pdfService;
    private readonly IOrderVlaggenMastService _orderService;
    private readonly IOrderBedrukteVlaggenService _orderBedrukteVlaggen;
    private readonly IHerrinneringService _herinneringService;
    private readonly IHuurcontractService _huurcontractService;
    private readonly IFactuurService _factuurService;
    private readonly IEmployeeService _employeeService;
    private readonly IPrijsopgaveBedrukteVlaggenService _prijsopgaveService;
    private readonly IOrderVlaggenMastService _orderVlaggenMastService;

    public KlantenController(
        ILogger<KlantenController> logger,
        IKlantenService clientService,
        IHuurcontractService contractService,
        IOfferteVlagMastService offerService,
        IPrijsopgaveBedrukteVlaggenService bedrukteVlaggen,
        IPDFService pdfService,
        IEmailService emailService,
        IOrderVlaggenMastService orderService,
        IOrderBedrukteVlaggenService orderBedrukteVlaggen,
        IHerrinneringService herinneringServic,
        IHuurcontractService huurcontractService,
        IFactuurService factuurService,
        IHerrinneringService herinneringService,
        IEmployeeService employeeService,
        IPrijsopgaveBedrukteVlaggenService prijsopgaveService,
        IOrderVlaggenMastService orderVlaggenMastService
    )
    {
        _logger = logger;
        _clientService = clientService;
        _contractService = contractService;
        _emailService = emailService;
        _pdfService = pdfService;
        _offerService = offerService;
        _bedrukteVlaggen = bedrukteVlaggen;
        _orderService = orderService;
        _orderBedrukteVlaggen = orderBedrukteVlaggen;
        _herinneringService = herinneringServic;
        _huurcontractService = huurcontractService;
        _factuurService = factuurService;
        _herinneringService = herinneringService;
        _employeeService = employeeService;
        _prijsopgaveService = prijsopgaveService;
        _orderVlaggenMastService = orderVlaggenMastService;
    }
>>>>>>> AtosEvidenFlags.Presentation/Controllers/KlantenController.cs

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
			return View();
		}

		return View(model);
	}

	[HttpPost]
	public async Task<IActionResult> SearchClient(string clientName, string currentAction)
	{
		if (string.IsNullOrWhiteSpace(clientName))
		{
			HttpContext.Session.SetString("ClientId", "");
			return RedirectToAction(currentAction ?? "Klanten");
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

		return RedirectToAction(currentAction ?? "Klanten");
	}

	[HttpPost]
	public async Task<IActionResult> UpdateClient(
		KlantenViewModel model,
		string toggleEdit,
		string saveClient
	)
	{
		var sessionClient = await GetClientFromSessionAsync();

		// Toggle edit mode
		if (!string.IsNullOrEmpty(toggleEdit) && !model.IsEditing)
		{
			model.Client = sessionClient;
			model.IsEditing = true;
			model.IsCreatingNewClient = false;
			return View("Klanten", model);
		}

		// Handle save logic
		if (!string.IsNullOrEmpty(saveClient))
		{
			if (!ModelState.IsValid)
			{
				if (model.IsCreatingNewClient)
				{
					model.IsEditing = true;
					model.IsCreatingNewClient = true;
					return View("Klanten", model);
				}
				else
				{
					model.IsEditing = true;
					model.IsCreatingNewClient = false;
					return View("Klanten", model);
				}
			}

			if (sessionClient == null || sessionClient.KlantId == null || model.IsCreatingNewClient)
			{
				model.Client.KlantId = await _clientService.CreateClientAsync(model.Client);
			}
			else
			{
				model.Client.KlantId = sessionClient.KlantId;
				await _clientService.UpdateClientAsync(model.Client);
			}

			HttpContext.Session.SetString("ClientId", model.Client.KlantId.ToString());
			return RedirectToAction("Klanten");
		}

		return View("Klanten", model);
	}

	[HttpPost]
	public IActionResult NewClient()
	{
		var model = new KlantenViewModel
		{
			IsEditing = true,
			IsCreatingNewClient = true,
			Client = new KlantDTO(), // empty fields
		};

		HttpContext.Session.SetString("ClientId", "");

		return View("Klanten", model);
	}

<<<<<<< AtosEvidenFlags.Presentation/Controllers/KlantenController.cs
	[HttpGet]
	public async Task<IActionResult> CreateFlagMastOffer()
	{
		List<PrijsopgaveVlaggenEnMastenDTO> offers =
			await _offerService.GetAllOffers() ?? new List<PrijsopgaveVlaggenEnMastenDTO>();
		FlagMastOffersViewModel model = new FlagMastOffersViewModel
		{
			FlagMastOffers = offers,
			NewOffer = new PrijsopgaveVlaggenEnMastenDTO(),
		};

		return View(model);
	}

	// public async Task<IActionResult> GenerateFlagMastOfferPdf(string KlantId)
	// {
	//     if (!int.TryParse(KlantId, out int clientId))
	//     {
	//         return BadRequest("KlantId must be a valid integer.");
	//     }

	//     KlantDTO client = await _clientService.GetClientAsync(clientId);

	//     List<PrijsopgaveVlaggenEnMastenDTO> offers = await _offerService.GetAllOffers();
	//     PrijsopgaveVlaggenEnMastenDTO offer = offers[0];

	//     List<ArtikelDTO> artikels = new List<ArtikelDTO>
	//     {
	//         new ArtikelDTO
	//         {
	//             ArtikelId = 1,
	//             ArtikelGroep = 10,
	//             ArtikelSubgroep = 101,
	//             Artikelnummer = "VLAG001",
	//             Omschrijving = "Nederlandse vlag",
	//             OmschrijvingLang = "Vlag van Nederland met standaard afmetingen",
	//             OmschrijvingVoorKoppeling = "NL vlag",
	//             FormaatId = 5,
	//             MastId = 2,
	//             Prijs = 49.99m,
	//             Actieprijs = 39.99m,
	//             Inkoopprijs = 25.00m,
	//             VoorraadArtikel = "Ja",
	//             Afbeelding = "vlag_nl.jpg",
	//             Aantal = 10,
	//             ActieVan = DateTime.Today,
	//             ActieTot = DateTime.Today.AddDays(10),
	//             Verzendkosten = "5.95",
	//             DatumWijziging = DateTime.Now,
	//         },
	//         new ArtikelDTO
	//         {
	//             ArtikelId = 2,
	//             ArtikelGroep = 10,
	//             ArtikelSubgroep = 102,
	//             Artikelnummer = "MAST002",
	//             Omschrijving = "Vlaggenmast aluminium",
	//             OmschrijvingLang = "Vlaggenmast van 6 meter, aluminium",
	//             OmschrijvingVoorKoppeling = "Mast 6m ALU",
	//             FormaatId = null,
	//             MastId = 2,
	//             Prijs = 120.00m,
	//             Actieprijs = 99.99m,
	//             Inkoopprijs = 80.00m,
	//             VoorraadArtikel = "Ja",
	//             Afbeelding = "mast_alu.jpg",
	//             Aantal = 5,
	//             ActieVan = DateTime.Today.AddDays(-5),
	//             ActieTot = DateTime.Today.AddDays(5),
	//             Verzendkosten = "10.00",
	//             DatumWijziging = DateTime.Now,
	//         },
	//     };
	//     Console.WriteLine($"Klant: {client.KlantId}");
	//     Console.WriteLine($"Offer: {offer.PrijsopgaveId}");
	//     Console.WriteLine($"Artikel: {artikels[0].ArtikelId}");
	//     Console.WriteLine($"PDFService: {_pdfService.GetType()}");

	//     byte[] pdf = _pdfService.PrijsopgaveVlaggenEnMastenToPDF(client, offer, artikels);
	//     return File(pdf, "application/pdf", "document.pdf");
	// }

	[HttpPost]
	public async Task<IActionResult> NewFlagMastOffer(FlagMastOffersViewModel model)
	{

		try
		{
			model.NewOffer.Template = "";
			model.NewOffer.OfferteInfo = "";
			model.NewOffer.Bijzonderheden = "";
			model.NewOffer.Referentie = "";
			model.NewOffer.Notities = string.IsNullOrWhiteSpace(model.NewOffer.Notities) ? "No note" : model.NewOffer.Notities;

			var client = await GetClientFromSessionAsync();
			if (client == null || client.KlantId == null)
			{
				TempData["ServiceResponse"] = "Client not found.";
				return RedirectToAction("CreateFlagMastOffer");
			}
			model.NewOffer.KlantId = client.KlantId.Value;
			var userid = HttpContext.Session.GetString("UserId");
			model.NewOffer.WerknemerId = int.Parse(userid);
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
=======
    [HttpGet]
    public async Task<IActionResult> CreateFlagMastOffer()
    {
        var offers =
            await _offerService.GetAllOffers() ?? new List<PrijsopgaveVlaggenEnMastenDTO>();
        var lines = await _offerService.GetOfferLines();

        var model = new FlagMastOffersViewModel
        {
            FlagMastOffers = offers,
            NewOffer = new PrijsopgaveVlaggenEnMastenDTO(),
            InsideLines = lines,
        };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> NewFlagMastOffer(FlagMastOffersViewModel model)
    {
        model.NewOffer.Template = "";
        model.NewOffer.OfferteInfo = "";
        model.NewOffer.Bijzonderheden = "";
        model.NewOffer.Referentie = "";
        model.NewOffer.Notities = string.IsNullOrWhiteSpace(model.NewOffer.Notities)
            ? "No note"
            : model.NewOffer.Notities;

        var client = await GetClientFromSessionAsync();
        if (client == null || client.KlantId == null)
        {
            TempData["ServiceResponse"] = "Client not found.";
            return RedirectToAction("CreateFlagMastOffer");
        }
        model.NewOffer.KlantId = client.KlantId.Value;
        var userid = HttpContext.Session.GetString("UserId");
        model.NewOffer.WerknemerId = int.Parse(userid);

        var created = await _offerService.CreateNewOffer(model.NewOffer);
        Console.WriteLine($"Offer created with ID: {created?.PrijsopgaveId}");

        var nl = model.NewLine;
        if (!string.IsNullOrWhiteSpace(nl.Artikelnummer) && nl.Hoeveelheid > 0 && nl.Prijs > 0)
        {
            nl.PrijsopgaveId = created!.PrijsopgaveId;
            var savedLine = await _offerService.AddOfferLine(nl);
            Console.WriteLine($"Line saved: {JsonSerializer.Serialize(savedLine)}");
        }
        return RedirectToAction("CreateFlagMastOffer");
    }
>>>>>>> AtosEvidenFlags.Presentation/Controllers/KlantenController.cs

    [HttpGet]
    public async Task<IActionResult> PopulateInsideTable()
    {
        var lines = await _offerService.GetOfferLines();
        System.Console.WriteLine($"Lines count: {lines.Count}");
        return PartialView("_InsideLinesTable", lines);
    }

<<<<<<< AtosEvidenFlags.Presentation/Controllers/KlantenController.cs
	[HttpPost]
	public async Task<IActionResult> ShowOfferDetails(int PrijsopgaveId)
	{
		var offer = await _offerService.GetOfferById(PrijsopgaveId);

		if (offer == null)
		{
			TempData["Error"] = "Offer not found.";
			return RedirectToAction("CreateFlagMastOffer");
		}

		var allOffers =
			await _offerService.GetAllOffers() ?? new List<PrijsopgaveVlaggenEnMastenDTO>();

		var model = new FlagMastOffersViewModel
		{
			FlagMastOffers = allOffers,
			SelectedOffer = offer,
			NewOffer = new PrijsopgaveVlaggenEnMastenDTO(),
		};

		return View("CreateFlagMastOffer", model);
	}
	[HttpPost]
	public async Task<IActionResult> EditFlagMastOffer([FromBody] PrijsopgaveVlaggenEnMastenDTO offer)
	{
		Console.WriteLine($"Incoming data: {System.Text.Json.JsonSerializer.Serialize(offer)}");

		if (!ModelState.IsValid)
		{
			var errors = ModelState
				.Where(ms => ms.Value.Errors.Any())
				.Select(ms => new
				{
					Field = ms.Key,
					Errors = ms.Value.Errors.Select(e => e.ErrorMessage).ToList()
				});

			foreach (var error in errors)
			{
				Console.WriteLine($"Validation failed for field {error.Field}: {string.Join(", ", error.Errors)}");
			}

			return Json(new { success = false, message = "Invalid data. Please check the form.", errors });
		}

		try
		{
			offer.Bijzonderheden ??= string.Empty;
			var result = await _offerService.UpdateOffer(offer);

			if (result == null)
			{
				return Json(new { success = false, message = "Offer not found in the database." });
			}

			return Json(new { success = true, message = "Offer updated successfully." });
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Error updating offer: {ex.Message}");
			return Json(new { success = false, message = $"Error updating offer: {ex.Message}" });
		}
	}

	[HttpPost]
	public async Task<IActionResult> DeleteFlagMastOffer(int prijsopgaveId)
	{
		try
		{
			bool result = await _offerService.DeleteOffer(prijsopgaveId);
			if (result)
			{
				return Json(new { success = true, message = "Offer deleted successfully." });
			}
			else
			{
				return Json(new { success = false, message = "Failed to delete offer." });
			}
		}
		catch (Exception ex)
		{
			return Json(new { success = false, message = $"Error deleting offer: {ex.Message}" });
		}
	}

	[HttpGet]
	public async Task<IActionResult> GetOfferDetails(int prijsopgaveId)
	{
		var offer = await _offerService.GetOfferById(prijsopgaveId);
		if (offer == null)
		{
			return NotFound();
		}

		return Json(new
		{
			prijsopgaveId = offer.PrijsopgaveId,
			emailAdres = offer.EmailAdres,
			contactpersoon = offer.Contactpersoon,
			bijzonderheden = offer.Bijzonderheden,
			levertijd = offer.Levertijd,
			referentie = offer.Referentie,
			werkenmerId = offer.WerknemerId,
			geprint = offer.Geprint,
			offerteInfo = offer.OfferteInfo,
			klantId = offer.KlantId,
			datumPrijsopgave = offer.DatumPrijsopgave.ToString("yyyy-MM-dd"),
			btw = offer.BTW,
			notities = offer.Notities


		});
	}



	[HttpGet]
	public async Task<IActionResult> CreatePrintedFlagOffer()
	{
		KlantDTO client = await GetClientFromSessionAsync();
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


		int MaxID = await _prijsopgaveService.GetMaxPrijsopgaveId() + 1;
		List<PrijsopgaveBedrukteVlaggenDTO> offers = await _clientService.GetPrintedOffersAsync(clientId);

		Dictionary<int, List<PrijsopgaveBedrukteVlaggenRegelsDTO>> regelsPerOffer = new();

		foreach (var offer in offers)
		{
			Console.WriteLine($"Offer ID: {offer.PrijsopgaveId}");

			if (offer.PrijsopgaveId != null)
			{
				var regels = await _prijsopgaveService.GetRegelsByPrijsopgaveId(offer.PrijsopgaveId.Value);
				Console.WriteLine($"Offer {offer.PrijsopgaveId.Value} returned {regels.Count} regels");
				regelsPerOffer[offer.PrijsopgaveId.Value] = regels;
				Console.WriteLine($"Aantal offers gevonden: {offers.Count}");
				foreach (var regel in regels)
				{
					Console.WriteLine($"PrijsopgaveId: {offer.PrijsopgaveId.Value}, RegelId: {regel.PrijsopgaveRegelId}");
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
		KlantDTO client = await GetClientFromSessionAsync();


		if (client?.KlantId == null)
		{

			TempData["ServiceResponse"] = "No client selected. Please search for a client first.";
			return RedirectToAction(nameof(Klanten));
		}
		Console.WriteLine("Si kokot?");



		if (!ModelState.IsValid)
		{
			model.PrintedOffers = await _prijsopgaveService.GetAllOffers(client);
			Console.WriteLine($"Fetched {model.PrintedOffers.Count} PrintedOffers for client.");

			var regelsPerOffer = new Dictionary<int, List<PrijsopgaveBedrukteVlaggenRegelsDTO>>();



			foreach (var offer in model.PrintedOffers)
			{
				if (offer.PrijsopgaveId != null)
				{
					var regels = await _prijsopgaveService.GetRegelsByPrijsopgaveId(offer.PrijsopgaveId.Value);
					Console.WriteLine($"Fetched {regels.Count} regels for PrijsopgaveId: {offer.PrijsopgaveId.Value}");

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

				var existing = await _prijsopgaveService.GetOfferById(model.NewPrijsopgave.PrijsopgaveId.Value);
				model.NewRegels.PrijsopgaveId = existing.PrijsopgaveId;
				if (existing.PrijsopgaveId != null)
				{
					Console.WriteLine("PrijsopgaveId is not null");
					Console.WriteLine($"PrijsopgaveId: {model.NewRegels.PrijsopgaveId}");

					if (IsUserAdmin())
					{

						await _prijsopgaveService.UpdateOffer(model.NewPrijsopgave);


						var existingRegels = await _prijsopgaveService.GetRegelsByPrijsopgaveId(existing.PrijsopgaveId.Value);
						var matchingRegel = existingRegels.FirstOrDefault(r => r.PrijsopgaveId == model.NewRegels.PrijsopgaveId);

						if (matchingRegel != null)
						{
							model.NewRegels.PrijsopgaveRegelId = matchingRegel.PrijsopgaveRegelId;
							Console.WriteLine($"Matched regel with ID: {model.NewRegels.PrijsopgaveRegelId}");
						}
						else
						{
							Console.WriteLine("No matching regel found; will not update.");
							TempData["ServiceResponse"] = "No matching regel found to update.";
							return RedirectToAction(nameof(CreatePrintedFlagOffer));
						}

						await _prijsopgaveService.UpdateRegels(model.NewRegels);
						TempData["ServiceResponse"] = "Offer updated successfully.";
					}
				}
				else
				{
					Console.WriteLine("PrijsopgaveId is null");
					var createdOffer = await _prijsopgaveService.CreateNewOffer(model.NewPrijsopgave);
					await _prijsopgaveService.AddRegelToOffer(createdOffer.PrijsopgaveId.Value, model.NewRegels);
					TempData["ServiceResponse"] = "Offer created successfully.";
				}
			}

			return RedirectToAction(nameof(CreatePrintedFlagOffer));
		}
		catch (Exception ex)
		{
			ModelState.AddModelError("", "Error saving reminder: " + ex.Message);
			model.PrintedOffers = await _prijsopgaveService.GetAllOffers(client);
			var regelsPerOffer = new Dictionary<int, List<PrijsopgaveBedrukteVlaggenRegelsDTO>>();
			return View(model);
		}

	}



	[HttpGet]
	public async Task<IActionResult> CreateFlagMastOrder()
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
		List<OrderVlaggenEnMastenDTO> orders = await _clientService.GetFlagOrdersAsync(clientId);

		FlagMastOrdersViewModel model = new FlagMastOrdersViewModel { ClientOrders = orders };

		return View(model);
	}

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

		PrintedOrdersViewModel model = new PrintedOrdersViewModel { PrintedOrders = orders };

		return View(model);
	}

	[HttpGet]
	public async Task<IActionResult> RentingContract()
	{
		KlantDTO client = await GetClientFromSessionAsync();

		if (client?.KlantId == null)
		{
			return View(
				new HuurcontractViewModel
				{
					AllContracts = new List<HuurcontractDTO>(),
					NewContract = new HuurcontractDTO(),
				}
			);
		}

		int maxID = await _contractService.GetMaxContractIdAsync() + 1;
		var contracts = await _contractService.GetContractsByClientIdAsync(client.KlantId.Value);
		var model = new HuurcontractViewModel
		{
			AllContracts = contracts,
			NewContract = new HuurcontractDTO(),
			MaxId = maxID,
		};

		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> CreateContract(HuurcontractViewModel model)
	{
		KlantDTO client = await GetClientFromSessionAsync();

		if (client?.KlantId == null)
		{
			TempData["ServiceResponse"] = "No client selected. Please search for a client first.";
			return RedirectToAction(nameof(Klanten));
		}

		if (!ModelState.IsValid)
		{
			model.AllContracts = await _contractService.GetContractsByClientIdAsync(
				client.KlantId.Value
			);
			return View("RentingContract", model);
		}

		try
		{
			model.NewContract.KlantId = client.KlantId;
			model.NewContract.WerknemerId = int.Parse(HttpContext.Session.GetString("UserId"));

			await _contractService.CreateContractAsync(model.NewContract);
			TempData["ServiceResponse"] = "Contract successfully created.";
		}
		catch (Exception ex)
		{
			ModelState.AddModelError("", "Error creating contract: " + ex.Message);
			model.AllContracts = await _contractService.GetContractsByClientIdAsync(
				client.KlantId.Value
			);
			return View("RentingContract", model);
		}

		return RedirectToAction(nameof(RentingContract));
	}

	[HttpGet]
	public IActionResult CreateInvoice() => View();

	[HttpGet]
	public async Task<IActionResult> CreateReminder()
	{
		KlantDTO client = await GetClientFromSessionAsync();

		if (client?.KlantId == null)
		{
			var emptyModel = new HerrineringViewModel
			{
				AllReminders = new List<HerinneringDTO>(),
				NewReminder = new HerinneringDTO()
			};

			return View(emptyModel);
		}

		int MaxID = await _herinneringService.GetMaxReminderId() + 1;
		var reminders = await _herinneringService.GetRemindersForClient(client);
		var model = new HerrineringViewModel
		{
			AllReminders = reminders,
			NewReminder = new HerinneringDTO(),
			MaxId = MaxID
		};

		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> CreateReminder(HerrineringViewModel model)
	{
		KlantDTO client = await GetClientFromSessionAsync();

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
		model.NewReminder.WerknemerId = int.Parse(HttpContext.Session.GetString("UserId"));

		try
		{
			if (model.NewReminder.HerinneringId != null)
			{
				var existing = await _herinneringService.GetReminderById(
					model.NewReminder.HerinneringId.Value
				);
				if (existing.HerinneringId != null)
				{
					if (IsUserAdmin())
					{
						await _herinneringService.UpdateReminder(model.NewReminder);
						TempData["ServiceResponse"] = "Reminder updated successfully.";
					}
				}
				else
				{
					await _herinneringService.CreateNewReminder(model.NewReminder);
					TempData["ServiceResponse"] = "Reminder created successfully.";
				}
			}
			//else
			//{

			//	await _herinneringService.CreateNewReminder(model.NewReminder);
			//	TempData["ServiceResponse"] = "Reminder created successfully.";
			//}

			return RedirectToAction(nameof(CreateReminder));
		}
		catch (Exception ex)
		{
			ModelState.AddModelError("", "Error saving reminder: " + ex.Message);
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

	private bool IsUserAdmin()
	{
		var isAdminString = HttpContext.Session.GetString("IsAdmin");
		return bool.TryParse(isAdminString, out bool isAdmin) && isAdmin;
	}



	[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
	public IActionResult Error()
	{
		return View(
			new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
		);
	}

	[HttpPost]
	public async Task<IActionResult> SendTestEmail()
	{
		try
		{
			await _emailService.SendEmailAsync(
				"aleyna111hasanova@gmail.com",
				" God did",
				"<p>Test.</p>"
			);

			TempData["Message"] = "Test email sent successfully!";
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "? Email sending failed");
			TempData["Message"] = "Failed to send email: " + ex.Message;
		}

		return RedirectToAction("CreatePrintedFlagOffer");
	}

	//     [HttpPost]
	//     [ValidateAntiForgeryToken]
	//     public async Task<IActionResult> SendOfferEmail()
	//     {
	//         try
	//         {
	//             var klantDto = await GetClientFromSessionAsync();
	//             if (klantDto == null)
	//             {
	//                 TempData["Message"] = "Geen klant geselecteerd.";
	//                 return RedirectToAction("CreatePrintedFlagOffer");
	//             }

	//             // 2) Get the specific offer DTO and its articles
	//             //    (you�ll need an ID or the �latest� offer � adjust as needed)
	//             var offerDto = await _offerService.GetOfferByClientAsync(klantDto.KlantId.Value);
	//             var artikelenDto = await _offerService.GetOfferArticlesAsync(offerDto.OfferteId);

	//             // 3) Map to your PDFService models
	//             var klantModel = new KlantModel
	//             {
	//                 Naam = klantDto.Naam,
	//                 Adres = klantDto.Adres,
	//                 Postcode = klantDto.Postcode,
	//                 Woonplaats = klantDto.Woonplaats,
	//                 Telefoon = klantDto.Telefoon,
	//                 Contactpersoon = klantDto.Contactpersoon
	//             };

	//             var prijsModel = new PrijsopgaveVlaggenEnMastenModel
	//             {
	//                 BTW = offerDto.BTW,
	//                 DatumPrijsopgave = offerDto.DatumPrijsopgave,
	//                 Notities = offerDto.Notities,
	//                 Referentie = offerDto.Referentie,
	//                 Levertijd = offerDto.Levertijd
	//             };

	//             var artikelModels = artikelenDto.Select(a => new ArtikelModel
	//             {
	//                 Aantal = a.Aantal,
	//                 Omschrijving = a.Omschrijving,
	//                 Prijs = a.Prijs
	//             }).ToList();

	//             // 4) Generate the PDF bytes
	//             byte[] pdfBytes = _pdfService
	//                 .PrijsopgaveVlaggenEnMastenToPDF(klantModel, prijsModel, artikelModels);

	//             // 5) Build attachment (with .pdf extension!)
	//             var attachment = new EmailAttachmentDto
	//             {
	//                 FileName = $"Offerte_{offerDto.OfferteId}.pdf",
	//                 Content = pdfBytes,
	//                 ContentType = "application/pdf"
	//             };

	//             // 6) Send it
	//             await _emailService.SendEmailAsync(
	//                 to: klantDto.EmailAdres,
	//                 subject: "Uw prijsopgave",
	//                 body: "<p>Beste klant, in de bijlage vindt u uw prijsopgave.</p>",
	//                 attachments: new[] { attachment }
	//             );

	//             TempData["Message"] = "Offerte per e-mail succesvol verzonden!";
	//         }
	//         catch (Exception ex)
	//         {
	//             _logger.LogError(ex, "Fout bij e-mailen van offerte");
	//             TempData["Message"] = "E-mail verzenden mislukt: " + ex.Message;
	//         }

	//         return RedirectToAction("CreatePrintedFlagOffer");

	//     }
	// }
=======
    [HttpPost]
    public async Task<IActionResult> ShowOfferDetails(int PrijsopgaveId)
    {
        var offer = await _offerService.GetOfferById(PrijsopgaveId);
        if (offer == null)
            return RedirectToAction("CreateFlagMastOffer");

        var offers =
            await _offerService.GetAllOffers() ?? new List<PrijsopgaveVlaggenEnMastenDTO>();
        var lines = await _offerService.GetOfferLines();

        var model = new FlagMastOffersViewModel
        {
            FlagMastOffers = offers,
            SelectedOffer = offer,
            InsideLines = lines,
        };
        return View("CreateFlagMastOffer", model);
    }

    [HttpPost]
    public async Task<IActionResult> EditFlagMastOffer(
        [FromBody] PrijsopgaveVlaggenEnMastenDTO offer
    )
    {
        Console.WriteLine($"Incoming data: {System.Text.Json.JsonSerializer.Serialize(offer)}");

        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(ms => ms.Value.Errors.Any())
                .Select(ms => new
                {
                    Field = ms.Key,
                    Errors = ms.Value.Errors.Select(e => e.ErrorMessage).ToList(),
                });

            foreach (var error in errors)
            {
                Console.WriteLine(
                    $"Validation failed for field {error.Field}: {string.Join(", ", error.Errors)}"
                );
            }

            return Json(
                new
                {
                    success = false,
                    message = "Invalid data. Please check the form.",
                    errors,
                }
            );
        }

        try
        {
            offer.Bijzonderheden ??= string.Empty;
            await _offerService.UpdateOffer(offer);

            return Json(new { success = true, message = "Offer updated successfully." });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating offer: {ex.Message}");
            return Json(new { success = false, message = $"Error updating offer: {ex.Message}" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeleteFlagMastOffer(int prijsopgaveId)
    {
        try
        {
            bool result = await _offerService.DeleteOffer(prijsopgaveId);
            if (result)
            {
                return Json(new { success = true, message = "Offer deleted successfully." });
            }
            else
            {
                return Json(new { success = false, message = "Failed to delete offer." });
            }
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = $"Error deleting offer: {ex.Message}" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetOfferDetails(int prijsopgaveId)
    {
        var offer = await _offerService.GetOfferById(prijsopgaveId);
        if (offer == null)
        {
            return NotFound();
        }

        return Json(
            new
            {
                prijsopgaveId = offer.PrijsopgaveId,
                emailAdres = offer.EmailAdres,
                contactpersoon = offer.Contactpersoon,
                bijzonderheden = offer.Bijzonderheden,
                levertijd = offer.Levertijd,
                referentie = offer.Referentie,
                werkenmerId = offer.WerknemerId,
                geprint = offer.Geprint,
                offerteInfo = offer.OfferteInfo,
                klantId = offer.KlantId,
                datumPrijsopgave = offer.DatumPrijsopgave.ToString("yyyy-MM-dd"),
                btw = offer.BTW,
                notities = offer.Notities,
            }
        );
    }

    [HttpGet]
    public async Task<IActionResult> CreatePrintedFlagOffer()
    {
        KlantDTO client = await GetClientFromSessionAsync();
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


        int MaxID = await _prijsopgaveService.GetMaxPrijsopgaveId() + 1;
        List<PrijsopgaveBedrukteVlaggenDTO> offers = await _clientService.GetPrintedOffersAsync(clientId);

        Dictionary<int, List<PrijsopgaveBedrukteVlaggenRegelsDTO>> regelsPerOffer = new();

        foreach (var offer in offers)
        {
            Console.WriteLine($"Offer ID: {offer.PrijsopgaveId}");

            if (offer.PrijsopgaveId != null)
            {
                var regels = await _prijsopgaveService.GetRegelsByPrijsopgaveId(offer.PrijsopgaveId.Value);
                Console.WriteLine($"Offer {offer.PrijsopgaveId.Value} returned {regels.Count} regels");
                regelsPerOffer[offer.PrijsopgaveId.Value] = regels;
                Console.WriteLine($"Aantal offers gevonden: {offers.Count}");
                foreach (var regel in regels)
                {
                    Console.WriteLine($"PrijsopgaveId: {offer.PrijsopgaveId.Value}, RegelId: {regel.PrijsopgaveRegelId}");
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
        KlantDTO client = await GetClientFromSessionAsync();


        if (client?.KlantId == null)
        {

            TempData["ServiceResponse"] = "No client selected. Please search for a client first.";
            return RedirectToAction(nameof(Klanten));
        }
        Console.WriteLine("Si kokot?");



        if (!ModelState.IsValid)
        {
            model.PrintedOffers = await _prijsopgaveService.GetAllOffers(client);
            Console.WriteLine($"Fetched {model.PrintedOffers.Count} PrintedOffers for client.");

            var regelsPerOffer = new Dictionary<int, List<PrijsopgaveBedrukteVlaggenRegelsDTO>>();



            foreach (var offer in model.PrintedOffers)
            {
                if (offer.PrijsopgaveId != null)
                {
                    var regels = await _prijsopgaveService.GetRegelsByPrijsopgaveId(offer.PrijsopgaveId.Value);
                    Console.WriteLine($"Fetched {regels.Count} regels for PrijsopgaveId: {offer.PrijsopgaveId.Value}");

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

                var existing = await _prijsopgaveService.GetOfferById(model.NewPrijsopgave.PrijsopgaveId.Value);
                model.NewRegels.PrijsopgaveId = existing.PrijsopgaveId;
                if (existing.PrijsopgaveId != null)
                {
                    Console.WriteLine("PrijsopgaveId is not null");
                    Console.WriteLine($"PrijsopgaveId: {model.NewRegels.PrijsopgaveId}");

                    if (IsUserAdmin())
                    {

                        await _prijsopgaveService.UpdateOffer(model.NewPrijsopgave);


                        var existingRegels = await _prijsopgaveService.GetRegelsByPrijsopgaveId(existing.PrijsopgaveId.Value);
                        var matchingRegel = existingRegels.FirstOrDefault(r => r.PrijsopgaveId == model.NewRegels.PrijsopgaveId);

                        if (matchingRegel != null)
                        {
                            model.NewRegels.PrijsopgaveRegelId = matchingRegel.PrijsopgaveRegelId;
                            Console.WriteLine($"Matched regel with ID: {model.NewRegels.PrijsopgaveRegelId}");
                        }
                        else
                        {
                            Console.WriteLine("No matching regel found; will not update.");
                            TempData["ServiceResponse"] = "No matching regel found to update.";
                            return RedirectToAction(nameof(CreatePrintedFlagOffer));
                        }

                        await _prijsopgaveService.UpdateRegels(model.NewRegels);
                        TempData["ServiceResponse"] = "Offer updated successfully.";
                    }
                }
                else
                {
                    Console.WriteLine("PrijsopgaveId is null");
                    var createdOffer = await _prijsopgaveService.CreateNewOffer(model.NewPrijsopgave);
                    await _prijsopgaveService.AddRegelToOffer(createdOffer.PrijsopgaveId.Value, model.NewRegels);
                    TempData["ServiceResponse"] = "Offer created successfully.";
                }
            }

            return RedirectToAction(nameof(CreatePrintedFlagOffer));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Error saving reminder: " + ex.Message);
            model.PrintedOffers = await _prijsopgaveService.GetAllOffers(client);
            var regelsPerOffer = new Dictionary<int, List<PrijsopgaveBedrukteVlaggenRegelsDTO>>();
            return View(model);
        }

    }

    [HttpGet]
    public async Task<IActionResult> CreateFlagMastOrder()
    {
        KlantDTO client = await GetClientFromSessionAsync();
        var model = new FlagMastOrdersViewModel();

        if (client?.KlantId != null)
        {
            int werknemerId = 0;
            if (HttpContext.Session.GetString("UserId") != null)
                int.TryParse(HttpContext.Session.GetString("UserId"), out werknemerId);

            WerknemersModel werknemerModel = await _employeeService.GetEmployeeAsync(werknemerId);
            WerknemersDTO werknemer =
                werknemerModel != null ? new WerknemersDTO(werknemerModel) : null;

            var offers = await _offerService.GetAllOffers();
			var orders = await _orderVlaggenMastService.GetAllClientOrders(client.KlantId.Value);
            var employees = await _employeeService.GetAllEmployeesAsync();

            model.AllWerkenemrs = employees;

            int maxOrderId = await _orderVlaggenMastService.GetMaxOrderIdAsync();
            int nextOrderId = maxOrderId + 1;

            model.Client = client;
            model.CurrentWerknemer = werknemer;
            model.ClientOrders = orders;
            model.NextOrderId = nextOrderId;
            model.VlagMastOffers = offers;
			model.CurrentOrder = new OrderVlaggenEnMastenDTO
			{
				KlantId = client.KlantId.Value,
				Orderdatum = DateTime.Today,
				Geprint = "Nee",
				Gefactureerd = "Nee",
				Contactpersoon = werknemer?.Werknemer ?? client.Contactpersoon ?? string.Empty,
				EmailAdres = string.Empty,
				AfleverNaam = client.Naam ?? string.Empty,
				AfleverAdres = client.Adres ?? string.Empty,
				AfleverPostcode = client.Postcode ?? string.Empty,
				AfleverWoonplaats = client.Woonplaats ?? string.Empty,
				AfleverTelefoon = client.Telefoon ?? string.Empty,
				AfleverContactpersoon = client.Contactpersoon ?? string.Empty,
			};
		}
		else
		{
			model.ClientOrders = new List<OrderVlaggenEnMastenDTO>();
			model.CurrentOrder = new OrderVlaggenEnMastenDTO();
		}

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> CreateFlagMastOrder(FlagMastOrdersViewModel model)
    {
        KlantDTO client = await GetClientFromSessionAsync();

        if (client?.KlantId == null)
        {
            TempData["ServiceResponse"] = "No client selected. Please search for a client first.";
            return RedirectToAction(nameof(Klanten));
        }

        model.CurrentOrder.WerknemerId = int.Parse(HttpContext.Session.GetString("UserId"));
        model.CurrentOrder.Afgeleverd = "0";

        try
        {
            if (model.CurrentOrder.OrderId != null)
            {
                bool exists = await _orderVlaggenMastService.OrderExistsAsync(
                    model.CurrentOrder.OrderId
                );

                if (!exists)
                {
                    await _orderVlaggenMastService.CreateFlagMastOrderAsync(model.CurrentOrder);
                    TempData["ServiceResponse"] = "New order created successfully!";
                }
                else
                {
                    if (IsUserAdmin())
                    {
                        bool updated = await _orderVlaggenMastService.UpdateFlagMastOrderAsync(
                            model.CurrentOrder
                        );
                        TempData["ServiceResponse"] = updated
                            ? "Order updated successfully (Admin)!"
                            : "Order update failed (Admin).";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            TempData["ServiceResponse"] = $"An error occurred: {ex.Message}";
        }

        return RedirectToAction(nameof(CreateFlagMastOrder));
    }

    [HttpPost]
    public async Task<IActionResult> AddOfferLine(
        [FromBody] PrijsopgaveVlaggenEnMastenRegelsDTO line
    )
    {
        if (line.PrijsopgaveId == 0)
            return Json(new { success = false, message = "Onbekende prijsopgave." });

        var created = await _offerService.AddOfferLine(line);
        if (created == null)
            return Json(new { success = false, message = "Opslaan mislukt." });

        return Json(new { success = true });
    }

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

        PrintedOrdersViewModel model = new PrintedOrdersViewModel { PrintedOrders = orders };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> RentingContract()
    {
        KlantDTO client = await GetClientFromSessionAsync();

        if (client?.KlantId == null)
        {
            return View(
                new HuurcontractViewModel
                {
                    AllContracts = new List<HuurcontractDTO>(),
                    NewContract = new HuurcontractDTO(),
                    MaxId = await _contractService.GetMaxContractIdAsync() + 1,
                }
            );
        }

        int maxID = await _contractService.GetMaxContractIdAsync() + 1;
        var contracts = await _contractService.GetContractsByClientIdAsync(client.KlantId.Value);
        var employees = await _employeeService.GetAllEmployeesAsync();
        var model = new HuurcontractViewModel
        {
            AllContracts = contracts,
            NewContract = new HuurcontractDTO(),
            MaxId = maxID,
            AllEmployees = employees,
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateContract(HuurcontractViewModel model)
    {
        KlantDTO client = await GetClientFromSessionAsync();

        if (client?.KlantId == null)
        {
            TempData["ServiceResponse"] = "No client selected. Please search for a client first.";
            return RedirectToAction(nameof(Klanten));
        }

        if (!ModelState.IsValid)
        {
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine("Model error: " + error.ErrorMessage);
            }
            model.AllContracts = await _contractService.GetContractsByClientIdAsync(
                client.KlantId.Value
            );
            model.AllEmployees = await _employeeService.GetAllEmployeesAsync();
            return View("RentingContract", model);
        }

        model.NewContract.KlantId = client.KlantId;
        /* model.NewContract.WerknemerId = int.Parse(HttpContext.Session.GetString("UserId")); */
        int maxID = await _contractService.GetMaxContractIdAsync() + 1;

        if (model.NewContract.HuurcontractId < maxID)
        {
            int id = model.NewContract.HuurcontractId.Value;

            // Existing contract - update
            var existing = await _contractService.GetContractAsync(id);
            if (existing != null)
            {
                await _contractService.UpdateContractAsync(model.NewContract);
                TempData["ServiceResponse"] = "Contract successfully updated.";
            }
        }
        else
        {
            // New contract - create
            await _contractService.CreateContractAsync(model.NewContract);
            TempData["ServiceResponse"] = "Contract successfully created.";
        }

        return RedirectToAction(nameof(RentingContract));
    }

    [HttpGet]
    public IActionResult CreateInvoice() => View();

    [HttpGet]
    public async Task<IActionResult> CreateReminder()
    {
        KlantDTO client = await GetClientFromSessionAsync();

        var model = new HerrineringViewModel();

        if (client?.KlantId != null)
        {
            var factuur = await _herinneringService.GetFactuurByKlantIdAsync(client.KlantId.Value);
            var factuurherinering = await _herinneringService.GetAllHerinneringFactuurAsync();
            int MaxID = await _herinneringService.GetMaxReminderId() + 1;
            var reminders = await _herinneringService.GetRemindersForClient(client);
            model = new HerrineringViewModel
            {
                AllReminders = reminders,
                NewReminder = new HerinneringDTO(),
                MaxId = MaxID,
                AllFactuurs = factuur,
                AllHerinneringFactuur = factuurherinering,
            };
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateReminder(HerrineringViewModel model)
    {
        KlantDTO client = await GetClientFromSessionAsync();

        if (client?.KlantId == null)
        {
            TempData["ServiceResponse"] = "No client selected. Please search for a client first.";
            return RedirectToAction(nameof(Klanten));
        }

        //if (!ModelState.IsValid)
        //{
        //	model.AllReminders = await _herinneringService.GetRemindersForClient(client);
        //	return View(model);
        //}

        model.NewReminder.KlantId = client.KlantId;
        model.NewReminder.WerknemerId = int.Parse(HttpContext.Session.GetString("UserId"));

        try
        {
            if (model.NewReminder.HerinneringId != null)
            {
                var existing = await _herinneringService.GetReminderById(
                    model.NewReminder.HerinneringId.Value
                );
                if (existing.HerinneringId != null)
                {
                    if (IsUserAdmin())
                    {
                        await _herinneringService.UpdateReminder(model.NewReminder);
                        TempData["ServiceResponse"] = "Reminder updated successfully.";
                    }
                }
                else
                {
                    await _herinneringService.CreateNewReminder(model.NewReminder);
                    TempData["ServiceResponse"] = "Reminder created successfully.";
                    if (model.SelectedFactuurIds != null && model.SelectedFactuurIds.Any())
                    {
                        await _herinneringService.AddHerinneringFacturenAsync(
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

    private bool IsUserAdmin()
    {
        var isAdminString = HttpContext.Session.GetString("IsAdmin");
        return bool.TryParse(isAdminString, out bool isAdmin) && isAdmin;
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }

    [HttpPost]
    public async Task<IActionResult> SendTestEmail()
    {
        try
        {
            await _emailService.SendEmailAsync(
                "aleyna111hasanova@gmail.com",
                " God did",
                "<p>Test.</p>"
            );

            TempData["Message"] = "Test email sent successfully!";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "? Email sending failed");
            TempData["Message"] = "Failed to send email: " + ex.Message;
        }

        return RedirectToAction("CreatePrintedFlagOffer");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendOfferEmail(
        int selectedOfferId,
        string pdfKind,
        int bedrukteOfferId,
        int selectedFlagAndMastOrderId,
        int selectedPrintedFlagOrderId,
        int selectedPrintedFlagOrder,
        int selectedContractId,
        int selectedFactuurId,
        int selectedReminderId
    )
    {
        try
        {
            var klantDto = await GetClientFromSessionAsync();
            if (klantDto == null)
            {
                TempData["Message"] = "Geen klant geselecteerd.";
                return RedirectToAction("CreatePrintedFlagOffer");
            }
            var klantModel = new KlantModel
            {
                KlantId = klantDto.KlantId,
                Naam = klantDto.Naam,
                Adres = klantDto.Adres,
                Woonplaats = klantDto.Woonplaats,
                Postcode = klantDto.Postcode,
                Telefoon = klantDto.Telefoon,
                Fax = klantDto.Fax,
                EmailAdres = klantDto.EmailAdres,
                Contactpersoon = klantDto.Contactpersoon,
                BTWnummer = klantDto.BTWnummer,
                Notities = klantDto.Notities,
                Debiteurnummer = klantDto.Debiteurnummer,
                FactuurNaam = klantDto.FactuurNaam,
                FactuurAdres = klantDto.FactuurAdres,
                FactuurWoonplaats = klantDto.FactuurWoonplaats,
                FactuurPostcode = klantDto.FactuurPostcode,
                FactuurContactpersoon = klantDto.FactuurContactpersoon,
                NotitiesContactpersoon = klantDto.NotitiesContactpersoon,
                GevondenIn = klantDto.GevondenIn,
                FactuurEmail = klantDto.FactuurEmail,
                Geblokkeerd = klantDto.Geblokkeerd,
            };

            List<byte[]> rawPdfs;
            switch (pdfKind)
            {
                case "FlagAndMastOffer":
                    {
                        var offer = await _offerService.GetOfferById(selectedOfferId, true);
                        var regelsDtos = await _offerService.GetAllOfferRulesAsync(selectedOfferId);
                        var regelsModels = regelsDtos
                            .Select(dto => new PrijsopgaveVlaggenEnMastenRegelsModel
                            {
                                PrijsopgaveRegelId = dto.PrijsopgaveRegelId,
                                PrijsopgaveId = dto.PrijsopgaveId,
                                Hoeveelheid = dto.Hoeveelheid,
                                Prijs = dto.Prijs,
                                Artikelnummer = dto.Artikelnummer,
                                Omschrijving = dto.Omschrijving,
                                Inkoopprijs = dto.Inkoopprijs,
                                Sorteervolgorde = dto.Sorteervolgorde,
                            })
                            .ToList();
                        rawPdfs = new[]
                        {
                            _pdfService.PrijsopgaveVlaggenEnMastenToPDF(
                                klantModel,
                                offer,
                                regelsModels
                            ),
                        }.ToList();
                    }
                    break;

                case "PrintedFlagOffers":
                    {
                        var offer = await _bedrukteVlaggen.GetOfferById(bedrukteOfferId);
                        /* var regelsDto = await _bedrukteVlaggen.GetPrintedOfferRules( */
                        /*     bedrukteOfferId */
                        /* ); */
                        /* var regelsModels = regelsDto */
                        /*     .Select(dto => new PrijsopgaveBedrukteVlaggenRegelsModel */
                        /*     { */
                        /*         PrijsopgaveRegelId = dto.PrijsopgaveRegelId, */
                        /*         PrijsopgaveId = dto.PrijsopgaveId, */
                        /*         Formaat = dto.Formaat, */
                        /*         Type = dto.Type, */
                        /*         Kleuren = dto.Kleuren, */
                        /*         Hoeveelheid = dto.Hoeveelheid, */
                        /*         Prijs = dto.Prijs, // make sure your property names line up */
                        /*         Inkoopprijs = dto.Inkoopprijs, */
                        /*     }) */
                        /*     .ToList(); */
                        /* rawPdfs = new[] */
                        /* { */
                        /*     _pdfService.PrijsopgaveBedrukteVlaggenToPDF( */
                        /*         klantModel, */
                        /*         offer, */
                        /*         regelsModels */
                        /*     ), */
                        /* }.ToList(); */
                    }
                    break;

                case "FlagAndMastOrders":
                    {
                        var orderDto = await _orderService.GetOrderById(selectedFlagAndMastOrderId);
                        var regelsDto = await _orderService.GetOrderBedrukteVlaggenRows(
                            selectedFlagAndMastOrderId
                        );
                        var orderModel = new OrderVlaggenEnMastenModel
                        {
                            OrderId = orderDto.OrderId,
                            Ordernummer = orderDto.Ordernummer,
                            Orderdatum = orderDto.Orderdatum,
                            Afleverdatum = orderDto.Afleverdatum,
                            KlantId = orderDto.KlantId,
                            Betaling = orderDto.Betaling,
                            Bevestiging = orderDto.Bevestiging,
                            PrijsopgaveId = orderDto.PrijsopgaveId,
                            BTW = orderDto.BTW,
                            Bijzonderheden = orderDto.Bijzonderheden,
                            Notities = orderDto.Notities,
                            Geprint = orderDto.Geprint,
                            Afgeleverd = orderDto.Afgeleverd,
                            Gefactureerd = orderDto.Gefactureerd,
                            AfleverAdres = orderDto.AfleverAdres,
                            AfleverWoonplaats = orderDto.AfleverWoonplaats,
                            AfleverPostcode = orderDto.AfleverPostcode,
                            AfleverContactpersoon = orderDto.AfleverContactpersoon,
                            AfleverTelefoon = orderDto.AfleverTelefoon,
                            AfleverNaam = orderDto.AfleverNaam,
                            WerknemerId = orderDto.WerknemerId,
                            EmailAdres = orderDto.EmailAdres,
                            Contactpersoon = orderDto.Contactpersoon,
                        };

                        var regelsModels = regelsDto
                            .Select(dto => new OrderVlaggenEnMastenRegelsModel
                            {
                                OrderRegelId = dto.OrderRegelId,
                                OrderId = dto.OrderId,
                                Artikelnummer = dto.Artikelnummer,
                                Omschrijving = dto.Omschrijving,
                                Hoeveelheid = dto.Hoeveelheid,
                                Prijs = dto.Prijs,
                                Inkoopprijs = dto.Inkoopprijs,
                                Notities = dto.Notities,
                                Sorteervolgorde = dto.Sorteervolgorde,
                            })
                            .ToList();

                        rawPdfs = _pdfService.OrderVlaggenEnMastenToPDF(
                            klantModel,
                            orderModel,
                            regelsModels
                        );
                    }
                    break;

                case "PrintedFlagOrders":
                    {
                        var orderDto = await _orderBedrukteVlaggen.GetPrintedFlagOrderById(
                            selectedPrintedFlagOrderId
                        );
                        var regelsDto = await _orderBedrukteVlaggen.GetOrderBedrukteVlaggenRows(
                            selectedPrintedFlagOrderId
                        );
                        var orderModel = new OrderBedrukteVlaggenModel
                        {
                            OrderId = orderDto.OrderId ?? 0,
                            Ordernummer = orderDto.Ordernummer,
                            Orderdatum = orderDto.Orderdatum ?? default,
                            Afleverdatum = orderDto.Afleverdatum ?? default,
                            Produktiedatum = orderDto.Produktiedatum ?? default,
                            KlantId = orderDto.KlantId ?? 0,
                            LeverancierId = orderDto.LeverancierId ?? 0,
                            NaamVlag = orderDto.NaamVlag,
                            Materiaal = orderDto.Materiaal,
                            Afwerking = orderDto.Afwerking,
                            Betaling = orderDto.Betaling,
                            Bevestiging = orderDto.Bevestiging,
                            Verpakking = orderDto.Verpakking,
                            Beeldmateriaal = orderDto.Beeldmateriaal,
                            PrijsopgaveId = orderDto.PrijsopgaveId ?? 0,
                            HerhaalOrderId = orderDto.HerhaalOrderId,
                            Notities = orderDto.Notities,
                            NotitiesInkoop = orderDto.NotitiesInkoop,
                            Bijzonderheden = orderDto.Bijzonderheden,
                            Geprint = orderDto.Geprint,
                            ProduktieKlaar = orderDto.ProduktieKlaar,
                            Afgeleverd = orderDto.Afgeleverd,
                            Gefactureerd = orderDto.Gefactureerd,
                            WerknemerId = orderDto.WerknemerId ?? 0,
                            LokatieVlag = orderDto.LokatieVlag,
                            Label = orderDto.Label,
                            Levering = orderDto.Levering,
                            Sticker = orderDto.Sticker,
                            EmailAdres = orderDto.EmailAdres,
                            Contactpersoon = orderDto.Contactpersoon,
                        };

                        var regelsModels = regelsDto
                            .Select(dto => new OrderBedrukteVlaggenRegelsModel
                            {
                                OrderRegelId = dto.OrderRegelId,
                                OrderId = dto.OrderId,
                                Formaat = dto.Formaat,
                                Type = dto.Type,
                                Kleuren = dto.Kleuren,
                                Afbeelding = dto.Afbeelding,
                                Hoeveelheid = dto.Hoeveelheid,
                                Prijs = dto.Prijs,
                                Inkoopprijs = dto.Inkoopprijs,
                                BTW = dto.BTW,
                                Notities = dto.Notities,
                                ExtraLevering = dto.ExtraLevering,
                                ExtraLeveringPrijs = dto.ExtraLeveringPrijs,
                            })
                            .ToList();
                        rawPdfs = _pdfService.OrderBedrukteVlaggenToPDF(
                            klantModel,
                            orderModel,
                            regelsModels
                        );
                    }
                    break;

                case "RentingContract":
                    {
                        var contractDto = await _huurcontractService.GetContractAsync(
                            selectedContractId
                        );
                        /* var regelsDto = await _huurcontractService.GetContractRegelsAsync( */
                        /*     selectedContractId */
                        /* ); */

                        var contractModel = new HuurcontractModel
                        {
                            HuurcontractId = contractDto.HuurcontractId ?? 0,
                            KlantId = contractDto.KlantId ?? 0,
                            HurenVanaf = contractDto.HurenVanaf,
                            HurenTot = contractDto.HurenTot,
                            Orderdatum = contractDto.Orderdatum,
                            Acceptatie = contractDto.Acceptatie,
                            BTW = contractDto.BTW ?? 0,
                            Betaling = contractDto.Betaling,
                            Bijzonderheden = contractDto.Bijzonderheden,
                            Notities = contractDto.Notities,
                            Geprint = contractDto.Geprint ?? false,
                            Afgeleverd = contractDto.Afgeleverd,
                            Gefactureerd = contractDto.Gefactureerd,
                            AfleverAdres = contractDto.AfleverAdres,
                            AfleverWoonplaats = contractDto.AfleverWoonplaats,
                            AfleverContactpersoon = contractDto.AfleverContactpersoon,
                            AfleverTelefoon = contractDto.AfleverTelefoon,
                            AfleverNaam = contractDto.AfleverNaam,
                            OfferteInfo = contractDto.OfferteInfo,
                            WerknemerId = contractDto.WerknemerId ?? 0,
                            EmailAdres = contractDto.EmailAdres,
                            ContactPersoon = contractDto.ContactPersoon,
                        };

                        /* var regelsModels = regelsDto */
                        /*     .Select(dto => new HuurcontractRegelsModel */
                        /*     { */
                        /*         HuurcontractRegelId = dto.HuurcontractRegelId ?? 0, */
                        /*         HuurcontractId = dto.HuurcontractId ?? 0, */
                        /*         Artikelnummer = dto.Artikelnummer, */
                        /*         Omschrijving = dto.Omschrijving, */
                        /*         Hoeveelheid = dto.Hoeveelheid ?? 0, */
                        /*         Prijs = dto.Prijs ?? 0, */
                        /*         Notities = dto.Notities, */
                        /*         Sorteervolgorde = dto.Sorteervolgorde ?? 0, */
                        /*     }) */
                        /*     .ToList(); */
                        /* rawPdfs = new[] */
                        /* { */
                        /*     _pdfService.HuurContractToPDF(klantModel, contractModel, regelsModels), */
                        /* }.ToList(); */
                    }
                    break;

                case "Invoice":
                    {
                        var factuurDto = await _factuurService.GetFactuurByIdAsync(
                            selectedFactuurId
                        );
                        var regelsDto = await _factuurService.GetFactuurRegelsAsync(
                            selectedFactuurId
                        );
                        var factuurModel = new FactuurModel
                        {
                            FactuurId = factuurDto.FactuurId ?? 0,
                            Factuurnummer = factuurDto.Factuurnummer ?? 0,
                            Order = factuurDto.Order ?? 0,
                            Huurcontract = factuurDto.Huurcontract ?? 0,
                            KlantId = factuurDto.KlantId ?? 0,
                            Factuurdatum = factuurDto.Factuurdatum ?? default,
                            Vervaldatum = factuurDto.Vervaldatum ?? default,
                            Betaling = factuurDto.Betaling ?? string.Empty,
                            BTW = factuurDto.BTW ?? 0,
                            Geprint = factuurDto.Geprint ?? false,
                            DigitaalGeprint = factuurDto.DigitaalGeprint ?? false,
                            FactuurAdres = factuurDto.FactuurAdres ?? string.Empty,
                            FactuurWoonplaats = factuurDto.FactuurWoonplaats ?? string.Empty,
                            FactuurPostcode = factuurDto.FactuurPostcode ?? string.Empty,
                            FactuurContactpersoon =
                                factuurDto.FactuurContactpersoon ?? string.Empty,
                            FactuurNaam = factuurDto.FactuurNaam ?? string.Empty,
                            FactuurReferentie = factuurDto.FactuurReferentie ?? string.Empty,
                            FactuurText = factuurDto.FactuurText ?? string.Empty,
                            Betaald = factuurDto.Betaald ?? false,
                            OpenstaandBedrag = factuurDto.OpenstaandBedrag,
                            EmailAdres = factuurDto.EmailAdres ?? string.Empty,
                            Contactpersoon = factuurDto.Contactpersoon ?? string.Empty,
                            BTWnummer = factuurDto.BTWnummer ?? string.Empty,
                            Verstuurd = factuurDto.Verstuurd ?? false,
                        };

                        // 3) map each FactuurRegelsDTO → FactuurRegelsModel
                        var regelsModels = regelsDto
                            .Select(dto => new FactuurRegelsModel
                            {
                                FactuurregelId = dto.FactuurregelId ?? 0,
                                FactuurId = dto.FactuurId ?? 0,
                                Artikelnummer = dto.Artikelnummer ?? string.Empty,
                                Hoeveelheid = dto.Hoeveelheid ?? 0,
                                Omschrijving = dto.Omschrijving ?? string.Empty,
                                Prijs = dto.Prijs ?? 0,
                                Sorteervolgorde = dto.Sorteervolgorde ?? 0,
                            })
                            .ToList();

                        // 4) generate the PDF
                        var pdfBytes = _pdfService.FactuurToPDF(
                            klantModel,
                            factuurModel,
                            regelsModels
                        );

                        // 5) collect into your rawPdfs list
                        rawPdfs = new List<byte[]> { pdfBytes };
                    }
                    break;

                case "Reminder":
                    {
                        var dto = await _herinneringService.GetReminderById(selectedReminderId);
                        var model = new HerinneringModel
                        {
                            HerinneringId = dto.HerinneringId ?? 0,
                            KlantId = dto.KlantId ?? 0,
                            BriefTerAttentieVan = dto.BriefTerAttentieVan,
                            Herinneringdatum = dto.Herinneringdatum,
                            Onderwerp = dto.Onderwerp,
                            HerinneringText = dto.HerinneringText,
                            WerknemerId = dto.WerknemerId ?? 0,
                            FactuurAdres = dto.FactuurAdres,
                            FactuurWoonplaats = dto.FactuurWoonplaats,
                            FactuurPostcode = dto.FactuurPostcode,
                            FactuurNaam = dto.FactuurNaam,
                            EmailAdres = dto.EmailAdres,
                        };

                        // 3) call your PDF‐service
                        rawPdfs = new[]
                        {
                            _pdfService.HerinneringToPDF(klantModel, model),
                        }.ToList();
                    }
                    break;

                default:
                    TempData["Message"] = "Onbekend document‐type.";
                    return RedirectToAction("CreatePrintedFlagOffer");
            }

            /* var attachments = rawPdfs */
            /*     .Select( */
            /*         (bytes, idx) => */
            /*             new EmailAttachmentDto */
            /*             { */
            /*                 FileName = $"{pdfKind}_{selectedOfferId}_{idx + 1}.pdf", */
            /*                 Content = bytes, */
            /*                 ContentType = "application/pdf", */
            /*             } */
            /*     ) */
            /*     .ToArray(); */

            /* await _emailService.SendEmailAsync( */
            /*     to: klantDto.EmailAdres, */
            /*     subject: "Uw prijsopgave", */
            /*     body: "<p>Beste klant, in de bijlage vindt u uw document(en).</p>", */
            /*     attachments: attachments */
            /* ); */

            TempData["Message"] = "Document per e-mail succesvol verzonden!";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fout bij e-mailen van document");
            TempData["Message"] = "E-mail verzenden mislukt: " + ex.Message;
        }

        return RedirectToAction("CreatePrintedFlagOffer");
    }
>>>>>>> AtosEvidenFlags.Presentation/Controllers/KlantenController.cs
}
