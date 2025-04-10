using System.ComponentModel.DataAnnotations;
<<<<<<< HEAD
using System.ComponentModel.DataAnnotations.Schema;
=======
>>>>>>> 7030a946e9c63212c0f5bfbcd43967936d55426b

namespace AtosEvidenFlags.DAL.Models
{
    public class ArtikelModel
    {
<<<<<<< HEAD
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
=======
        
>>>>>>> 7030a946e9c63212c0f5bfbcd43967936d55426b
        public required int ArtikelId { get; set; }

        [Required]
        public required int ArtikelGroep { get; set; }

        [Required]
        public required int ArtikelSubgroep { get; set; }
        
        [Key]
        [Required]
        [MaxLength(50)]
        public required string Artikelnummer { get; set; }

<<<<<<< HEAD
        [MaxLength(50)]
        public required string Omschrijving { get; set; }

        [MaxLength(255)]
        public required string OmschrijvingLang { get; set; }

=======
        [Required]
        [MaxLength(50)]
        public required string Omschrijving { get; set; }

        [Required]
        [MaxLength(50)]
        public required string OmschrijvingLang { get; set; }

        [Required]
>>>>>>> 7030a946e9c63212c0f5bfbcd43967936d55426b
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
<<<<<<< HEAD
        public required string VoorraadArtikel { get; set; }

=======
        public required string Webwinkel { get; set; }

        [Required]
        [MaxLength(50)]
        public required string VoorraadArtikel { get; set; }

        [Required]
>>>>>>> 7030a946e9c63212c0f5bfbcd43967936d55426b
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
