using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class OrderVlaggenEnMastenRegelsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderRegelId { get; set; }

        [Required]
        [ForeignKey("OrderVlaggenEnMastenModel")]
        public int OrderId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Artikelnummer { get; set; }

        [Required]
        [MaxLength(50)]
        public string Omschrijving { get; set; }

        [Required]
        public int Hoeveelheid { get; set; }

        [Required]
        public decimal Prijs { get; set; }

        [Required]
        public decimal Inkoopprijs { get; set; }

        public string Notities { get; set; }

        [Required]
        public int Sorteervolgorde { get; set; }

        public OrderVlaggenEnMastenModel Order { get; set; }
    }
}
