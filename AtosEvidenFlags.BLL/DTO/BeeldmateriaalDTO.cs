using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class BeeldmateriaalDTO
    {
        public required int BeeldmateriaalId { get; set; }
        public required string Beeldmateriaal { get; set; }

        public BeeldmateriaalDTO() { }

        public BeeldmateriaalDTO(BeeldmateriaalModel x) {
            BeeldmateriaalId = x.BeeldmateriaalId;
            Beeldmateriaal = x.Beeldmateriaal;
        }
    }
}
