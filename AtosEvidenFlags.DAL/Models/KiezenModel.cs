using System.ComponentModel.DataAnnotations;

namespace AtosEvidenFlags.DAL.Models
{
    public class KiezenModel
    {
        [Key]
        [MaxLength(50)]
        public string? Kiezen { get; set; } = string.Empty;
    }
}
