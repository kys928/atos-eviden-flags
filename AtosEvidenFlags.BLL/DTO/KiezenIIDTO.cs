using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class KiezenIIDTO
    {
        public string Kiezen { get; set; }

        public KiezenIIDTO() { }
        public KiezenIIDTO(KiezenIIModel x) {
            Kiezen = x.Kiezen;
        }
    }
}
