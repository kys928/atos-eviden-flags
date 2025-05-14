using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class OrderBedrukteVlaggenModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public required int OrderId { get; set; }

        [Required]
        [MaxLength(10)]
        public required string Ordernummer { get; set; }

        [Required]
        public DateTime Orderdatum { get; set; }

        [Required]
        public DateTime Afleverdatum { get; set; }

        [Required]
        public DateTime Produktiedatum { get; set; }

        [Required]
        [ForeignKey("KlantModel")]
        public required int KlantId { get; set; }

        [Required]
        public required int LeverancierId { get; set; }

        [Required]
        [MaxLength(50)]
        public required string NaamVlag { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Materiaal { get; set; }

        [Required]
        [MaxLength(255)]
        public required string Afwerking { get; set; }

        [Required]
        [MaxLength(255)]
        public required string Betaling { get; set; }

        [Required]
        [MaxLength(255)]
        public required string Bevestiging { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Verpakking { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Beeldmateriaal { get; set; }

        [Required]
        public required int PrijsopgaveId { get; set; }

        [Required]
        public required int HerhaalOrderId { get; set; }

        public required string Notities { get; set; }

        public required string NotitiesInkoop { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Bijzonderheden { get; set; }

        [Column(TypeName = "TINYINT(1)")]
        [Required]
        public bool Geprint { get; set; }

        [Column(TypeName = "TINYINT(1)")]
        [Required]
        public bool ProduktieKlaar { get; set; }

        [Column(TypeName = "TINYINT(1)")]
        [Required]
        public bool Afgeleverd { get; set; }

        [Required]
        [MaxLength(15)]
        public required string Gefactureerd { get; set; }

        [Required]
        [ForeignKey("WerknemersModel")]
        public required int WerknemerId { get; set; }

        [Required]
        [MaxLength(255)]
        public required string LokatieVlag { get; set; }

        [Required]
        [MaxLength(5)]
        public required string Label { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Levering { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Sticker { get; set; }

        [Required]
        [MaxLength(50)]
        public required string EmailAdres { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Contactpersoon { get; set; }

        public required ICollection<OrderBedrukteVlaggenRegelsModel> OrderBedrukteVlaggenRegelsModel { get; set; }

        public KlantModel Klant { get; set; }

        public WerknemersModel Werknemer { get; set; }
    }
}
