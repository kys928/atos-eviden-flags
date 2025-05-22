using AtosEvidenFlags.BLL.DTO;

public class OfferteVlagMastViewModel
{
    public List<PrijsopgaveVlaggenEnMastenDTO> AllOffers { get; set; }
    public PrijsopgaveVlaggenEnMastenDTO NewOffer { get; set; }
    public PrijsopgaveVlaggenEnMastenDTO SelectedOffer { get; set; }
    public List<WerknemersDTO> Employees { get; set; }

}
