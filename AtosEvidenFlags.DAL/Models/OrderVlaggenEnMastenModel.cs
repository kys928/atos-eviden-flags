using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class OrderVlaggenEnMastenModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Ordernummer { get; set; }

        [Required]
        public DateTime Orderdatum { get; set; }

        [Required]
        public DateTime Afleverdatum { get; set; }

        [Required]
        [ForeignKey("KlantModel")]
        public int KlantId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Betaling { get; set; }

        [Required]
        [MaxLength(50)]
        public string Bevestiging { get; set; }

        [Required]
        public int PrijsopgaveId { get; set; }

        [Required]
        public double BTW { get; set; }

        [MaxLength(50)]
        public string Bijzonderheden { get; set; }

        public string Notities { get; set; }

        [Required]
        [MaxLength(50)]
        public string Geprint { get; set; }

        [Required]
        [MaxLength(50)]
        public string Afgeleverd { get; set; }

        [Required]
        [MaxLength(50)]
        public string Gefactureerd { get; set; }

        [Required]
        [MaxLength(50)]
        public string AfleverAdres { get; set; }

        [Required]
        [MaxLength(50)]
        public string AfleverWoonplaats { get; set; }

        [Required]
        [MaxLength(50)]
        public string AfleverPostcode { get; set; }

        [Required]
        [MaxLength(50)]
        public string AfleverContactpersoon { get; set; }

        [Required]
        [MaxLength(50)]
        public string AfleverTelefoon { get; set; }

        [Required]
        [MaxLength(50)]
        public string AfleverNaam { get; set; }

        [Required]
        [ForeignKey("WerknemersModel")]
        public int WerknemerId { get; set; }

        [Required]
        [MaxLength(50)]
        public string EmailAdres { get; set; }

        [Required]
        [MaxLength(50)]
        public string Contactpersoon { get; set; }

        public ICollection<OrderVlaggenEnMastenRegelsModel> OrderVlaggenEnMastenRegelsModel { get; set; }
        public KlantModel Klant { get; set; }
        public WerknemersModel Werknemer { get; set; }
        /* public OrderVlaggenEnMastenModel Order { get; set; } */
    }
}
