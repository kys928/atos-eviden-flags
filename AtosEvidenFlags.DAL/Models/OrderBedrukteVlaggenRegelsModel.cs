using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class OrderBedrukteVlaggenRegelsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderRegelId { get; private set; }

        //TODO foreign key references order bedrukte vlaggen
        [Required]
        public int OrderId { get; private set; }

        [Required]
        [MaxLength(255)]
        public string Formaat { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Type { get; private set; }

        [Required]
        [MaxLength(255)]
        public string Kleuren { get; private set; }

        [Required]
        [MaxLength(60)]
        public string Afbeelding { get; private set; }

        [Required]
        public int Hoeveelheid { get; private set; }

        [Required]
        public decimal Prijs { get; private set; }

        [Required]
        public decimal Inkoopprijs { get; private set; }

        [Required]
        public double BTW { get; private set; }

        [Required]
        public string Notities { get; private set; }

        [Required]
        [MaxLength(70)]
        public string ExtraLevering { get; private set; }

        [Required]
        public decimal ExtraLeveringPrijs { get; private set; }
    }
}
