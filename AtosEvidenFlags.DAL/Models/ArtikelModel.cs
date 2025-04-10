using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class ArtikelModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public required int ArtikelId { get; set; }

        [Required]
        [ForeignKey("ArtikelgroepModel")]
        public required int ArtikelGroep { get; set; }

        [Required]
        [ForeignKey("ArtikelsubgroepModel")]
        public required int ArtikelSubgroep { get; set; }
        
        [Key]
        [Required]
        [MaxLength(50)]
        public required string Artikelnummer { get; set; }

        [MaxLength(50)]
        public required string Omschrijving { get; set; }

        [MaxLength(255)]
        public required string OmschrijvingLang { get; set; }

        [MaxLength(50)]
        public required string OmschrijvingVoorKoppeling { get; set; }

        [Required]
        public required int FormaatId { get; set; }

        [Required]
        public required int MastId { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public required decimal Prijs { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public required decimal Actieprijs { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public required decimal Inkoopprijs { get; set; }

        [Required]
        [MaxLength(50)]
        public required string VoorraadArtikel { get; set; }

        [MaxLength(50)]
        public required string Afbeelding { get; set; }

        [Required]
        public required int Aantal { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public required DateTime ActieVan { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public required DateTime ActieTot { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Verzendkosten { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public required DateTime DatumWijziging { get; set; }
    }
}
