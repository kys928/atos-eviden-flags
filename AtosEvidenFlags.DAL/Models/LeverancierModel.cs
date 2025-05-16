using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AtosEvidenFlags.DAL.Models
{
    public class LeverancierModel
    {
        [Key]
        public int? LeverancierId { get; set; } = null;

        [MaxLength(50)]
        public string? Naam { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Adres { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Woonplaats { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Postcode { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Telefoon { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Fax { get; set; } = string.Empty;

        [MaxLength(50)]
        [EmailAddress]
        public string? EmailAdres { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Contactpersoon { get; set; } = string.Empty;

        public string? Notities { get; set; } = string.Empty;

        public ICollection<DruktypeModel> Druktypes { get; set; } = new List<DruktypeModel>();
    }
}
