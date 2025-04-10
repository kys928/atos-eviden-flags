using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class WerknemersDTO
    {
        public int WerknemerId { get; private set; }
        public string Werknemer { get; private set; }
        public string Ondergetekende { get; private set; }
        public bool Admin { get; private set; }

        public WerknemersDTO() { }
        public WerknemersDTO(WerknemersModel x) {
            WerknemerId = x.WerknemerId;
            Werknemer = x.Werknemer;
            Ondergetekende = x.Ondergetekende;
            Admin = x.Admin;
        }
    }
}
