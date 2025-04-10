using System.ComponentModel.DataAnnotations;

namespace AtosEvidenFlags.DAL.Models
{
    public class ArtikelgroepModel
    {
        [Key]
        public required int ArtikelGroepId { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Omschrijving { get; set; }

        public ICollection<ArtikelModel> ArtikelModel { get; set; }
    }
}
