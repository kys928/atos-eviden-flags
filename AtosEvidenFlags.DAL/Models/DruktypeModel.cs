using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class DruktypeModel
    {
        [Key]
        public int? TypeId { get; set; } = null;

        [MaxLength(50)]
        public string? Type { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? TypeCode { get; set; } = string.Empty;

        public decimal? Marge { get; set; } = null;

        public decimal? Korting { get; set; } = null;

        [ForeignKey("LeverancierModel")]
        public int? LeverancierId { get; set; } = null;

        public LeverancierModel? Leverancier { get; set; } = null;
    }
}
