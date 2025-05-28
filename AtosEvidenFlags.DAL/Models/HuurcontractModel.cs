using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class HuurcontractModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? HuurcontractId { get; set; } = null;

        [ForeignKey("KlantModel")]
        public int? KlantId { get; set; } = null;

        public DateTime? HurenVanaf { get; set; } = null;

        public DateTime? HurenTot { get; set; } = null;

        public DateTime? Orderdatum { get; set; } = null;

        public string? Referentie { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Acceptatie { get; set; } = string.Empty;

        public double? BTW { get; set; } = null;

        [MaxLength(255)]
        public string? Betaling { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Bijzonderheden { get; set; } = string.Empty;

        public string? Notities { get; set; } = string.Empty;

        [Column(TypeName = "TINYINT(1)")]
        public bool? Geprint { get; set; } = null;

        [MaxLength(255)]
        public string? Afgeleverd { get; set; } = string.Empty;

        [MaxLength(15)]
        public string? Gefactureerd { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? AfleverAdres { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? AfleverWoonplaats { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? AfleverPostcode { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? AfleverContactpersoon { get; set; } = string.Empty;

        [MaxLength(15)]
        public string? AfleverTelefoon { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? AfleverNaam { get; set; } = string.Empty;

        public string? OfferteInfo { get; set; } = string.Empty;

        [ForeignKey("WerknemersModel")]
        public int? WerknemerId { get; set; } = null;

        [MaxLength(50)]
        public string? EmailAdres { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? ContactPersoon { get; set; } = string.Empty;

        public KlantModel? Klant { get; set; } = null;

        public WerknemersModel? Werknemer { get; set; } = null;

        public ICollection<HuurcontractRegelsModel>? Huurcontractregels { get; set; } =
            new List<HuurcontractRegelsModel>();
    }
}
