using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AtosEvidenFlags.BLL.DTO
{
    public class KlantDTO
    {
        public int KlantId { get; private set; }
        public string Naam { get; private set; }
        public string Adres { get; private set; }
        public string Woonplaats { get; private set; }
        public string Postcode { get; private set; }
        public string Telefoon { get; private set; }
        public string Fax { get; private set; }
        public string EmailAdres { get; private set; }
        public string Contactpersoon { get; private set; }
        public string BTWnummer { get; private set; }
        public string Notities { get; private set; }
        public int Debiteurnummer { get; private set; }
        public string FactuurNaam { get; private set; }
        public string FactuurAdres { get; private set; }
        public string FactuurWoonplaats { get; private set; }
        public string FactuurPostcode { get; private set; }
        public string FactuurContactpersoon { get; private set; }
        public string NotitiesContactpersoon { get; private set; }
        public string GevondenIn { get; private set; }
        public string FactuurEmail { get; private set; }
        public string Geblokkeerd { get; private set; }

        public KlantDTO() { }
        public KlantDTO(KlantModel x) {
            KlantId = x.KlantId;
            Naam = x.Naam;
            Adres = x.Adres;
            Woonplaats = x.Woonplaats;
            Postcode = x.Postcode;
            Telefoon = x.Telefoon;
            Fax = x.Fax;
            EmailAdres = x.EmailAdres;
            Contactpersoon = x.Contactpersoon;
            BTWnummer = x.BTWnummer;
            Notities = x.Notities;
            Debiteurnummer = x.Debiteurnummer;
            FactuurNaam = x.FactuurNaam;
            FactuurAdres = x.FactuurAdres;
            FactuurWoonplaats = x.FactuurWoonplaats;
            FactuurPostcode = x.FactuurPostcode;
            FactuurContactpersoon = x.FactuurContactpersoon;
            NotitiesContactpersoon = x.NotitiesContactpersoon;
            GevondenIn = x.GevondenIn;
            FactuurEmail = x.FactuurEmail;
            Geblokkeerd = x.Geblokkeerd;
        }
    }
}
