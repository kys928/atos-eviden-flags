using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class WerknemersModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WerknemerId { get; set; }

        [MaxLength(50)]
        public string Werknemer { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Ondergetekende { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Password { get; set; } = string.Empty;

        [Column(TypeName = "TINYINT(1)")]
        public bool Admin { get; set; }

        public ICollection<OrderBedrukteVlaggenModel> OrderBedrukteVlaggenModel { get; set; } =
            new List<OrderBedrukteVlaggenModel>();
        public ICollection<PrijsopgaveBedrukteVlaggenModel> PrijsopgaveBedrukteVlaggenModel { get; set; } =
            new List<PrijsopgaveBedrukteVlaggenModel>();
        public ICollection<PrijsopgaveVlaggenEnMastenModel> PrijsopgaveVlaggenEnMastenModel { get; set; } =
            new List<PrijsopgaveVlaggenEnMastenModel>();
        public ICollection<OrderVlaggenEnMastenModel> OrderVlaggenEnMastenModel { get; set; } =
            new List<OrderVlaggenEnMastenModel>();
        public ICollection<HerinneringModel> Herinnerings { get; set; } =
            new List<HerinneringModel>();
        public ICollection<HuurcontractModel> Huurcontract { get; set; } =
            new List<HuurcontractModel>();
    }
}
