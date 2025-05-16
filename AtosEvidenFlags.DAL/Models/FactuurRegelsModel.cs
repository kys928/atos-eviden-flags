using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class FactuurRegelsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? FactuurregelId { get; set; } = null;

        [ForeignKey("FactuurModel")]
        public int? FactuurId { get; set; } = null;

        [MaxLength(20)]
        public string? Artikelnummer { get; set; } = string.Empty;

        public int? Hoeveelheid { get; set; } = null;

        [MaxLength(70)]
        public string? Omschrijving { get; set; } = string.Empty;

        public double? Prijs { get; set; } = null;

        public int? Sorteervolgorde { get; set; } = null;

        public FactuurModel? Factuur { get; set; } = null;
    }
}
