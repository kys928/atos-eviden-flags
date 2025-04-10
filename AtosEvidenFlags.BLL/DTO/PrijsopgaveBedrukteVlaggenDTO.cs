using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class PrijsopgaveBedrukteVlaggenDTO
    {
        public int PrijsopgaveId { get; set; }
        public string Afwerking { get; set; }
        public string Bijzonderheden { get; set; }
        public DateTime DatumPrijsopgave { get; set; }
        public int KlantId { get; set; }
        public string Levertijd { get; set; }
        public string Materiaal { get; set; }
        public string Verpakking { get; set; }
        public int WerknemerId { get; set; }
        public double BTW { get; set; }
        public string Notities { get; set; }
        public string Geprint { get; set; }
        public string OfferteInfo { get; set; }
        public string EmailAdres { get; set; }
        public string Contactpersoon { get; set; }

        public PrijsopgaveBedrukteVlaggenDTO() { }
        public PrijsopgaveBedrukteVlaggenDTO(PrijsopgaveBedrukteVlaggenModel x) {
            PrijsopgaveId = x.PrijsopgaveId;
            Afwerking = x.Afwerking;
            Bijzonderheden = x.Bijzonderheden;
            DatumPrijsopgave = x.DatumPrijsopgave;
            KlantId = x.KlantId;
            Levertijd = x.Levertijd;
            Materiaal = x.Materiaal;
            Verpakking = x.Verpakking;
            WerknemerId = x.WerknemerId;
            BTW = x.BTW;
            Notities = x.Notities;
            Geprint = x.Geprint;
            OfferteInfo = x.OfferteInfo;
            EmailAdres = x.EmailAdres;
            Contactpersoon = x.Contactpersoon;
        }
    }
}