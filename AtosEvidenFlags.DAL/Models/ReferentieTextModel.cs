using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class ReferentieTextModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReferentieId { get; set; }

        [Required]
        [MaxLength(255)]
        public string ReferentieText { get; set; } = string.Empty;
    }
}
