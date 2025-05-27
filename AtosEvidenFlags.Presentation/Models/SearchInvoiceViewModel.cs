using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models
{
    public class SearchInvoiceViewModel
    {
        public SearchInvoiceViewModel(List<FactuurDTO> allInvoices, List<KlantDTO> allClients)
        {
            AllInvoices = allInvoices;
            AllClients = allClients;
        }

        public List<FactuurDTO> AllInvoices { get; set; }

        public List<KlantDTO> AllClients { get; set; }
    }
}
