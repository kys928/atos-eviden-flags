using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class OrderBetalingDTO
    {
        public int BetalingId { get; set; }
        public string Betaling { get; set; }

        public OrderBetalingDTO() { }

        public OrderBetalingDTO(OrderBetalingModel x)
        {
            BetalingId = x.BetalingId;
            Betaling = x.Betaling;
        }
    }
}
