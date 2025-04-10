using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class FactuurDTO
    {
        public int FactuurId { get; private set; }
        public int Factuurnummer { get; private set; }
        public int Order { get; private set; }
        public int Huurcontract { get; private set; }
        public int KlantId { get; private set; }
        public DateTime Factuurdatum { get; private set; }
        public DateTime Vervaldatum { get; private set; }
        public string Betaling { get; private set; }
        public double BTW { get; private set; }
        public bool Geprint { get; private set; }
        public bool DigitaalGeprint { get; private set; }
        public string FactuurAdres { get; private set; }
        public string FactuurWoonplaats { get; private set; }
        public string FactuurPostcode { get; private set; }
        public string FactuurContactpersoon { get; private set; }
        public string FactuurNaam { get; private set; }
        public string FactuurReferentie { get; private set; }
        public string FactuurText { get; private set; }
        public bool Betaald { get; private set; }
        public decimal OpenstaandBedrag { get; private set; }
        public string EmailAdres { get; private set; }
        public string Contactpersoon { get; private set; }
        public string BTWnummer { get; private set; }
        public bool Verstuurd { get; private set; }

        public FactuurDTO() { }

        public FactuurDTO(FactuurModel x) {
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
