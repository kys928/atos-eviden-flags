using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class OrderBedrukteVlaggenRegelsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderRegelId { get; set; }

        [ForeignKey("OrderBedrukteVlaggenModel")]
        public int OrderId { get; set; }

        [MaxLength(255)]
        public string Formaat { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Type { get; set; } = string.Empty;

        [MaxLength(255)]
        public string Kleuren { get; set; } = string.Empty;

        [MaxLength(60)]
        public string Afbeelding { get; set; } = string.Empty;

        public int Hoeveelheid { get; set; }

        public decimal Prijs { get; set; }

        public decimal Inkoopprijs { get; set; }

        public double BTW { get; set; }

        public string? Notities { get; set; } = null;

        [MaxLength(70)]
        public string? ExtraLevering { get; set; } = null;

        public decimal ExtraLeveringPrijs { get; set; }

        public OrderBedrukteVlaggenModel? Order { get; set; } = null;
    }
}
