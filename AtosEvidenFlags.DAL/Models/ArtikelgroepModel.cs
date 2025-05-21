using System.ComponentModel.DataAnnotations;

namespace AtosEvidenFlags.DAL.Models
{
    public class ArtikelgroepModel
    {
        [Key]
        public int? ArtikelGroepId { get; set; } = null;

        [MaxLength(50)]
        public string? Omschrijving { get; set; } = string.Empty;

        public ICollection<ArtikelModel>? ArtikelModel { get; set; } = new List<ArtikelModel>();
    }
}
