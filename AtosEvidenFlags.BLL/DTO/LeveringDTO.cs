using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class LeveringDTO
    {
        public int LeveringId { get; set; }
        public string Levering { get; set; }

        public LeveringDTO() { }
        public LeveringDTO(LeveringModel x) {
            LeveringId = x.LeveringId;
            Levering = x.Levering;
        }
    }
}
