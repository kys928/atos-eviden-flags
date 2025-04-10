using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class LevertijdDTO
    {
        public int LevertijdId { get; set; }
        public string Levertijd { get; set; }

        public LevertijdDTO() { }
        public LevertijdDTO(LevertijdModel x) {
            LevertijdId = x.LevertijdId;
            Levertijd = x.Levertijd;
        }
    }
}
