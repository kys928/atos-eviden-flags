namespace AtosEvidenFlags.Presentation.Models;
using AtosEvidenFlags.BLL.DTO;

public class CreateFlagMastOrderModel
{
    public KlantDTO Client { get; set; }
    public List<OrderVlaggenEnMastenDTO> ClientOrders { get; set; }
    public PrijsopgaveVlaggenEnMastenDTO OrderOffer { get; set; }

}
