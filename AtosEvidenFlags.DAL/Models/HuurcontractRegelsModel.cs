using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class HuurcontractRegelsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HuurcontractRegelId { get; private set; }

        [Required]
        [ForeignKey("HuurcontractModel")]
        public int HuurcontractId { get; private set; }

        [Required]
        [MaxLength(20)]
        public string Artikelnummer { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Omschrijving { get; private set; }

        [Required]
        public int Hoeveelheid { get; private set; }

        [Required]
        public double Prijs { get; private set; }

        public string Notities { get; private set; }

        [Required]
        public int Sorteervolgorde { get; private set; }

        public HuurcontractModel Huurcontract { get; set; }
    }
}
