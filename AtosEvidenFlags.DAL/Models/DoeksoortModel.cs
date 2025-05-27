using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class DoeksoortModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DoeksoortId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Doeksoort { get; set; } = string.Empty;
    }
}
