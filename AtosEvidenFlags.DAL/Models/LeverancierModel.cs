using System.ComponentModel.DataAnnotations;

namespace AtosEvidenFlags.DAL.Models
{
    public class LeverancierModel
    {
        [Key]
        public required int LeverancierId { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Naam { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Adres { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Woonplaats { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Postcode { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Telefoon { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Fax { get; set; }

        [Required]
        [MaxLength(50)]
        [EmailAddress]
        public required string EmailAdres { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Contactpersoon { get; set; }

        [Required]
        public required string Notities { get; set; }

        public ICollection<DruktypeModel> Druktypes { get; set; }
    }
}

