using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class PrijsopgaveVlaggenEnMastenModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PrijsopgaveId { get; set; } // Offer ID

        [Required]
        [MaxLength(50)]
        public string Bijzonderheden { get; set; } = string.Empty; // Special requirements

        [Required]
        public DateTime DatumPrijsopgave { get; set; } // Offer date

        [Required]
        [ForeignKey("KlantModel")]
        public int KlantId { get; set; } // Client ID

        [Required]
        [MaxLength(50)]
        public string Levertijd { get; set; } = string.Empty; // Delivery time

        [Required]
        public double BTW { get; set; } // VAT

        [Required]
        [ForeignKey("WerknemersModel")]
        public int WerknemerId { get; set; } // Employee ID

        [Required]
        public string Notities { get; set; } = string.Empty; // Notes

        [Required]
        [MaxLength(50)]
        public string Geprint { get; set; } = string.Empty; // Printed

        [Required]
        public string OfferteInfo { get; set; } = string.Empty; // Offer info

        [Required]
        [MaxLength(50)]
        public string EmailAdres { get; set; } = string.Empty; // Email address

        [Required]
        [MaxLength(50)]
        public string Contactpersoon { get; set; } = string.Empty; // Contact person

        [Required]
        [MaxLength(50)]
        public string? Template { get; set; } //Template

        public string? Referentie { get; set; } //Reference

        public ICollection<PrijsopgaveVlaggenEnMastenRegelsModel> PrijsopgaveVlaggenEnMastenRegelsModel { get; set; } =
            new List<PrijsopgaveVlaggenEnMastenRegelsModel>(); // Offer lines

        public virtual WerknemersModel? Werknemer { get; set; }
        public virtual KlantModel? Klant { get; set; }
    }
}
