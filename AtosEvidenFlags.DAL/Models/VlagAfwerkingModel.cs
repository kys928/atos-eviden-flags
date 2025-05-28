using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class VlagAfwerkingModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AfwerkingId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Afwerking { get; set; } = string.Empty;
    }
}
