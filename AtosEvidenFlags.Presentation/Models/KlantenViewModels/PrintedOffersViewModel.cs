using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models;

public class PrintedOffersViewModel
{
    public KlantDTO Client { get; set; } = new KlantDTO();
    public List<PrijsopgaveBedrukteVlaggenDTO> PrintedOffers { get; set; } =
        new List<PrijsopgaveBedrukteVlaggenDTO>();
}
