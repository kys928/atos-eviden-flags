using System.ComponentModel.DataAnnotations;

namespace AtosEvidenFlags.DAL.Models
{
    public class BetalingsvormModel
    {
        [Key]
        public int? BetalingsvormId { get; set; } = null;

        [MaxLength(255)]
        public string? Betalingsvorm { get; set; } = string.Empty;
    }
}
