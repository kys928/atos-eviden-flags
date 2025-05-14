using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public string Artikelnummer { get; set; }

        [Required]
        [MaxLength(50)]
        public string Omschrijving { get; set; }

        [Required]
        public decimal Inkoopprijs { get; set; }

        [Required]
        public int Sorteervolgorde { get; set; }

        public PrijsopgaveVlaggenEnMastenModel Prijsopgave { get; set; }
    }
}
