using System.ComponentModel.DataAnnotations;

namespace AtosEvidenFlags.DAL.Models
{
    public class BeeldmateriaalModel
    {
        [Key]
        public int? BeeldmateriaalId { get; set; } = null;

        [MaxLength(50)]
        public string? Beeldmateriaal { get; set; } = string.Empty;
    }
}
