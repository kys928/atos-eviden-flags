using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class FactuurRegelsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FactuurregelId { get; private set; }

        [Required]
        [ForeignKey("FactuurModel")]
        public int FactuurId { get; private set; }

        [Required]
        [MaxLength(20)]
        public string Artikelnummer { get; private set; }

        [Required]
        public int Hoeveelheid { get; private set; }

        [MaxLength(70)]
        public string Omschrijving { get; private set; }

        [Required]
        public double Prijs { get; private set; }

        [Required]
        public int Sorteervolgorde { get; private set; }

        public FactuurModel Factuur { get; set; }
    }
}
