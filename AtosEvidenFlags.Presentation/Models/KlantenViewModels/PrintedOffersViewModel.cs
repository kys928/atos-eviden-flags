using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models;

public class PrintedOffersViewModel
{
    public List<PrijsopgaveBedrukteVlaggenDTO> PrintedOffers { get; set; } = new List<PrijsopgaveBedrukteVlaggenDTO>();
    public PrijsopgaveBedrukteVlaggenDTO NewPrijsopgave { get; set; } = new PrijsopgaveBedrukteVlaggenDTO();
    public int MaxId { get; set; } = new int();
}
