using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models;

public class PrintedOrdersViewModel
{
    public KlantDTO Client { get; set; } = new KlantDTO();
    public List<OrderBedrukteVlaggenDTO> PrintedOrders { get; set; } =
        new List<OrderBedrukteVlaggenDTO>();
}
