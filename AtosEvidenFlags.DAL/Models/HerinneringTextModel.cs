using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class HerinneringTextModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? HerinneringTextId { get; set; } = null;

        [MaxLength(50)]
        public string? HerinneringText { get; set; } = string.Empty;

        public string? HerinneringTextBrief { get; set; } = string.Empty;
    }
}
