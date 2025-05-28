using AtosEvidenFlags.BLL.DTO;

public class KlantenViewModel
{
    public KlantDTO Client { get; set; } = new KlantDTO();
    public List<PrijsopgaveVlaggenEnMastenDTO> FlagMastOffers { get; set; } =
        new List<PrijsopgaveVlaggenEnMastenDTO>();
    public List<PrijsopgaveBedrukteVlaggenDTO> PrintedOffers { get; set; } =
        new List<PrijsopgaveBedrukteVlaggenDTO>();
    public List<OrderVlaggenEnMastenDTO> FlagMastOrders { get; set; } =
        new List<OrderVlaggenEnMastenDTO>();
    public List<OrderBedrukteVlaggenDTO> PrintedOrders { get; set; } =
        new List<OrderBedrukteVlaggenDTO>();

    public OrderVlaggenEnMastenDTO NewOrder { get; set; } = new OrderVlaggenEnMastenDTO
    {
        Orderdatum = DateTime.Today,
        Afleverdatum = DateTime.Today
    };

    public PrijsopgaveBedrukteVlaggenDTO SelectedPrintedFlag { get; set; }
}
