using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class PrijsopgaveBedrukteVlaggenModel
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PrijsopgaveId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Afwerking { get; set; }

        [Required]
        [MaxLength(50)]
        public string Bijzonderheden { get; set; }

        [Required]
        public DateTime DatumPrijsopgave { get; set; }

        [Required]
        //TODO: KlantId foreign key
        public int KlantId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Levertijd { get; set; }

        [Required]
        [MaxLength(50)]
        public string Materiaal { get; set; }

        [Required]
        [MaxLength(50)]
        public string Verpakking { get; set; }

        [Required]
        //TODO: WerknemerId foreign key
        public int WerknemerId { get; set; }

        [Required]
        public double BTW { get; set; }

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
    }
}
