using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class OrderBetalingDTO
    {
        public int BetalingId { get; set; }
        public string Betaling { get; set; }

        public OrderBetalingDTO() { }
        public OrderBetalingDTO(OrderBetalingModel x) {
            BetalingId = x.BetalingId;
            Betaling = x.Betaling;
        }
    }
}
