using AtosEvidenFlags.BLL.DTO;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace AtosEvidenFlags.Presentation.Models;

public class FactuurViewModel
{
    public List<FactuurDTO> AllInvoices { get; set; } = new List<FactuurDTO>();
    public FactuurDTO NewInvoice { get; set; } = new FactuurDTO();
    public List<WerknemersDTO> AllEmployees { get; set; } = new List<WerknemersDTO>();
    public List<OrderBedrukteVlaggenDTO> PrintedFlagOrders { get; set; } =
        new List<OrderBedrukteVlaggenDTO>();
    public List<OrderVlaggenEnMastenDTO> FlagMastOrders { get; set; } =
        new List<OrderVlaggenEnMastenDTO>();
    public List<HuurcontractDTO> Contracts { get; set; } = new List<HuurcontractDTO>();

    [ValidateNever]
    public KlantDTO Client { get; set; } = new KlantDTO();
    public int MaxId { get; set; } = new int();
    public FactuurDTO SelectedInvoice { get; set; } = new FactuurDTO();
    public List<KlantDTO> AllClients { get; set; } = new();
}
