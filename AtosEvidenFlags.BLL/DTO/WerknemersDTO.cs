using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class WerknemersDTO
    {
        public int WerknemerId { get; set; }
        public string Werknemer { get; set; }
        public string Ondergetekende { get; set; }
        public bool Admin { get; set; }

        public WerknemersDTO() { }

        public WerknemersDTO(WerknemersModel x)
        {
            WerknemerId = x.WerknemerId;
            Werknemer = x.Werknemer;
            Ondergetekende = x.Ondergetekende;
            Admin = x.Admin;
        }
    }
}
