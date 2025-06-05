using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.Presentation.Filters;
using AtosEvidenFlags.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers;

[SessionAuthorize]
public class RentingContractController : Controller
{
    private readonly IHuurcontractService _contractService;
    private readonly IKlantenService _clientService;
    private readonly IEmployeeService _employeeService;
    private readonly ISessionClientService _sessionClientService;

    public RentingContractController(
        IHuurcontractService contractService,
        IKlantenService clientService,
        IEmployeeService employeeService,
        ISessionClientService sessionClientService
    )
    {
        this._contractService = contractService;
        this._clientService = clientService;
        this._employeeService = employeeService;
        this._sessionClientService = sessionClientService;
    }

    [HttpGet]
    public async Task<IActionResult> RentingContract()
    {
        KlantDTO client = await _sessionClientService.GetClientFromSessionAsync(HttpContext);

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
        KlantDTO client = await _sessionClientService.GetClientFromSessionAsync(HttpContext);

        if (client?.KlantId == null)
        {
            TempData["ServiceResponse"] = "No client selected. Please search for a client first.";
            return RedirectToAction("Klanten", "Klanten");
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
}
