using AtosEvidenFlags.BLL.DTO;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AtosEvidenFlags.Presentation.Models;

public class HuurcontractViewModel
{
    public List<HuurcontractDTO> AllContracts { get; set; } = new List<HuurcontractDTO>();
    public HuurcontractDTO NewContract { get; set; } = new HuurcontractDTO();
    public List<WerknemersDTO> AllEmployees { get; set; } = new List<WerknemersDTO>();

    public List<SelectListItem> OnderwerpOptions { get; set; } = new List<SelectListItem>();

    public List<SelectListItem> AfgehandeldOptions { get; set; } = new List<SelectListItem>();
}
