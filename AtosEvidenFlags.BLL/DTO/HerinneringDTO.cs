using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class HerinneringDTO
    {
        public int? HerinneringId { get; set; }
        public int? KlantId { get; set; }
        public string BriefTerAttentieVan { get; set; }
        public DateTime? Herinneringdatum { get; set; }
        public string Onderwerp { get; set; }
        public string HerinneringText { get; set; }
        public int? WerknemerId { get; set; }
        public string FactuurAdres { get; set; }
        public string FactuurWoonplaats { get; set; }
        public string FactuurPostcode { get; set; }
        public string FactuurNaam { get; set; }
        public string EmailAdres { get; set; }

        public HerinneringDTO() { }

        public HerinneringDTO(HerinneringModel x)
        {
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
