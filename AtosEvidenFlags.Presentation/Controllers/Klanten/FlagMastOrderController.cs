using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.Presentation.Filters;
using AtosEvidenFlags.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

[SessionAuthorize]
public class FlagMastOrderController : Controller
{
    private readonly IOfferteVlagMastService _flagMastOfferService;
    private readonly IOrderVlaggenMastService _flagMastOrderService;
    private readonly IKlantenService _clientService;
    private readonly IEmployeeService _employeeService;
    private readonly ISessionClientService _sessionClientService;

    public FlagMastOrderController(
        IOfferteVlagMastService flagMastOfferService,
        IOrderVlaggenMastService flagMastOrderService,
        IKlantenService clientService,
        IEmployeeService employeeService,
        ISessionClientService sessionClientService
    )
    {
        this._flagMastOfferService = flagMastOfferService;
        this._flagMastOrderService = flagMastOrderService;
        this._clientService = clientService;
        this._employeeService = employeeService;
        this._sessionClientService = sessionClientService;
    }

    [HttpGet]
    public async Task<IActionResult> CreateFlagMastOrder()
    {
        KlantDTO client = await _sessionClientService.GetClientFromSessionAsync(HttpContext);
        var model = new FlagMastOrdersViewModel();

        if (client?.KlantId != null)
        {
            int werknemerId = 0;
            if (HttpContext.Session.GetString("UserId") != null)
                int.TryParse(HttpContext.Session.GetString("UserId"), out werknemerId);

            WerknemersModel werknemerModel = await _employeeService.GetEmployeeAsync(werknemerId);
            WerknemersDTO werknemer =
                werknemerModel != null ? new WerknemersDTO(werknemerModel) : null;

            var offers = await _flagMastOfferService.GetAllOffers();
            var orders = await _flagMastOrderService.GetAllClientOrders(client.KlantId.Value);
            var employees = await _employeeService.GetAllEmployeesAsync();

            model.AllWerkenemrs = employees;

            int maxOrderId = await _flagMastOrderService.GetMaxOrderIdAsync();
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
        KlantDTO client = await _sessionClientService.GetClientFromSessionAsync(HttpContext);

        if (client?.KlantId == null)
        {
            TempData["ServiceResponse"] = "No client selected. Please search for a client first.";
            return RedirectToAction("Klanten", "Klanten");
        }

        model.CurrentOrder.WerknemerId = int.Parse(HttpContext.Session.GetString("UserId"));
        model.CurrentOrder.Afgeleverd = "0";

        try
        {
            bool exists = await _flagMastOrderService.OrderExistsAsync(model.CurrentOrder.OrderId);

            if (!exists)
            {
                await _flagMastOrderService.CreateFlagMastOrderAsync(model.CurrentOrder);
                TempData["ServiceResponse"] = "New order created successfully!";
            }
            else
            {
                if (_sessionClientService.IsUserAdmin(HttpContext))
                {
                    bool updated = await _flagMastOrderService.UpdateFlagMastOrderAsync(
                        model.CurrentOrder
                    );
                    TempData["ServiceResponse"] = updated
                        ? "Order updated successfully (Admin)!"
                        : "Order update failed (Admin).";
                }
            }
        }
        catch (Exception ex)
        {
            TempData["ServiceResponse"] = $"An error occurred: {ex.Message}";
        }

        return RedirectToAction(nameof(CreateFlagMastOrder));
    }
}
