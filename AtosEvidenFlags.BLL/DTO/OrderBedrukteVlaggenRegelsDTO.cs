using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class OrderBedrukteVlaggenRegelsDTO
    {
        public int OrderRegelId { get; private set; }
        public int OrderId { get; private set; }
        public string Formaat { get; private set; }
        public string Type { get; private set; }
        public string Kleuren { get; private set; }
        public string Afbeelding { get; private set; }
        public int Hoeveelheid { get; private set; }
        public decimal Prijs { get; private set; }
        public decimal Inkoopprijs { get; private set; }
        public double BTW { get; private set; }
        public string Notities { get; private set; }
        public string ExtraLevering { get; private set; }
        public decimal ExtraLeveringPrijs { get; private set; }

        public OrderBedrukteVlaggenRegelsDTO() { }
        public OrderBedrukteVlaggenRegelsDTO(OrderBedrukteVlaggenRegelsModel x) {
            OrderRegelId = x.OrderRegelId;
            OrderId = x.OrderId;
            Formaat = x.Formaat;
            Type = x.Type;
            Kleuren = x.Kleuren;
            Afbeelding = x.Afbeelding;
            Hoeveelheid = x.Hoeveelheid;
            Prijs = x.Prijs;
            Inkoopprijs = x.Inkoopprijs;
            BTW = x.BTW;
            Notities = x.Notities;
            ExtraLevering = x.ExtraLevering;
            ExtraLeveringPrijs = x.ExtraLeveringPrijs;
        }
    }
}
