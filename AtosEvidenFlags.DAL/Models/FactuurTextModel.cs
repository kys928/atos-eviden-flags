using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class FactuurTextModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? FactuurTextId { get; set; } = null;

        [MaxLength(255)]
        public string? FactuurText { get; set; } = string.Empty;
    }
}
