using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class HerinneringModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? HerinneringId { get; set; } = null;

        [ForeignKey("KlantModel")]
        public int? KlantId { get; set; } = null;

        [MaxLength(50)]
        public string? BriefTerAttentieVan { get; set; } = string.Empty;

        public DateTime? Herinneringdatum { get; set; } = null;

        [MaxLength(50)]
        public string? Onderwerp { get; set; } = string.Empty;

        public string? HerinneringText { get; set; } = string.Empty;

        [ForeignKey("WerknemersModel")]
        public int? WerknemerId { get; set; } = null;

        [MaxLength(50)]
        public string? FactuurAdres { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? FactuurWoonplaats { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? FactuurPostcode { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? FactuurNaam { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? EmailAdres { get; set; } = string.Empty;

        public ICollection<HerinneringFactuurModel>? HerinneringFactuur { get; set; } =
            new List<HerinneringFactuurModel>();

        public KlantModel? Klant { get; set; } = null;

        public WerknemersModel? Werknemer { get; set; } = null;
    }
}
