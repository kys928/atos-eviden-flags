using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models;

public class FactuurViewModel
{
    public List<FactuurDTO> AllInvoices { get; set; } = new List<FactuurDTO>();
    public FactuurDTO NewInvoice { get; set; } = new FactuurDTO();
    public List<WerknemersDTO> AllEmployees { get; set; } = new List<WerknemersDTO>();
    public KlantDTO Client { get; set; } = new KlantDTO();
    public int MaxId { get; set; } = new int();
    public FactuurDTO SelectedInvoice { get; set; } = new FactuurDTO();
}
