using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class OrderVlaggenEnMastenRegelsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderRegelId { get; set; }

        [Required]
        [ForeignKey("OrderVlaggenEnMastenModel")]
        public int OrderId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Artikelnummer { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Omschrijving { get; set; } = string.Empty;

        [Required]
        public int Hoeveelheid { get; set; }

        [Required]
        public decimal Prijs { get; set; }

        [Required]
        public decimal Inkoopprijs { get; set; }

        public string? Notities { get; set; }

        [Required]
        public int Sorteervolgorde { get; set; }

        public OrderVlaggenEnMastenModel? Order { get; set; }
    }
}
