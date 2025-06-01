using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class OrderBedrukteVlaggenDTO
    {
        public int? OrderId { get; set; }
        public string Ordernummer { get; set; }
        public DateTime? Orderdatum { get; set; }
        public DateTime? Afleverdatum { get; set; }
        public DateTime? Produktiedatum { get; set; }
        public int? KlantId { get; set; }
        public int? LeverancierId { get; set; }
        public string NaamVlag { get; set; }
        public string Materiaal { get; set; }
        public string Afwerking { get; set; }
        public string Betaling { get; set; }
        public string Referentie { get; set; }
        public string Bevestiging { get; set; }
        public string Verpakking { get; set; }
        public string Beeldmateriaal { get; set; }
        public int? PrijsopgaveId { get; set; }
        public int? HerhaalOrderId { get; set; }
        public string Notities { get; set; }
        public string NotitiesInkoop { get; set; }
        public string Bijzonderheden { get; set; }
        public bool Geprint { get; set; }
        public bool ProduktieKlaar { get; set; }
        public bool Afgeleverd { get; set; }
        public string Gefactureerd { get; set; }
        public int? WerknemerId { get; set; }
        public string LokatieVlag { get; set; }
        public string Label { get; set; }
        public string Levering { get; set; }
        public string Sticker { get; set; }
        public string EmailAdres { get; set; }
        public string Contactpersoon { get; set; }

        public OrderBedrukteVlaggenDTO() { }

        public OrderBedrukteVlaggenDTO(OrderBedrukteVlaggenModel x)
        {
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
            Referentie = x.Referentie;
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
            Referentie = x.Referentie;
        }
    }
}
