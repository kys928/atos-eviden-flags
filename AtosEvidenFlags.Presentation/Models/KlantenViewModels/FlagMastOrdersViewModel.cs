using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models;

public class FlagMastOrdersViewModel
{
    public KlantDTO Client { get; set; } = new KlantDTO();
	public WerknemersDTO CurrentWerknemer { get; set; }
	public List<OrderVlaggenEnMastenDTO> ClientOrders { get; set; } = new List<OrderVlaggenEnMastenDTO>();
    public PrijsopgaveVlaggenEnMastenDTO OrderOffer { get; set; } = new PrijsopgaveVlaggenEnMastenDTO();
	public OrderVlaggenEnMastenDTO CurrentOrder { get; set; } = new OrderVlaggenEnMastenDTO();
	public List<WerknemersDTO> AllWerkenemrs { get; set; } = new List<WerknemersDTO>();
	public int NextOrderId { get; set; } = 0;
	public List<PrijsopgaveVlaggenEnMastenDTO> VlagMastOffers { get; set; }
}
