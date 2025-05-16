using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class OrderBetalingModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BetalingId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Betaling { get; set; } = string.Empty;
    }
}
