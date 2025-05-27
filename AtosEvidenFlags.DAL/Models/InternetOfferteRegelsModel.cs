using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class InternetOfferteRegelsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OfferteRegelId { get; set; }

        [ForeignKey("InternetOfferteModel")]
        public int OfferteId { get; set; }

        [Required]
        public int Hoogte { get; set; }

        [Required]
        public int Breedte { get; set; }

        [Required]
        public int Aantal { get; set; }

        [Required]
        public decimal Stuksprijs { get; set; }

        [MaxLength(255)]
        public string? Omschrijving { get; set; } = string.Empty;

        public InternetOfferteModel? InternetOfferte { get; set; }
    }
}
