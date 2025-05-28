using System.Diagnostics;
using System.Threading.Tasks;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

public class SearchController : Controller
{
    private readonly ILogger<SearchController> _logger;
    private readonly IFactuurService _factuurService;
    private readonly IKlantenService _klantenService;
    private readonly IOrderBedrukteVlaggenService _orderService;

    public SearchController(ILogger<SearchController> logger, IFactuurService factuurService, IKlantenService klantens, IOrderBedrukteVlaggenService orderService)
    {
        _logger = logger;
        _factuurService = factuurService;
        _klantenService = klantens;
        _orderService = orderService;
    }

    public async Task<IActionResult> SearchInvoice()
    {
        List<FactuurDTO> allinvoices = await _factuurService.GetAllFacturenAsync();
        List<KlantDTO> allClients = await _klantenService.GetAllClients();
        SearchInvoiceViewModel model = new(allinvoices, allClients);
        return View(model);
    }

    public async Task<IActionResult> SearchOrder()
    {
        List<OrderBedrukteVlaggenDTO> allOrders = await _orderService.GetAllPrintedOrders();
        List<KlantDTO> allClients = await _klantenService.GetAllClients();
        SearchOrderViewModel model = new(allOrders, allClients);
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }
}
