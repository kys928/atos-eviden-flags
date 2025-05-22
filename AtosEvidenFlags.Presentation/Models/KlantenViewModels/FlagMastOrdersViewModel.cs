using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models;

public class FlagMastOrdersViewModel
{
    public KlantDTO Client { get; set; } = new KlantDTO();
    public List<OrderVlaggenEnMastenDTO> ClientOrders { get; set; } =
        new List<OrderVlaggenEnMastenDTO>();
    public PrijsopgaveVlaggenEnMastenDTO OrderOffer { get; set; } =
        new PrijsopgaveVlaggenEnMastenDTO();
}
