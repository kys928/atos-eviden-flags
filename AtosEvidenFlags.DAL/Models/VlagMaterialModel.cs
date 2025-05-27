using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class VlagMaterialModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MateriaalId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Materiaal { get; set; } = string.Empty;
    }
}
