using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class PrijsopgaveBedrukteVlaggenModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PrijsopgaveId { get; set; } // Offer ID

        [Required]
        [MaxLength(50)]
        public string Afwerking { get; set; } // Finishing

        [MaxLength(50)]
        public string Bijzonderheden { get; set; } // Special features

        [Required]
        public DateTime DatumPrijsopgave { get; set; } // Offer date

        [Required]
        [ForeignKey("KlantModel")]
        public int KlantId { get; set; } // Customer ID

        [Required]
        [MaxLength(50)]
        public string Levertijd { get; set; } // Delivery time

        [Required]
        [MaxLength(50)]
        public string Materiaal { get; set; } // Material

        [Required]
        [MaxLength(50)]
        public string Verpakking { get; set; } // Packaging

        [Required]
        [ForeignKey("WerknemersModel")]
        public int WerknemerId { get; set; } // Employee ID

        [Required]
        public double BTW { get; set; } // VAT

        public string Notities { get; set; } // Notes

        [Required]
        [MaxLength(50)]
        public string Geprint { get; set; } // Printed

        [Required]
        public string OfferteInfo { get; set; } // Offer info

        [Required]
        [MaxLength(50)]
        public string EmailAdres { get; set; } // Email address

        [Required]
        [MaxLength(50)]
        public string Contactpersoon { get; set; } // Contact person

        public ICollection<PrijsopgaveBedrukteVlaggenRegelsModel> PrijsopgaveBedrukteVlaggenRegelsModel { get; set; } // for later

        public KlantModel Klant { get; set; }

        public WerknemersModel Werknemer { get; set; }
    }
}
