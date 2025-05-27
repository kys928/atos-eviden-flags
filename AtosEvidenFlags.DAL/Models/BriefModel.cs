using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class BriefModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BriefId { get; set; }

        [ForeignKey("KlantModel")]
        public int? KlantId { get; set; }

        [Required]
        public DateTime Briefdatum { get; set; }

        [MaxLength(100)]
        public string? BriefTerAttentieVan { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Onderwerp { get; set; } = string.Empty;

        public string? BriefText { get; set; } = string.Empty;

        [ForeignKey("WerknemerModel")]
        public int? WerknemerId { get; set; }

        public KlantModel? Klant { get; set; } = null;
        public WerknemersModel? Werknemer { get; set; } = null;
    }
}
