using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class OrderBedrukteVlaggenModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; private set; }

        [Required]
        [MaxLength(10)]
        public string Ordernummer { get; private set; }

        [Required]
        public DateTime Orderdatum { get; private set; }

        [Required]
        public DateTime Afleverdatum { get; private set; }

        [Required]
        public DateTime Produktiedatum { get; private set; }

        //TODO Foreign key references Klant
        [Required]
        public int KlantId { get; private set; }

        [Required]
        public int LeverancierId { get; private set; }

        [Required]
        [MaxLength(50)]
        public string NaamVlag { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Materiaal { get; private set; }

        [Required]
        [MaxLength(255)]
        public string Afwerking { get; private set; }

        [Required]
        [MaxLength(255)]
        public string Betaling { get; private set; }

        [Required]
        [MaxLength(255)]
        public string Bevestiging { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Verpakking { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Beeldmateriaal { get; private set; }

        [Required]
        public int PrijsopgaveId { get; private set; }

        [Required]
        public int HerhaalOrderId { get; private set; }

        public string Notities { get; private set; }

        public string NotitiesInkoop { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Bijzonderheden { get; private set; }

        [Required]
        public bool Geprint { get; private set; }

        [Required]
        public bool ProduktieKlaar { get; private set; }

        [Required]
        public bool Afgeleverd { get; private set; }

        [Required]
        [MaxLength(15)]
        public string Gefactureerd { get; private set; }

        [Required]
        [ForeignKey("WerknemersModel")]
        public int WerknemerId { get; private set; }

        [Required]
        [MaxLength(255)]
        public string LokatieVlag { get; private set; }

        [Required]
        [MaxLength(5)]
        public string Label { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Levering { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Sticker { get; private set; }

        [Required]
        [MaxLength(50)]
        public string EmailAdres { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Contactpersoon { get; private set; }

        public ICollection<OrderBedrukteVlaggenRegelsModel> OrderBedrukteVlaggenRegelsModel { get; set;}
    }
}
