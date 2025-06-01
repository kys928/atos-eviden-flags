using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class OrderBedrukteVlaggenModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? OrderId { get; set; } = null;

        [MaxLength(10)]
        public string? Ordernummer { get; set; } = string.Empty;

        public DateTime? Orderdatum { get; set; } = null;

        public DateTime? Afleverdatum { get; set; } = null;

        public DateTime? Produktiedatum { get; set; } = null;

        [ForeignKey("KlantModel")]
        public int? KlantId { get; set; } = null;

        public int? LeverancierId { get; set; } = null;

        [MaxLength(50)]
        public string? NaamVlag { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Materiaal { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Afwerking { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Betaling { get; set; } = string.Empty;

        public string Referentie { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Bevestiging { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Verpakking { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Beeldmateriaal { get; set; } = string.Empty;

        public int? PrijsopgaveId { get; set; } = null;

        public int? HerhaalOrderId { get; set; } = null;

        public string? Notities { get; set; } = string.Empty;

        public string? NotitiesInkoop { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Bijzonderheden { get; set; } = string.Empty;

        [Column(TypeName = "TINYINT(1)")]
        public bool Geprint { get; set; } = false;

        [Column(TypeName = "TINYINT(1)")]
        public bool ProduktieKlaar { get; set; } = false;

        [Column(TypeName = "TINYINT(1)")]
        public bool Afgeleverd { get; set; } = false;

        [MaxLength(15)]
        public string? Gefactureerd { get; set; } = string.Empty;

        [ForeignKey("WerknemersModel")]
        public int? WerknemerId { get; set; } = null;

        [MaxLength(255)]
        public string? LokatieVlag { get; set; } = string.Empty;

        [MaxLength(5)]
        public string? Label { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Levering { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Sticker { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? EmailAdres { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Contactpersoon { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Referentie { get; set; } = string.Empty;

        public ICollection<OrderBedrukteVlaggenRegelsModel>? OrderBedrukteVlaggenRegelsModel { get; set; } =
            new List<OrderBedrukteVlaggenRegelsModel>();

        public KlantModel? Klant { get; set; }

        public WerknemersModel? Werknemer { get; set; }
    }
}
