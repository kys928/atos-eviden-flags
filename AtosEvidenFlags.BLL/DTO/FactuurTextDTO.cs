using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class FactuurTextDTO
    {
        public int? FactuurTextId { get; set; }
        public string FactuurText { get; set; }

        public FactuurTextDTO() { }

        public FactuurTextDTO(FactuurTextModel x)
        {
            FactuurTextId = x.FactuurTextId;
            FactuurText = x.FactuurText;
        }
    }
}
