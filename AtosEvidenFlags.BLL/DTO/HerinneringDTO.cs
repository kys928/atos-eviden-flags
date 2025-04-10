using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class HerinneringDTO
    {
        public int HerinneringId { get; private set; }
        public int KlantId { get; private set; }
        public string BriefTerAttentieVan { get; private set; }
        public DateTime Herinneringdatum { get; private set; }
        public string Onderwerp { get; private set; }
        public string HerinneringText { get; private set; }
        public int WerknemerId { get; private set; }
        public string FactuurAdres { get; private set; }
        public string FactuurWoonplaats { get; private set; }
        public string FactuurPostcode { get; private set; }
        public string FactuurNaam { get; private set; }
        public string EmailAdres { get; private set; }

        public HerinneringDTO() { }
        public HerinneringDTO(HerinneringModel x) {
            HerinneringId = x.HerinneringId;
            KlantId = x.KlantId;
            BriefTerAttentieVan = x.BriefTerAttentieVan;
            Herinneringdatum = x.Herinneringdatum;
            Onderwerp = x.Onderwerp;
            HerinneringText = x.HerinneringText;
            WerknemerId = x.WerknemerId;
            FactuurAdres = x.FactuurAdres;
            FactuurWoonplaats = x.FactuurWoonplaats;
            FactuurPostcode = x.FactuurPostcode;
            FactuurNaam = x.FactuurNaam;
            EmailAdres = x.EmailAdres;
        }
    }
}
