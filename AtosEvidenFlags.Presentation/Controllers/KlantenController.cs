using System.Diagnostics;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.BLL.Services;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.Presentation.Filters;
using AtosEvidenFlags.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

[SessionAuthorize]
public class KlantenController : Controller
{
    private readonly ILogger<KlantenController> _logger;
    private readonly IKlantenService _clientService;
    private readonly IOfferteVlagMastService _offerService;
    private readonly IEmailService _emailService;
    private readonly PDFService _pdfService;
    private readonly IHerrinneringService _herinneringService;
	private readonly IEmployeeService _employeeService;
    private readonly ILeverancierService _leverancierService;
    private readonly IOrderBedrukteVlaggenRegelsService _orderBedrukteVlaggenRegelsService;
    private readonly IPrijsopgaveBedrukteVlaggenService _offerBedrukteVlaggenRegelsService;
    private readonly IPrijsopgaveBedrukteVlaggenRegelsService _offerRows;
    private readonly IOrderBedrukteVlaggenService _orderbedruktevlaggenservice;

    public KlantenController(
        ILogger<KlantenController> logger,
        IKlantenService clientService,
        IOfferteVlagMastService offerService,
        IPDFService pdfService,
        IEmailService emailService,
        IHerrinneringService herinneringService,
        IEmployeeService employeeService,
        ILeverancierService leverancier,
        IOrderBedrukteVlaggenRegelsService orderregels,
        IPrijsopgaveBedrukteVlaggenService offerBedrukteVlaggenRegelsService,
        IPrijsopgaveBedrukteVlaggenRegelsService offerrows,
        IOrderBedrukteVlaggenService orderbedruktevlaggenservice
    )
    {
        _logger = logger;
        _clientService = clientService;
        _emailService = emailService;
        _offerService = offerService;
		_herinneringService = herinneringService;
		_employeeService = employeeService;
        _leverancierService = leverancier;
        _orderBedrukteVlaggenRegelsService = orderregels;
        _offerBedrukteVlaggenRegelsService = offerBedrukteVlaggenRegelsService;
        _offerRows = offerrows;
        _orderbedruktevlaggenservice = orderbedruktevlaggenservice;
	}

    [HttpGet]
    public async Task<IActionResult> Klanten()
    {
        var model = new KlantenViewModel { Client = await GetClientFromSessionAsync(), AllClients = await _clientService.GetAllClients() };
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
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            model.NewOffer.Template = "";
            model.NewOffer.OfferteInfo = "";
            model.NewOffer.Bijzonderheden = "";
            model.NewOffer.Referentie = "";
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

        // Pass the selected offer and all offers to the view model
        var model = new FlagMastOffersViewModel
        {
            FlagMastOffers = allOffers,
            SelectedOffer = offer,
            NewOffer = new PrijsopgaveVlaggenEnMastenDTO(),
        };

        return View("CreateFlagMastOffer", model);
    }

    [HttpPost]
    public async Task<IActionResult> EditFlagMastOffer(int prijsopgaveId)
    {
        var offer = await _offerService.GetOfferById(prijsopgaveId);

        if (offer == null)
        {
            TempData["Error"] = "Offer not found.";
            return RedirectToAction("CreateFlagMastOffer");
        }

        var allOffers = await _offerService.GetAllOffers();

        var model = new FlagMastOffersViewModel
        {
            FlagMastOffers = allOffers,
            SelectedOffer = offer,
        };

        // Pass the model back to the view with the modal open
        ViewData["OpenEditModal"] = true;
        return View("CreateFlagMastOffer", model);
    }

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

        PrintedOffersViewModel model = new PrintedOffersViewModel { PrintedOffers = offers };

        return View(model);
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
        List<KlantDTO> klanten = await _clientService.GetAllClients();
        List<LeverancierDTO> levers = await _leverancierService.GetAllLeveranciers();
        List<OrderBedrukteVlaggenRegelsDTO> rows = await _orderBedrukteVlaggenRegelsService.GetAllRows();
        List<PrijsopgaveBedrukteVlaggenDTO> prijsopgaven = await _offerBedrukteVlaggenRegelsService.GetAllOffers();
        List<PrijsopgaveBedrukteVlaggenDTO> filteredopgaven = prijsopgaven.Where(x => x.KlantId == clientId).ToList();
        List<PrijsopgaveBedrukteVlaggenRegelsDTO> prijsrows = await _offerRows.GetAllRows();
        List<WerknemersDTO> emps = (await _employeeService.GetAllEmployeesAsync()).ToList();


