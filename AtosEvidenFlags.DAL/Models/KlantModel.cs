using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class KlantModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int KlantId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Naam { get; set; }

        [Required]
        [MaxLength(50)]
        public string Adres { get; set; }

        [Required]
        [MaxLength(50)]
        public string Woonplaats { get; set; }

        [Required]
        [MaxLength(50)]
        public string Postcode { get; set; }

        [Required]
        [MaxLength(50)]
        public string Telefoon { get; set; }

        [Required]
        [MaxLength(50)]
        public string Fax { get; set; }

        [Required]
        [MaxLength(50)]
        public string EmailAdres { get; set; }

        [Required]
        [MaxLength(50)]
        public string Contactpersoon { get; set; }

        [Required]
        [MaxLength(50)]
        public string BTWnummer { get; set; }

        [Required]
        public string Notities { get; set; }

        [Required]
        public int Debiteurnummer { get; set; }

        [Required]
        [MaxLength(50)]
        public string FactuurNaam { get; set; }

        [Required]
        [MaxLength(50)]
        public string FactuurAdres { get; set; }

        [Required]
        [MaxLength(50)]
        public string FactuurWoonplaats { get; set; }

        [Required]
        [MaxLength(50)]
        public string FactuurPostcode { get; set; }

        [Required]
        [MaxLength(50)]
        public string FactuurContactpersoon { get; set; }

        [Required]
        public string NotitiesContactpersoon { get; set; }

        [Required]
        [MaxLength(50)]
        public string GevondenIn { get; set; }

        [Required]
        [MaxLength(50)]
        public string FactuurEmail { get; set; }

        [Required]
        [MaxLength(50)]
        public string Geblokkeerd { get; set; }

        public ICollection<PrijsopgaveBedrukteVlaggenModel> PrijsopgaveBedrukteVlaggenModel { get; set; }
        public ICollection<PrijsopgaveVlaggenEnMastenModel> PrijsopgaveVlaggenEnMastenModel { get; set; }
        public ICollection<OrderVlaggenEnMastenModel> OrderVlaggenEnMastenModel { get; set; }
        public ICollection<FactuurModel> Factuur { get; set; }
        public ICollection<HerinneringModel> Herinnering { get; set; }
        public ICollection<HuurcontractModel> Huurcontract { get; set; }
        public ICollection<OrderBedrukteVlaggenModel> OrderBedrukteVlaggen { get; set; }
    }
}
