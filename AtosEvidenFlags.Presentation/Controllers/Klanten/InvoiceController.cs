using System.Text.Json;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.Presentation.Filters;
using AtosEvidenFlags.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

[SessionAuthorize]
public class InvoiceController : Controller
{
    private readonly IFactuurService _factuurService;
    private readonly IHuurcontractService _contractService;
    private readonly IOrderVlaggenEnMastenRegelsService _flagMastOrderRowsService;
    private readonly IOrderBedrukteVlaggenRegelsService _printedFlagOrderRowsService;
    private readonly IHuurcontractRegelsService _contractRowsService;
    private readonly IKlantenService _clientService;
    private readonly IEmployeeService _employeeService;
    private readonly IFactuurRegelsService _invoiceRowsService;
    private readonly ISessionClientService _sessionClientService;

    public InvoiceController(
        IFactuurService factuurService,
        IKlantenService clientService,
        IEmployeeService employeeService,
        IHuurcontractService contractService,
        IHuurcontractRegelsService contractRowsService,
        IOrderVlaggenEnMastenRegelsService flagMastOrderRowsService,
        IOrderBedrukteVlaggenRegelsService printedFlagOrderRowsService,
        IFactuurRegelsService invoiceRowsService,
        ISessionClientService sessionClientService
    )
    {
        this._factuurService = factuurService;
        this._clientService = clientService;
        this._employeeService = employeeService;
        this._contractService = contractService;
        this._flagMastOrderRowsService = flagMastOrderRowsService;
        this._printedFlagOrderRowsService = printedFlagOrderRowsService;
        this._contractRowsService = contractRowsService;
        this._invoiceRowsService = invoiceRowsService;
        this._sessionClientService = sessionClientService;
    }

    [HttpGet]
    public async Task<IActionResult> CreateInvoice()
    {
        KlantDTO client = await _sessionClientService.GetClientFromSessionAsync(HttpContext);
        var clients = await _clientService.GetAllClients();

        if (client?.KlantId == null)
        {
            return View(
                new FactuurViewModel
                {
                    AllInvoices = new List<FactuurDTO>(),
                    NewInvoice = new FactuurDTO(),
                    AllClients = clients,
                    MaxId = await _factuurService.GetMaxInvoiceIdAsync() + 1,
                }
            );
        }

        int maxID = await _factuurService.GetMaxInvoiceIdAsync() + 1;
        var invoices = await _factuurService.GetFacturenByKlantIdAsync(client.KlantId.Value);
        var employees = await _employeeService.GetAllEmployeesAsync();
        var printedFlagOrders = await _clientService.GetPrintedOrdersAsync(client.KlantId.Value);
        var flagMastOrders = await _clientService.GetFlagOrdersAsync(client.KlantId.Value);
        var contracts = await _contractService.GetContractsByClientIdAsync(client.KlantId.Value);
        //Regels
        var printedFlagrows = await _printedFlagOrderRowsService.GetAllRows();
        var flagMastRows = await _flagMastOrderRowsService.GetAllRows();
        var contractRow = await _contractRowsService.GetAllRows();
        var invoiceRows = await _invoiceRowsService.GetAllRows();

        var model = new FactuurViewModel
        {
            AllInvoices = invoices,
            NewInvoice = new FactuurDTO(),
            MaxId = maxID,
            AllEmployees = employees,
            PrintedFlagOrders = printedFlagOrders,
            FlagMastOrders = flagMastOrders,
            Contracts = contracts,
            AllClients = clients,
            PrintedFlagOrderRegels = printedFlagrows,
            FlagMastOrderRegels = flagMastRows,
            ContractRegels = contractRow,
            FactuurRegels = invoiceRows,
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInvoice(FactuurViewModel model)
    {
        KlantDTO client = await _sessionClientService.GetClientFromSessionAsync(HttpContext);
        var rows = JsonSerializer.Deserialize<List<FactuurRegelsModel>>(model.FilteredRows);

        if (client?.KlantId == null)
        {
            TempData["ServiceResponse"] = "No client selected. Please search for a client first.";
            return RedirectToAction("Klanten", "Klanten");
        }

        if (!ModelState.IsValid)
        {
            foreach (var kvp in ModelState)
            {
                foreach (var error in kvp.Value.Errors)
                {
                    Console.WriteLine($"Field: {kvp.Key}, Error: {error.ErrorMessage}");
                }
            }
            model.AllInvoices = await _factuurService.GetFacturenByKlantIdAsync(
                client.KlantId.Value
            );
            model.AllEmployees = await _employeeService.GetAllEmployeesAsync();
            return View("CreateInvoice", model);
        }

        model.NewInvoice.KlantId = client.KlantId;
        /* model.NewInvoice.WerknemerId = int.Parse(HttpContext.Session.GetString("UserId")); */
        int maxID = await _factuurService.GetMaxInvoiceIdAsync() + 1;

        if (model.NewInvoice.FactuurId < maxID)
        {
            int id = model.NewInvoice.FactuurId.Value;

            // Existing contract - update
            var existing = await _factuurService.GetFactuurByIdAsync(id);
            if (existing != null)
            {
                await _factuurService.UpdateFactuurAsync(model.NewInvoice);
                TempData["ServiceResponse"] = "Contract successfully updated.";
            }
        }
        else
        {
            // New contract - create
            await _factuurService.CreateFactuurAsync(model.NewInvoice);
            foreach (FactuurRegelsModel x in rows)
            {
                x.FactuurId = model.NewInvoice.FactuurId;
                await _invoiceRowsService.CreateNewRow(x);
            }
            TempData["ServiceResponse"] = "Contract successfully created.";
        }

        return RedirectToAction(nameof(CreateInvoice));
    }
}
