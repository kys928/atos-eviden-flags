using System.ComponentModel.DataAnnotations;

namespace AtosEvidenFlags.DAL.Models
{
    public class BetalingsvormModel
    {
        [Key]
        public required int BetalingsvormId { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Betalingsvorm { get; set; }
               
    }
}
