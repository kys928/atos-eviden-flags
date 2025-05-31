using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class FactuurDTO
    {
        public int? FactuurId { get; set; }
        public int? Factuurnummer { get; set; }
        public int? Order { get; set; }
        public int? Huurcontract { get; set; }
        public int? KlantId { get; set; }
        public DateTime? Factuurdatum { get; set; }
        public DateTime? Vervaldatum { get; set; }
        public string Betaling { get; set; }
        public double? BTW { get; set; }
        public bool? Geprint { get; set; }
        public bool? DigitaalGeprint { get; set; }
        public string FactuurAdres { get; set; }
        public string FactuurWoonplaats { get; set; }
        public string FactuurPostcode { get; set; }
        public string FactuurContactpersoon { get; set; }
        public string FactuurNaam { get; set; }
        public string FactuurReferentie { get; set; }
        public string FactuurText { get; set; }
        public bool? Betaald { get; set; }
        public decimal? OpenstaandBedrag { get; set; }
        public string EmailAdres { get; set; }
        public string Contactpersoon { get; set; }
        public string BTWnummer { get; set; }
        public bool? Verstuurd { get; set; }

        public FactuurDTO() { }

        public FactuurDTO(FactuurModel x)
        {
            FactuurId = x.FactuurId;
            Factuurnummer = x.Factuurnummer;
            Order = x.Order;
            Huurcontract = x.Huurcontract;
            KlantId = x.KlantId;
            Factuurdatum = x.Factuurdatum;
            Vervaldatum = x.Vervaldatum;
            Betaling = x.Betaling;
            BTW = x.BTW;
            Geprint = x.Geprint;
            DigitaalGeprint = x.DigitaalGeprint;
            FactuurAdres = x.FactuurAdres;
            FactuurWoonplaats = x.FactuurWoonplaats;
            FactuurPostcode = x.FactuurPostcode;
            FactuurContactpersoon = x.FactuurContactpersoon;
            FactuurNaam = x.FactuurNaam;
            FactuurReferentie = x.FactuurReferentie;
            FactuurText = x.FactuurText;
            Betaald = x.Betaald;
            OpenstaandBedrag = x.OpenstaandBedrag;
            EmailAdres = x.EmailAdres;
            Contactpersoon = x.Contactpersoon;
            BTWnummer = x.BTWnummer;
            Verstuurd = x.Verstuurd;
        }
    }
}
