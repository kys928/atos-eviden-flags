using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class PrijslijstModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PrijslijstId { get; set; } // Added primary key since none provided

        [Required]
        public int FormaatId { get; set; }

        [Required]
        public int Hoeveelheid { get; set; }

        [Required]
        public int TypeId { get; set; }

        [Required]
        public int Kleuren { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Prijs { get; set; }

        [MaxLength(50)]
        public string? ArtikelCode { get; set; } = string.Empty;
    }
}
