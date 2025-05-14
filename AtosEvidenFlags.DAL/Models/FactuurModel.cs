using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class FactuurModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FactuurId { get; set; }

        [Required]
        public int Factuurnummer { get; set; }

        [Required]
        public int Order { get; set; }

        [Required]
        public int Huurcontract { get; set; }

        [Required]
        [ForeignKey("KlantModel")]
        public int KlantId { get; set; }

        [Required]
        public DateTime Factuurdatum { get; set; }

        [Required]
        public DateTime Vervaldatum { get; set; }

        [Required]
        [MaxLength(255)]
        public string Betaling { get; set; }

        [Required]
        public double BTW { get; set; }

        [Column(TypeName = "TINYINT(1)")]
        [Required]
        public bool Geprint { get; set; }

        [Column(TypeName = "TINYINT(1)")]
        [Required]
        public bool DigitaalGeprint { get; set; }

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
        [MaxLength(50)]
        public string FactuurNaam { get; set; }

        [Required]
        [MaxLength(50)]
        public string FactuurReferentie { get; set; }

        [Required]
        public string FactuurText { get; set; }

        [Column(TypeName = "TINYINT(1)")]
        [Required]
        public bool Betaald { get; set; }

        [Required]
        public decimal OpenstaandBedrag { get; set; }

        [Required]
        [MaxLength(50)]
        public string EmailAdres { get; set; }

        [Required]
        [MaxLength(50)]
        public string Contactpersoon { get;  set; }

        [Required]
        [MaxLength(50)]
        public string BTWnummer { get; set; }

        [Column(TypeName = "TINYINT(1)")]
        [Required]
        public bool Verstuurd { get; private set; }
        public KlantModel Klant { get; set; }

        public ICollection<FactuurRegelsModel> Factuurregels { get; set; }
    }
}
