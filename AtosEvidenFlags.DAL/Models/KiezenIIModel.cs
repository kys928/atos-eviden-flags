using System.ComponentModel.DataAnnotations;

namespace AtosEvidenFlags.DAL.Models
{
    public class KiezenIIModel
    {
        [Key]
        [MaxLength(50)]
        public string? Kiezen { get; set; } = String.Empty;
    }
}
