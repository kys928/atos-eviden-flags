using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class HuurcontractDTO
    {
        public int? HuurcontractId { get; set; } = null;
        public int? KlantId { get; set; }
        public DateTime? HurenVanaf { get; set; }
        public DateTime? HurenTot { get; set; }
        public DateTime? Orderdatum { get; set; }
        public string Referentie { get; set; } = string.Empty;
        public string Acceptatie { get; set; }
        public double? BTW { get; set; }
        public string Betaling { get; set; }
        public string Bijzonderheden { get; set; }
        public string Notities { get; set; }
        public bool? Geprint { get; set; }
        public string Afgeleverd { get; set; }
        public string Gefactureerd { get; set; }
        public string AfleverAdres { get; set; }
        public string AfleverWoonplaats { get; set; }
        public string AfleverPostcode { get; set; }
        public string AfleverContactpersoon { get; set; }
        public string AfleverTelefoon { get; set; }
        public string AfleverNaam { get; set; }
        public string OfferteInfo { get; set; }
        public int? WerknemerId { get; set; }
        public string EmailAdres { get; set; }
        public string ContactPersoon { get; set; }

        public HuurcontractDTO() { }

        public HuurcontractDTO(HuurcontractModel x)
        {
            HuurcontractId = x.HuurcontractId;
            KlantId = x.KlantId;
            HurenVanaf = x.HurenVanaf;
            HurenTot = x.HurenTot;
            Orderdatum = x.Orderdatum;
            Referentie = x.Referentie;
            Acceptatie = x.Acceptatie;
            BTW = x.BTW;
            Betaling = x.Betaling;
            Bijzonderheden = x.Bijzonderheden;
            Notities = x.Notities;
            Geprint = x.Geprint;
            Afgeleverd = x.Afgeleverd;
            Gefactureerd = x.Gefactureerd;
            AfleverAdres = x.AfleverAdres;
            AfleverPostcode = x.AfleverPostcode;
            AfleverWoonplaats = x.AfleverWoonplaats;
            AfleverContactpersoon = x.AfleverContactpersoon;
            AfleverTelefoon = x.AfleverTelefoon;
            AfleverNaam = x.AfleverNaam;
            OfferteInfo = x.OfferteInfo;
            WerknemerId = x.WerknemerId;
            EmailAdres = x.EmailAdres;
            ContactPersoon = x.ContactPersoon;
        }
    }
}
