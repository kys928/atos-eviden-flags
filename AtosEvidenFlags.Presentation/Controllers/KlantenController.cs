using System.Diagnostics;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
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
    private readonly IPDFService _pdfService;
    private readonly IOrderVlaggenMastService _orderService;

    public KlantenController(
        ILogger<KlantenController> logger,
        IKlantenService clientService,
        IOfferteVlagMastService offerService,
        IPDFService pdfService,
        IEmailService emailService,
        IOrderVlaggenMastService orderService
    )
    {
        _logger = logger;
        _clientService = clientService;
        _emailService = emailService;
        _pdfService = pdfService;
        _offerService = offerService;
        _orderService = orderService;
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
                "rushen34@icloud.com", 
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
    public async Task<IActionResult> SendOfferEmail(int selectedOfferId, int selectedPrintedFlagId, string pdfKind)
    {
        Console.WriteLine(selectedOfferId.ToString());
        try
        {
            var klantDto = await GetClientFromSessionAsync();
            if (klantDto == null)
            {
                TempData["Message"] = "Geen klant geselecteerd.";
                return RedirectToAction("CreatePrintedFlagOffer");
            }
            //pdf1
            PrijsopgaveVlaggenEnMastenModel offerModel = await _offerService.GetOfferById(selectedOfferId, true);
            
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
                Geblokkeerd = klantDto.Geblokkeerd
            };
            var regels = await _offerService.GetAllOfferRows(selectedOfferId);

            //pdf2
            PrijsopgaveBedrukteVlaggenModel prijsopgave = await _offerService.GetPrintedFlagById(selectedPrintedFlagId, true);
            var bedruktevlagenRegels = await _offerService.GetPrintedFlagRows(selectedPrintedFlagId);
            // expects List<PrijsopgaveBedrukteVlaggenRegelsModel> regels
            byte[] pdfBytes;
            if(pdfKind == "CreateFlagMastOffer")
            {
                pdfBytes = _pdfService
                .PrijsopgaveVlaggenEnMastenToPDF(klantModel, offerModel, regels);
            }
            else if(pdfKind == "CreatePrintedFlagOffer")
            {
                pdfBytes = _pdfService
                    .PrijsopgaveBedrukteVlaggenToPDF(klantModel,prijsopgave, bedruktevlagenRegels);
            }
           

                var attachment = new EmailAttachmentDto
                {
                    FileName = $"Offerte_{selectedOfferId}.pdf",
                    //Content = pdfBytes,
                    ContentType = "application/pdf"
                };
        /*var klant = await GetClientFromSessionAsync();
        if (klant == null)
        {
            TempData["Message"] = "Geen klant geselecteerd.";
            return RedirectToAction("CreatePrintedFlagOffer");
        }*/
        try
        {
            // byte[] pdfBytes =
            var attachment = new EmailAttachmentDto
            {
                //FileName = $"Offerte_{klant.KlantId}.pdf",
                FileName = "mock",
                //Content = pdfBytes,
                ContentType = "application/pdf"
            };

            await _emailService.SendEmailAsync(
                //to: klant.EmailAdres,
                to: "aleyna111hasanova@gmail.com",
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
