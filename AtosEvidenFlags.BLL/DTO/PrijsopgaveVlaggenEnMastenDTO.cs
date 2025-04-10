using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class PrijsopgaveVlaggenEnMastenDTO
    {
        public int PrijsopgaveId { get; set; }
        public string Bijzonderheden { get; set; }
        public DateTime DatumPrijsopgave { get; set; }
        public int KlantId { get; set; }
        public string Levertijd { get; set; }
        public double BTW { get; set; }
        public int WerknemerId { get; set; }
        public string Notities { get; set; }
        public string Geprint { get; set; }
        public string OfferteInfo { get; set; }
        public string EmailAdres { get; set; }
        public string Contactpersoon { get; set; }
        public string Template { get; set; }

        public PrijsopgaveVlaggenEnMastenDTO() { }
        public PrijsopgaveVlaggenEnMastenDTO(PrijsopgaveVlaggenEnMastenModel x) {
            PrijsopgaveId = x.PrijsopgaveId;
            Bijzonderheden = x.Bijzonderheden;
            DatumPrijsopgave = x.DatumPrijsopgave;
            KlantId = x.KlantId;
            Levertijd = x.Levertijd;
            BTW = x.BTW;
            WerknemerId = x.WerknemerId;
            Notities = x.Notities;
            Geprint = x.Geprint;
            OfferteInfo = x.OfferteInfo;
            EmailAdres = x.EmailAdres;
            Contactpersoon = x.Contactpersoon;
            Template = x.Template;
        }
    }
}
