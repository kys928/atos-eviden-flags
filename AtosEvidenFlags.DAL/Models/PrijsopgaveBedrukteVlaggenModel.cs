using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class PrijsopgaveBedrukteVlaggenModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? PrijsopgaveId { get; set; } // Offer ID

        [MaxLength(50)]
        public string? Afwerking { get; set; } = string.Empty; // Finishing

        [MaxLength(50)]
        public string? Bijzonderheden { get; set; } // Special features

        public DateTime DatumPrijsopgave { get; set; } // Offer date

        [ForeignKey("KlantModel")]
        public int? KlantId { get; set; } // Customer ID

        [MaxLength(50)]
        public string? Levertijd { get; set; } = string.Empty; // Delivery time

        [MaxLength(50)]
        public string? Materiaal { get; set; } = string.Empty; // Material

        [MaxLength(50)]
        public string? Verpakking { get; set; } = string.Empty; // Packaging

        [ForeignKey("WerknemersModel")]
        public int? WerknemerId { get; set; } // Employee ID

        public double BTW { get; set; } // VAT

        public string? Notities { get; set; } // Notes

        [MaxLength(50)]
        public string? Geprint { get; set; } = string.Empty; // Printed

        public string? OfferteInfo { get; set; } = string.Empty; // Offer info

        [MaxLength(50)]
        public string? EmailAdres { get; set; } = string.Empty; // Email address

        [MaxLength(50)]
        public string? Contactpersoon { get; set; } = string.Empty; // Contact person

        public ICollection<PrijsopgaveBedrukteVlaggenRegelsModel>? PrijsopgaveBedrukteVlaggenRegelsModel { get; set; } =
            new List<PrijsopgaveBedrukteVlaggenRegelsModel>(); // for later

        public KlantModel? Klant { get; set; }

        public WerknemersModel? Werknemer { get; set; }
    }
}
