using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class PrijsopgaveBedrukteVlaggenRegelsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PrijsopgaveRegelId { get; set; }

        [Required]
        [ForeignKey("PrijsopgaveBedrukteVlaggenModel")]
        public int PrijsopgaveId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Formaat { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Kleuren { get; set; } = string.Empty;

        [Required]
        public int Hoeveelheid { get; set; }

        [Required]
        public decimal Prijs { get; set; }

        [Required]
        public decimal Inkoopprijs { get; set; }

        public PrijsopgaveBedrukteVlaggenModel? Prijsopgave { get; set; }
    }
}
