using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class InternetOfferteModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OfferteId { get; set; }

        [ForeignKey("KlantModel")]
        public int? KlantId { get; set; }

        [ForeignKey("WerknemerModel")]
        public int? WerknemerId { get; set; }

        [Required]
        public DateTime DatumOfferte { get; set; }

        [MaxLength(100)]
        public string? Afwerking { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Verpakking { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Levertijd { get; set; } = string.Empty;

        [Column(TypeName = "TINYINT(1)")]
        public bool? Geprint { get; set; } = null;

        public string? Bijzonderheden { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? EmailAdres { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Betaling { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Contactpersoon { get; set; } = string.Empty;

        public KlantModel? Klant { get; set; } = null;
        public WerknemersModel? Werknemer { get; set; } = null;
    }
}
