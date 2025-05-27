using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class WinkelverkoopModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WinkelVerkoopId { get; set; }

        [Required]
        public DateTime DatumWinkelverkoop { get; set; }

        [MaxLength(50)]
        public string? Kassabonnummer { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Referentie { get; set; } = string.Empty;

        public string? Notities { get; set; } = string.Empty;

        public int? KlantId { get; set; }

        [MaxLength(100)]
        public string? Naam { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Adres { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Woonplaats { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Postcode { get; set; } = string.Empty;

        [Column(TypeName = "TINYINT(1)")]
        public bool? Geprint { get; set; }

        [MaxLength(100)]
        public string? Betalingsvorm { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Werknemer { get; set; } = string.Empty;

        [Required]
        public double BTW { get; set; }
    }
}
