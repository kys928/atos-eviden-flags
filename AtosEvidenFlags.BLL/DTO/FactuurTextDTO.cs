using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class FactuurTextDTO
    {
        public int FactuurTextId { get; set; }
        public string FactuurText { get; set; }

        public FactuurTextDTO() { }
        public FactuurTextDTO(FactuurTextModel x) {
            FactuurTextId = x.FactuurTextId;
            FactuurText = x.FactuurText;
        }
    }
}
