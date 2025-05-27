using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models;

public class FlagMastOffersViewModel
{
    public KlantDTO Client { get; set; } = new KlantDTO();
    public List<PrijsopgaveVlaggenEnMastenDTO> FlagMastOffers { get; set; } =
        new List<PrijsopgaveVlaggenEnMastenDTO>();
    public PrijsopgaveVlaggenEnMastenDTO NewOffer { get; set; } =
        new PrijsopgaveVlaggenEnMastenDTO();
    public PrijsopgaveVlaggenEnMastenDTO SelectedOffer { get; set; } =
        new PrijsopgaveVlaggenEnMastenDTO();
}
