using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class FactuurModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? FactuurId { get; set; } = null;

        public int? Factuurnummer { get; set; } = null;

        public int? Order { get; set; } = null;

        public int? Huurcontract { get; set; } = null;

        [ForeignKey("KlantModel")]
        public int? KlantId { get; set; } = null;

        [Required]
        public DateTime? Factuurdatum { get; set; } = null;

        [Required]
        public DateTime? Vervaldatum { get; set; } = null;

        [MaxLength(255)]
        public string Betaling { get; set; } = string.Empty;

        [Required]
        public double? BTW { get; set; } = null;

        [Column(TypeName = "TINYINT(1)")]
        [Required]
        public bool? Geprint { get; set; } = null;

        [Column(TypeName = "TINYINT(1)")]
        [Required]
        public bool? DigitaalGeprint { get; set; } = null;

        [MaxLength(50)]
        public string FactuurAdres { get; set; } = string.Empty;

        [MaxLength(50)]
        public string FactuurWoonplaats { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? FactuurPostcode { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? FactuurContactpersoon { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? FactuurNaam { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? FactuurReferentie { get; set; } = string.Empty;

        public string? FactuurText { get; set; } = string.Empty;

        [Column(TypeName = "TINYINT(1)")]
        public bool? Betaald { get; set; } = null;

        public decimal? OpenstaandBedrag { get; set; } = null;

        [MaxLength(50)]
        public string? EmailAdres { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Contactpersoon { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? BTWnummer { get; set; } = string.Empty;

        [Column(TypeName = "TINYINT(1)")]
        public bool? Verstuurd { get; set; } = null;

        public KlantModel? Klant { get; set; } = null;

        public ICollection<FactuurRegelsModel>? Factuurregels { get; set; } =
            new List<FactuurRegelsModel>();
    }
}
