using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class VoorraadTextModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int VoorraadTextId { get; set; }

        [Required]
        [MaxLength(100)]
        public string VoorraadText { get; set; } = string.Empty;
    }
}
