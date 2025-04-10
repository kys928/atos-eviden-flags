using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class OrderBedrukteVlaggenDTO
    {
        public int OrderId { get; private set; }
        public string Ordernummer { get; private set; }
        public DateTime Orderdatum { get; private set; }
        public DateTime Afleverdatum { get; private set; }
        public DateTime Produktiedatum { get; private set; }
        public int KlantId { get; private set; }
        public int LeverancierId { get; private set; }
        public string NaamVlag { get; private set; }
        public string Materiaal { get; private set; }
        public string Afwerking { get; private set; }
        public string Betaling { get; private set; }
        public string Bevestiging { get; private set; }
        public string Verpakking { get; private set; }
        public string Beeldmateriaal { get; private set; }
        public int PrijsopgaveId { get; private set; }
        public int HerhaalOrderId { get; private set; }
        public string Notities { get; private set; }
        public string NotitiesInkoop { get; private set; }
        public string Bijzonderheden { get; private set; }
        public bool Geprint { get; private set; }
        public bool ProduktieKlaar { get; private set; }
        public bool Afgeleverd { get; private set; }
        public string Gefactureerd { get; private set; }
        public int WerknemerId { get; private set; }
        public string LokatieVlag { get; private set; }
        public string Label { get; private set; }
        public string Levering { get; private set; }
        public string Sticker { get; private set; }
        public string EmailAdres { get; private set; }
        public string Contactpersoon { get; private set; }

        public OrderBedrukteVlaggenDTO() { }
        public OrderBedrukteVlaggenDTO(OrderBedrukteVlaggenModel x) {
            OrderId = x.OrderId;
            Ordernummer = x.Ordernummer;
            Orderdatum = x.Orderdatum;
            Afleverdatum = x.Afleverdatum;
            Produktiedatum = x.Produktiedatum;
            KlantId = x.KlantId;
            LeverancierId = x.LeverancierId;
            NaamVlag = x.NaamVlag;
            Materiaal = x.Materiaal;
            Afwerking = x.Afwerking;
            Betaling = x.Betaling;
            Bevestiging = x.Bevestiging;
            Verpakking = x.Verpakking;
            Beeldmateriaal = x.Beeldmateriaal;
            PrijsopgaveId = x.PrijsopgaveId;
            HerhaalOrderId = x.HerhaalOrderId;
            Notities = x.Notities;
            NotitiesInkoop = x.NotitiesInkoop;
            Bijzonderheden = x.Bijzonderheden;
            Geprint = x.Geprint;
            ProduktieKlaar = x.ProduktieKlaar;
            Afgeleverd = x.Afgeleverd;
            Gefactureerd = x.Gefactureerd;
            WerknemerId = x.WerknemerId;
            LokatieVlag = x.LokatieVlag;
            Label = x.Label;
            Levering = x.Levering;
            Sticker = x.Sticker;
            EmailAdres = x.EmailAdres;
            Contactpersoon = x.Contactpersoon;
        }
    }
}
