using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class HuurcontractRegelsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? HuurcontractRegelId { get; set; } = null;

        [ForeignKey("HuurcontractModel")]
        public int? HuurcontractId { get; set; } = null;

        [MaxLength(20)]
        public string? Artikelnummer { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Omschrijving { get; set; } = string.Empty;

        public int? Hoeveelheid { get; set; } = null;

        public double? Prijs { get; set; } = null;

        public string? Notities { get; set; } = string.Empty;

        public int? Sorteervolgorde { get; set; } = null;

        public HuurcontractModel? Huurcontract { get; set; } = null;
    }
}
