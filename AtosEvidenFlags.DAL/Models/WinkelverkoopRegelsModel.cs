using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class WinkelverkoopRegelsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WinkelVerkoopRegelId { get; set; }

        [ForeignKey("WinkelverkoopModel")]
        public int WinkelVerkoopId { get; set; }

        [MaxLength(50)]
        public string? Artikelnummer { get; set; } = string.Empty;

        public int Hoeveelheid { get; set; }

        [MaxLength(255)]
        public string? Omschrijving { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Prijs { get; set; }

        public int Sorteervolgorde { get; set; }

        public WinkelverkoopModel? Winkelverkoop { get; set; }
    }
}
