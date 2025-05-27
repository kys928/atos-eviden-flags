using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class PrijsopgaveVlaggenEnMastenRegelsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PrijsopgaveRegelId { get; set; }

        [Required]
        [ForeignKey("PrijsopgaveVlaggenEnMastenModel")]
        public int PrijsopgaveId { get; set; }

        [Required]
        public int Hoeveelheid { get; set; }

        [Required]
        public decimal Prijs { get; set; }

        [Required]
        [MaxLength(50)]
        public string Artikelnummer { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Omschrijving { get; set; } = string.Empty;

        [Required]
        public decimal Inkoopprijs { get; set; }

        [Required]
        public int Sorteervolgorde { get; set; }

        public PrijsopgaveVlaggenEnMastenModel? Prijsopgave { get; set; }
    }
}