        PrintedOrdersViewModel model = new();
        if (client != null)
        {
            model = new PrintedOrdersViewModel(klanten, orders, levers, rows, filteredopgaven, prijsrows, emps, client);
        }
        else {
            model = new PrintedOrdersViewModel(klanten, orders, levers, rows, filteredopgaven, prijsrows, emps);
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult RentingContract() => View();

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
		model.NewReminder.WerknemerId = int.Parse(HttpContext.Session.GetString("UserId"));

		try
		{
			if (model.NewReminder.HerinneringId != null)
			{
				var existing = await _herinneringService.GetReminderById(model.NewReminder.HerinneringId.Value);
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

    [HttpPost]
    public async Task<IActionResult> UpdateOrderPrintedFlag(
    #region 500 parameters
        string? EmailAdres,
        string? Contactpersoon,
        int Order,
        string? NaamVlag,
        decimal Prijsopgave,
        string? Bevestiging,
        int Herhaalorder,
        string? Materiaal,
        string? Ordernummer,
        string? Betaling,
        DateTime OrderDatum,
        int Leverancier,
        DateTime ProductieKlaar,
        string? Verpakking,
        DateTime AfleverDatum,
        string? Beeldmateriaal,
        string? Afwerking,
        string? Referentie,
        string? NotitiesInkoop,
        string? ExtraInfoOrderbon,
        int klantId,
        string? Labels,
        string? Levering,
        int Regel,
        string? Kleuren,
        string? Formaat,
        string? Afbeelding,
        string? Type,
        int Hoeveelheid,
        decimal Prijs,
        decimal Btw,
        decimal ExtraLevering,
        string? ExtraLeveringInfo,
        decimal Inkoopprijs,
        string? OpmerkingBevestiging
    #endregion
        )

    {
        #region Nullable bullshit
        EmailAdres ??= "";
        Contactpersoon ??= "";
        NaamVlag ??= "";
        Bevestiging ??= "";
        Materiaal ??= "";
        Ordernummer ??= "";
        Betaling ??= "";
        Verpakking ??= "";
        Beeldmateriaal ??= "";
        Afwerking ??= "";
        Referentie ??= "";
        NotitiesInkoop ??= "";
        ExtraInfoOrderbon ??= "";
        Labels ??= "";
        Levering ??= "";
        Kleuren ??= "";
        Formaat ??= "";
        Afbeelding ??= "";
        Type ??= "";
        ExtraLeveringInfo ??= "";
        OpmerkingBevestiging ??= "";
        #endregion

        Console.WriteLine(klantId);
        var allorders = await _orderbedruktevlaggenservice.GetAllPrintedOrders();
        var allleveranciers = await _leverancierService.GetAllLeveranciers();

        bool alreadyExists = allorders.Any(x => x.OrderId == Order);

        if (alreadyExists)
        {
            OrderBedrukteVlaggenModel model = new()
            {
                OrderId = Order,
                EmailAdres = EmailAdres,
                Contactpersoon = Contactpersoon,
                NaamVlag = NaamVlag,
                PrijsopgaveId = (int?)Prijsopgave,
                Bevestiging = Bevestiging,
                HerhaalOrderId = Herhaalorder,
                Materiaal = Materiaal,
                Ordernummer = Ordernummer,
                Betaling = Betaling,
                Orderdatum = OrderDatum,
                LeverancierId = Leverancier,
                Produktiedatum = ProductieKlaar,
                Verpakking = Verpakking,
                Afleverdatum = AfleverDatum,
                Beeldmateriaal = Beeldmateriaal,
                Afwerking = Afwerking,
                NotitiesInkoop = NotitiesInkoop,
                Notities = ExtraInfoOrderbon,
                KlantId = klantId,
                Label = Labels,
                Levering = Levering,
                LokatieVlag = Kleuren,
                Gefactureerd = Formaat,
                Bijzonderheden = OpmerkingBevestiging,
                Referentie = Referentie
            };
            OrderBedrukteVlaggenRegelsModel regel = new()
            {
                OrderRegelId = Regel,
                OrderId = model.OrderId ?? 0,
                Afbeelding = Afbeelding,
                Type = Type,
                Hoeveelheid = Hoeveelheid,
                Prijs = Prijs,
                BTW = (double)Btw,
                ExtraLeveringPrijs = ExtraLevering,
                ExtraLevering = ExtraLeveringInfo,
                Inkoopprijs = Inkoopprijs,
            };
            await _orderbedruktevlaggenservice.UpdateOrderAsync(model);
            await _orderBedrukteVlaggenRegelsService.UpdateRowAsync(regel);
        }
        else {
            OrderBedrukteVlaggenModel model = new()
            {
                EmailAdres = EmailAdres,
                Contactpersoon = Contactpersoon,
                NaamVlag = NaamVlag,
                PrijsopgaveId = (int?)Prijsopgave,
                Bevestiging = Bevestiging,
                HerhaalOrderId = Herhaalorder,
                Materiaal = Materiaal,
                Ordernummer = Ordernummer,
                Betaling = Betaling,
                Orderdatum = OrderDatum,
                LeverancierId = Leverancier,
                Produktiedatum = ProductieKlaar,
                Verpakking = Verpakking,
                Afleverdatum = AfleverDatum,
                Beeldmateriaal = Beeldmateriaal,
                Afwerking = Afwerking,
                NotitiesInkoop = NotitiesInkoop,
                Notities = ExtraInfoOrderbon,
                KlantId = klantId,
                Label = Labels,
                Levering = Levering,
                LokatieVlag = Kleuren,
                Gefactureerd = Formaat,
                Bijzonderheden = OpmerkingBevestiging,
                Referentie = Referentie
            };
            OrderBedrukteVlaggenRegelsModel regel = new() {
                OrderId = Order,
                Afbeelding = Afbeelding,
                Type = Type,
                Hoeveelheid = Hoeveelheid,
                Prijs = Prijs,
                BTW = (double)Btw,
                ExtraLeveringPrijs = ExtraLevering,
                ExtraLevering = ExtraLeveringInfo,
                Inkoopprijs = Inkoopprijs,
            };
            await _orderbedruktevlaggenservice.AddOrderAsync(model);
            await _orderBedrukteVlaggenRegelsService.AddRowAsync(regel);
        }
        return RedirectToAction("CreatePrintedFlagOrder");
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
}
