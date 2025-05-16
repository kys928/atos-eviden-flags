using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class LeveringModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? LeveringId { get; set; } = null;

        [MaxLength(50)]
        public string? Levering { get; set; } = string.Empty;
    }
}
