using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class KlantDTO
    {
        public int KlantId { get; set; }
        public string Naam { get; set; }
        public string Adres { get; set; }
        public string Woonplaats { get; set; }
        public string Postcode { get; set; }
        public string Telefoon { get; set; }
        public string Fax { get; set; }
        public string EmailAdres { get; set; }
        public string Contactpersoon { get; set; }
        public string BTWnummer { get; set; }
        public string Notities { get; set; }
        public int Debiteurnummer { get; set; }
        public string FactuurNaam { get; set; }
        public string FactuurAdres { get; set; }
        public string FactuurWoonplaats { get; set; }
        public string FactuurPostcode { get; set; }
        public string FactuurContactpersoon { get; set; }
        public string NotitiesContactpersoon { get; set; }
        public string GevondenIn { get; set; }
        public string FactuurEmail { get; set; }
        public string Geblokkeerd { get; set; }

        public KlantDTO() { }

        public KlantDTO(KlantModel x)
        {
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
