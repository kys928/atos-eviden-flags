using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class HerinneringFactuurModel
    {
        [ForeignKey("HerinneringModel")]
        public int? HerinneringId { get; set; } = null;

        [ForeignKey("FactuurModel")]
        public int? FactuurId { get; set; } = null;

        public decimal? OpenstaandBedrag { get; set; } = null;

        public decimal? FactuurBedrag { get; set; } = null;
    }
}
