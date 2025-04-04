using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class FactuurModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FactuurId { get; private set; }

        [Required]
        public int Factuurnummer { get; private set; }

        [Required]
        public int Order { get; private set; }

        [Required]
        public int Huurcontract { get; private set; }

        //TODO Foreign key referencing Klant
        [Required]
        public int KlantId { get; private set; }

        [Required]
        public DateTime Factuurdatum { get; private set; }

        [Required]
        public DateTime Vervaldatum { get; private set; }

        [Required]
        [MaxLength(255)]
        public string Betaling { get; private set; }

        [Required]
        public double BTW { get; private set; }

        [Required]
        public bool Geprint { get; private set; }

        [Required]
        public bool DigitaalGeprint { get; private set; }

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
        [MaxLength(50)]
        public string FactuurNaam { get; private set; }

        [Required]
        [MaxLength(50)]
        public string FactuurReferentie { get; private set; }

        [Required]
        public string FactuurText { get; private set; }

        [Required]
        public bool Betaald { get; private set; }

        [Required]
        public decimal OpenstaandBedrag { get; private set; }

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
        public bool Verstuurd { get; private set; }
    }
}
