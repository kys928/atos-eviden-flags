using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class HuurcontractModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HuurcontractId { get; private set; }

        [Required]
        [ForeignKey("KlantModel")]
        public int KlantId { get; private set; }

        [Required]
        public DateTime HurenVanaf { get; private set; }

        [Required]
        public DateTime HurenTot { get; private set; }

        [Required]
        public DateTime Orderdatum { get; private set; }

        [Required]
        [MaxLength(255)]
        public string Acceptatie { get; private set; }

        [Required]
        public double BTW { get; private set; }

        [Required]
        [MaxLength(255)]
        public string Betaling { get; private set; }

        [MaxLength(50)]
        public string Bijzonderheden { get; private set; }

        public string Notities { get; private set; }

        [Column(TypeName = "TINYINT(1)")]
        [Required]
        public bool Geprint { get; private set; }

        [Required]
        [MaxLength(255)]
        public string Afgeleverd { get; private set; }

        [Required]
        [MaxLength(15)]
        public string Gefactureerd { get; private set; }

        [Required]
        [MaxLength(50)]
        public string AfleverAdres { get; private set; }

        [Required]
        [MaxLength(50)]
        public string AfleverWoonplaats { get; private set; }

        [Required]
        [MaxLength(50)]
        public string AfleverContactpersoon { get; private set; }

        [Required]
        [MaxLength(15)]
        public string AfleverTelefoon { get; private set; }

        [Required]
        [MaxLength(50)]
        public string AfleverNaam { get; private set; }

        [Required]
        public string OfferteInfo { get; private set; }

        [Required]
        [ForeignKey("WerknemersModel")]
        public int WerknemerId { get; private set; }

        [Required]
        [MaxLength(50)]
        public string EmailAdres { get; private set; }

        [Required]
        [MaxLength(50)]
        public string ContactPersoon { get; private set; }

        public KlantModel Klant { get; set; }
        public WerknemersModel Werknemer { get; set; }

        public ICollection<HuurcontractRegelsModel> Huurcontractregels { get; set; }
    }
}
