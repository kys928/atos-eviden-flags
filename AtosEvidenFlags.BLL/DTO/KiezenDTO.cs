using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class KiezenDTO
    {
        public string Kiezen { get; set; }

        public KiezenDTO() { }

        public KiezenDTO(KiezenModel x) {
            Kiezen = x.Kiezen;
        }
    }
}
