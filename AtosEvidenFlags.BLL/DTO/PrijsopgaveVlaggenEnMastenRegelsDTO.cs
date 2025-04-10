using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class PrijsopgaveVlaggenEnMastenRegelsDTO
    {
        public int PrijsopgaveRegelId { get; set; }
        public int PrijsopgaveId { get; set; }
        public int Hoeveelheid { get; set; }
        public decimal Prijs { get; set; }
        public string Artikelnummer { get; set; }
        public string Omschrijving { get; set; }
        public decimal Inkoopprijs { get; set; }
        public int Sorteervolgorde { get; set; }

        public PrijsopgaveVlaggenEnMastenRegelsDTO() { }
        public PrijsopgaveVlaggenEnMastenRegelsDTO(PrijsopgaveVlaggenEnMastenRegelsModel x) {
            PrijsopgaveRegelId = x.PrijsopgaveRegelId;
            PrijsopgaveId = x.PrijsopgaveId;
            Hoeveelheid = x.Hoeveelheid;
            Prijs = x.Prijs;
            Artikelnummer = x.Artikelnummer;
            Omschrijving = x.Omschrijving;
            Inkoopprijs = x.Inkoopprijs;
            Sorteervolgorde = x.Sorteervolgorde;
        }
    }
}
