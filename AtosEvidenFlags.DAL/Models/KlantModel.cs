using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class KlantModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int? KlantId { get; set; } = null;

        [MaxLength(50)]
        public string? Naam { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Adres { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Woonplaats { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Postcode { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Telefoon { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Fax { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? EmailAdres { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Contactpersoon { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? BTWnummer { get; set; } = string.Empty;

        public string? Notities { get; set; } = string.Empty;

        public int? Debiteurnummer { get; set; } = null;

        [MaxLength(50)]
        public string? FactuurNaam { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? FactuurAdres { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? FactuurWoonplaats { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? FactuurPostcode { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? FactuurContactpersoon { get; set; } = string.Empty;

        public string? NotitiesContactpersoon { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? GevondenIn { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? FactuurEmail { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Geblokkeerd { get; set; } = string.Empty;

        public ICollection<PrijsopgaveBedrukteVlaggenModel> PrijsopgaveBedrukteVlaggen { get; set; } =
            new List<PrijsopgaveBedrukteVlaggenModel>();

        public ICollection<PrijsopgaveVlaggenEnMastenModel> PrijsopgaveVlaggenEnMasten { get; set; } =
            new List<PrijsopgaveVlaggenEnMastenModel>();

        public ICollection<OrderVlaggenEnMastenModel> OrderVlaggenEnMasten { get; set; } =
            new List<OrderVlaggenEnMastenModel>();

        public ICollection<FactuurModel> Factuur { get; set; } = new List<FactuurModel>();

        public ICollection<HerinneringModel> Herinnering { get; set; } =
            new List<HerinneringModel>();

        public ICollection<HuurcontractModel> Huurcontract { get; set; } =
            new List<HuurcontractModel>();

        public ICollection<OrderBedrukteVlaggenModel> OrderBedrukteVlaggen { get; set; } =
            new List<OrderBedrukteVlaggenModel>();
    }
}
