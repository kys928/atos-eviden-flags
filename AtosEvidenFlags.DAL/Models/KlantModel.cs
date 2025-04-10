using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class KlantModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int KlantId { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Naam { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Adres { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Woonplaats { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Postcode { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Telefoon { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Fax { get; private set; }

        [Required]
        [MaxLength(50)]
        public string EmailAdres { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Contactpersoon { get; private set; }

        [Required]
        [MaxLength(50)]
        public string BTWnummer { get; private set; }

        [Required]
        public string Notities { get; private set; }

        [Required]
        public int Debiteurnummer { get; private set; }

        [Required]
        [MaxLength(50)]
        public string FactuurNaam { get; private set; }

        [Required]
        [MaxLength(50)]
        public string FactuurAdres { get; private set; }

        [Required]
        [MaxLength(50)]
        public string FactuurWoonplaats { get; private set; }

        [Required]
        [MaxLength(50)]
        public string FactuurPostcode { get; private set; }

        [Required]
        [MaxLength(50)]
        public string FactuurContactpersoon { get; private set; }

        [Required]
        public string NotitiesContactpersoon { get; private set; }

        [Required]
        [MaxLength(50)]
        public string GevondenIn { get; private set; }

        [Required]
        [MaxLength(50)]
        public string FactuurEmail { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Geblokkeerd { get; private set; }

        public ICollection<PrijsopgaveBedrukteVlaggenModel> PrijsopgaveBedrukteVlaggenModel { get; set; }
        public ICollection<PrijsopgaveVlaggenEnMastenModel> PrijsopgaveVlaggenEnMastenModel { get; set; }
        public ICollection<OrderVlaggenEnMastenModel> OrderVlaggenEnMastenModel { get; set; }
        public ICollection<FactuurModel> Factuur { get; set; }
        public ICollection<HerinneringModel> Herinnering { get; set; }
        public ICollection<HuurcontractModel> Huurcontract { get; set; }
        public ICollection<OrderBedrukteVlaggenModel> OrderBedrukteVlaggen { get; set; }
    }
}
