using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class StickerModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StickerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Sticker { get; set; } = string.Empty;
    }
}
