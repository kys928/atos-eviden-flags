using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class ArtikelsubgroepModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? ArtikelsubgroepId { get; set; } = null;

        [MaxLength(50)]
        public string? Omschrijving { get; set; } = string.Empty;

        public int? Sorteervolgorde { get; set; } = null;

        public ICollection<ArtikelModel>? ArtikelModel { get; set; } = new List<ArtikelModel>();
    }
}
