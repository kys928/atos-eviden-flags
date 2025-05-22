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
    private readonly IEmailService _emailService;
    private readonly PDFService _pdfService;

    public KlantenController(
        ILogger<KlantenController> logger,
        IKlantenService clientService,
        IOfferteVlagMastService offerService, IEmailService emailService, PDFService pdfService
    )
    {
        _logger = logger;
        _clientService = clientService;
        _emailService = emailService;
        _offerService = offerService;
        _pdfService = pdfService;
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

    //[AllowAnonymous]
    [HttpGet]
    public IActionResult CreateReminder() => View();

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
    [AllowAnonymous]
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
    public async Task<IActionResult> SendOfferEmail()
    {
        try
        {
            var klantDto = await GetClientFromSessionAsync();
            if (klantDto == null)
            {
                TempData["Message"] = "Geen klant geselecteerd.";
                return RedirectToAction("CreatePrintedFlagOffer");
            }

            // 2) Get the specific offer DTO and its articles
            //    (you’ll need an ID or the “latest” offer – adjust as needed)
            var offerDto = await _offerService.GetOfferByClientAsync(klantDto.KlantId.Value);
            var artikelenDto = await _offerService.GetOfferArticlesAsync(offerDto.OfferteId);

            // 3) Map to your PDFService models
            var klantModel = new KlantModel
            {
                Naam = klantDto.Naam,
                Adres = klantDto.Adres,
                Postcode = klantDto.Postcode,
                Woonplaats = klantDto.Woonplaats,
                Telefoon = klantDto.Telefoon,
                Contactpersoon = klantDto.Contactpersoon
            };

            var prijsModel = new PrijsopgaveVlaggenEnMastenModel
            {
                BTW = offerDto.BTW,
                DatumPrijsopgave = offerDto.DatumPrijsopgave,
                Notities = offerDto.Notities,
                Referentie = offerDto.Referentie,
                Levertijd = offerDto.Levertijd
            };

            var artikelModels = artikelenDto.Select(a => new ArtikelModel
            {
                Aantal = a.Aantal,
                Omschrijving = a.Omschrijving,
                Prijs = a.Prijs
            }).ToList();

            // 4) Generate the PDF bytes
            byte[] pdfBytes = _pdfService
                .PrijsopgaveVlaggenEnMastenToPDF(klantModel, prijsModel, artikelModels);

            // 5) Build attachment (with .pdf extension!)
            var attachment = new EmailAttachmentDto
            {
                FileName = $"Offerte_{offerDto.OfferteId}.pdf",
                Content = pdfBytes,
                ContentType = "application/pdf"
            };

            // 6) Send it
            await _emailService.SendEmailAsync(
                to: klantDto.EmailAdres,
                subject: "Uw prijsopgave",
                body: "<p>Beste klant, in de bijlage vindt u uw prijsopgave.</p>",
                attachments: new[] { attachment }
            );

            TempData["Message"] = "Offerte per e-mail succesvol verzonden!";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fout bij e-mailen van offerte");
            TempData["Message"] = "E-mail verzenden mislukt: " + ex.Message;
        }

    return RedirectToAction("CreatePrintedFlagOffer");
        
    }
}
