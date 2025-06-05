using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.Presentation.Filters;
using AtosEvidenFlags.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

[SessionAuthorize]
public class PrintedFlagOrderController : Controller
{
    private readonly IPrijsopgaveBedrukteVlaggenService _printedFlagOfferService;
    private readonly IOrderBedrukteVlaggenService _printedFlagOrderService;
    private readonly IKlantenService _clientService;
    private readonly IEmployeeService _employeeService;
    private readonly ISessionClientService _sessionClientService;
    private readonly ILeverancierService _leverancierService;
    private readonly IOrderBedrukteVlaggenRegelsService _printedFlagOrderRowsService;
    private readonly IPrijsopgaveBedrukteVlaggenRegelsService _printedFlagOfferRowsService;

    public PrintedFlagOrderController(
        IPrijsopgaveBedrukteVlaggenService printedFlagOfferService,
        IOrderBedrukteVlaggenService printedFlagOrderService,
        IKlantenService clientService,
        IEmployeeService employeeService,
        ISessionClientService sessionClientService,
        ILeverancierService leverancierService,
        IOrderBedrukteVlaggenRegelsService printedFlagOrderRowsService,
        IPrijsopgaveBedrukteVlaggenRegelsService printedFlagOfferRowsService
    )
    {
        this._printedFlagOfferService = printedFlagOfferService;
        this._printedFlagOrderService = printedFlagOrderService;
        this._clientService = clientService;
        this._employeeService = employeeService;
        this._sessionClientService = sessionClientService;
        this._leverancierService = leverancierService;
        this._printedFlagOrderRowsService = printedFlagOrderRowsService;
        this._printedFlagOfferRowsService = printedFlagOfferRowsService;
    }

    [HttpGet]
    public async Task<IActionResult> CreatePrintedFlagOrder()
    {
        KlantDTO client = await _sessionClientService.GetClientFromSessionAsync(HttpContext);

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
        List<OrderBedrukteVlaggenRegelsDTO> rows = await _printedFlagOrderRowsService.GetAllRows();
        List<PrijsopgaveBedrukteVlaggenDTO> prijsopgaven =
            await _printedFlagOfferService.GetAllOffers(clientId);
        List<PrijsopgaveBedrukteVlaggenDTO> filteredopgaven = prijsopgaven
            .Where(x => x.KlantId == clientId)
            .ToList();
        List<PrijsopgaveBedrukteVlaggenRegelsDTO> prijsrows =
            await _printedFlagOfferRowsService.GetAllRows();
        List<WerknemersDTO> emps = (await _employeeService.GetAllEmployeesAsync()).ToList();

        PrintedOrdersViewModel model = new();
        if (client != null)
        {
            model = new PrintedOrdersViewModel(
                klanten,
                orders,
                levers,
                rows,
                filteredopgaven,
                prijsrows,
                emps,
                client
            );
        }
        else
        {
            model = new PrintedOrdersViewModel(
                klanten,
                orders,
                levers,
                rows,
                filteredopgaven,
                prijsrows,
                emps
            );
        }

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateOrderPrintedFlag(
        #region 500 parameters
        string EmailAdres,
        string Contactpersoon,
        int Order,
        string NaamVlag,
        decimal Prijsopgave,
        string Bevestiging,
        int Herhaalorder,
        string Materiaal,
        string Ordernummer,
        string Betaling,
        DateTime OrderDatum,
        int Leverancier,
        DateTime ProductieKlaar,
        string Verpakking,
        DateTime AfleverDatum,
        string Beeldmateriaal,
        string Afwerking,
        string Referentie,
        string NotitiesInkoop,
        string ExtraInfoOrderbon,
        int klantId,
        string Labels,
        string Levering,
        int Regel,
        string Kleuren,
        string Formaat,
        string Afbeelding,
        string Type,
        int Hoeveelheid,
        decimal Prijs,
        decimal Btw,
        decimal ExtraLevering,
        string ExtraLeveringInfo,
        decimal Inkoopprijs,
        string OpmerkingBevestiging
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
        var allorders = await _printedFlagOrderService.GetAllPrintedOrders();
        var allleveranciers = await _leverancierService.GetAllLeveranciers();

        bool alreadyExists = allorders.Any(x => x.OrderId == Order);

        if (alreadyExists)
        {
            OrderBedrukteVlaggenModel model = new()
            {
                OrderId = int.TryParse(Order.ToString(), out var o) ? o : 0,
                EmailAdres = EmailAdres,
                Contactpersoon = Contactpersoon,
                NaamVlag = NaamVlag,
                PrijsopgaveId = int.TryParse(
                    (Prijsopgave.ToString() ?? "").Replace(",", "."),
                    out var p
                )
                    ? p
                    : null,
                Bevestiging = Bevestiging,
                HerhaalOrderId = int.TryParse(Herhaalorder.ToString(), out var h) ? h : 0,
                Materiaal = Materiaal,
                Ordernummer = Ordernummer,
                Betaling = Betaling,
                Orderdatum = OrderDatum,
                LeverancierId = int.TryParse(Leverancier.ToString(), out var l) ? l : 0,
                Produktiedatum = ProductieKlaar,
                Verpakking = Verpakking,
                Afleverdatum = AfleverDatum,
                Beeldmateriaal = Beeldmateriaal,
                Afwerking = Afwerking,
                NotitiesInkoop = NotitiesInkoop,
                Notities = ExtraInfoOrderbon,
                KlantId = int.TryParse(klantId.ToString(), out var k) ? k : 0,
                Label = Labels,
                Levering = Levering,
                LokatieVlag = Kleuren,
                Gefactureerd = Formaat,
                Bijzonderheden = OpmerkingBevestiging,
                Referentie = Referentie,
            };

            OrderBedrukteVlaggenRegelsModel regel = new()
            {
                OrderRegelId = int.TryParse(Regel.ToString(), out var r) ? r : 0,
                OrderId = model.OrderId ?? 0,
                Afbeelding = Afbeelding,
                Type = Type,
                Hoeveelheid = int.TryParse(
                    Hoeveelheid.ToString().Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var hoev
                )
                    ? hoev
                    : 0,
                Prijs = decimal.TryParse(
                    Prijs.ToString().Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var pr
                )
                    ? pr
                    : 0,
                BTW = double.TryParse(
                    Btw.ToString().Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var b
                )
                    ? b
                    : 0,
                ExtraLeveringPrijs = decimal.TryParse(
                    ExtraLevering.ToString().Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var el
                )
                    ? el
                    : 0,
                ExtraLevering = ExtraLeveringInfo,
                Inkoopprijs = Inkoopprijs,
                Kleuren = Kleuren,
                Formaat = Formaat,
            };
            await _printedFlagOrderService.UpdateOrderAsync(model);
            await _printedFlagOrderRowsService.UpdateRowAsync(regel);
        }
        else
        {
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
                Referentie = Referentie,
            };
            OrderBedrukteVlaggenRegelsModel regel = new()
            {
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
            await _printedFlagOrderService.AddOrderAsync(model);
            await _printedFlagOrderRowsService.AddRowAsync(regel);
        }
        return RedirectToAction("CreatePrintedFlagOrder");
    }
}
