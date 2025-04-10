using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class OrderVlaggenEnMastenDTO{
        public int OrderId { get; set; }
        public string Ordernummer { get; set; }
        public DateTime Orderdatum { get; set; }
        public DateTime Afleverdatum { get; set; }
        public int KlantId { get; set; }
        public string Betaling { get; set; }
        public string Bevestiging { get; set; }
        public int PrijsopgaveId { get; set; }
        public double BTW { get; set; }
        public string Bijzonderheden { get; set; }
        public string Notities { get; set; }
        public string Geprint { get; set; }
        public string Afgeleverd { get; set; }
        public string Gefactureerd { get; set; }
        public string AfleverAdres { get; set; }
        public string AfleverWoonplaats { get; set; }
        public string AfleverPostcode { get; set; }
        public string AfleverContactpersoon { get; set; }
        public string AfleverTelefoon { get; set; }
        public string AfleverNaam { get; set; }
        public int WerknemerId { get; set; }
        public string EmailAdres { get; set; }
        public string Contactpersoon { get; set; }

        public OrderVlaggenEnMastenDTO() { }
        public OrderVlaggenEnMastenDTO(OrderVlaggenEnMastenModel x) {
            OrderId = x.OrderId;
            Ordernummer = x.Ordernummer;
            Orderdatum = x.Orderdatum;
            Afleverdatum = x.Afleverdatum;
            KlantId = x.KlantId;
            Betaling = x.Betaling;
            Bevestiging = x.Bevestiging;
            PrijsopgaveId = x.PrijsopgaveId;
            BTW = x.BTW;
            Bijzonderheden = x.Bijzonderheden;
            Notities = x.Notities;
            Geprint = x.Geprint;
            Afgeleverd = x.Afgeleverd;
            Gefactureerd = x.Gefactureerd;
            AfleverAdres = x.AfleverAdres;
            AfleverWoonplaats = x.AfleverWoonplaats;
            AfleverPostcode = x.AfleverPostcode;
            AfleverContactpersoon = x.AfleverContactpersoon;
            AfleverTelefoon = x.AfleverTelefoon;
            AfleverNaam = x.AfleverNaam;
            WerknemerId = x.WerknemerId;
            EmailAdres = x.EmailAdres;
            Contactpersoon = x.Contactpersoon;
        }
    }
}
