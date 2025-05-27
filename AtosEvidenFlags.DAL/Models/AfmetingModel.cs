using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class AfmetingModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FormaatId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Formaat { get; set; } = string.Empty;
    }
}
