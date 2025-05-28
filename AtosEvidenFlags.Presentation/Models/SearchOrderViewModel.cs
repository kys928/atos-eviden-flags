using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models
{
    public class SearchOrderViewModel
    {
        public SearchOrderViewModel(List<OrderBedrukteVlaggenDTO> orders, List<KlantDTO> klanten) {
            Orders = orders;
            Klanten = klanten;
        }

        public List<OrderBedrukteVlaggenDTO> Orders { get; set; }
        public List<KlantDTO> Klanten { get; set; }
    }
}
