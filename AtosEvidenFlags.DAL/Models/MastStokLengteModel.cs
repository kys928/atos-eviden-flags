using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class MastStokLengteModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MastId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Lengte { get; set; } = string.Empty;
    }
}
