using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class VlagVerpakkingModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int VerpakkingId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Verpakking { get; set; } = string.Empty;
    }
}
