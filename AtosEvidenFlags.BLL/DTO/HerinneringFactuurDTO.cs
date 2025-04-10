using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class HerinneringFactuurDTO
    {
        public int HerinneringId { get; private set; }
        public int FactuurId { get; private set; }
        public decimal OpenstaandBedrag { get; private set; }
        public decimal FactuurBedrag { get; private set; }

        public HerinneringFactuurDTO() { }

        public HerinneringFactuurDTO(HerinneringFactuurModel x) {
            HerinneringId = x.HerinneringId;
            FactuurId = x.FactuurId;
            OpenstaandBedrag = x.OpenstaandBedrag;
            FactuurBedrag = x.FactuurBedrag;
        }
    }
}
