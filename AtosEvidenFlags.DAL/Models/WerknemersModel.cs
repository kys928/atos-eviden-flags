using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class WerknemersModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WerknemerId { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Werknemer { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Ondergetekende { get; private set; }

		[Required]
		[MaxLength(100)]
		public string Password { get; private set; }

		[Required]
        public bool Admin { get; private set; }

        public ICollection<OrderBedrukteVlaggenModel> OrderBedrukteVlaggenModel { get; set; }
        public ICollection<PrijsopgaveBedrukteVlaggenModel> PrijsopgaveBedrukteVlaggenModel { get; set; }
        public ICollection<PrijsopgaveVlaggenEnMastenModel> PrijsopgaveVlaggenEnMastenModel { get; set; }
        public ICollection<OrderVlaggenEnMastenModel> OrderVlaggenEnMastenModel { get; set; }
        public ICollection<HerinneringModel> Herinnering { get; set; }
        public ICollection<HuurcontractModel> Huurcontract { get; set; }
    }
}
