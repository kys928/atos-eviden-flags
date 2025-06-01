using System.ComponentModel.DataAnnotations.Schema;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class PrijsopgaveBedrukteVlaggenRegelsDTO
    {
        public int PrijsopgaveRegelId { get; set; }
        public int? PrijsopgaveId { get; set; }
        public string Formaat { get; set; }
        public string Type { get; set; }
        public string Kleuren { get; set; }
        public int Hoeveelheid { get; set; }
        public decimal Prijs { get; set; }
        public decimal? Inkoopprijs { get; set; }

        [NotMapped]
        public decimal Totaal => Math.Round((decimal)(Hoeveelheid * Prijs), 2);

        public PrijsopgaveBedrukteVlaggenRegelsDTO() { }

        public PrijsopgaveBedrukteVlaggenRegelsDTO(PrijsopgaveBedrukteVlaggenRegelsModel x)
        {
            PrijsopgaveRegelId = x.PrijsopgaveRegelId;
            PrijsopgaveId = x.PrijsopgaveId;
            Formaat = x.Formaat;
            Type = x.Type;
            Kleuren = x.Kleuren;
            Hoeveelheid = x.Hoeveelheid;
            Prijs = x.Prijs;
            Inkoopprijs = x.Inkoopprijs;
        }
    }
}
