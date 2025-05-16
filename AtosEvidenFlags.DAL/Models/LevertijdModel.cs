using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class LevertijdModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? LevertijdId { get; set; } = null;

        [MaxLength(50)]
        public string? Levertijd { get; set; } = string.Empty;
    }
}
