using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AtosEvidenFlags.DAL.Models
{
    public class PrijsopgaveVlaggenEnMastenModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PrijsopgaveId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Bijzonderheden { get; set; }

        [Required]
        public DateTime DatumPrijsopgave { get; set; }

        [Required]
        [ForeignKey("KlantModel")]
        public int KlantId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Levertijd { get; set; }

        [Required]
        public double BTW { get; set; }

        [Required]
        [ForeignKey("WerknemersModel")]
        public int WerknemerId { get; set; }

        [Required]
        public string Notities { get; set; }

        [Required]
        [MaxLength(50)]
        public string Geprint { get; set; }

        [Required]
        public string OfferteInfo { get; set; }

        [Required]
        [MaxLength(50)]
        public string EmailAdres { get; set; }

        [Required]
        [MaxLength(50)]
        public string Contactpersoon { get; set; }

        [Required]
        [MaxLength(50)]
        public string Template { get; set; }

        public ICollection<PrijsopgaveVlaggenEnMastenRegelsModel> PrijsopgaveVlaggenEnMastenRegelsModel { get; set; }
    }
}
