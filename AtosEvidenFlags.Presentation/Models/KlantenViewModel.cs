using AtosEvidenFlags.BLL.DTO;

public class KlantenViewModel
{
    public KlantDTO Client { get; set; } = new KlantDTO();
    public List<PrijsopgaveVlaggenEnMastenDTO> FlagMastOffers { get; set; } =
        new List<PrijsopgaveVlaggenEnMastenDTO>();
}
