using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class PrijsopgaveVlaggenEnMastenModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PrijsopgaveId { get; set; } //OfferId

        [Required]
        [MaxLength(50)]
        public string Bijzonderheden { get; set; } //Special requirements

        [Required]
        public DateTime DatumPrijsopgave { get; set; } //Offer date

        [Required]
        [ForeignKey("KlantModel")]
        public int KlantId { get; set; } //ClientId

        [Required]
        [MaxLength(50)]
        public string Levertijd { get; set; } //Delivery time

        [Required]
        public double BTW { get; set; } //VAT

        [Required]
        [ForeignKey("WerknemersModel")]
        public int WerknemerId { get; set; } //EmployeeId

        [Required]
        public string Notities { get; set; } //Notes

        [Required]
        [MaxLength(50)]
        public string Geprint { get; set; } //Printed

        [Required]
        public string OfferteInfo { get; set; } //Offer info

        [Required]
        [MaxLength(50)]
        public string EmailAdres { get; set; } //Email address

        [Required]
        [MaxLength(50)]
        public string Contactpersoon { get; set; } //Contact person

        [Required]
        [MaxLength(50)]
        public string Template { get; set; } //Template

        public string Referentie { get; set; } //Reference

        public ICollection<PrijsopgaveVlaggenEnMastenRegelsModel> PrijsopgaveVlaggenEnMastenRegelsModel { get; set; } //Offer lines

        public virtual WerknemersModel Werknemer { get; set; }
        public virtual KlantModel Klant { get; set; }
    }
}
