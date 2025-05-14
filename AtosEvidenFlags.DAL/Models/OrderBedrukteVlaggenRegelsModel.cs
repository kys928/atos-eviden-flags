using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class OrderBedrukteVlaggenRegelsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderRegelId { get; private set; }

        [Required]
        [ForeignKey("OrderBedrukteVlaggenModel")]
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

        public string Notities { get; private set; }

        [MaxLength(70)]
        public string ExtraLevering { get; private set; }

        public decimal ExtraLeveringPrijs { get; private set; }

        public OrderBedrukteVlaggenModel Order { get; set; }
    }
}
