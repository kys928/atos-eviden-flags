using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models;

public class HuurcontractViewModel
{
    public List<HuurcontractDTO> AllContracts { get; set; } = new List<HuurcontractDTO>();
    public HuurcontractDTO NewContract { get; set; } = new HuurcontractDTO();
    public int MaxId { get; set; } = new int();
    public HuurcontractDTO SelectedRentingContract { get; set; } = new HuurcontractDTO();
}
