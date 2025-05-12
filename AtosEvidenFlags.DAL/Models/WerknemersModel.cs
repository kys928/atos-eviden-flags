using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class WerknemersModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WerknemerId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Werknemer { get; set; }

        [Required]
        [MaxLength(50)]
        public string Ondergetekende { get; set; }

        [Required]
        [MaxLength(100)]
        public string Password { get; set; }

        [Column(TypeName = "TINYINT(1)")]
        [Required]
        public bool Admin { get; set; }

        public ICollection<OrderBedrukteVlaggenModel> OrderBedrukteVlaggenModel { get; set; }
        public ICollection<PrijsopgaveBedrukteVlaggenModel> PrijsopgaveBedrukteVlaggenModel { get; set; }
        public ICollection<PrijsopgaveVlaggenEnMastenModel> PrijsopgaveVlaggenEnMastenModel { get; set; }
        public ICollection<OrderVlaggenEnMastenModel> OrderVlaggenEnMastenModel { get; set; }
        public ICollection<HerinneringModel> Herinnerings { get; set; }
        public ICollection<HuurcontractModel> Huurcontract { get; set; }
    }
}
