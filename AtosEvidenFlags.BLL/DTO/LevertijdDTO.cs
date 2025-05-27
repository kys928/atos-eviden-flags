using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class LevertijdDTO
    {
        public int? LevertijdId { get; set; }
        public string Levertijd { get; set; }

        public LevertijdDTO() { }

        public LevertijdDTO(LevertijdModel x)
        {
            LevertijdId = x.LevertijdId;
            Levertijd = x.Levertijd;
        }
    }
}
