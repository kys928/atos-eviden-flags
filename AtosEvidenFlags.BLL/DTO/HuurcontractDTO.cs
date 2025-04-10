using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class HuurcontractDTO
    {
        public int HuurcontractId { get; private set; }
        public int KlantId { get; private set; }
        public DateTime HurenVanaf { get; private set; }
        public DateTime HurenTot { get; private set; }
        public DateTime Orderdatum { get; private set; }
        public string Acceptatie { get; private set; }
        public double BTW { get; private set; }
        public string Betaling { get; private set; }
        public string Bijzonderheden { get; private set; }
        public string Notities { get; private set; }
        public bool Geprint { get; private set; }
        public string Afgeleverd { get; private set; }
        public string Gefactureerd { get; private set; }
        public string AfleverAdres { get; private set; }
        public string AfleverWoonplaats { get; private set; }
        public string AfleverContactpersoon { get; private set; }
        public string AfleverTelefoon { get; private set; }
        public string AfleverNaam { get; private set; }
        public string OfferteInfo { get; private set; }
        public int WerknemerId { get; private set; }
        public string EmailAdres { get; private set; }
        public string ContactPersoon { get; private set; }

        public HuurcontractDTO() { }
        public HuurcontractDTO(HuurcontractModel x) {
            HuurcontractId = x.HuurcontractId;
            KlantId = x.KlantId;
            HurenVanaf = x.HurenVanaf;
            HurenTot = x.HurenTot;
            Orderdatum = x.Orderdatum;
            Acceptatie = x.Acceptatie;
            BTW = x.BTW;
            Betaling = x.Betaling;
            Bijzonderheden = x.Bijzonderheden;
            Notities = x.Notities;
            Geprint = x.Geprint;
            Afgeleverd = x.Afgeleverd;
            Gefactureerd = x.Gefactureerd;
            AfleverAdres = x.AfleverAdres;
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
