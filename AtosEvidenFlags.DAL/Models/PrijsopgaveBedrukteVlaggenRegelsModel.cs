using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public string Formaat { get; set; }

        [Required]
        [MaxLength(50)]
        public string Type { get; set; }

        [Required]
        [MaxLength(50)]
        public string Kleuren { get; set; }

        [Required]
        public int Hoeveelheid { get; set; }

        [Required]
        public decimal Prijs { get; set; }

        [Required]
        public decimal Inkoopprijs { get; set; }

        public PrijsopgaveBedrukteVlaggenModel Prijsopgave { get; set; }
    }
}
